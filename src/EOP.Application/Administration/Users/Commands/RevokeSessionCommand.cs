using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Users.Commands;

public sealed record RevokeSessionCommand(Guid UserId, Guid SessionId) : IRequest<Result>;

public sealed class RevokeSessionCommandValidator : AbstractValidator<RevokeSessionCommand>
{
    public RevokeSessionCommandValidator()
    {
        RuleFor(command => command.UserId).NotEmpty();
        RuleFor(command => command.SessionId).NotEmpty();
    }
}

public sealed class RevokeSessionCommandHandler : IRequestHandler<RevokeSessionCommand, Result>
{
    private readonly IUserAdministrationService _service;

    public RevokeSessionCommandHandler(IUserAdministrationService service) => _service = service;

    public Task<Result> Handle(RevokeSessionCommand request, CancellationToken cancellationToken) =>
        _service.RevokeSessionAsync(request.UserId, request.SessionId, cancellationToken);
}
