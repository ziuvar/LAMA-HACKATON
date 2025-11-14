using System.Collections.Generic;
using System.Linq;

namespace LamaMembers.App.Auth;

public record AppUser(string Username, string Password, string DisplayName, string[] Roles)
{
    public string Provider { get; init; } = string.Empty;
}

public static class FakeUserStore
{
    public static readonly List<AppUser> Users =
    [
        new AppUser(
            "admin@lama.co",
            "Admin123!",
            "Lucia Admin",
            new[] { "Admin", "Reportes" }
        ),
        new AppUser(
            "operaciones@lama.co",
            "Ops123!",
            "Carlos Operaciones",
            new[] { "Operaciones", "Reportes" }
        ),
        new AppUser(
            "captain.google@lama.co",
            "social",
            "Google Captain",
            new[] { "Admin", "Reportes" }
        )
        {
            Provider = "google"
        },
        new AppUser(
            "community.fb@lama.co",
            "social",
            "Facebook Community",
            new[] { "Operaciones", "Reportes" }
        )
        {
            Provider = "facebook"
        }
    ];

    public static AppUser? Validate(string username, string password)
        => Users.FirstOrDefault(u =>
            string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase)
            && u.Password == password);

    public static AppUser? FromProvider(string provider)
        => Users.FirstOrDefault(u =>
            !string.IsNullOrWhiteSpace(u.Provider) &&
            string.Equals(u.Provider, provider, StringComparison.OrdinalIgnoreCase));
}
