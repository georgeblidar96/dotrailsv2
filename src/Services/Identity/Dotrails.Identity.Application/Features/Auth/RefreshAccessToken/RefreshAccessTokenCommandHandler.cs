using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.BuildingBlocks.Domain;
using Dotrails.Identity.Application.Abstractions;
using Dotrails.Identity.Application.Models;
using Dotrails.Identity.Domain.Entities;
using Dotrails.Identity.Domain.Errors;
using Dotrails.Identity.Domain.Repositories;

namespace Dotrails.Identity.Application.Features.Auth.RefreshAccessToken;

public sealed class RefreshAccessTokenCommandHandler(
    ITokenService tokenService,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork,
    IIdentityUserService identityUserService
) : ICommandHandler<RefreshAccessTokenCommand, AuthTokenResponse>
{
    public async Task<Result<AuthTokenResponse>> Handle(RefreshAccessTokenCommand request, CancellationToken cancellationToken)
    {
        var hashedRefreshToken = tokenService.HashToken(request.RefreshToken);

        var existingRefreshToken = await refreshTokenRepository.GetByTokenHashAsync(hashedRefreshToken, cancellationToken);
        if (existingRefreshToken is null)
        {
            return IdentityErrors.InvalidRefreshToken;
        }

        if (existingRefreshToken.IsRevoked)
        {
            await refreshTokenRepository.RevokeAllForUserAsync(existingRefreshToken.UserId, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return IdentityErrors.RefreshTokenRevoked;
        }

        if (existingRefreshToken.IsExpired)
        {
            return IdentityErrors.RefreshTokenExpired;
        }

        var user = await identityUserService.GetByIdAsync(existingRefreshToken.UserId, cancellationToken);
        if (user is null)
        {
            return IdentityErrors.UserNotFound;
        }

        existingRefreshToken.Revoke();

        var (accessToken, accessExpiresAt) = tokenService.GenerateAccessToken(user);
        var (rawRefreshToken, tokenHash, refreshExpiresAt) = tokenService.GenerateRefreshToken();

        var refreshToken = RefreshToken.Create(user.Id, tokenHash, refreshExpiresAt);
        refreshTokenRepository.Add(refreshToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthTokenResponse(accessToken, rawRefreshToken, accessExpiresAt);
    }
}