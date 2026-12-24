namespace Dotrails.BuildingBlocks.Infrastructure.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    /// <summary>
    /// Optional OIDC Authority (e.g., Keycloak realm URL in Phase 2).
    /// When set, JWT Bearer automatically uses OIDC discovery instead of symmetric SigningKey.
    /// </summary>
    public string? Authority { get; init; }

    public string Issuer { get; init; } = "dotrails.identity";
    public string Audience { get; init; } = "dotrails.api";
    public string SigningKey { get; init; } = "dotrails-dev-super-secret-signing-key-minimum-32-chars!!";
    public int AccessTokenMinutes { get; init; } = 30;
    public int RefreshTokenDays { get; init; } = 14;
    public bool RequireHttpsMetadata { get; init; } = false;
}
