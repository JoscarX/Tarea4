using ProductManagement.Web.Models;

namespace ProductManagement.Web.Services.Interfaces;

public interface IAuthService
{
    User? Authenticate(string email, string password);
}
