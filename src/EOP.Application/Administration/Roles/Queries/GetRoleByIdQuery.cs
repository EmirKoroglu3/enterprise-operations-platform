using EOP.Application.Administration.Roles.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Roles.Queries;

public sealed record GetRoleByIdQuery(Guid RoleId) : IRequest<Result<RoleDetailDto>>;

public sealed class GetRoleByIdQueryValidator : AbstractValidator<GetRoleByIdQuery>
{
    public GetRoleByIdQueryValidator()
    {
        RuleFor(q => q.RoleId).NotEmpty();
    }
}

public sealed class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQuery, Result<RoleDetailDto>>
{
    private readonly IRoleAdministrationService _service;
    public GetRoleByIdQueryHandler(IRoleAdministrationService service) => _service = service;
    public Task<Result<RoleDetailDto>> Handle(GetRoleByIdQuery request, CancellationToken ct) =>
        _service.GetRoleByIdAsync(request.RoleId, ct);
}
