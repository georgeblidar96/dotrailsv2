using Dotrails.BuildingBlocks.Application.CQRS;
using Dotrails.Identity.Application.Models;

namespace Dotrails.Identity.Application.Features.Auth.RegisterCustomer;

public sealed record RegisterCustomerCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string PreferredLanguage = "en"
) : ICommand<AuthTokenResponse>;