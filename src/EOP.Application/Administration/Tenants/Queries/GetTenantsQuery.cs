using EOP.Application.Administration.Tenants.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;
using EOP.Domain.Platform.Enums;
using EOP.Application.Administration.Common;
using EOP.Application.Common.Models;

namespace EOP.Application.Administration.Tenants.Queries;

public sealed record GetTenantsQuery(int PageNumber, int PageSize, string? Search) : IRequest<Result<PaginatedList<TenantListItemDto>>>;

public sealed class GetTenantsQueryValidator : AbstractValidator<GetTenantsQuery>
{
    public GetTenantsQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0); RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetTenantsQueryHandler : IRequestHandler<GetTenantsQuery, Result<PaginatedList<TenantListItemDto>>>
{
    private readonly ITenantAdministrationService _service;
    public GetTenantsQueryHandler(ITenantAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<TenantListItemDto>>> Handle(GetTenantsQuery request, CancellationToken ct) =>
        _service.GetTenantsAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.Search, ct);
}
