using EOP.Application.Identity.Commands.RefreshToken;
using FluentValidation;
using MediatR;

namespace EOP.Application.Identity.Commands.RefreshToken;

public sealed record RefreshTokenCommand(string RefreshToken, Guid? TenantId)
    : IRequest<SharedKernel.Results.Result<Models.AuthTokenResponse>>;

public sealed class RefreshTokenCommandHandler
    : IRequestHandler<RefreshTokenCommand, SharedKernel.Results.Result<Models.AuthTokenResponse>>
{
    private readonly Interfaces.IAuthenticationService _authenticationService;

    public RefreshTokenCommandHandler(Interfaces.IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    public Task<SharedKernel.Results.Result<Models.AuthTokenResponse>> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        return _authenticationService.RefreshTokenAsync(
            new Models.RefreshTokenRequest(request.RefreshToken, request.TenantId),
            cancellationToken);
    }
}

public sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(command => command.RefreshToken).NotEmpty();
    }
}
