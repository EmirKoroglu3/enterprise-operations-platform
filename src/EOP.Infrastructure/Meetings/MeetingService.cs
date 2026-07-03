using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;
using EOP.Application.Meetings;
using EOP.Application.Meetings.Models;
using EOP.BuildingBlocks.Authorization;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Meetings.Entities;
using EOP.Domain.Meetings.Enums;
using EOP.Infrastructure.Administration;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Exceptions;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Meetings;

internal sealed class MeetingService : IMeetingService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly MeetingAuthorizationHelper _authorization;
    private readonly IPermissionService _permissionService;

    public MeetingService(
        ApplicationDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        MeetingAuthorizationHelper authorization,
        IPermissionService permissionService)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _authorization = authorization;
        _permissionService = permissionService;
    }

    public async Task<Result<PaginatedList<MeetingListItemDto>>> GetMeetingsAsync(
        PaginationRequest pagination,
        MeetingListFilter filter,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<MeetingListItemDto>>();
        }

        var hasManage = await _authorization.HasManagePermissionAsync(userId, tenantId, cancellationToken);
        var hasRead = await _authorization.HasReadPermissionAsync(userId, tenantId, cancellationToken);
        var departmentIds = await _authorization.GetUserDepartmentIdsAsync(userId, tenantId, cancellationToken);
        var roleIds = await _authorization.GetUserRoleIdsAsync(userId, tenantId, cancellationToken);

        var query = _authorization.ApplyReadAccessFilter(
            _dbContext.Meetings.AsQueryable(),
            userId,
            tenantId,
            hasManage,
            hasRead,
            departmentIds,
            roleIds);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLowerInvariant();
            query = query.Where(meeting => meeting.Title.ToLower().Contains(term));
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(meeting => meeting.Status == filter.Status.Value);
        }

        if (filter.StartFrom.HasValue)
        {
            query = query.Where(meeting => meeting.StartAt >= filter.StartFrom.Value);
        }

        if (filter.StartTo.HasValue)
        {
            query = query.Where(meeting => meeting.StartAt <= filter.StartTo.Value);
        }

        var ordered = filter.Sort switch
        {
            MeetingListSort.StartAtAsc => query.OrderBy(meeting => meeting.StartAt),
            MeetingListSort.TitleAsc => query.OrderBy(meeting => meeting.Title),
            MeetingListSort.TitleDesc => query.OrderByDescending(meeting => meeting.Title),
            MeetingListSort.PriorityDesc => query.OrderByDescending(meeting => meeting.Priority).ThenByDescending(meeting => meeting.StartAt),
            _ => query.OrderByDescending(meeting => meeting.StartAt)
        };

        var projected = ordered.Select(meeting => new MeetingListItemDto(
            meeting.Id,
            meeting.Title,
            meeting.Status,
            meeting.Priority,
            meeting.Format,
            meeting.StartAt,
            meeting.EndAt,
            meeting.OrganizerUserId,
            meeting.DepartmentId));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<MeetingDetailDto>> GetMeetingByIdAsync(Guid meetingId, CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<MeetingDetailDto>();
        }

        var meeting = await WithDetails(_dbContext.Meetings)
            .FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);

        if (meeting is null)
        {
            return Result.Failure<MeetingDetailDto>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanReadMeetingAsync(meeting, userId, tenantId, cancellationToken))
        {
            return Result.Failure<MeetingDetailDto>(Error.Forbidden("Meetings.AccessDenied", "You do not have access to this meeting."));
        }

        return Result.Success(MapDetail(meeting));
    }

    public async Task<Result<Guid>> CreateMeetingAsync(CreateMeetingRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await _permissionService.HasPermissionAsync(userId, tenantId, MeetingAuthorizationHelper.CreatePermission, cancellationToken))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to create meetings."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            var meeting = Meeting.CreateDraft(
                tenantId,
                request.Title,
                userId,
                request.StartAt,
                request.EndAt,
                userId,
                timestamp,
                request.TimeZone,
                request.Description,
                request.DepartmentId,
                request.CompanyId,
                request.MeetingTypeId,
                request.CategoryId,
                request.TemplateId,
                request.Format,
                request.Scope,
                request.Priority,
                request.MeetingRoomId,
                request.Capacity,
                request.OnlineMeetingUrl);

            if (request.LabelIds is not null)
            {
                foreach (var labelId in request.LabelIds)
                {
                    meeting.AssignLabel(labelId, userId, timestamp);
                }
            }

            await _dbContext.Meetings.AddAsync(meeting, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(meeting.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    public async Task<Result> UpdateMeetingAsync(Guid meetingId, UpdateMeetingRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await WithDetails(_dbContext.Meetings)
            .FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);

        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanManageMeetingAsync(meeting, userId, tenantId, cancellationToken))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to update this meeting."));
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            meeting.UpdateDetails(
                request.Title,
                request.Description,
                request.StartAt,
                request.EndAt,
                request.TimeZone,
                request.Format,
                request.Scope,
                request.Priority,
                request.MeetingTypeId,
                request.CategoryId,
                request.MeetingRoomId,
                request.Capacity,
                request.OnlineMeetingUrl,
                request.DepartmentId,
                request.CompanyId,
                userId,
                timestamp);

            if (request.LabelIds is not null)
            {
                meeting.SyncLabels(request.LabelIds, userId, timestamp);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    public async Task<Result> DeleteMeetingAsync(Guid meetingId, CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await _dbContext.Meetings.FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanManageMeetingAsync(meeting, userId, tenantId, cancellationToken) &&
            !await _permissionService.HasPermissionAsync(userId, tenantId, MeetingAuthorizationHelper.DeletePermission, cancellationToken))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to delete this meeting."));
        }

        meeting.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> PublishMeetingAsync(Guid meetingId, CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        if (!await _permissionService.HasPermissionAsync(userId, tenantId, MeetingAuthorizationHelper.PublishPermission, cancellationToken))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to publish meetings."));
        }

        var meeting = await _dbContext.Meetings.FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanManageMeetingAsync(meeting, userId, tenantId, cancellationToken))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to publish this meeting."));
        }

        try
        {
            meeting.Publish(userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    public async Task<Result> CancelMeetingAsync(Guid meetingId, CancelMeetingRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await _dbContext.Meetings.FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanManageMeetingAsync(meeting, userId, tenantId, cancellationToken))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to cancel this meeting."));
        }

        try
        {
            meeting.Cancel(request.Reason ?? string.Empty, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    public async Task<Result<Guid>> RescheduleMeetingAsync(Guid meetingId, RescheduleMeetingRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var meeting = await WithDetails(_dbContext.Meetings)
            .FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);

        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanManageMeetingAsync(meeting, userId, tenantId, cancellationToken))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to reschedule this meeting."));
        }

        try
        {
            var timestamp = _dateTimeProvider.UtcNow;
            var rescheduled = meeting.Reschedule(request.NewStartAt, request.NewEndAt, userId, timestamp);
            await _dbContext.Meetings.AddAsync(rescheduled, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(rescheduled.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    public async Task<Result<PaginatedList<MeetingTypeListItemDto>>> GetMeetingTypesAsync(
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<MeetingTypeListItemDto>>();
        }

        var projected = _dbContext.MeetingTypes
            .OrderBy(type => type.Name)
            .Select(type => new MeetingTypeListItemDto(type.Id, type.Name, type.Code, type.IsActive));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<MeetingTypeDetailDto>> GetMeetingTypeByIdAsync(Guid typeId, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<MeetingTypeDetailDto>();
        }

        var type = await _dbContext.MeetingTypes.FirstOrDefaultAsync(t => t.Id == typeId, cancellationToken);
        if (type is null)
        {
            return Result.Failure<MeetingTypeDetailDto>(Error.NotFound("Meetings.TypeNotFound", "Meeting type was not found."));
        }

        return Result.Success(new MeetingTypeDetailDto(type.Id, type.Name, type.Code, type.Description, type.IsActive));
    }

    public async Task<Result<Guid>> CreateMeetingTypeAsync(CreateMeetingTypeRequest request, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var timestamp = _dateTimeProvider.UtcNow;

        try
        {
            var type = MeetingType.Create(tenantId, request.Name, request.Code, request.Description, userId, timestamp);
            await _dbContext.MeetingTypes.AddAsync(type, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(type.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    public async Task<Result> UpdateMeetingTypeAsync(Guid typeId, UpdateMeetingTypeRequest request, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionResultAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out _, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var type = await _dbContext.MeetingTypes.FirstOrDefaultAsync(t => t.Id == typeId, cancellationToken);
        if (type is null)
        {
            return Result.Failure(Error.NotFound("Meetings.TypeNotFound", "Meeting type was not found."));
        }

        try
        {
            type.Update(request.Name, request.Description, request.IsActive, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    public async Task<Result> DeleteMeetingTypeAsync(Guid typeId, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionResultAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out _, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var type = await _dbContext.MeetingTypes.FirstOrDefaultAsync(t => t.Id == typeId, cancellationToken);
        if (type is null)
        {
            return Result.Failure(Error.NotFound("Meetings.TypeNotFound", "Meeting type was not found."));
        }

        type.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<PaginatedList<MeetingCategoryListItemDto>>> GetMeetingCategoriesAsync(
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<MeetingCategoryListItemDto>>();
        }

        var projected = _dbContext.MeetingCategories
            .OrderBy(category => category.Name)
            .Select(category => new MeetingCategoryListItemDto(category.Id, category.Name, category.Code, category.Color, category.IsActive));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<MeetingCategoryDetailDto>> GetMeetingCategoryByIdAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<MeetingCategoryDetailDto>();
        }

        var category = await _dbContext.MeetingCategories.FirstOrDefaultAsync(c => c.Id == categoryId, cancellationToken);
        if (category is null)
        {
            return Result.Failure<MeetingCategoryDetailDto>(Error.NotFound("Meetings.CategoryNotFound", "Meeting category was not found."));
        }

        return Result.Success(new MeetingCategoryDetailDto(category.Id, category.Name, category.Code, category.Color, category.IsActive));
    }

    public async Task<Result<Guid>> CreateMeetingCategoryAsync(CreateMeetingCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        try
        {
            var category = MeetingCategory.Create(tenantId, request.Name, request.Code, request.Color, userId, _dateTimeProvider.UtcNow);
            await _dbContext.MeetingCategories.AddAsync(category, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(category.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    public async Task<Result> UpdateMeetingCategoryAsync(Guid categoryId, UpdateMeetingCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionResultAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out _, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var category = await _dbContext.MeetingCategories.FirstOrDefaultAsync(c => c.Id == categoryId, cancellationToken);
        if (category is null)
        {
            return Result.Failure(Error.NotFound("Meetings.CategoryNotFound", "Meeting category was not found."));
        }

        try
        {
            category.Update(request.Name, request.Color, request.IsActive, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    public async Task<Result> DeleteMeetingCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionResultAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out _, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var category = await _dbContext.MeetingCategories.FirstOrDefaultAsync(c => c.Id == categoryId, cancellationToken);
        if (category is null)
        {
            return Result.Failure(Error.NotFound("Meetings.CategoryNotFound", "Meeting category was not found."));
        }

        category.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<PaginatedList<MeetingLabelListItemDto>>> GetMeetingLabelsAsync(
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<MeetingLabelListItemDto>>();
        }

        var projected = _dbContext.MeetingLabels
            .OrderBy(label => label.Name)
            .Select(label => new MeetingLabelListItemDto(label.Id, label.Name, label.Color));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<MeetingLabelDetailDto>> GetMeetingLabelByIdAsync(Guid labelId, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<MeetingLabelDetailDto>();
        }

        var label = await _dbContext.MeetingLabels.FirstOrDefaultAsync(l => l.Id == labelId, cancellationToken);
        if (label is null)
        {
            return Result.Failure<MeetingLabelDetailDto>(Error.NotFound("Meetings.LabelNotFound", "Meeting label was not found."));
        }

        return Result.Success(new MeetingLabelDetailDto(label.Id, label.Name, label.Color));
    }

    public async Task<Result<Guid>> CreateMeetingLabelAsync(CreateMeetingLabelRequest request, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var label = MeetingLabel.Create(tenantId, request.Name, request.Color, userId, _dateTimeProvider.UtcNow);
        await _dbContext.MeetingLabels.AddAsync(label, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(label.Id);
    }

    public async Task<Result> UpdateMeetingLabelAsync(Guid labelId, UpdateMeetingLabelRequest request, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionResultAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out _, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var label = await _dbContext.MeetingLabels.FirstOrDefaultAsync(l => l.Id == labelId, cancellationToken);
        if (label is null)
        {
            return Result.Failure(Error.NotFound("Meetings.LabelNotFound", "Meeting label was not found."));
        }

        label.Update(request.Name, request.Color, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteMeetingLabelAsync(Guid labelId, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionResultAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out _, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var label = await _dbContext.MeetingLabels.FirstOrDefaultAsync(l => l.Id == labelId, cancellationToken);
        if (label is null)
        {
            return Result.Failure(Error.NotFound("Meetings.LabelNotFound", "Meeting label was not found."));
        }

        label.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<PaginatedList<MeetingTemplateListItemDto>>> GetMeetingTemplatesAsync(
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<MeetingTemplateListItemDto>>();
        }

        var projected = _dbContext.MeetingTemplates
            .OrderBy(template => template.Name)
            .Select(template => new MeetingTemplateListItemDto(
                template.Id,
                template.Name,
                template.IsActive,
                template.DefaultFormat,
                template.DefaultDurationMinutes));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<MeetingTemplateDetailDto>> GetMeetingTemplateByIdAsync(Guid templateId, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<MeetingTemplateDetailDto>();
        }

        var template = await _dbContext.MeetingTemplates.FirstOrDefaultAsync(t => t.Id == templateId, cancellationToken);
        if (template is null)
        {
            return Result.Failure<MeetingTemplateDetailDto>(Error.NotFound("Meetings.TemplateNotFound", "Meeting template was not found."));
        }

        return Result.Success(new MeetingTemplateDetailDto(
            template.Id,
            template.Name,
            template.Description,
            template.MeetingTypeId,
            template.CategoryId,
            template.DefaultFormat,
            template.DefaultScope,
            template.DefaultPriority,
            template.DefaultDurationMinutes,
            template.IsActive));
    }

    public async Task<Result<Guid>> CreateMeetingTemplateAsync(CreateMeetingTemplateRequest request, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        try
        {
            var template = MeetingTemplate.Create(
                tenantId,
                request.Name,
                userId,
                _dateTimeProvider.UtcNow,
                request.Description,
                request.MeetingTypeId,
                request.CategoryId,
                request.DefaultFormat,
                request.DefaultScope,
                request.DefaultPriority,
                request.DefaultDurationMinutes);

            await _dbContext.MeetingTemplates.AddAsync(template, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(template.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    public async Task<Result> UpdateMeetingTemplateAsync(Guid templateId, UpdateMeetingTemplateRequest request, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionResultAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out _, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var template = await _dbContext.MeetingTemplates.FirstOrDefaultAsync(t => t.Id == templateId, cancellationToken);
        if (template is null)
        {
            return Result.Failure(Error.NotFound("Meetings.TemplateNotFound", "Meeting template was not found."));
        }

        template.Update(
            request.Name,
            request.Description,
            request.MeetingTypeId,
            request.CategoryId,
            request.DefaultFormat,
            request.DefaultScope,
            request.DefaultPriority,
            request.DefaultDurationMinutes,
            request.IsActive,
            userId,
            _dateTimeProvider.UtcNow);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteMeetingTemplateAsync(Guid templateId, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionResultAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out _, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var template = await _dbContext.MeetingTemplates.FirstOrDefaultAsync(t => t.Id == templateId, cancellationToken);
        if (template is null)
        {
            return Result.Failure(Error.NotFound("Meetings.TemplateNotFound", "Meeting template was not found."));
        }

        template.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<PaginatedList<MeetingRoomListItemDto>>> GetMeetingRoomsAsync(
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<MeetingRoomListItemDto>>();
        }

        var projected = _dbContext.MeetingRooms
            .OrderBy(room => room.Name)
            .Select(room => new MeetingRoomListItemDto(room.Id, room.Name, room.Code, room.Capacity, room.IsActive));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<MeetingRoomDetailDto>> GetMeetingRoomByIdAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<MeetingRoomDetailDto>();
        }

        var room = await _dbContext.MeetingRooms.FirstOrDefaultAsync(r => r.Id == roomId, cancellationToken);
        if (room is null)
        {
            return Result.Failure<MeetingRoomDetailDto>(Error.NotFound("Meetings.RoomNotFound", "Meeting room was not found."));
        }

        return Result.Success(new MeetingRoomDetailDto(room.Id, room.Name, room.Code, room.Location, room.Capacity, room.IsActive));
    }

    public async Task<Result<Guid>> CreateMeetingRoomAsync(CreateMeetingRoomRequest request, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        try
        {
            var room = MeetingRoom.Create(tenantId, request.Name, request.Code, request.Capacity, userId, _dateTimeProvider.UtcNow, request.Location);
            await _dbContext.MeetingRooms.AddAsync(room, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(room.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    public async Task<Result> UpdateMeetingRoomAsync(Guid roomId, UpdateMeetingRoomRequest request, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionResultAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out _, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var room = await _dbContext.MeetingRooms.FirstOrDefaultAsync(r => r.Id == roomId, cancellationToken);
        if (room is null)
        {
            return Result.Failure(Error.NotFound("Meetings.RoomNotFound", "Meeting room was not found."));
        }

        try
        {
            room.Update(request.Name, request.Location, request.Capacity, request.IsActive, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    public async Task<Result> DeleteMeetingRoomAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        var manageCheck = await RequireManagePermissionResultAsync(cancellationToken);
        if (!manageCheck.IsSuccess)
        {
            return manageCheck;
        }

        if (!TryGetContext(out _, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var room = await _dbContext.MeetingRooms.FirstOrDefaultAsync(r => r.Id == roomId, cancellationToken);
        if (room is null)
        {
            return Result.Failure(Error.NotFound("Meetings.RoomNotFound", "Meeting room was not found."));
        }

        room.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<MeetingParticipantDto>>> GetParticipantsAsync(
        Guid meetingId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<MeetingParticipantDto>>();
        }

        var meeting = await _dbContext.Meetings.FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);
        if (meeting is null)
        {
            return Result.Failure<IReadOnlyList<MeetingParticipantDto>>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanReadMeetingAsync(meeting, userId, tenantId, cancellationToken))
        {
            return Result.Failure<IReadOnlyList<MeetingParticipantDto>>(Error.Forbidden("Meetings.AccessDenied", "You do not have access to this meeting."));
        }

        var participants = await _dbContext.MeetingParticipants
            .Where(participant => participant.MeetingId == meetingId)
            .OrderBy(participant => participant.Role)
            .Select(participant => new MeetingParticipantDto(
                participant.Id,
                participant.Role,
                participant.Source,
                participant.AttendanceRequirement,
                participant.InvitationStatus,
                participant.UserId,
                participant.DepartmentId,
                participant.AuthorizationRoleId,
                participant.ExternalEmail,
                participant.ExternalName,
                participant.RespondedAt))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<MeetingParticipantDto>>(participants);
    }

    public async Task<Result<Guid>> AddUserParticipantAsync(
        Guid meetingId,
        AddUserParticipantRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out _))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var userExists = await _dbContext.UserTenantMemberships
            .AnyAsync(membership => membership.UserId == request.UserId && membership.TenantId == tenantId, cancellationToken);

        if (!userExists)
        {
            return Result.Failure<Guid>(Error.Validation("Meetings.InvalidUser", "User is not a member of this tenant."));
        }

        return await AddParticipantAsync(
            meetingId,
            cancellationToken,
            (meeting, tenantId, userId, timestamp) =>
                MeetingParticipant.CreateUser(meeting.Id, tenantId, request.UserId, request.Role, request.AttendanceRequirement, userId, timestamp));
    }

    public async Task<Result<Guid>> AddDepartmentParticipantAsync(
        Guid meetingId,
        AddDepartmentParticipantRequest request,
        CancellationToken cancellationToken = default)
    {
        return await AddParticipantAsync(
            meetingId,
            cancellationToken,
            (meeting, tenantId, userId, timestamp) =>
                MeetingParticipant.CreateDepartment(meeting.Id, tenantId, request.DepartmentId, request.Role, request.AttendanceRequirement, userId, timestamp));
    }

    public async Task<Result<Guid>> AddRoleParticipantAsync(
        Guid meetingId,
        AddRoleParticipantRequest request,
        CancellationToken cancellationToken = default)
    {
        return await AddParticipantAsync(
            meetingId,
            cancellationToken,
            (meeting, tenantId, userId, timestamp) =>
                MeetingParticipant.CreateRole(meeting.Id, tenantId, request.RoleId, request.Role, request.AttendanceRequirement, userId, timestamp));
    }

    public async Task<Result<Guid>> AddExternalParticipantAsync(
        Guid meetingId,
        AddExternalParticipantRequest request,
        CancellationToken cancellationToken = default)
    {
        return await AddParticipantAsync(
            meetingId,
            cancellationToken,
            (meeting, tenantId, userId, timestamp) =>
                MeetingParticipant.CreateExternal(meeting.Id, tenantId, request.Email, request.Name, request.Role, request.AttendanceRequirement, userId, timestamp));
    }

    public async Task<Result> RemoveParticipantAsync(Guid meetingId, Guid participantId, CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await WithDetails(_dbContext.Meetings).FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanManageMeetingAsync(meeting, userId, tenantId, cancellationToken))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to modify participants."));
        }

        try
        {
            meeting.RemoveParticipant(participantId, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    public async Task<Result> RespondInvitationAsync(
        Guid meetingId,
        Guid participantId,
        RespondInvitationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var participant = await _dbContext.MeetingParticipants
            .FirstOrDefaultAsync(p => p.MeetingId == meetingId && p.Id == participantId, cancellationToken);

        if (participant is null)
        {
            return Result.Failure(Error.NotFound("Meetings.ParticipantNotFound", "Participant was not found."));
        }

        var meeting = await _dbContext.Meetings
            .FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);

        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanReadMeetingAsync(meeting, userId, tenantId, cancellationToken))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have access to this meeting."));
        }

        if (!await _authorization.CanActOnParticipantAsync(meeting, participant, userId, tenantId, cancellationToken))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You can only respond to your own invitation."));
        }

        participant.Respond(request.Status, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<Guid>> CheckInAsync(Guid meetingId, Guid participantId, CancellationToken cancellationToken = default)
    {
        return await UpsertAttendanceAsync(meetingId, participantId, record => record.CheckIn(_dateTimeProvider.UtcNow), cancellationToken);
    }

    public async Task<Result> JoinMeetingAsync(Guid meetingId, Guid participantId, CancellationToken cancellationToken = default)
    {
        var result = await UpsertAttendanceAsync(meetingId, participantId, record => record.Join(_dateTimeProvider.UtcNow), cancellationToken);
        return result.IsSuccess ? Result.Success() : Result.Failure(result.Error);
    }

    public async Task<Result> LeaveMeetingAsync(Guid meetingId, Guid participantId, CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await _dbContext.Meetings.FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        var participant = await _dbContext.MeetingParticipants
            .FirstOrDefaultAsync(p => p.MeetingId == meetingId && p.Id == participantId, cancellationToken);

        if (participant is null)
        {
            return Result.Failure(Error.NotFound("Meetings.ParticipantNotFound", "Participant was not found."));
        }

        if (!await _authorization.CanActOnParticipantAsync(meeting, participant, userId, tenantId, cancellationToken))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You can only leave on behalf of your own participation."));
        }

        var record = await _dbContext.MeetingAttendanceRecords
            .FirstOrDefaultAsync(r => r.MeetingId == meetingId && r.ParticipantId == participantId, cancellationToken);

        if (record is null)
        {
            return Result.Failure(Error.NotFound("Meetings.AttendanceNotFound", "Attendance record was not found."));
        }

        record.Leave(_dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<MeetingDocumentDto>>> GetDocumentsAsync(
        Guid meetingId,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<MeetingDocumentDto>>();
        }

        var meeting = await _dbContext.Meetings.FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);
        if (meeting is null)
        {
            return Result.Failure<IReadOnlyList<MeetingDocumentDto>>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanReadMeetingAsync(meeting, userId, tenantId, cancellationToken))
        {
            return Result.Failure<IReadOnlyList<MeetingDocumentDto>>(Error.Forbidden("Meetings.AccessDenied", "You do not have access to this meeting."));
        }

        var documents = await _dbContext.MeetingDocuments
            .Where(document => document.MeetingId == meetingId)
            .Select(document => new MeetingDocumentDto(
                document.Id,
                document.DocumentType,
                document.FileName,
                document.ContentType,
                document.SizeInBytes,
                document.StoredFileId))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<MeetingDocumentDto>>(documents);
    }

    public async Task<Result<Guid>> AddDocumentAsync(
        Guid meetingId,
        AddMeetingDocumentRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var meeting = await WithDetails(_dbContext.Meetings).FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);
        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanManageMeetingAsync(meeting, userId, tenantId, cancellationToken))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to add documents."));
        }

        var timestamp = _dateTimeProvider.UtcNow;
        var document = MeetingDocument.Create(
            tenantId,
            meetingId,
            request.DocumentType,
            request.FileName,
            request.ContentType,
            request.SizeInBytes,
            request.StorageKey,
            userId,
            timestamp,
            request.StoredFileId);

        meeting.AddDocument(document, userId, timestamp);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(document.Id);
    }

    public async Task<Result> RemoveDocumentAsync(Guid meetingId, Guid documentId, CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return Result.Failure(Error.Validation("Meetings.TenantRequired", "Tenant context is required."));
        }

        var meeting = await WithDetails(_dbContext.Meetings).FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);
        if (meeting is null)
        {
            return Result.Failure(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanManageMeetingAsync(meeting, userId, tenantId, cancellationToken))
        {
            return Result.Failure(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to remove documents."));
        }

        try
        {
            meeting.RemoveDocument(documentId, userId, _dateTimeProvider.UtcNow);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException exception)
        {
            return Result.Failure(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    public async Task<Result<IReadOnlyList<CalendarEventDto>>> GetCalendarAsync(
        CalendarQueryRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<IReadOnlyList<CalendarEventDto>>();
        }

        var (rangeStart, rangeEnd) = GetCalendarRange(request.View, request.ReferenceDate);
        var hasManage = await _authorization.HasManagePermissionAsync(userId, tenantId, cancellationToken);
        var hasRead = await _authorization.HasReadPermissionAsync(userId, tenantId, cancellationToken);
        var departmentIds = await _authorization.GetUserDepartmentIdsAsync(userId, tenantId, cancellationToken);
        var roleIds = await _authorization.GetUserRoleIdsAsync(userId, tenantId, cancellationToken);

        var query = MeetingAuthorizationHelper.ApplyVisibleCalendarStatusFilter(_dbContext.Meetings)
            .Where(meeting => meeting.StartAt < rangeEnd && meeting.EndAt > rangeStart);

        query = request.Scope switch
        {
            CalendarScope.Personal => query.Where(meeting =>
                meeting.OrganizerUserId == userId ||
                meeting.Participants.Any(participant =>
                    participant.Source == ParticipantSource.User && participant.UserId == userId)),
            CalendarScope.Department => query.Where(meeting =>
                meeting.DepartmentId != null && departmentIds.Contains(meeting.DepartmentId.Value)),
            CalendarScope.Company => hasManage
                ? query
                : _authorization.ApplyReadAccessFilter(query, userId, tenantId, false, hasRead, departmentIds, roleIds),
            _ => query
        };

        var events = await query
            .OrderBy(meeting => meeting.StartAt)
            .Take(500)
            .Select(meeting => new CalendarEventDto(
                meeting.Id,
                meeting.Title,
                meeting.Status,
                meeting.Format,
                meeting.StartAt,
                meeting.EndAt,
                meeting.OrganizerUserId,
                meeting.DepartmentId,
                null))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<CalendarEventDto>>(events);
    }

    private async Task<Result<Guid>> AddParticipantAsync(
        Guid meetingId,
        CancellationToken cancellationToken,
        Func<Meeting, Guid, Guid, DateTimeOffset, MeetingParticipant> factory)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var meeting = await WithDetails(_dbContext.Meetings).FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);
        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanManageMeetingAsync(meeting, userId, tenantId, cancellationToken))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have permission to modify participants."));
        }

        try
        {
            var timestamp = _dateTimeProvider.UtcNow;
            var participant = factory(meeting, tenantId, userId, timestamp);
            meeting.AddParticipant(participant, userId, timestamp);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success(participant.Id);
        }
        catch (DomainException exception)
        {
            return Result.Failure<Guid>(Error.Validation("Meetings.Validation", exception.Message));
        }
    }

    private async Task<Result<Guid>> UpsertAttendanceAsync(
        Guid meetingId,
        Guid participantId,
        Action<MeetingAttendanceRecord> update,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        var participant = await _dbContext.MeetingParticipants
            .FirstOrDefaultAsync(p => p.MeetingId == meetingId && p.Id == participantId, cancellationToken);

        if (participant is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.ParticipantNotFound", "Participant was not found."));
        }

        var meeting = await _dbContext.Meetings
            .FirstOrDefaultAsync(m => m.Id == meetingId, cancellationToken);

        if (meeting is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Meetings.NotFound", "Meeting was not found."));
        }

        if (!await _authorization.CanReadMeetingAsync(meeting, userId, tenantId, cancellationToken))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You do not have access to this meeting."));
        }

        if (!await _authorization.CanActOnParticipantAsync(meeting, participant, userId, tenantId, cancellationToken))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "You can only record attendance for your own participation."));
        }

        var record = await _dbContext.MeetingAttendanceRecords
            .FirstOrDefaultAsync(r => r.MeetingId == meetingId && r.ParticipantId == participantId, cancellationToken);

        if (record is null)
        {
            record = MeetingAttendanceRecord.Create(tenantId, meetingId, participantId, userId, _dateTimeProvider.UtcNow);
            await _dbContext.MeetingAttendanceRecords.AddAsync(record, cancellationToken);
        }

        update(record);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(record.Id);
    }

    private static IQueryable<Meeting> WithDetails(IQueryable<Meeting> query) =>
        query
            .Include(meeting => meeting.Participants)
            .Include(meeting => meeting.Documents)
            .Include(meeting => meeting.Labels);

    private static MeetingDetailDto MapDetail(Meeting meeting) =>
        new(
            meeting.Id,
            meeting.Title,
            meeting.Description,
            meeting.OrganizerUserId,
            meeting.DepartmentId,
            meeting.CompanyId,
            meeting.MeetingTypeId,
            meeting.CategoryId,
            meeting.TemplateId,
            meeting.MeetingRoomId,
            meeting.Status,
            meeting.Priority,
            meeting.Format,
            meeting.Scope,
            meeting.TimeZone,
            meeting.StartAt,
            meeting.EndAt,
            meeting.OnlineMeetingUrl,
            meeting.Capacity,
            meeting.RecurrenceFrequency,
            meeting.RecurrenceInterval,
            meeting.RecurrenceEndDate,
            meeting.RecurrenceDaysOfWeek,
            meeting.RescheduledFromMeetingId,
            meeting.CancellationReason,
            meeting.PublishedAt,
            meeting.CancelledAt,
            meeting.Labels.Select(label => label.LabelId).ToList());

    private static (DateTimeOffset Start, DateTimeOffset End) GetCalendarRange(CalendarView view, DateTimeOffset referenceDate)
    {
        var date = referenceDate.UtcDateTime.Date;

        return view switch
        {
            CalendarView.Day => (
                new DateTimeOffset(date, TimeSpan.Zero),
                new DateTimeOffset(date.AddDays(1), TimeSpan.Zero)),
            CalendarView.Week => (
                new DateTimeOffset(date.AddDays(-(int)date.DayOfWeek), TimeSpan.Zero),
                new DateTimeOffset(date.AddDays(7 - (int)date.DayOfWeek), TimeSpan.Zero)),
            _ => (
                new DateTimeOffset(new DateTime(date.Year, date.Month, 1), TimeSpan.Zero),
                new DateTimeOffset(new DateTime(date.Year, date.Month, 1).AddMonths(1), TimeSpan.Zero))
        };
    }

    private bool TryGetTenant(out Guid tenantId)
    {
        if (!_tenantContext.HasTenant)
        {
            tenantId = Guid.Empty;
            return false;
        }

        tenantId = _tenantContext.TenantId!.Value;
        return true;
    }

    private bool TryGetContext(out Guid tenantId, out Guid userId)
    {
        if (!_tenantContext.HasTenant || !_currentUserContext.IsAuthenticated)
        {
            tenantId = Guid.Empty;
            userId = Guid.Empty;
            return false;
        }

        tenantId = _tenantContext.TenantId!.Value;
        userId = _currentUserContext.UserId!.Value;
        return true;
    }

    private async Task<Result<Guid>> RequireManagePermissionAsync(CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var userId))
        {
            return AdministrationQueryExtensions.TenantFailure<Guid>();
        }

        if (!await _permissionService.HasPermissionAsync(userId, tenantId, MeetingAuthorizationHelper.ManagePermission, cancellationToken))
        {
            return Result.Failure<Guid>(Error.Forbidden("Meetings.AccessDenied", "Meetings manage permission is required."));
        }

        return Result.Success(Guid.Empty);
    }

    private async Task<Result> RequireManagePermissionResultAsync(CancellationToken cancellationToken)
    {
        var result = await RequireManagePermissionAsync(cancellationToken);
        return result.IsSuccess ? Result.Success() : Result.Failure(result.Error);
    }
}
