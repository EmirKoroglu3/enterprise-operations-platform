using FluentValidation;
using MediatR;

namespace EOP.Application.Identity.Commands.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(command => command.Email).NotEmpty().EmailAddress();
        RuleFor(command => command.Password).NotEmpty().MinimumLength(8);
        RuleFor(command => command)
            .Must(command => command.TenantId.HasValue || !string.IsNullOrWhiteSpace(command.TenantSlug))
            .WithMessage("TenantId or TenantSlug is required.");
    }
}
