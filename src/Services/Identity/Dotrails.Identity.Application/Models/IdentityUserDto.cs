namespace Dotrails.Identity.Application.Models;

public sealed record IdentityUserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string PreferredLanguage,
    IReadOnlyList<string> Roles
);
