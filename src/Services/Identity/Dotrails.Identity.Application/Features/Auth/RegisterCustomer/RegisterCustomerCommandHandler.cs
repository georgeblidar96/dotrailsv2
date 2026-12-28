using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.BuildingBlocks.Domain;
using Dotrails.Contracts.Events;
using Dotrails.Identity.Application.Abstractions;
using Dotrails.Identity.Application.Models;
using Dotrails.Identity.Domain.Constants;
using Dotrails.Identity.Domain.Entities;
using Dotrails.Identity.Domain.Repositories;

namespace Dotrails.Identity.Application.Features.Auth.RegisterCustomer;

public sealed class RegisterCustomerCommandHandler(
    IIdentityUserService identityUserService,
    ITokenService tokenService,
    IRefreshTokenRepository refreshTokenRepository,
    IIntegrationEventPublisher integrationEventPublisher,
    IUnitOfWork unitOfWork) : ICommandHandler<RegisterCustomerCommand, AuthTokenResponse>
{
    public async Task<Result<AuthTokenResponse>> Handle(RegisterCustomerCommand request, CancellationToken cancellationToken)
    {
        var createdUserResult = await identityUserService.CreateUserAsync(
            request.Email,
            request.Password,
            request.FirstName,
            request.LastName,
            request.PreferredLanguage,
            Roles.Customer,
            cancellationToken
        );

        if (createdUserResult.IsFailure)
        {
            return createdUserResult.Error;
        }

        var user = createdUserResult.Value;

        var (accessToken, accessExpiresAt) = tokenService.GenerateAccessToken(user);
        var (rawRefreshToken, tokenHash, refreshExpiresAt) = tokenService.GenerateRefreshToken();

        var refreshToken = RefreshToken.Create(user.Id, tokenHash, refreshExpiresAt);
        refreshTokenRepository.Add(refreshToken);

        await integrationEventPublisher.PublishAsync(new CustomerRegistered(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.PreferredLanguage,
            DateTimeOffset.UtcNow
        ), cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthTokenResponse(accessToken, rawRefreshToken, accessExpiresAt);
    }
}