using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.BuildingBlocks.Domain;
using Dotrails.Identity.Application.Abstractions;
using Dotrails.Identity.Application.Models;
using Dotrails.Identity.Domain.Entities;
using Dotrails.Identity.Domain.Repositories;

namespace Dotrails.Identity.Application.Features.Auth.Login;

public sealed class LoginCommandHandler(
    IIdentityUserService identityUserService,
    ITokenService tokenService,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork
) : ICommandHandler<LoginCommand, AuthTokenResponse>
{
    public async Task<Result<AuthTokenResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var identityUserResult = await identityUserService.ValidateCredentialsAsync(
            request.Email,
            request.Password,
            cancellationToken
        );

        if (identityUserResult.IsFailure)
        {
            return identityUserResult.Error;
        }

        var identityUser = identityUserResult.Value;

        var accessTokenTuple = tokenService.GenerateAccessToken(identityUser);
        var refreshTokenTuple = tokenService.GenerateRefreshToken();

        var refreshToken = RefreshToken.Create(identityUser.Id, refreshTokenTuple.TokenHash, refreshTokenTuple.ExpiresAtUtc);

        refreshTokenRepository.Add(refreshToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthTokenResponse(accessTokenTuple.AccessToken, refreshTokenTuple.RawToken, accessTokenTuple.ExpiresAtUtc);
    }
}