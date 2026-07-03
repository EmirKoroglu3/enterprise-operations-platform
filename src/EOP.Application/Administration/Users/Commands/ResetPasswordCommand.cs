using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Users.Commands;

public sealed record ResetPasswordCommand(Guid UserId, string NewPassword) : IRequest<Result>;

public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(command => command.UserId).NotEmpty();
        RuleFor(command => command.NewPassword).NotEmpty().MinimumLength(8);
    }
}

public sealed class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, Result>
{
    private readonly IUserAdministrationService _service;

    public ResetPasswordCommandHandler(IUserAdministrationService service) => _service = service;

    public Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken) =>
        _service.ResetPasswordAsync(request.UserId, request.NewPassword, cancellationToken);
}
