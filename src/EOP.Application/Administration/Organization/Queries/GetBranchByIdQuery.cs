using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record GetBranchByIdQuery(Guid Id) : IRequest<Result<BranchDetailDto>>;

public sealed class GetBranchByIdQueryValidator : AbstractValidator<GetBranchByIdQuery>
{
    public GetBranchByIdQueryValidator() => RuleFor(q => q.Id).NotEmpty();
}

public sealed class GetBranchByIdQueryHandler : IRequestHandler<GetBranchByIdQuery, Result<BranchDetailDto>>
{
    private readonly IOrganizationAdministrationService _service;
    public GetBranchByIdQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<BranchDetailDto>> Handle(GetBranchByIdQuery request, CancellationToken ct) =>
        _service.GetBranchByIdAsync(request.Id, ct);
}
