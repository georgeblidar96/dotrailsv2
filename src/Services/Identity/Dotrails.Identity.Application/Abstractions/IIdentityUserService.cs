using Dotrails.BuildingBlocks.Domain;
using Dotrails.Identity.Application.Models;

namespace Dotrails.Identity.Application.Abstractions;

public interface IIdentityUserService
{
    Task<Result<IdentityUserDto>> CreateUserAsync(
        string email,
        string password,
        string firstName,
        string lastName,
        string preferredLanguage,
        string role,
        CancellationToken cancellationToken = default
    );

    Task<Result<IdentityUserDto>> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default
    );

    Task<IdentityUserDto?> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    );

    Task<Result> ReplaceRoleAsync(
        Guid userId,
        string newRole,
        CancellationToken cancellationToken = default
    );
}