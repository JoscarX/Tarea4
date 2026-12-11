using ProductManagement.Web.Models;

namespace ProductManagement.Web.Services.Interfaces;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllAsync(string? search);
    Task<Product?> GetByIdAsync(int id);
    Task CreateAsync(Product product);
    Task<bool> UpdateAsync(int id, Product product);
    Task<bool> DeleteAsync(int id);
}
