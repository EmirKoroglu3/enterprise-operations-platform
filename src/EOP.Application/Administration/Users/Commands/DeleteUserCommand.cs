using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Users.Commands;

public sealed record DeleteUserCommand(Guid UserId) : IRequest<Result>;

public sealed class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
{
    public DeleteUserCommandValidator() => RuleFor(command => command.UserId).NotEmpty();
}

public sealed class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result>
{
    private readonly IUserAdministrationService _service;

    public DeleteUserCommandHandler(IUserAdministrationService service) => _service = service;

    public Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken) =>
        _service.DeleteUserAsync(request.UserId, cancellationToken);
}
