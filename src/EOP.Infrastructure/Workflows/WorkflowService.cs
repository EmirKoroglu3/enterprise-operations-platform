using System.Text.Json;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Workflows;
using EOP.Application.Workflows.Models;
using EOP.BuildingBlocks.Authorization;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Decisions.Entities;
using EOP.Domain.Meetings.Entities;
using EOP.Domain.Tasks.Entities;
using EOP.Domain.Workflows.Entities;
using EOP.Domain.Workflows.Enums;
using EOP.Infrastructure.Administration;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Exceptions;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;
using NCalc;

namespace EOP.Infrastructure.Workflows;

internal sealed class WorkflowService : IWorkflowService
{
    private const string WorkflowReadPermission = "workflows.read";
    private const string WorkflowManagePermission = "workflows.manage";
    private const string WorkflowExecutePermission = "workflows.execute";
    private const string WorkflowApprovePermission = "workflows.approve";

    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPermissionService _permissionService;
    private readonly IReadOnlyList<IWorkflowVariableAdapter> _variableAdapters;

    public WorkflowService(
        ApplicationDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IPermissionService permissionService,
        IEnumerable<IWorkflowVariableAdapter>? variableAdapters = null)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _permissionService = permissionService;

        _variableAdapters = (variableAdapters ?? [])
            .Append(new TaskWorkflowVariableAdapter(dbContext))
            .Append(new DecisionWorkflowVariableAdapter(dbContext))
            .Append(new MeetingWorkflowVariableAdapter(dbContext))
            .GroupBy(a => a.GetType())
            .Select(g => g.First())
            .ToList();
    }

    // Definitions

    public async Task<Result<PaginatedList<WorkflowDefinitionListItemDto>>> SearchDefinitionsAsync(
        PaginationRequest pagination,
        WorkflowSearchFilter filter,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<WorkflowDefinitionListItemDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<PaginatedList<WorkflowDefinitionListItemDto>>(
                Error.Forbidden("Workflows.AccessDenied", "You do not have access to workflows."));
        }

        var query = _dbContext.WorkflowDefinitions.AsNoTracking().Where(w => w.TenantId == tenantId);
        if (filter.CategoryId.HasValue) query = query.Where(w => w.CategoryId == filter.CategoryId.Value);
        if (filter.IsActive.HasValue) query = query.Where(w => w.IsActive == filter.IsActive.Value);
        if (filter.PublishedState.HasValue)
        {
            query = filter.PublishedState.Value switch
            {
                WorkflowLifecycleState.Published => query.Where(w => w.PublishedVersionId.HasValue),
                WorkflowLifecycleState.Draft => query.Where(w => !w.PublishedVersionId.HasValue),
                _ => query
            };
        }

        if (!string.IsNullOrWhiteSpace(filter.Keywords))
        {
            var kw = filter.Keywords.Trim();
            query = query.Where(w =>
                EF.Functions.ILike(w.Name, $"%{kw}%") ||
                EF.Functions.ILike(w.Code, $"%{kw}%") ||
                (w.Description != null && EF.Functions.ILike(w.Description, $"%{kw}%")));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(w => w.CreatedAt)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(w => new WorkflowDefinitionListItemDto(
                w.Id,
                w.Name,
                w.Code,
                w.Description,
                w.CategoryId,
                w.IsActive,
                w.PublishedVersionId,
                w.CreatedAt))
            .ToListAsync(ct);

        return Result.Success(new PaginatedList<WorkflowDefinitionListItemDto>(items, totalCount, pagination.PageNumber, pagination.PageSize));
    }

    public async Task<Result<WorkflowDefinitionDetailDto>> GetDefinitionByIdAsync(Guid workflowDefinitionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<WorkflowDefinitionDetailDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<WorkflowDefinitionDetailDto>(
                Error.Forbidden("Workflows.AccessDenied", "You do not have access to workflows."));
        }

        var definition = await _dbContext.WorkflowDefinitions
            .Include(w => w.Versions)
            .AsSplitQuery()
            .FirstOrDefaultAsync(w => w.TenantId == tenantId && w.Id == workflowDefinitionId, ct);

        if (definition is null)
        {
            return Result.Failure<WorkflowDefinitionDetailDto>(Error.NotFound("Workflows.NotFound", "Workflow was not found."));
        }

        var versions = definition.Versions
            .OrderByDescending(v => v.VersionNumber)
            .Select(v => new WorkflowVersionSummaryDto(
                v.Id,
                v.VersionNumber,
                v.State,
                v.Changelog,
                v.IsActive,
                NodeCount: 0,
                EdgeCount: 0,
                v.CreatedAt))
            .ToList();

        return Result.Success(
            new WorkflowDefinitionDetailDto(
                definition.Id,
                definition.Name,
                definition.Code,
                definition.Description,
                definition.CategoryId,
                definition.IsActive,
                definition.PublishedVersionId,
                versions,
                definition.CreatedAt));
    }

    public async Task<Result<Guid>> CreateDefinitionAsync(CreateWorkflowDefinitionRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        try
        {
            var entity = WorkflowDefinition.Create(
                tenantId,
                request.Name,
                request.Code,
                request.Description,
                request.CategoryId,
                userId,
                _dateTimeProvider.UtcNow);

            _dbContext.WorkflowDefinitions.Add(entity);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Workflows.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateDefinitionAsync(Guid workflowDefinitionId, UpdateWorkflowDefinitionRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var entity = await _dbContext.WorkflowDefinitions.FirstOrDefaultAsync(w => w.TenantId == tenantId && w.Id == workflowDefinitionId, ct);
        if (entity is null) return Result.Failure(Error.NotFound("Workflows.NotFound", "Workflow was not found."));

        try
        {
            entity.Update(request.Name, request.Code, request.Description, request.CategoryId, request.IsActive, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Workflows.Invalid", ex.Message));
        }
    }

    public async Task<Result> DeleteDefinitionAsync(Guid workflowDefinitionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var entity = await _dbContext.WorkflowDefinitions.FirstOrDefaultAsync(w => w.TenantId == tenantId && w.Id == workflowDefinitionId, ct);
        if (entity is null) return Result.Failure(Error.NotFound("Workflows.NotFound", "Workflow was not found."));

        _dbContext.WorkflowDefinitions.Remove(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public Task<Result> ActivateDefinitionAsync(Guid workflowDefinitionId, CancellationToken ct = default) =>
        SetDefinitionActiveAsync(workflowDefinitionId, isActive: true, ct);

    public Task<Result> DeactivateDefinitionAsync(Guid workflowDefinitionId, CancellationToken ct = default) =>
        SetDefinitionActiveAsync(workflowDefinitionId, isActive: false, ct);

    // Versions

    public async Task<Result<WorkflowVersionDetailDto>> GetVersionByIdAsync(Guid workflowVersionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<WorkflowVersionDetailDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<WorkflowVersionDetailDto>(
                Error.Forbidden("Workflows.AccessDenied", "You do not have access to workflows."));
        }

        var version = await _dbContext.WorkflowVersions
            .Include(v => v.Nodes)
            .Include(v => v.Edges)
            .AsSplitQuery()
            .FirstOrDefaultAsync(v => v.TenantId == tenantId && v.Id == workflowVersionId, ct);

        if (version is null) return Result.Failure<WorkflowVersionDetailDto>(Error.NotFound("Workflows.VersionNotFound", "Workflow version was not found."));

        var nodes = version.Nodes
            .Select(n => new WorkflowNodeDto(n.Id, n.NodeType, n.Name, n.ConfigJson, n.IsActive, n.PositionX, n.PositionY, n.Width, n.Height))
            .ToList();
        var edges = version.Edges
            .Select(e => new WorkflowEdgeDto(e.Id, e.FromNodeId, e.ToNodeId, e.EdgeType, e.ConditionExpression))
            .ToList();

        var dto = new WorkflowVersionDetailDto(
            version.Id,
            version.WorkflowDefinitionId,
            version.VersionNumber,
            version.State,
            version.Changelog,
            version.IsActive,
            new WorkflowDesignerFoundationDto("v1"),
            nodes,
            edges,
            version.CreatedAt);

        return Result.Success(dto);
    }

    public async Task<Result<Guid>> CreateDraftVersionAsync(Guid workflowDefinitionId, string? changelog, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var wf = await _dbContext.WorkflowDefinitions
            .Include(w => w.Versions)
            .FirstOrDefaultAsync(w => w.TenantId == tenantId && w.Id == workflowDefinitionId, ct);

        if (wf is null) return Result.Failure<Guid>(Error.NotFound("Workflows.NotFound", "Workflow was not found."));

        try
        {
            var v = wf.CreateDraftVersion(changelog, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(v.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Workflows.Invalid", ex.Message));
        }
    }

    public async Task<Result> PublishVersionAsync(Guid workflowDefinitionId, Guid workflowVersionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var wf = await _dbContext.WorkflowDefinitions
            .Include(w => w.Versions)
                .ThenInclude(v => v.Nodes)
            .FirstOrDefaultAsync(w => w.TenantId == tenantId && w.Id == workflowDefinitionId, ct);

        if (wf is null) return Result.Failure(Error.NotFound("Workflows.NotFound", "Workflow was not found."));

        try
        {
            wf.PublishVersion(workflowVersionId, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Workflows.Invalid", ex.Message));
        }
    }

    public async Task<Result> UnpublishDefinitionAsync(Guid workflowDefinitionId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var wf = await _dbContext.WorkflowDefinitions.FirstOrDefaultAsync(w => w.TenantId == tenantId && w.Id == workflowDefinitionId, ct);
        if (wf is null) return Result.Failure(Error.NotFound("Workflows.NotFound", "Workflow was not found."));

        _dbContext.Entry(wf).Property(w => w.PublishedVersionId).CurrentValue = null;
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public Task<Result> ActivateVersionAsync(Guid workflowVersionId, CancellationToken ct = default) =>
        SetVersionActiveAsync(workflowVersionId, isActive: true, ct);

    public Task<Result> DeactivateVersionAsync(Guid workflowVersionId, CancellationToken ct = default) =>
        SetVersionActiveAsync(workflowVersionId, isActive: false, ct);

    // Graph editing

    public async Task<Result<Guid>> AddNodeAsync(Guid workflowVersionId, AddWorkflowNodeRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var version = await _dbContext.WorkflowVersions
            .Include(v => v.Nodes)
            .Include(v => v.Edges)
            .FirstOrDefaultAsync(v => v.TenantId == tenantId && v.Id == workflowVersionId, ct);

        if (version is null) return Result.Failure<Guid>(Error.NotFound("Workflows.VersionNotFound", "Workflow version was not found."));

        try
        {
            var node = version.AddNode(
                request.NodeType,
                request.Name,
                request.ConfigJson,
                request.PositionX,
                request.PositionY,
                request.Width,
                request.Height,
                userId,
                _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(node.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Workflows.Invalid", ex.Message));
        }
    }

    public async Task<Result> RemoveNodeAsync(Guid workflowVersionId, Guid nodeId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var version = await _dbContext.WorkflowVersions
            .Include(v => v.Nodes)
            .Include(v => v.Edges)
            .FirstOrDefaultAsync(v => v.TenantId == tenantId && v.Id == workflowVersionId, ct);

        if (version is null) return Result.Failure(Error.NotFound("Workflows.VersionNotFound", "Workflow version was not found."));

        version.RemoveNode(nodeId, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<Guid>> AddEdgeAsync(Guid workflowVersionId, AddWorkflowEdgeRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var version = await _dbContext.WorkflowVersions
            .Include(v => v.Nodes)
            .Include(v => v.Edges)
            .FirstOrDefaultAsync(v => v.TenantId == tenantId && v.Id == workflowVersionId, ct);

        if (version is null) return Result.Failure<Guid>(Error.NotFound("Workflows.VersionNotFound", "Workflow version was not found."));

        try
        {
            var edge = version.AddEdge(request.FromNodeId, request.ToNodeId, request.EdgeType, request.ConditionExpression, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(edge.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Workflows.Invalid", ex.Message));
        }
    }

    public async Task<Result> RemoveEdgeAsync(Guid workflowVersionId, Guid edgeId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var version = await _dbContext.WorkflowVersions
            .Include(v => v.Nodes)
            .Include(v => v.Edges)
            .FirstOrDefaultAsync(v => v.TenantId == tenantId && v.Id == workflowVersionId, ct);

        if (version is null) return Result.Failure(Error.NotFound("Workflows.VersionNotFound", "Workflow version was not found."));

        version.RemoveEdge(edgeId, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Run instances

    public async Task<Result<Guid>> StartInstanceAsync(StartWorkflowInstanceRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasExecuteAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to execute workflows."));
        }

        var now = _dateTimeProvider.UtcNow;

        var definition = await _dbContext.WorkflowDefinitions
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.TenantId == tenantId && w.Id == request.WorkflowDefinitionId, ct);

        if (definition is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Workflows.NotFound", "Workflow was not found."));
        }

        var versionId = request.WorkflowVersionId ?? definition.PublishedVersionId;
        if (!versionId.HasValue)
        {
            return Result.Failure<Guid>(Error.Validation("Workflows.VersionRequired", "Workflow must have a published version (or explicit version id)."));
        }

        var version = await LoadVersionGraphAsync(tenantId, versionId.Value, ct);
        if (version is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Workflows.VersionNotFound", "Workflow version was not found."));
        }

        if (!definition.IsActive || !version.IsActive)
        {
            return Result.Failure<Guid>(Error.Validation("Workflows.Inactive", "Inactive workflow cannot be executed."));
        }

        var startNode = version.Nodes.FirstOrDefault(n => n.NodeType == WorkflowNodeType.Start && n.IsActive);
        if (startNode is null)
        {
            return Result.Failure<Guid>(Error.Validation("Workflows.MissingStart", "Workflow must have an active Start node."));
        }

        var primaryType = ParseAttachedObjectType(request.PrimaryLink.ObjectType);
        var instance = WorkflowInstance.Create(
            tenantId,
            definition.Id,
            version.Id,
            WorkflowLinkedObject.Create(tenantId, Guid.Empty, primaryType, request.PrimaryLink.ObjectId, request.PrimaryLink.ExternalReference),
            request.VariablesJson,
            userId,
            now);

        _dbContext.WorkflowInstances.Add(instance);
        await _unitOfWork.SaveChangesAsync(ct);

        if (request.AdditionalLinks is { Count: > 0 })
        {
            foreach (var link in request.AdditionalLinks)
            {
                instance.AddLink(ParseAttachedObjectType(link.ObjectType), link.ObjectId, link.ExternalReference, userId, now);
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }

        var nextNodeId = await ResolveNextNodeIdAsync(version, startNode.Id, instance, ct);
        instance.Start(startNode.Id, nextNodeId, userId, now);
        await _unitOfWork.SaveChangesAsync(ct);

        await RunEngineAsync(instance.Id, ct);
        return Result.Success(instance.Id);
    }

    public async Task<Result<WorkflowInstanceDetailDto>> GetInstanceByIdAsync(Guid workflowInstanceId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<WorkflowInstanceDetailDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<WorkflowInstanceDetailDto>(
                Error.Forbidden("Workflows.AccessDenied", "You do not have access to workflows."));
        }

        var instance = await _dbContext.WorkflowInstances
            .Include(i => i.LinkedObjects)
            .Include(i => i.Steps)
            .Include(i => i.Events)
            .Include(i => i.Approvals).ThenInclude(a => a.Assignees)
            .Include(i => i.Approvals).ThenInclude(a => a.Records)
            .AsSplitQuery()
            .FirstOrDefaultAsync(i => i.TenantId == tenantId && i.Id == workflowInstanceId, ct);

        if (instance is null)
        {
            return Result.Failure<WorkflowInstanceDetailDto>(Error.NotFound("Workflows.InstanceNotFound", "Workflow instance was not found."));
        }

        return Result.Success(MapInstanceDetail(instance));
    }

    public async Task<Result> PauseInstanceAsync(Guid workflowInstanceId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasExecuteAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to execute workflows."));
        }

        var instance = await _dbContext.WorkflowInstances.FirstOrDefaultAsync(i => i.TenantId == tenantId && i.Id == workflowInstanceId, ct);
        if (instance is null) return Result.Failure(Error.NotFound("Workflows.InstanceNotFound", "Workflow instance was not found."));

        instance.Pause(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> ResumeInstanceAsync(Guid workflowInstanceId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasExecuteAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to execute workflows."));
        }

        var instance = await _dbContext.WorkflowInstances.FirstOrDefaultAsync(i => i.TenantId == tenantId && i.Id == workflowInstanceId, ct);
        if (instance is null) return Result.Failure(Error.NotFound("Workflows.InstanceNotFound", "Workflow instance was not found."));

        instance.Resume(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);

        await RunEngineAsync(instance.Id, ct);
        return Result.Success();
    }

    public async Task<Result> CancelInstanceAsync(Guid workflowInstanceId, string reason, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasExecuteAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to execute workflows."));
        }

        var instance = await _dbContext.WorkflowInstances.FirstOrDefaultAsync(i => i.TenantId == tenantId && i.Id == workflowInstanceId, ct);
        if (instance is null) return Result.Failure(Error.NotFound("Workflows.InstanceNotFound", "Workflow instance was not found."));

        instance.Cancel(reason, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> CompleteInstanceAsync(Guid workflowInstanceId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasExecuteAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to execute workflows."));
        }

        var instance = await _dbContext.WorkflowInstances.FirstOrDefaultAsync(i => i.TenantId == tenantId && i.Id == workflowInstanceId, ct);
        if (instance is null) return Result.Failure(Error.NotFound("Workflows.InstanceNotFound", "Workflow instance was not found."));

        instance.Complete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Approvals

    public async Task<Result<IReadOnlyList<WorkflowApprovalQueueItemDto>>> GetApprovalQueueAsync(Guid? assigneeUserId = null, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<WorkflowApprovalQueueItemDto>>();
        }

        if (!await HasApproveAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<WorkflowApprovalQueueItemDto>>(
                Error.Forbidden("Workflows.AccessDenied", "You do not have access to approvals."));
        }

        var q = _dbContext.WorkflowApprovalRequests.AsNoTracking()
            .Include(a => a.Assignees)
            .Where(a => a.TenantId == tenantId && a.Decision == WorkflowApprovalDecision.Pending);

        if (assigneeUserId.HasValue)
        {
            var uid = assigneeUserId.Value;
            q = q.Where(a => a.Assignees.Any(x => x.UserId == uid));
        }

        var items = await q
            .OrderBy(a => a.DueAt ?? DateTimeOffset.MaxValue)
            .ThenByDescending(a => a.CreatedAt)
            .Take(200)
            .Select(a => new
            {
                Approval = a,
                Instance = _dbContext.WorkflowInstances.AsNoTracking().FirstOrDefault(i => i.Id == a.WorkflowInstanceId && i.TenantId == tenantId),
                PrimaryLink = _dbContext.WorkflowLinkedObjects.AsNoTracking()
                    .Where(l => l.WorkflowInstanceId == a.WorkflowInstanceId && l.TenantId == tenantId)
                    .OrderBy(l => l.CreatedAt)
                    .Select(l => new { l.ObjectType, l.ObjectId, l.ExternalReference })
                    .FirstOrDefault()
            })
            .ToListAsync(ct);

        var dtos = items
            .Where(x => x.Instance is not null && x.PrimaryLink is not null)
            .Select(x => new WorkflowApprovalQueueItemDto(
                x.Approval.Id,
                x.Approval.WorkflowInstanceId,
                x.Instance!.WorkflowDefinitionId,
                x.Instance.WorkflowVersionId,
                x.Approval.NodeId,
                x.Approval.Mode,
                x.Approval.DueAt,
                new WorkflowAttachedObjectLinkDto(
                    x.PrimaryLink!.ObjectType.ToString(),
                    x.PrimaryLink.ObjectId,
                    x.PrimaryLink.ExternalReference),
                x.Approval.CreatedAt))
            .ToList();

        return Result.Success<IReadOnlyList<WorkflowApprovalQueueItemDto>>(dtos);
    }

    public async Task<Result> ApproveAsync(Guid workflowInstanceId, Guid approvalRequestId, ApproveWorkflowRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasApproveAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have access to approvals."));
        }

        var instance = await _dbContext.WorkflowInstances
            .Include(i => i.Approvals).ThenInclude(a => a.Assignees)
            .Include(i => i.Approvals).ThenInclude(a => a.Records)
            .FirstOrDefaultAsync(i => i.TenantId == tenantId && i.Id == workflowInstanceId, ct);

        if (instance is null) return Result.Failure(Error.NotFound("Workflows.InstanceNotFound", "Workflow instance was not found."));

        var approval = instance.Approvals.FirstOrDefault(a => a.Id == approvalRequestId);
        if (approval is null) return Result.Failure(Error.NotFound("Workflows.ApprovalNotFound", "Approval request was not found."));

        try
        {
            approval.Approve(request.ApproverUserId, request.Note, actorUserId: userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Workflows.Invalid", ex.Message));
        }

        if (approval.Decision is WorkflowApprovalDecision.Approved or WorkflowApprovalDecision.AutoApproved)
        {
            await RunEngineAsync(instance.Id, ct);
        }

        return Result.Success();
    }

    public async Task<Result> RejectAsync(Guid workflowInstanceId, Guid approvalRequestId, RejectWorkflowRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasApproveAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have access to approvals."));
        }

        var instance = await _dbContext.WorkflowInstances
            .Include(i => i.Approvals).ThenInclude(a => a.Assignees)
            .Include(i => i.Approvals).ThenInclude(a => a.Records)
            .FirstOrDefaultAsync(i => i.TenantId == tenantId && i.Id == workflowInstanceId, ct);

        if (instance is null) return Result.Failure(Error.NotFound("Workflows.InstanceNotFound", "Workflow instance was not found."));

        var approval = instance.Approvals.FirstOrDefault(a => a.Id == approvalRequestId);
        if (approval is null) return Result.Failure(Error.NotFound("Workflows.ApprovalNotFound", "Approval request was not found."));

        try
        {
            approval.Reject(request.ApproverUserId, request.Reason, actorUserId: userId, _dateTimeProvider.UtcNow);
            instance.Cancel($"Rejected: {request.Reason}", userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Workflows.Invalid", ex.Message));
        }
    }

    // Conditions

    public async Task<Result<WorkflowConditionEvaluationResultDto>> EvaluateConditionAsync(
        WorkflowConditionEvaluationRequest request,
        CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<WorkflowConditionEvaluationResultDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<WorkflowConditionEvaluationResultDto>(
                Error.Forbidden("Workflows.AccessDenied", "You do not have access to workflows."));
        }

        try
        {
            var vars = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            vars.Merge(ParseVariablesJson(request.VariablesJson));

            if (request.ContextObject is not null)
            {
                var type = ParseAttachedObjectType(request.ContextObject.ObjectType);
                var adapter = _variableAdapters.FirstOrDefault(a => a.CanHandle(type));
                if (adapter is not null)
                {
                    var ctxVars = await adapter.GetVariablesAsync(tenantId, request.ContextObject.ObjectId, ct);
                    vars.Merge(ctxVars);
                }
            }

            var isMatch = EvaluateExpression(request.Expression, vars);
            return Result.Success(new WorkflowConditionEvaluationResultDto(isMatch, Details: null));
        }
        catch (Exception ex)
        {
            return Result.Failure<WorkflowConditionEvaluationResultDto>(
                Error.Validation("Workflows.InvalidExpression", $"Condition evaluation failed: {ex.Message}"));
        }
    }

    // Dashboard / widgets

    public async Task<Result<WorkflowDashboardDto>> GetDashboardAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<WorkflowDashboardDto>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<WorkflowDashboardDto>(
                Error.Forbidden("Workflows.AccessDenied", "You do not have access to workflows."));
        }

        var byStatus = await _dbContext.WorkflowInstances.AsNoTracking()
            .Where(i => i.TenantId == tenantId)
            .GroupBy(i => i.Status)
            .Select(g => new WorkflowCountByRunStatusDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var byState = await _dbContext.WorkflowVersions.AsNoTracking()
            .Where(v => v.TenantId == tenantId)
            .GroupBy(v => v.State)
            .Select(g => new WorkflowCountByLifecycleStateDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var approvals = (await GetApprovalQueueAsync(assigneeUserId: userId, ct)).Value ?? [];

        var recent = await _dbContext.WorkflowInstances.AsNoTracking()
            .Where(i => i.TenantId == tenantId)
            .OrderByDescending(i => i.CreatedAt)
            .Take(10)
            .Select(i => new WorkflowInstanceListItemDto(
                i.Id,
                i.WorkflowDefinitionId,
                i.WorkflowVersionId,
                i.Status,
                i.CurrentNodeId,
                i.PreviousNodeId,
                i.NextNodeId,
                new WorkflowAttachedObjectLinkDto("External", Guid.Empty, null),
                i.CreatedAt))
            .ToListAsync(ct);

        // enrich primary link for recent (small N)
        var recentIds = recent.Select(r => r.Id).ToList();
        var links = await _dbContext.WorkflowLinkedObjects.AsNoTracking()
            .Where(l => l.TenantId == tenantId && recentIds.Contains(l.WorkflowInstanceId))
            .GroupBy(l => l.WorkflowInstanceId)
            .Select(g => new
            {
                InstanceId = g.Key,
                Link = g.OrderBy(x => x.CreatedAt).Select(x => new WorkflowAttachedObjectLinkDto(x.ObjectType.ToString(), x.ObjectId, x.ExternalReference)).FirstOrDefault()
            })
            .ToListAsync(ct);

        var linkMap = links.Where(x => x.Link is not null).ToDictionary(x => x.InstanceId, x => x.Link!);
        var recentEnriched = recent
            .Select(r => linkMap.TryGetValue(r.Id, out var l) ? r with { PrimaryLink = l } : r)
            .ToList();

        return Result.Success(new WorkflowDashboardDto(byStatus, byState, approvals, recentEnriched));
    }

    // Catalog

    public async Task<Result<IReadOnlyList<WorkflowCategoryDto>>> GetCategoriesAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<WorkflowCategoryDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<WorkflowCategoryDto>>(
                Error.Forbidden("Workflows.AccessDenied", "You do not have access to workflows."));
        }

        var items = await _dbContext.WorkflowCategories.AsNoTracking()
            .Where(c => c.TenantId == tenantId)
            .OrderBy(c => c.Name)
            .Select(c => new WorkflowCategoryDto(c.Id, c.Name, c.Code, c.Color, c.IsActive))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<WorkflowCategoryDto>>(items);
    }

    public async Task<Result<Guid>> CreateCategoryAsync(string name, string code, string? color, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        try
        {
            var entity = WorkflowCategory.Create(tenantId, name, code, color, userId, _dateTimeProvider.UtcNow);
            _dbContext.WorkflowCategories.Add(entity);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Workflows.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateCategoryAsync(Guid categoryId, string name, string code, string? color, bool isActive, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var entity = await _dbContext.WorkflowCategories.FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == categoryId, ct);
        if (entity is null) return Result.Failure(Error.NotFound("Workflows.CategoryNotFound", "Workflow category was not found."));

        try
        {
            entity.Update(name, code, color, isActive, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Workflows.Invalid", ex.Message));
        }
    }

    public async Task<Result> DeleteCategoryAsync(Guid categoryId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var entity = await _dbContext.WorkflowCategories.FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == categoryId, ct);
        if (entity is null) return Result.Failure(Error.NotFound("Workflows.CategoryNotFound", "Workflow category was not found."));

        _dbContext.WorkflowCategories.Remove(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<WorkflowTemplateDto>>> GetTemplatesAsync(CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<WorkflowTemplateDto>>();
        }

        if (!await HasReadAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<IReadOnlyList<WorkflowTemplateDto>>(
                Error.Forbidden("Workflows.AccessDenied", "You do not have access to workflows."));
        }

        var items = await _dbContext.WorkflowTemplates.AsNoTracking()
            .Where(t => t.TenantId == tenantId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new WorkflowTemplateDto(t.Id, t.Name, t.Description, t.CategoryId, t.DefinitionJson, t.IsActive))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<WorkflowTemplateDto>>(items);
    }

    public async Task<Result<Guid>> CreateTemplateAsync(CreateWorkflowTemplateRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure<Guid>(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        try
        {
            var entity = WorkflowTemplate.Create(
                tenantId,
                request.Name,
                request.Description,
                request.CategoryId,
                request.DefinitionJson,
                graphJson: null,
                WorkflowTemplateScope.Tenant,
                companyId: null,
                departmentId: null,
                isSystem: false,
                sourceWorkflowDefinitionId: null,
                userId,
                _dateTimeProvider.UtcNow);

            _dbContext.WorkflowTemplates.Add(entity);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success(entity.Id);
        }
        catch (DomainException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Workflows.Invalid", ex.Message));
        }
    }

    public async Task<Result> UpdateTemplateAsync(Guid templateId, UpdateWorkflowTemplateRequest request, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var entity = await _dbContext.WorkflowTemplates.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == templateId, ct);
        if (entity is null) return Result.Failure(Error.NotFound("Workflows.TemplateNotFound", "Workflow template was not found."));

        try
        {
            entity.Update(
                request.Name,
                request.Description,
                request.CategoryId,
                request.DefinitionJson,
                graphJson: entity.GraphJson,
                entity.Scope,
                entity.CompanyId,
                entity.DepartmentId,
                entity.IsSystem,
                request.IsActive,
                userId,
                _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Workflows.Invalid", ex.Message));
        }
    }

    public async Task<Result> DeleteTemplateAsync(Guid templateId, CancellationToken ct = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var entity = await _dbContext.WorkflowTemplates.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == templateId, ct);
        if (entity is null) return Result.Failure(Error.NotFound("Workflows.TemplateNotFound", "Workflow template was not found."));

        _dbContext.WorkflowTemplates.Remove(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    // Engine internals

    private async Task RunEngineAsync(Guid workflowInstanceId, CancellationToken ct)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return;
        }

        var instance = await _dbContext.WorkflowInstances
            .Include(i => i.LinkedObjects)
            .Include(i => i.Approvals).ThenInclude(a => a.Assignees)
            .Include(i => i.Approvals).ThenInclude(a => a.Records)
            .Include(i => i.Steps)
            .FirstOrDefaultAsync(i => i.TenantId == tenantId && i.Id == workflowInstanceId, ct);

        if (instance is null) return;
        if (instance.Status is WorkflowRunStatus.Completed or WorkflowRunStatus.Cancelled or WorkflowRunStatus.Failed) return;
        if (instance.Status == WorkflowRunStatus.Paused) return;

        var version = await LoadVersionGraphAsync(tenantId, instance.WorkflowVersionId, ct);
        if (version is null)
        {
            instance.Cancel("Workflow version not found.", userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return;
        }

        var currentNodeId = instance.CurrentNodeId;
        if (!currentNodeId.HasValue) return;

        var currentNode = version.Nodes.FirstOrDefault(n => n.Id == currentNodeId.Value);
        if (currentNode is null) return;

        // Safety valve: prevent accidental infinite loops
        var maxSteps = 250;
        var processed = 0;

        while (processed++ < maxSteps)
        {
            if (instance.Status != WorkflowRunStatus.Running) break;
            currentNodeId = instance.CurrentNodeId;
            if (!currentNodeId.HasValue) break;

            currentNode = version.Nodes.FirstOrDefault(n => n.Id == currentNodeId.Value);
            if (currentNode is null) break;

            if (!currentNode.IsActive)
            {
                instance.Cancel("Workflow node is inactive.", userId, _dateTimeProvider.UtcNow);
                break;
            }

            // Approval: stop engine until resolved
            if (currentNode.NodeType == WorkflowNodeType.Approval)
            {
                var existingPending = instance.Approvals.Any(a =>
                    a.NodeId == currentNode.Id &&
                    a.Decision == WorkflowApprovalDecision.Pending);

                if (!existingPending)
                {
                    var cfg = ParseApprovalConfigOrDefault(currentNode.ConfigJson);
                    instance.CreateApproval(
                        currentNode.Id,
                        cfg.Mode,
                        cfg.UserApproverIds,
                        cfg.DepartmentId,
                        cfg.RoleId,
                        cfg.DueAt,
                        createdByUserId: userId,
                        _dateTimeProvider.UtcNow);

                    instance.ExitStep(
                        instance.EnterStep(currentNode.Id, userId, _dateTimeProvider.UtcNow).Id,
                        userId,
                        _dateTimeProvider.UtcNow,
                        "Approval assigned.");
                }

                break;
            }

            // Enter/exit step for non-approval nodes
            var step = instance.EnterStep(currentNode.Id, userId, _dateTimeProvider.UtcNow);
            instance.ExitStep(step.Id, userId, _dateTimeProvider.UtcNow, note: null);

            if (currentNode.NodeType == WorkflowNodeType.End)
            {
                instance.Complete(userId, _dateTimeProvider.UtcNow);
                break;
            }

            // If current node had an approval that is now approved, continue.
            if (currentNode.NodeType == WorkflowNodeType.Approval)
            {
                var pending = instance.Approvals.Any(a => a.NodeId == currentNode.Id && a.Decision == WorkflowApprovalDecision.Pending);
                if (pending) break;
            }

            var nextNodeId = await ResolveNextNodeIdAsync(version, currentNode.Id, instance, ct);
            _dbContext.Entry(instance).Property(i => i.NextNodeId).CurrentValue = nextNodeId;

            if (!nextNodeId.HasValue)
            {
                instance.Cancel("Workflow has no valid outgoing edge.", userId, _dateTimeProvider.UtcNow);
                break;
            }

            instance.EnterStep(nextNodeId.Value, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);

            if (version.Nodes.FirstOrDefault(n => n.Id == nextNodeId.Value)?.NodeType == WorkflowNodeType.Approval)
            {
                break;
            }
        }

        if (processed >= maxSteps)
        {
            instance.Cancel("Workflow execution exceeded step limit.", userId, _dateTimeProvider.UtcNow);
        }

        await _unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Guid?> ResolveNextNodeIdAsync(
        WorkflowVersion version,
        Guid fromNodeId,
        WorkflowInstance instance,
        CancellationToken ct)
    {
        var outgoing = version.Edges
            .Where(e => e.FromNodeId == fromNodeId)
            .ToList();

        if (outgoing.Count == 0) return null;
        if (outgoing.Count == 1 && string.IsNullOrWhiteSpace(outgoing[0].ConditionExpression)) return outgoing[0].ToNodeId;

        var tenantId = instance.TenantId;
        var variables = await BuildEvaluationVariablesAsync(tenantId, instance, ct);

        // Prefer condition edges that match
        foreach (var edge in outgoing.Where(e => !string.IsNullOrWhiteSpace(e.ConditionExpression)))
        {
            var ok = EvaluateExpression(edge.ConditionExpression!, variables);
            if (ok) return edge.ToNodeId;
        }

        // Fallback: Default edge or first edge
        var fallback = outgoing.FirstOrDefault(e => e.EdgeType == WorkflowEdgeType.Default) ?? outgoing.First();
        return fallback.ToNodeId;
    }

    private async Task<Dictionary<string, object?>> BuildEvaluationVariablesAsync(Guid tenantId, WorkflowInstance instance, CancellationToken ct)
    {
        var vars = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        // instance variables
        vars.Merge(ParseVariablesJson(instance.VariablesJson));

        // primary link variables (first linked object)
        var primary = instance.LinkedObjects.OrderBy(l => l.CreatedAt).FirstOrDefault();
        if (primary is not null)
        {
            var adapter = _variableAdapters.FirstOrDefault(a => a.CanHandle(primary.ObjectType));
            if (adapter is not null)
            {
                var linked = await adapter.GetVariablesAsync(tenantId, primary.ObjectId, ct);
                vars.Merge(linked);
            }
        }

        return vars;
    }

    // Helpers / mapping

    private static WorkflowAttachedObjectType ParseAttachedObjectType(string objectType)
    {
        if (Enum.TryParse<WorkflowAttachedObjectType>(objectType, ignoreCase: true, out var parsed))
        {
            return parsed;
        }

        return WorkflowAttachedObjectType.External;
    }

    private static Dictionary<string, object?> ParseVariablesJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

            var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                result[prop.Name] = prop.Value.ValueKind switch
                {
                    JsonValueKind.String => prop.Value.GetString(),
                    JsonValueKind.Number => prop.Value.TryGetInt64(out var l) ? l : prop.Value.GetDecimal(),
                    JsonValueKind.True => true,
                    JsonValueKind.False => false,
                    JsonValueKind.Null => null,
                    _ => prop.Value.ToString()
                };
            }

            return result;
        }
        catch
        {
            return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private static bool EvaluateExpression(string expression, IReadOnlyDictionary<string, object?> variables)
    {
        var exp = new Expression(expression);
        foreach (var kvp in variables)
        {
            exp.Parameters[kvp.Key] = kvp.Value;
        }

        var value = exp.Evaluate();
        return value switch
        {
            bool b => b,
            null => false,
            _ => bool.TryParse(value.ToString(), out var parsed) && parsed
        };
    }

    private static WorkflowApprovalNodeConfig ParseApprovalConfigOrDefault(string? configJson)
    {
        if (string.IsNullOrWhiteSpace(configJson))
        {
            return WorkflowApprovalNodeConfig.Default;
        }

        try
        {
            var cfg = JsonSerializer.Deserialize<WorkflowApprovalNodeConfig>(configJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return cfg ?? WorkflowApprovalNodeConfig.Default;
        }
        catch
        {
            return WorkflowApprovalNodeConfig.Default;
        }
    }

    private WorkflowInstanceDetailDto MapInstanceDetail(WorkflowInstance instance)
    {
        var primary = instance.LinkedObjects.OrderBy(l => l.CreatedAt).FirstOrDefault();
        var primaryDto = primary is null
            ? new WorkflowAttachedObjectLinkDto("External", Guid.Empty, null)
            : new WorkflowAttachedObjectLinkDto(primary.ObjectType.ToString(), primary.ObjectId, primary.ExternalReference);

        var links = instance.LinkedObjects
            .OrderBy(l => l.CreatedAt)
            .Select(l => new WorkflowAttachedObjectLinkDto(l.ObjectType.ToString(), l.ObjectId, l.ExternalReference))
            .ToList();

        var steps = instance.Steps
            .OrderBy(s => s.EnteredAt)
            .Select(s => new WorkflowStepExecutionDto(s.Id, s.NodeId, s.EnteredAt, s.EnteredByUserId, s.ExitedAt, s.ExitedByUserId, s.Note))
            .ToList();

        var events = instance.Events
            .OrderBy(e => e.OccurredAt)
            .Select(e => new WorkflowExecutionEventDto(e.Id, e.EventType, e.ActorUserId, e.OccurredAt, e.Message))
            .ToList();

        var approvals = instance.Approvals
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new WorkflowApprovalRequestDto(
                a.Id,
                a.WorkflowInstanceId,
                a.NodeId,
                a.Mode,
                a.Decision,
                a.DueAt,
                a.DepartmentId,
                a.RoleId,
                a.Assignees.Select(x => new WorkflowApprovalAssigneeDto(x.UserId)).ToList(),
                a.Records.OrderBy(r => r.OccurredAt).Select(r => new WorkflowApprovalRecordDto(r.ApproverUserId, r.IsApproved, r.Note, r.OccurredAt)).ToList(),
                a.CreatedAt))
            .ToList();

        return new WorkflowInstanceDetailDto(
            instance.Id,
            instance.WorkflowDefinitionId,
            instance.WorkflowVersionId,
            instance.Status,
            instance.CurrentNodeId,
            instance.PreviousNodeId,
            instance.NextNodeId,
            instance.VariablesJson,
            links,
            steps,
            events,
            approvals,
            instance.CreatedAt);
    }

    private async Task<Result> SetDefinitionActiveAsync(Guid workflowDefinitionId, bool isActive, CancellationToken ct)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var entity = await _dbContext.WorkflowDefinitions.FirstOrDefaultAsync(w => w.TenantId == tenantId && w.Id == workflowDefinitionId, ct);
        if (entity is null) return Result.Failure(Error.NotFound("Workflows.NotFound", "Workflow was not found."));

        entity.SetActive(isActive, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    private async Task<Result> SetVersionActiveAsync(Guid workflowVersionId, bool isActive, CancellationToken ct)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return TenantFailure();
        }

        if (!await HasManageAccessAsync(userId, tenantId, ct))
        {
            return Result.Failure(Error.Forbidden("Workflows.AccessDenied", "You do not have permission to manage workflows."));
        }

        var entity = await _dbContext.WorkflowVersions.FirstOrDefaultAsync(v => v.TenantId == tenantId && v.Id == workflowVersionId, ct);
        if (entity is null) return Result.Failure(Error.NotFound("Workflows.VersionNotFound", "Workflow version was not found."));

        entity.SetActive(isActive, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    private async Task<WorkflowVersion?> LoadVersionGraphAsync(Guid tenantId, Guid versionId, CancellationToken ct)
    {
        return await _dbContext.WorkflowVersions
            .Include(v => v.Nodes)
            .Include(v => v.Edges)
            .AsSplitQuery()
            .FirstOrDefaultAsync(v => v.TenantId == tenantId && v.Id == versionId, ct);
    }

    private bool TryGetContext(out Guid tenantId, out Guid userId)
    {
        tenantId = _tenantContext.TenantId ?? Guid.Empty;
        userId = _currentUserContext.UserId ?? Guid.Empty;
        return tenantId != Guid.Empty && userId != Guid.Empty;
    }

    private static Result TenantFailure() =>
        Result.Failure(Error.Validation("Admin.TenantRequired", "Tenant context is required."));

    private async Task<bool> HasReadAccessAsync(Guid userId, Guid tenantId, CancellationToken ct)
    {
        if (await _permissionService.HasPermissionAsync(userId, tenantId, WorkflowReadPermission, ct))
        {
            return true;
        }

        return await _permissionService.HasPermissionAsync(userId, tenantId, WorkflowManagePermission, ct);
    }

    private Task<bool> HasManageAccessAsync(Guid userId, Guid tenantId, CancellationToken ct) =>
        _permissionService.HasPermissionAsync(userId, tenantId, WorkflowManagePermission, ct);

    private async Task<bool> HasExecuteAccessAsync(Guid userId, Guid tenantId, CancellationToken ct)
    {
        if (await _permissionService.HasPermissionAsync(userId, tenantId, WorkflowExecutePermission, ct))
        {
            return true;
        }

        return await _permissionService.HasPermissionAsync(userId, tenantId, WorkflowManagePermission, ct);
    }

    private async Task<bool> HasApproveAccessAsync(Guid userId, Guid tenantId, CancellationToken ct)
    {
        if (await _permissionService.HasPermissionAsync(userId, tenantId, WorkflowApprovePermission, ct))
        {
            return true;
        }

        return await _permissionService.HasPermissionAsync(userId, tenantId, WorkflowManagePermission, ct);
    }

    // Adapter pattern for condition variables
    internal interface IWorkflowVariableAdapter
    {
        bool CanHandle(WorkflowAttachedObjectType objectType);
        Task<IReadOnlyDictionary<string, object?>> GetVariablesAsync(Guid tenantId, Guid objectId, CancellationToken ct);
    }

    private sealed record WorkflowApprovalNodeConfig(
        WorkflowApprovalMode Mode,
        IReadOnlyList<Guid> UserApproverIds,
        Guid? DepartmentId,
        Guid? RoleId,
        DateTimeOffset? DueAt)
    {
        public static WorkflowApprovalNodeConfig Default { get; } =
            new(WorkflowApprovalMode.Single, Array.Empty<Guid>(), null, null, null);
    }

    private sealed class TaskWorkflowVariableAdapter(ApplicationDbContext dbContext) : IWorkflowVariableAdapter
    {
        public bool CanHandle(WorkflowAttachedObjectType objectType) => objectType == WorkflowAttachedObjectType.Task;

        public async Task<IReadOnlyDictionary<string, object?>> GetVariablesAsync(Guid tenantId, Guid objectId, CancellationToken ct)
        {
            var task = await dbContext.WorkTasks.AsNoTracking()
                .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == objectId, ct);

            if (task is null) return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

            return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
            {
                ["task.status"] = task.Status.ToString(),
                ["task.priority"] = task.Priority.ToString(),
                ["task.departmentId"] = task.ResponsibleDepartmentId,
                ["task.responsibleUserId"] = task.ResponsibleUserId,
                ["task.startDate"] = task.StartDate,
                ["task.dueDate"] = task.DueDate,
                ["task.createdAt"] = task.CreatedAt
            };
        }
    }

    private sealed class DecisionWorkflowVariableAdapter(ApplicationDbContext dbContext) : IWorkflowVariableAdapter
    {
        public bool CanHandle(WorkflowAttachedObjectType objectType) => objectType == WorkflowAttachedObjectType.Decision;

        public async Task<IReadOnlyDictionary<string, object?>> GetVariablesAsync(Guid tenantId, Guid objectId, CancellationToken ct)
        {
            var decision = await dbContext.Decisions.AsNoTracking()
                .FirstOrDefaultAsync(d => d.TenantId == tenantId && d.Id == objectId, ct);

            if (decision is null) return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

            return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
            {
                ["decision.status"] = decision.Status.ToString(),
                ["decision.priority"] = decision.Priority.ToString(),
                ["decision.departmentId"] = decision.ResponsibleDepartmentId,
                ["decision.ownerUserId"] = decision.OwnerUserId,
                ["decision.dueDate"] = decision.DueDate,
                ["decision.reviewDate"] = decision.ReviewDate,
                ["decision.createdAt"] = decision.CreatedAt
            };
        }
    }

    private sealed class MeetingWorkflowVariableAdapter(ApplicationDbContext dbContext) : IWorkflowVariableAdapter
    {
        public bool CanHandle(WorkflowAttachedObjectType objectType) => objectType == WorkflowAttachedObjectType.Meeting;

        public async Task<IReadOnlyDictionary<string, object?>> GetVariablesAsync(Guid tenantId, Guid objectId, CancellationToken ct)
        {
            var meeting = await dbContext.Meetings.AsNoTracking()
                .FirstOrDefaultAsync(m => m.TenantId == tenantId && m.Id == objectId, ct);

            if (meeting is null) return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

            return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
            {
                ["meeting.status"] = meeting.Status.ToString(),
                ["meeting.priority"] = meeting.Priority.ToString(),
                ["meeting.departmentId"] = meeting.DepartmentId,
                ["meeting.organizerUserId"] = meeting.OrganizerUserId,
                ["meeting.startAt"] = meeting.StartAt,
                ["meeting.endAt"] = meeting.EndAt,
                ["meeting.createdAt"] = meeting.CreatedAt
            };
        }
    }
}

file static class WorkflowDictionaryExtensions
{
    public static void Merge(this Dictionary<string, object?> target, IReadOnlyDictionary<string, object?> source)
    {
        foreach (var kvp in source)
        {
            target[kvp.Key] = kvp.Value;
        }
    }
}
