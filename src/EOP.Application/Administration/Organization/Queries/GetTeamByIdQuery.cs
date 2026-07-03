using EOP.Application.Administration.Organization.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Organization.Queries;

public sealed record GetTeamByIdQuery(Guid Id) : IRequest<Result<TeamDetailDto>>;

public sealed class GetTeamByIdQueryValidator : AbstractValidator<GetTeamByIdQuery>
{
    public GetTeamByIdQueryValidator() => RuleFor(q => q.Id).NotEmpty();
}

public sealed class GetTeamByIdQueryHandler : IRequestHandler<GetTeamByIdQuery, Result<TeamDetailDto>>
{
    private readonly IOrganizationAdministrationService _service;
    public GetTeamByIdQueryHandler(IOrganizationAdministrationService service) => _service = service;
    public Task<Result<TeamDetailDto>> Handle(GetTeamByIdQuery request, CancellationToken ct) =>
        _service.GetTeamByIdAsync(request.Id, ct);
}
