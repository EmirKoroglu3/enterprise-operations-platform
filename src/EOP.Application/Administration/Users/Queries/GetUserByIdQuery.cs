using EOP.Application.Administration.Users.Models;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Users.Queries;

public sealed record GetUserByIdQuery(Guid UserId) : IRequest<Result<UserDetailDto>>;

public sealed class GetUserByIdQueryValidator : AbstractValidator<GetUserByIdQuery>
{
    public GetUserByIdQueryValidator() => RuleFor(query => query.UserId).NotEmpty();
}

public sealed class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDetailDto>>
{
    private readonly IUserAdministrationService _service;

    public GetUserByIdQueryHandler(IUserAdministrationService service) => _service = service;

    public Task<Result<UserDetailDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken) =>
        _service.GetUserByIdAsync(request.UserId, cancellationToken);
}
