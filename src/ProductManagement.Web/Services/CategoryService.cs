using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Data;
using ProductManagement.Web.Models;
using ProductManagement.Web.ViewModels;

namespace ProductManagement.Web.Services;

public class CategoryService(InventoryDbContext database)
{
    public async Task<bool> CreateAsync(CategoryViewModel input)
    {
        var name = CatalogRules.Normalize(input.Name);

        if (await database.Categories.AnyAsync(category => category.NormalizedName == name))
        {
            return false;
        }

        database.Categories.Add(new Category
        {
            Name = input.Name,
            NormalizedName = name,
            Description = input.Description?.Trim()
        });

        try
        {
            await database.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException exception) when (CatalogRules.IsDuplicate(exception))
        {
            return false;
        }
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync(string? search)
    {
        var query = database.Categories.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(category => category.Name.Contains(search));
        }

        return await query.OrderBy(category => category.Name).ToListAsync();
    }
}
