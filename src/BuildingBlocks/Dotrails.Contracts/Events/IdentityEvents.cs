namespace Dotrails.Contracts.Events;

public sealed record CustomerRegistered(
    Guid CustomerId,
    string Email,
    string FirstName,
    string LastName,
    string PreferredLanguage,
    DateTimeOffset RegisteredAtUtc);
