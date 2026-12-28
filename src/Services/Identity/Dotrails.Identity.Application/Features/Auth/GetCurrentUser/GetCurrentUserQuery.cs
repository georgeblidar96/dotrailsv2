using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.Identity.Application.Models;

namespace Dotrails.Identity.Application.Features.Auth.GetCurrentUser;

public sealed record GetCurrentUserQuery : IQuery<CurrentUserResponse>;