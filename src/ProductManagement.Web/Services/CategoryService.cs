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

    public Task<Category?> GetByIdAsync(int id) =>
        database.Categories.AsNoTracking().SingleOrDefaultAsync(category => category.CategoryId == id);

    public async Task<bool> UpdateAsync(int id, CategoryViewModel input)
    {
        var category = await database.Categories.SingleOrDefaultAsync(item => item.CategoryId == id);

        if (category is null)
        {
            return false;
        }

        var name = CatalogRules.Normalize(input.Name);

        if (await database.Categories.AnyAsync(item => item.CategoryId != id && item.NormalizedName == name))
        {
            return false;
        }

        category.Name = input.Name;
        category.NormalizedName = name;
        category.Description = input.Description?.Trim();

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
}
