using EOP.Application.Administration.Tenants.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;

namespace EOP.Application.Administration.Tenants.Queries;

public sealed record GetBusinessCalendarsQuery(int PageNumber, int PageSize) : IRequest<Result<PaginatedList<BusinessCalendarListItemDto>>>;

public sealed class GetBusinessCalendarsQueryValidator : AbstractValidator<GetBusinessCalendarsQuery>
{
    public GetBusinessCalendarsQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetBusinessCalendarsQueryHandler : IRequestHandler<GetBusinessCalendarsQuery, Result<PaginatedList<BusinessCalendarListItemDto>>>
{
    private readonly ITenantAdministrationService _service;
    public GetBusinessCalendarsQueryHandler(ITenantAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<BusinessCalendarListItemDto>>> Handle(GetBusinessCalendarsQuery request, CancellationToken ct) =>
        _service.GetBusinessCalendarsAsync(new PaginationRequest(request.PageNumber, request.PageSize), ct);
}
