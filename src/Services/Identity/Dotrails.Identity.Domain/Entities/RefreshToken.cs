using Dotrails.BuildingBlocks.Domain;

namespace Dotrails.Identity.Domain.Entities;

public sealed class RefreshToken : AggregateRoot<Guid>
{
    private RefreshToken()
    {
    }

    private RefreshToken(
        Guid id,
        Guid userId,
        string tokenHash,
        DateTimeOffset expiresAtUtc,
        DateTimeOffset createdAtUtc)
        : base(id)
    {
        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAtUtc = expiresAtUtc;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTimeOffset ExpiresAtUtc { get; private set; }
    public DateTimeOffset? RevokedAtUtc { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public bool IsRevoked => RevokedAtUtc is not null;
    public bool IsExpired => DateTimeOffset.UtcNow >= ExpiresAtUtc;
    public bool IsActive => !IsRevoked && !IsExpired;

    public void Revoke()
    {
        if (IsRevoked)
        {
            return;
        }

        RevokedAtUtc = DateTimeOffset.UtcNow;
    }

    public static RefreshToken Create(Guid userId, string tokenHash, DateTimeOffset expiresAtUtc)
    {
        var now = DateTimeOffset.UtcNow;

        if (userId == Guid.Empty)
        {
            throw new DomainException("RefreshToken.InvalidUserId", "User ID cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(tokenHash))
        {
            throw new DomainException("RefreshToken.InvalidTokenHash", "Token hash cannot be empty.");
        }

        if (expiresAtUtc <= now)
        {
            throw new DomainException("RefreshToken.InvalidExpiration", "Expiration time must be in the future.");
        }

        return new RefreshToken(Guid.CreateVersion7(), userId, tokenHash, expiresAtUtc, now);
    }
}