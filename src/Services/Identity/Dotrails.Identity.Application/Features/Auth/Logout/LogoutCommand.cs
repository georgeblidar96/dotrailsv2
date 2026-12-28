using Dotrails.BuildingBlocks.Application.CQRS;

namespace Dotrails.Identity.Application.Features.Auth.Logout;

public sealed record LogoutCommand(string RefreshToken) : ICommand;