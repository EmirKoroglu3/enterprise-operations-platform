using EOP.Application.Administration.Common;
using EOP.Application.Administration.NotificationTemplates.Models;
using EOP.Application.Common.Models;
using EOP.Domain.Administration.Enums;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.NotificationTemplates;

public interface INotificationTemplateService
{
    Task<Result<PaginatedList<NotificationTemplateListItemDto>>> GetTemplatesAsync(
        PaginationRequest pagination, NotificationTemplateType? type, string? search, CancellationToken cancellationToken = default);

    Task<Result<NotificationTemplateDetailDto>> GetTemplateByIdAsync(Guid templateId, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateTemplateAsync(CreateNotificationTemplateRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateTemplateAsync(Guid templateId, UpdateNotificationTemplateRequest request, CancellationToken cancellationToken = default);

    Task<Result> DeleteTemplateAsync(Guid templateId, CancellationToken cancellationToken = default);
}
