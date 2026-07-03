using EOP.Application.Administration.Tenants.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
using EOP.Domain.Platform.Enums;

namespace EOP.Application.Administration.Tenants.Queries;

public sealed record GetTenantByIdQuery(Guid TenantId) : IRequest<Result<TenantDetailDto>>;

public sealed class GetTenantByIdQueryValidator : AbstractValidator<GetTenantByIdQuery>
{
    public GetTenantByIdQueryValidator()
    {
        RuleFor(q => q.TenantId).NotEmpty();
    }
}

public sealed class GetTenantByIdQueryHandler : IRequestHandler<GetTenantByIdQuery, Result<TenantDetailDto>>
{
    private readonly ITenantAdministrationService _service;
    public GetTenantByIdQueryHandler(ITenantAdministrationService service) => _service = service;
    public Task<Result<TenantDetailDto>> Handle(GetTenantByIdQuery request, CancellationToken ct) =>
        _service.GetTenantByIdAsync(request.TenantId, ct);
}
