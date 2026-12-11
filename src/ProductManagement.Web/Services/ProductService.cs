using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Data;
using ProductManagement.Web.Models;
using ProductManagement.Web.Services.Interfaces;

namespace ProductManagement.Web.Services;

public class ProductService(InventoryDbContext database) : IProductService
{
    private IQueryable<Product> ActiveProducts => database.Products.Where(product => product.IsActive);

    public async Task<IReadOnlyList<Product>> GetAllAsync(string? search)
    {
        var products = ActiveProducts.AsNoTracking().Include(product => product.Category).AsQueryable();
        var term = search?.Trim();

        if (!string.IsNullOrEmpty(term))
        {
            products = products.Where(product => product.Name.Contains(term));
        }

        return await products.OrderBy(product => product.Id).ToListAsync();
    }

    public Task<Product?> GetByIdAsync(int id) =>
        ActiveProducts.AsNoTracking().SingleOrDefaultAsync(product => product.Id == id);

    public async Task CreateAsync(Product product)
    {
        database.Products.Add(product);
        await database.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(int id, Product changes)
    {
        var product = await ActiveProducts.SingleOrDefaultAsync(item => item.Id == id);

        if (product is null)
        {
            return false;
        }

        product.Name = changes.Name;
        product.Description = changes.Description;
        product.Price = changes.Price;
        product.CategoryId = changes.CategoryId;
        product.MinimumStock = changes.MinimumStock;

        await database.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await ActiveProducts.SingleOrDefaultAsync(item => item.Id == id);

        if (product is null)
        {
            return false;
        }

        product.IsActive = false;
        await database.SaveChangesAsync();
        return true;
    }
}
