using EOP.Application.Identity.Interfaces;
using EOP.Application.Identity.Models;
using EOP.SharedKernel.Results;
using MediatR;

namespace EOP.Application.Identity.Commands.Login;

public sealed record LoginCommand(string Email, string Password, Guid? TenantId, string? TenantSlug)
    : IRequest<Result<AuthTokenResponse>>;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthTokenResponse>>
{
    private readonly IAuthenticationService _authenticationService;

    public LoginCommandHandler(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    public Task<Result<AuthTokenResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        return _authenticationService.LoginAsync(
            new LoginRequest(request.Email, request.Password, request.TenantId, request.TenantSlug),
            cancellationToken);
    }
}
