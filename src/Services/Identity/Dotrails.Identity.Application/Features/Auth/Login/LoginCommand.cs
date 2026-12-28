using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.Identity.Application.Models;

namespace Dotrails.Identity.Application.Features.Auth.Login;

public sealed record LoginCommand(string Email, string Password) : ICommand<AuthTokenResponse>;