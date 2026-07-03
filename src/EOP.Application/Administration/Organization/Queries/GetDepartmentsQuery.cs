using EOP.Application.Administration.Common;
using EOP.Application.Administration.Organization.Models;
using EOP.Application.Common.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record GetDepartmentsQuery(int PageNumber, int PageSize, Guid? BranchId, string? Search)
    : IRequest<Result<PaginatedList<DepartmentListItemDto>>>;

public sealed class GetDepartmentsQueryValidator : AbstractValidator<GetDepartmentsQuery>
{
    public GetDepartmentsQueryValidator()
    {
        RuleFor(q => q.PageNumber).GreaterThan(0);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetDepartmentsQueryHandler : IRequestHandler<GetDepartmentsQuery, Result<PaginatedList<DepartmentListItemDto>>>
{
    private readonly IOrganizationAdministrationService _service;
    public GetDepartmentsQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<PaginatedList<DepartmentListItemDto>>> Handle(GetDepartmentsQuery request, CancellationToken ct) =>
        _service.GetDepartmentsAsync(new PaginationRequest(request.PageNumber, request.PageSize), request.BranchId, request.Search, ct);
}
