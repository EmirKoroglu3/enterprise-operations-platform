using EOP.Application.Administration.Common;
using EOP.Application.Administration.NotificationTemplates;
using EOP.Application.Administration.NotificationTemplates.Models;
using EOP.Application.Common.Models;
using EOP.BuildingBlocks.Context;
using EOP.BuildingBlocks.Persistence;
using EOP.BuildingBlocks.Time;
using EOP.Domain.Administration.Entities;
using EOP.Domain.Administration.Enums;
using EOP.Infrastructure.Persistence;
using EOP.SharedKernel.Results;
using Microsoft.EntityFrameworkCore;

namespace EOP.Infrastructure.Administration;

internal sealed class NotificationTemplateAdministrationService : INotificationTemplateService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;

    public NotificationTemplateAdministrationService(
        ApplicationDbContext dbContext,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PaginatedList<NotificationTemplateListItemDto>>> GetTemplatesAsync(
        PaginationRequest pagination, NotificationTemplateType? type, string? search, CancellationToken cancellationToken = default)
    {
        if (!TryGetTenant(out _))
        {
            return AdministrationQueryExtensions.TenantFailure<PaginatedList<NotificationTemplateListItemDto>>();
        }

        var query = _dbContext.NotificationTemplates.AsQueryable();
        if (type.HasValue)
        {
            query = query.Where(template => template.TemplateType == type.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(template => template.Name.ToLower().Contains(term) || template.Code.Contains(term));
        }

        var projected = query
            .OrderBy(template => template.Code)
            .Select(template => new NotificationTemplateListItemDto(
                template.Id, template.TemplateType, template.Code, template.Name, template.IsActive));

        return Result.Success(await projected.ToPaginatedListAsync(pagination, cancellationToken));
    }

    public async Task<Result<NotificationTemplateDetailDto>> GetTemplateByIdAsync(Guid templateId, CancellationToken cancellationToken = default)
    {
        var template = await _dbContext.NotificationTemplates.FirstOrDefaultAsync(t => t.Id == templateId, cancellationToken);
        if (template is null)
        {
            return Result.Failure<NotificationTemplateDetailDto>(Error.NotFound("Admin.Templates.NotFound", "Template was not found."));
        }

        return Result.Success(new NotificationTemplateDetailDto(
            template.Id, template.TemplateType, template.Code, template.Name,
            template.Subject, template.Body, template.IsActive));
    }

    public async Task<Result<Guid>> CreateTemplateAsync(CreateNotificationTemplateRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out var tenantId, out var userId, out var error))
        {
            return Result.Failure<Guid>(error);
        }

        var template = NotificationTemplate.Create(
            tenantId, request.TemplateType, request.Code, request.Name,
            request.Subject, request.Body, userId, _dateTimeProvider.UtcNow);

        await _dbContext.NotificationTemplates.AddAsync(template, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(template.Id);
    }

    public async Task<Result> UpdateTemplateAsync(Guid templateId, UpdateNotificationTemplateRequest request, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var template = await _dbContext.NotificationTemplates.FirstOrDefaultAsync(t => t.Id == templateId, cancellationToken);
        if (template is null)
        {
            return Result.Failure(Error.NotFound("Admin.Templates.NotFound", "Template was not found."));
        }

        template.Update(request.Name, request.Subject, request.Body, request.IsActive, userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteTemplateAsync(Guid templateId, CancellationToken cancellationToken = default)
    {
        if (!TryGetActor(out _, out var userId, out var error))
        {
            return Result.Failure(error);
        }

        var template = await _dbContext.NotificationTemplates.FirstOrDefaultAsync(t => t.Id == templateId, cancellationToken);
        if (template is null)
        {
            return Result.Failure(Error.NotFound("Admin.Templates.NotFound", "Template was not found."));
        }

        template.SoftDelete(userId, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private bool TryGetTenant(out Guid tenantId)
    {
        if (_tenantContext.HasTenant && _tenantContext.TenantId.HasValue)
        {
            tenantId = _tenantContext.TenantId.Value;
            return true;
        }

        tenantId = Guid.Empty;
        return false;
    }

    private bool TryGetActor(out Guid tenantId, out Guid userId, out Error error)
    {
        if (!_tenantContext.HasTenant || !_tenantContext.TenantId.HasValue)
        {
            tenantId = Guid.Empty;
            userId = Guid.Empty;
            error = Error.Validation("Admin.TenantRequired", "Tenant context is required.");
            return false;
        }

        if (!_currentUserContext.UserId.HasValue)
        {
            tenantId = Guid.Empty;
            userId = Guid.Empty;
            error = Error.Forbidden("Admin.Forbidden", "Authenticated user is required.");
            return false;
        }

        tenantId = _tenantContext.TenantId.Value;
        userId = _currentUserContext.UserId.Value;
        error = Error.None;
        return true;
    }
}
