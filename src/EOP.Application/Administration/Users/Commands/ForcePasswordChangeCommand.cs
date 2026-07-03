using EOP.SharedKernel.Results;
using FluentValidation;
using MediatR;

namespace EOP.Application.Administration.Users.Commands;

public sealed record ForcePasswordChangeCommand(Guid UserId) : IRequest<Result>;

public sealed class ForcePasswordChangeCommandValidator : AbstractValidator<ForcePasswordChangeCommand>
{
    public ForcePasswordChangeCommandValidator() => RuleFor(command => command.UserId).NotEmpty();
}

public sealed class ForcePasswordChangeCommandHandler : IRequestHandler<ForcePasswordChangeCommand, Result>
{
    private readonly IUserAdministrationService _service;

    public ForcePasswordChangeCommandHandler(IUserAdministrationService service) => _service = service;

    public Task<Result> Handle(ForcePasswordChangeCommand request, CancellationToken cancellationToken) =>
        _service.ForcePasswordChangeAsync(request.UserId, cancellationToken);
}
