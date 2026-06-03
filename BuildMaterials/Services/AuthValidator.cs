using Npgsql;
using BuildMaterials.Models;

namespace BuildMaterials.Services;

public static class AuthValidator
{
    public static async Task<UserAccount?> ValidateCredentialsAsync(string login, string password)
    {
        const string sql = """
            SELECT u.id, u.full_name, u.login, u.password, r.name
            FROM users u
            JOIN roles r ON r.id = u.role_id
            WHERE LOWER(u.login) = LOWER(@login) AND u.password = @password
            """;

        await using var connection = DatabaseHelper.CreateConnection();
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("login", login.Trim());
        command.Parameters.AddWithValue("password", password);

        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
            return null;

        var roleTitle = reader.GetString(4);
        return new UserAccount
        {
            Id = reader.GetInt32(0),
            FullName = reader.GetString(1),
            Username = reader.GetString(2),
            PasswordHash = reader.GetString(3),
            RoleTitle = roleTitle,
            Role = UserAccount.ParseRoleName(roleTitle)
        };
    }
}