namespace BuildMaterials.Models;

public class UserAccount
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string RoleTitle { get; set; } = string.Empty;
    public UserRole Role { get; set; }

    public static UserRole ParseRoleName(string roleName) => roleName switch
    {
        "Администратор" => UserRole.Admin,
        "Менеджер" => UserRole.Manager,
        "Авторизованный клиент" => UserRole.Client,
        _ => UserRole.Guest
    };
}