using EOP.Application.Administration.Users.Models;
using EOP.Domain.Identity.Enums;
using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Users.Commands;

public sealed record UpdateUserCommand(
    Guid UserId,
    string FirstName,
    string LastName,
    UserStatus Status,
    string PreferredLanguage,
    string TimeZone,
    string? AvatarUrl) : IRequest<Result>;

public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(command => command.UserId).NotEmpty();
        RuleFor(command => command.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.LastName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.PreferredLanguage).NotEmpty().MaximumLength(10);
        RuleFor(command => command.TimeZone).NotEmpty().MaximumLength(64);
    }
}

public sealed class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result>
{
    private readonly IUserAdministrationService _service;

    public UpdateUserCommandHandler(IUserAdministrationService service) => _service = service;

    public Task<Result> Handle(UpdateUserCommand request, CancellationToken cancellationToken) =>
        _service.UpdateUserAsync(
            request.UserId,
            new UpdateUserRequest(
                request.FirstName,
                request.LastName,
                request.Status,
                request.PreferredLanguage,
                request.TimeZone,
                request.AvatarUrl),
            cancellationToken);
}
