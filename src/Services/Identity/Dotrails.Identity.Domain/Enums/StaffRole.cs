using Dotrails.Identity.Domain.Constants;

namespace Dotrails.Identity.Domain.Enums;

public enum StaffRole
{
    SuperAdmin = 0,
    Dispatcher = 1,
    FleetManager = 2,
    ContentEditor = 3,
    Support = 4,
    Driver = 5,
    Conductor = 6
}

public static class StaffRoleExtensions
{
    public static string ToRoleName(this StaffRole role) => role switch
    {
        StaffRole.SuperAdmin => Roles.SuperAdmin,
        StaffRole.Dispatcher => Roles.Dispatcher,
        StaffRole.FleetManager => Roles.FleetManager,
        StaffRole.ContentEditor => Roles.ContentEditor,
        StaffRole.Support => Roles.Support,
        StaffRole.Driver => Roles.Driver,
        StaffRole.Conductor => Roles.Conductor,
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, "Unsupported staff role.")
    };
}
