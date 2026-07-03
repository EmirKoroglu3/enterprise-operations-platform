using System.Text.Json;
using EOP.Application.Administration.Common;
using EOP.Application.Workflows;
using EOP.Application.Workflows.Models;
using EOP.BuildingBlocks.Authorization;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Workflows.Entities;
using EOP.Domain.Workflows.Enums;
using EOP.Infrastructure.Persistence;
using EOP.Application.Workflows.Designer;
using EOP.SharedKernel.Exceptions;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Workflows;

internal sealed class WorkflowDesignerService : IWorkflowDesignerService
{
    private const string DesignerRead = "workflows.designer.read";
    private const string DesignerEdit = "workflows.designer.edit";
    private const string DesignerSimulate = "workflows.designer.simulate";
    private const string DesignerAdmin = "workflows.designer.admin";
    private const string WorkflowManage = "workflows.manage";
    private const string WorkflowRead = "workflows.read";

    private readonly ApplicationDbContext _db;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPermissionService _permissions;

    public WorkflowDesignerService(
        ApplicationDbContext db,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider clock,
        IUnitOfWork unitOfWork,
        IPermissionService permissions)
    {
        _db = db;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _clock = clock;
        _unitOfWork = unitOfWork;
        _permissions = permissions;
    }

    public async Task<Result<WorkflowDesignerCanvasDto>> GetCanvasAsync(Guid workflowVersionId, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<WorkflowDesignerCanvasDto>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerRead, WorkflowRead, ct))
            return Forbidden<WorkflowDesignerCanvasDto>();

        var version = await LoadVersionAsync(tenantId, workflowVersionId, ct);
        if (version is null)
            return NotFound<WorkflowDesignerCanvasDto>("Designer.VersionNotFound", "Workflow version was not found.");

        return Result.Success(MapCanvas(version));
    }

    public async Task<Result<WorkflowDesignerCanvasDto>> SaveCanvasAsync(Guid workflowVersionId, SaveWorkflowDesignerCanvasRequest request, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<WorkflowDesignerCanvasDto>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerEdit, WorkflowManage, ct))
            return Forbidden<WorkflowDesignerCanvasDto>();

        var version = await LoadVersionAsync(tenantId, workflowVersionId, ct, tracking: true);
        if (version is null)
            return NotFound<WorkflowDesignerCanvasDto>("Designer.VersionNotFound", "Workflow version was not found.");

        if (version.State != WorkflowLifecycleState.Draft)
            return Result.Failure<WorkflowDesignerCanvasDto>(Error.Validation("Designer.NotDraft", "Only draft versions can be edited in the designer."));

        var now = _clock.UtcNow;
        foreach (var nodeDto in request.Nodes)
        {
            var node = version.Nodes.FirstOrDefault(n => n.Id == nodeDto.Id);
            if (node is null) continue;
            node.Update(nodeDto.Label, nodeDto.ConfigJson, node.IsActive, userId, now);
            node.UpdateLayout(nodeDto.PositionX, nodeDto.PositionY, nodeDto.Width, nodeDto.Height, userId, now);
        }

        var revision = await NextRevisionAsync(tenantId, workflowVersionId, ct);
        var graphJson = WorkflowDesignerGraphValidator.SerializeGraph(workflowVersionId, request.Nodes, request.Edges, request.Viewport);
        await _db.Set<WorkflowDesignerSnapshot>().AddAsync(
            WorkflowDesignerSnapshot.Create(tenantId, workflowVersionId, userId, revision, graphJson, request.IsAutoSave, request.ChangeSummary, now),
            ct);

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(MapCanvas(version));
    }

    public async Task<Result> UpdateNodeAsync(Guid workflowVersionId, Guid nodeId, UpdateWorkflowDesignerNodeRequest request, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerEdit, WorkflowManage, ct))
            return Forbidden();

        var version = await LoadVersionAsync(tenantId, workflowVersionId, ct, tracking: true);
        if (version is null)
            return NotFound("Designer.VersionNotFound", "Workflow version was not found.");

        if (version.State != WorkflowLifecycleState.Draft)
            return Result.Failure(Error.Validation("Designer.NotDraft", "Only draft versions can be edited."));

        var node = version.Nodes.FirstOrDefault(n => n.Id == nodeId);
        if (node is null)
            return NotFound("Designer.NodeNotFound", "Node was not found.");

        var now = _clock.UtcNow;
        node.Update(request.Name, request.ConfigJson, request.IsActive, userId, now);
        node.UpdateLayout(request.PositionX, request.PositionY, request.Width, request.Height, userId, now);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<WorkflowDesignerValidationResultDto>> ValidateCanvasAsync(Guid workflowVersionId, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<WorkflowDesignerValidationResultDto>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerRead, WorkflowRead, ct))
            return Forbidden<WorkflowDesignerValidationResultDto>();

        var version = await LoadVersionAsync(tenantId, workflowVersionId, ct);
        if (version is null)
            return NotFound<WorkflowDesignerValidationResultDto>("Designer.VersionNotFound", "Workflow version was not found.");

        return Result.Success(WorkflowDesignerGraphValidator.Validate(version.Nodes.ToList(), version.Edges.ToList()));
    }

    public async Task<Result<IReadOnlyList<WorkflowDesignerSnapshotDto>>> GetSnapshotsAsync(Guid workflowVersionId, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<IReadOnlyList<WorkflowDesignerSnapshotDto>>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerRead, WorkflowRead, ct))
            return Forbidden<IReadOnlyList<WorkflowDesignerSnapshotDto>>();

        var items = await _db.Set<WorkflowDesignerSnapshot>()
            .AsNoTracking()
            .Where(s => s.TenantId == tenantId && s.WorkflowVersionId == workflowVersionId)
            .OrderByDescending(s => s.RevisionNumber)
            .Select(s => new WorkflowDesignerSnapshotDto(s.Id, s.RevisionNumber, s.IsAutoSave, s.ChangeSummary, s.CreatedAt))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<WorkflowDesignerSnapshotDto>>(items);
    }

    public async Task<Result<WorkflowDesignerSnapshotDetailDto>> GetSnapshotByIdAsync(Guid snapshotId, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<WorkflowDesignerSnapshotDetailDto>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerRead, WorkflowRead, ct))
            return Forbidden<WorkflowDesignerSnapshotDetailDto>();

        var snap = await _db.Set<WorkflowDesignerSnapshot>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.Id == snapshotId, ct);

        if (snap is null)
            return NotFound<WorkflowDesignerSnapshotDetailDto>("Designer.SnapshotNotFound", "Snapshot was not found.");

        return Result.Success(new WorkflowDesignerSnapshotDetailDto(
            snap.Id, snap.RevisionNumber, snap.GraphJson, snap.IsAutoSave, snap.ChangeSummary, snap.CreatedAt));
    }

    public async Task<Result<WorkflowVersionDiffDto>> CompareVersionsAsync(Guid leftVersionId, Guid rightVersionId, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<WorkflowVersionDiffDto>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerRead, WorkflowRead, ct))
            return Forbidden<WorkflowVersionDiffDto>();

        var left = await LoadVersionAsync(tenantId, leftVersionId, ct);
        var right = await LoadVersionAsync(tenantId, rightVersionId, ct);
        if (left is null || right is null)
            return NotFound<WorkflowVersionDiffDto>("Designer.VersionNotFound", "One or both versions were not found.");

        var nodeChanges = DiffNodes(left, right);
        var edgeChanges = DiffEdges(left, right);
        return Result.Success(new WorkflowVersionDiffDto(leftVersionId, rightVersionId, nodeChanges, edgeChanges));
    }

    public async Task<Result> ArchiveVersionAsync(Guid workflowVersionId, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerAdmin, WorkflowManage, ct))
            return Forbidden();

        var version = await LoadVersionAsync(tenantId, workflowVersionId, ct, tracking: true);
        if (version is null)
            return NotFound("Designer.VersionNotFound", "Workflow version was not found.");

        try
        {
            version.Archive(userId, _clock.UtcNow);
            await _unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(Error.Validation("Designer.Invalid", ex.Message));
        }
    }

    public async Task<Result<Guid>> RollbackVersionAsync(Guid workflowDefinitionId, RollbackWorkflowVersionRequest request, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<Guid>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerAdmin, WorkflowManage, ct))
            return Result.Failure<Guid>(Error.Forbidden("Designer.AccessDenied", "Access denied."));

        var source = await LoadVersionAsync(tenantId, request.SourceVersionId, ct);
        if (source is null || source.WorkflowDefinitionId != workflowDefinitionId)
            return Result.Failure<Guid>(Error.NotFound("Designer.VersionNotFound", "Source version was not found."));

        var wf = await _db.WorkflowDefinitions
            .Include(w => w.Versions).ThenInclude(v => v.Nodes)
            .Include(w => w.Versions).ThenInclude(v => v.Edges)
            .FirstOrDefaultAsync(w => w.TenantId == tenantId && w.Id == workflowDefinitionId, ct);

        if (wf is null)
            return Result.Failure<Guid>(Error.NotFound("Workflows.NotFound", "Workflow was not found."));

        var now = _clock.UtcNow;
        var draft = wf.CreateDraftVersion(request.Changelog ?? $"Rollback from v{source.VersionNumber}", userId, now);
        var idMap = new Dictionary<Guid, Guid>();

        foreach (var node in source.Nodes.Where(n => n.IsActive))
        {
            var copy = draft.AddNode(node.NodeType, node.Name, node.ConfigJson, node.PositionX, node.PositionY, node.Width, node.Height, userId, now);
            idMap[node.Id] = copy.Id;
        }

        foreach (var edge in source.Edges)
        {
            if (!idMap.TryGetValue(edge.FromNodeId, out var from) || !idMap.TryGetValue(edge.ToNodeId, out var to))
                continue;
            draft.AddEdge(from, to, edge.EdgeType, edge.ConditionExpression, userId, now);
        }

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(draft.Id);
    }

    public async Task<Result<IReadOnlyList<WorkflowDesignerTemplateDto>>> GetDesignerTemplatesAsync(WorkflowTemplateScope? scope = null, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<IReadOnlyList<WorkflowDesignerTemplateDto>>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerRead, WorkflowRead, ct))
            return Forbidden<IReadOnlyList<WorkflowDesignerTemplateDto>>();

        var query = _db.WorkflowTemplates.AsNoTracking().Where(t => t.TenantId == tenantId && t.IsActive);
        if (scope.HasValue) query = query.Where(t => t.Scope == scope.Value);

        var items = await query.OrderByDescending(t => t.CreatedAt)
            .Select(t => new WorkflowDesignerTemplateDto(
                t.Id, t.Name, t.Description, t.Scope, t.CategoryId, t.CompanyId, t.DepartmentId,
                t.IsSystem, t.IsActive, t.SourceWorkflowDefinitionId, t.CreatedAt))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<WorkflowDesignerTemplateDto>>(items);
    }

    public async Task<Result<IReadOnlyList<WorkflowDesignerLibraryItemDto>>> GetLibraryAsync(CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<IReadOnlyList<WorkflowDesignerLibraryItemDto>>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerRead, WorkflowRead, ct))
            return Forbidden<IReadOnlyList<WorkflowDesignerLibraryItemDto>>();

        var items = await (
            from t in _db.WorkflowTemplates.AsNoTracking()
            join c in _db.WorkflowCategories.AsNoTracking() on t.CategoryId equals c.Id into cg
            from c in cg.DefaultIfEmpty()
            where t.TenantId == tenantId && t.IsActive
            orderby t.IsSystem descending, t.Name
            select new WorkflowDesignerLibraryItemDto(
                t.Id, t.Name, t.Description, t.Scope, c != null ? c.Name : null, t.IsSystem, t.CreatedAt))
            .ToListAsync(ct);

        return Result.Success<IReadOnlyList<WorkflowDesignerLibraryItemDto>>(items);
    }

    public async Task<Result<Guid>> CreateDesignerTemplateAsync(CreateWorkflowDesignerTemplateRequest request, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<Guid>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerEdit, WorkflowManage, ct))
            return Result.Failure<Guid>(Error.Forbidden("Designer.AccessDenied", "Access denied."));

        string? graphJson = null;
        Guid? sourceDefId = null;
        if (request.SourceWorkflowVersionId.HasValue)
        {
            var version = await LoadVersionAsync(tenantId, request.SourceWorkflowVersionId.Value, ct);
            if (version is null)
                return Result.Failure<Guid>(Error.NotFound("Designer.VersionNotFound", "Source version was not found."));
            sourceDefId = version.WorkflowDefinitionId;
            graphJson = JsonSerializer.Serialize(MapCanvas(version));
        }

        var entity = WorkflowTemplate.Create(
            tenantId, request.Name, request.Description, request.CategoryId,
            definitionJson: null, graphJson, request.Scope, request.CompanyId, request.DepartmentId,
            isSystem: request.Scope == WorkflowTemplateScope.System,
            sourceDefId, userId, _clock.UtcNow);

        _db.WorkflowTemplates.Add(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(entity.Id);
    }

    public async Task<Result<Guid>> CloneDesignerTemplateAsync(Guid templateId, CloneWorkflowDesignerTemplateRequest request, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<Guid>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerEdit, WorkflowManage, ct))
            return Result.Failure<Guid>(Error.Forbidden("Designer.AccessDenied", "Access denied."));

        var source = await _db.WorkflowTemplates.FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == templateId, ct);
        if (source is null)
            return Result.Failure<Guid>(Error.NotFound("Designer.TemplateNotFound", "Template was not found."));

        var scope = request.Scope ?? source.Scope;
        var clone = WorkflowTemplate.Create(
            tenantId, request.Name, source.Description, source.CategoryId,
            source.DefinitionJson, source.GraphJson, scope, source.CompanyId, source.DepartmentId,
            source.IsSystem, source.SourceWorkflowDefinitionId, userId, _clock.UtcNow);

        _db.WorkflowTemplates.Add(clone);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(clone.Id);
    }

    public async Task<Result<Guid>> ImportDesignerTemplateAsync(ImportWorkflowDesignerTemplateRequest request, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<Guid>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerEdit, WorkflowManage, ct))
            return Result.Failure<Guid>(Error.Forbidden("Designer.AccessDenied", "Access denied."));

        var entity = WorkflowTemplate.Create(
            tenantId, request.Name, null, request.CategoryId,
            definitionJson: null, request.GraphJson, request.Scope, null, null, false, null, userId, _clock.UtcNow);

        _db.WorkflowTemplates.Add(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(entity.Id);
    }

    public async Task<Result<ExportWorkflowDesignerTemplateDto>> ExportDesignerTemplateAsync(Guid templateId, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<ExportWorkflowDesignerTemplateDto>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerRead, WorkflowRead, ct))
            return Forbidden<ExportWorkflowDesignerTemplateDto>();

        var template = await _db.WorkflowTemplates.AsNoTracking()
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == templateId, ct);

        if (template is null)
            return NotFound<ExportWorkflowDesignerTemplateDto>("Designer.TemplateNotFound", "Template was not found.");

        return Result.Success(new ExportWorkflowDesignerTemplateDto(
            template.Id, template.Name, template.GraphJson ?? "{}", "designer-v1"));
    }

    public async Task<Result<WorkflowSimulationSessionDto>> StartSimulationAsync(StartWorkflowSimulationRequest request, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<WorkflowSimulationSessionDto>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerSimulate, WorkflowRead, ct))
            return Forbidden<WorkflowSimulationSessionDto>();

        var version = await LoadVersionAsync(tenantId, request.WorkflowVersionId, ct);
        if (version is null)
            return NotFound<WorkflowSimulationSessionDto>("Designer.VersionNotFound", "Workflow version was not found.");

        var now = _clock.UtcNow;
        var timeline = WorkflowDesignerGraphValidator.BuildSimulationTimeline(version.Nodes.ToList(), version.Edges.ToList(), now);
        var timelineJson = JsonSerializer.Serialize(timeline);
        var session = WorkflowSimulationSession.Create(tenantId, request.WorkflowVersionId, userId, timelineJson, now);
        await _db.Set<WorkflowSimulationSession>().AddAsync(session, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(MapSimulation(session, timeline));
    }

    public async Task<Result<WorkflowSimulationSessionDto>> GetSimulationAsync(Guid sessionId, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<WorkflowSimulationSessionDto>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerSimulate, WorkflowRead, ct))
            return Forbidden<WorkflowSimulationSessionDto>();

        var session = await _db.Set<WorkflowSimulationSession>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.Id == sessionId, ct);

        if (session is null)
            return NotFound<WorkflowSimulationSessionDto>("Designer.SimulationNotFound", "Simulation was not found.");

        var timeline = JsonSerializer.Deserialize<List<WorkflowSimulationStepDto>>(session.TimelineJson) ?? [];
        return Result.Success(MapSimulation(session, timeline));
    }

    public async Task<Result<WorkflowSimulationSessionDto>> AdvanceSimulationAsync(Guid sessionId, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure<WorkflowSimulationSessionDto>(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerSimulate, WorkflowRead, ct))
            return Forbidden<WorkflowSimulationSessionDto>();

        var session = await _db.Set<WorkflowSimulationSession>()
            .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.Id == sessionId, ct);

        if (session is null)
            return NotFound<WorkflowSimulationSessionDto>("Designer.SimulationNotFound", "Simulation was not found.");

        var timeline = JsonSerializer.Deserialize<List<WorkflowSimulationStepDto>>(session.TimelineJson) ?? [];
        var next = session.CurrentStepIndex + 1;
        if (next >= timeline.Count)
        {
            session.Complete(userId, _clock.UtcNow);
        }
        else
        {
            session.AdvanceStep(next, userId, _clock.UtcNow);
        }

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(MapSimulation(session, timeline));
    }

    public async Task<Result> CancelSimulationAsync(Guid sessionId, CancellationToken ct = default)
    {
        if (!TryActor(out var tenantId, out var userId, out var error))
            return Result.Failure(error);

        if (!await HasPermissionAsync(userId, tenantId, DesignerSimulate, WorkflowRead, ct))
            return Forbidden();

        var session = await _db.Set<WorkflowSimulationSession>()
            .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.Id == sessionId, ct);

        if (session is null)
            return NotFound("Designer.SimulationNotFound", "Simulation was not found.");

        session.Cancel(userId, _clock.UtcNow);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    private async Task<WorkflowVersion?> LoadVersionAsync(Guid tenantId, Guid versionId, CancellationToken ct, bool tracking = false)
    {
        var query = _db.WorkflowVersions
            .Include(v => v.Nodes)
            .Include(v => v.Edges)
            .AsSplitQuery()
            .Where(v => v.TenantId == tenantId && v.Id == versionId);

        return tracking ? await query.FirstOrDefaultAsync(ct) : await query.AsNoTracking().FirstOrDefaultAsync(ct);
    }

    private async Task<int> NextRevisionAsync(Guid tenantId, Guid versionId, CancellationToken ct)
    {
        var max = await _db.Set<WorkflowDesignerSnapshot>()
            .Where(s => s.TenantId == tenantId && s.WorkflowVersionId == versionId)
            .MaxAsync(s => (int?)s.RevisionNumber, ct);
        return (max ?? 0) + 1;
    }

    private static WorkflowDesignerCanvasDto MapCanvas(WorkflowVersion version)
    {
        var nodes = version.Nodes.Select(n => new WorkflowDesignerNodeDto(
            n.Id, n.Id.ToString(), n.NodeType, n.Name, n.ConfigJson,
            n.PositionX ?? 0, n.PositionY ?? 0, n.Width ?? 180, n.Height ?? 56)).ToList();

        var edges = version.Edges.Select(e => new WorkflowDesignerEdgeDto(
            e.Id, e.Id.ToString(), e.FromNodeId, e.ToNodeId, e.EdgeType, e.ConditionExpression)).ToList();

        return new WorkflowDesignerCanvasDto(
            version.Id, version.WorkflowDefinitionId, version.VersionNumber, version.State,
            "designer-v1", nodes, edges, null);
    }

    private static WorkflowSimulationSessionDto MapSimulation(WorkflowSimulationSession session, IReadOnlyList<WorkflowSimulationStepDto> timeline) =>
        new(session.Id, session.WorkflowVersionId, session.Status, session.CurrentStepIndex, timeline, session.StartedAt, session.CompletedAt);

    private static IReadOnlyList<WorkflowVersionDiffItemDto> DiffNodes(WorkflowVersion left, WorkflowVersion right)
    {
        var changes = new List<WorkflowVersionDiffItemDto>();
        var rightByName = right.Nodes.ToDictionary(n => n.Name, n => n);
        foreach (var n in left.Nodes)
        {
            if (!right.Nodes.Any(r => r.Id == n.Id))
                changes.Add(new("Removed", "Node", n.Id, n.Name));
            else if (right.Nodes.First(r => r.Id == n.Id) is var r && (r.NodeType != n.NodeType || r.ConfigJson != n.ConfigJson))
                changes.Add(new("Modified", "Node", n.Id, n.Name));
        }
        foreach (var n in right.Nodes.Where(r => left.Nodes.All(l => l.Id != r.Id)))
            changes.Add(new("Added", "Node", n.Id, n.Name));
        return changes;
    }

    private static IReadOnlyList<WorkflowVersionDiffItemDto> DiffEdges(WorkflowVersion left, WorkflowVersion right)
    {
        var changes = new List<WorkflowVersionDiffItemDto>();
        foreach (var e in left.Edges.Where(e => right.Edges.All(r => r.Id != e.Id)))
            changes.Add(new("Removed", "Edge", e.Id, $"{e.FromNodeId}->{e.ToNodeId}"));
        foreach (var e in right.Edges.Where(e => left.Edges.All(l => l.Id != e.Id)))
            changes.Add(new("Added", "Edge", e.Id, $"{e.FromNodeId}->{e.ToNodeId}"));
        return changes;
    }

    private bool TryActor(out Guid tenantId, out Guid userId, out Error error)
    {
        if (!_tenantContext.HasTenant || !_tenantContext.TenantId.HasValue)
        {
            tenantId = default;
            userId = default;
            error = Error.Forbidden("Designer.TenantRequired", "Tenant context is required.");
            return false;
        }

        if (!_currentUserContext.IsAuthenticated || !_currentUserContext.UserId.HasValue)
        {
            tenantId = default;
            userId = default;
            error = Error.Forbidden("Designer.UserRequired", "Authenticated user is required.");
            return false;
        }

        tenantId = _tenantContext.TenantId.Value;
        userId = _currentUserContext.UserId.Value;
        error = default!;
        return true;
    }

    private async Task<bool> HasPermissionAsync(Guid userId, Guid tenantId, string primary, string fallback, CancellationToken ct)
    {
        var perms = await _permissions.GetUserPermissionsAsync(userId, tenantId, ct);
        var set = perms.ToHashSet(StringComparer.OrdinalIgnoreCase);
        return set.Contains(primary) || set.Contains(fallback) || set.Contains(WorkflowManage);
    }

    private static Result<T> Forbidden<T>() =>
        Result.Failure<T>(Error.Forbidden("Designer.AccessDenied", "You do not have designer access."));

    private static Result Forbidden() =>
        Result.Failure(Error.Forbidden("Designer.AccessDenied", "You do not have designer access."));

    private static Result<T> NotFound<T>(string code, string message) =>
        Result.Failure<T>(Error.NotFound(code, message));

    private static Result NotFound(string code, string message) =>
        Result.Failure(Error.NotFound(code, message));
}
