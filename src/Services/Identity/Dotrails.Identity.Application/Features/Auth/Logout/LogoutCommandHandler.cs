using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.BuildingBlocks.Domain;
using Dotrails.Identity.Application.Abstractions;
using Dotrails.Identity.Domain.Errors;
using Dotrails.Identity.Domain.Repositories;
using MediatR;

namespace Dotrails.Identity.Application.Features.Auth.Logout;

public sealed class LogoutCommandHandler(
    ITokenService tokenService,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService
) : ICommandHandler<LogoutCommand>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var hashedToken = tokenService.HashToken(request.RefreshToken);

        var token = await refreshTokenRepository.GetByTokenHashAsync(hashedToken, cancellationToken);
        if (token is null)
        {
            return Result.Success();
        }

        if (token.UserId != currentUserService.UserId)
        {
            return Result.Failure(IdentityErrors.InvalidRefreshToken);
        }

        token.Revoke();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}