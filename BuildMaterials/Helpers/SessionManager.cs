using BuildMaterials.Models;

namespace BuildMaterials.Helpers;

public static class SessionManager
{
    public static UserAccount? ActiveUser { get; set; }

    public static UserRole CurrentRole => ActiveUser?.Role ?? UserRole.Guest;

    public static bool IsGuestMode => CurrentRole == UserRole.Guest;
    public static bool IsClientMode => CurrentRole == UserRole.Client;
    public static bool CanUseFilters => CurrentRole is UserRole.Manager or UserRole.Admin;
    public static bool CanModifyProducts => CurrentRole == UserRole.Admin;
    public static bool CanViewAllOrders => CurrentRole is UserRole.Manager or UserRole.Admin;
    public static bool CanModifyOrders => CurrentRole == UserRole.Admin;
}