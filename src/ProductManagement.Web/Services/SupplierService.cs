using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Data;
using ProductManagement.Web.Models;
using ProductManagement.Web.ViewModels;

namespace ProductManagement.Web.Services;

public class SupplierService(InventoryDbContext database)
{
    public async Task<bool> CreateAsync(SupplierViewModel input)
    {
        var name = CatalogRules.Normalize(input.Name);

        if (await database.Suppliers.AnyAsync(supplier => supplier.NormalizedName == name))
        {
            return false;
        }

        database.Suppliers.Add(new Supplier
        {
            Name = input.Name,
            NormalizedName = name,
            Phone = input.Phone?.Trim(),
            Email = input.Email,
            Address = input.Address?.Trim()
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

    public async Task<IReadOnlyList<Supplier>> GetAllAsync(string? search)
    {
        var query = database.Suppliers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(supplier => supplier.Name.Contains(search));
        }

        return await query.OrderBy(supplier => supplier.Name).ToListAsync();
    }
}
