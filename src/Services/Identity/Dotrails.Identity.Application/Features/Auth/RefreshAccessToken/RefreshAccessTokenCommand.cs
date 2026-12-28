using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.Identity.Application.Models;

namespace Dotrails.Identity.Application.Features.Auth.RefreshAccessToken;

public sealed record RefreshAccessTokenCommand(string RefreshToken) : ICommand<AuthTokenResponse>;