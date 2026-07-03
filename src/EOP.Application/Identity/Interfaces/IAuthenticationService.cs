using EOP.Application.Identity.Models;
using EOP.SharedKernel.Results;

namespace EOP.Application.Identity.Interfaces;

public interface IAuthenticationService
{
    Task<Result<AuthTokenResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task<Result<AuthTokenResponse>> RefreshTokenAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> LogoutAsync(
        LogoutRequest request,
        CancellationToken cancellationToken = default);
}
