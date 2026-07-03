using EOP.Application.Administration.Users.Models;
using EOP.Domain.Identity.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Users.Commands;

public sealed record CreateUserCommand(
    string Email,
    string FirstName,
    string LastName,
    string Password,
    UserStatus Status = UserStatus.Active) : IRequest<Result<Guid>>;

public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(command => command.Email).NotEmpty().EmailAddress();
        RuleFor(command => command.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.LastName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.Password).NotEmpty().MinimumLength(8);
    }
}

public sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    private readonly IUserAdministrationService _service;

    public CreateUserCommandHandler(IUserAdministrationService service) => _service = service;

    public Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken cancellationToken) =>
        _service.CreateUserAsync(
            new CreateUserRequest(request.Email, request.FirstName, request.LastName, request.Password, request.Status),
            cancellationToken);
}
