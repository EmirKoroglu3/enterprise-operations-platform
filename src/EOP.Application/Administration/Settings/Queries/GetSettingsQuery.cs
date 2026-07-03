using EOP.Application.Administration.Settings.Models;
using EOP.Domain.Administration.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;

namespace EOP.Application.Administration.Settings.Queries;

public sealed record GetSettingsQuery(int PageNumber, int PageSize, SettingCategory? Category) : IRequest<Result<PaginatedList<SettingListItemDto>>>;

public sealed class GetSettingsQueryValidator : AbstractValidator<GetSettingsQuery>
{
    public GetSettingsQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetSettingsQueryHandler : IRequestHandler<GetSettingsQuery, Result<PaginatedList<SettingListItemDto>>>
{
    private readonly ISettingsAdministrationService _service;
    public GetSettingsQueryHandler(ISettingsAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<SettingListItemDto>>> Handle(GetSettingsQuery request, CancellationToken ct) =>
        _service.GetSettingsAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Category, ct);
}
