using Dotrails.Identity.Application.Models;

namespace Dotrails.Identity.Application.Abstractions;

public interface ITokenService
{
    (string AccessToken, DateTimeOffset ExpiresAtUtc) GenerateAccessToken(IdentityUserDto user);
    (string RawToken, string TokenHash, DateTimeOffset ExpiresAtUtc) GenerateRefreshToken();
    string HashToken(string rawToken);
}