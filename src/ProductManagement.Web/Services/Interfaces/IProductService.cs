using ProductManagement.Web.Models;

namespace ProductManagement.Web.Services.Interfaces;

public interface IProductService
{
    IReadOnlyList<Product> GetAll(string? search);

    Product? GetById(int id);

    Product Create(Product product);

    bool Update(int id, Product product);

    bool Delete(int id);
}
