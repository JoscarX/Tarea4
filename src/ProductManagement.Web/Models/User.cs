namespace ProductManagement.Web.Models;

public class User
{
    public required string Email { get; init; }

    public string PasswordHash { get; set; } = string.Empty;
}
