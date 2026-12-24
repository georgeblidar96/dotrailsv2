namespace Dotrails.Identity.Domain.Constants;

public static class Roles
{
    public const string Customer = "CUSTOMER";
    public const string SuperAdmin = "SUPER_ADMIN";
    public const string Dispatcher = "DISPATCHER";
    public const string FleetManager = "FLEET_MANAGER";
    public const string ContentEditor = "CONTENT_EDITOR";
    public const string Support = "SUPPORT";
    public const string Driver = "DRIVER";
    public const string Conductor = "CONDUCTOR";

    public static readonly IReadOnlyList<string> All =
    [
        Customer,
        SuperAdmin,
        Dispatcher,
        FleetManager,
        ContentEditor,
        Support,
        Driver,
        Conductor
    ];
}
