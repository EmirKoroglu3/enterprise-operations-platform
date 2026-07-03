using EOP.Application.Administration.Tenants.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Tenants.Queries;

public sealed record GetBusinessCalendarByIdQuery(Guid CalendarId) : IRequest<Result<BusinessCalendarDetailDto>>;

public sealed class GetBusinessCalendarByIdQueryValidator : AbstractValidator<GetBusinessCalendarByIdQuery>
{
    public GetBusinessCalendarByIdQueryValidator()
    {
        RuleFor(c => c.CalendarId).NotEmpty();
    }
}

public sealed class GetBusinessCalendarByIdQueryHandler : IRequestHandler<GetBusinessCalendarByIdQuery, Result<BusinessCalendarDetailDto>>
{
    private readonly ITenantAdministrationService _service;
    public GetBusinessCalendarByIdQueryHandler(ITenantAdministrationService service) => _service = service;
    public Task<Result<BusinessCalendarDetailDto>> Handle(GetBusinessCalendarByIdQuery request, CancellationToken ct) =>
        _service.GetBusinessCalendarByIdAsync(request.CalendarId, ct);
}
