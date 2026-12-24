using Dotrails.BuildingBlocks.Domain;

namespace Dotrails.Identity.Domain.Errors;

public static class IdentityErrors
{
    public static readonly Error DuplicateEmail = Error.Conflict(
        "Identity.DuplicateEmail",
        "An account with this email address already exists.");

    public static readonly Error InvalidCredentials = Error.Unauthorized(
        "Identity.InvalidCredentials",
        "The provided email or password is incorrect.");

    public static readonly Error InvalidRefreshToken = Error.Unauthorized(
        "Identity.InvalidRefreshToken",
        "The refresh token is invalid.");

    public static readonly Error RefreshTokenRevoked = Error.Unauthorized(
        "Identity.RefreshTokenRevoked",
        "The refresh token has already been revoked.");

    public static readonly Error RefreshTokenExpired = Error.Unauthorized(
        "Identity.RefreshTokenExpired",
        "The refresh token has expired.");

    public static readonly Error UserNotFound = Error.NotFound(
        "Identity.UserNotFound",
        "The requested user was not found.");

    public static readonly Error DuplicateEmployeeNumber = Error.Conflict(
        "Identity.DuplicateEmployeeNumber",
        "A staff member with this employee number already exists.");

    public static readonly Error StaffProfileNotFound = Error.NotFound(
        "Identity.StaffProfileNotFound",
        "The requested staff profile was not found.");

    public static readonly Error CannotChangeOwnRole = Error.Validation(
        "Identity.CannotChangeOwnRole",
        "Administrators cannot change their own role.");
}
