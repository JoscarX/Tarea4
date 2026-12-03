using Microsoft.AspNetCore.Identity;
using ProductManagement.Web.Models;
using ProductManagement.Web.Services.Interfaces;

namespace ProductManagement.Web.Services;

public class AuthService : IAuthService
{
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly Dictionary<string, User> _users = new(StringComparer.OrdinalIgnoreCase);

    public AuthService(IPasswordHasher<User> passwordHasher)
    {
        _passwordHasher = passwordHasher;
        AddUser("admin@demo.com", "Admin12345");
        AddUser("limite@demo.com",
            "Demo1234Demo1234Demo1234Demo1234Demo1234Demo1234Demo1234Demo1234");
    }

    public User? Authenticate(string email, string password)
    {
        if (!_users.TryGetValue(email.Trim(), out var user))
        {
            return null;
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Failed ? null : user;
    }

    private void AddUser(string email, string password)
    {
        var user = new User { Email = email };
        user.PasswordHash = _passwordHasher.HashPassword(user, password);
        _users.Add(email, user);
    }
}
