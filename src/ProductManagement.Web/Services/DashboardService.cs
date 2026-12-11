using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Data;
using ProductManagement.Web.Models;
using ProductManagement.Web.ViewModels;

namespace ProductManagement.Web.Services;

public class DashboardService(InventoryDbContext database)
{
    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var products = await database.Products.AsNoTracking().Where(product => product.IsActive)
            .GroupBy(_ => 1)
            .Select(group => new DashboardViewModel
            {
                TotalProducts = group.Count(),
                TotalUnits = group.Sum(product => (long)product.Stock),
                LowStock = group.Count(product => product.Stock > 0 && product.Stock <= product.MinimumStock),
                OutOfStock = group.Count(product => product.Stock == 0)
            }).SingleOrDefaultAsync();

        var unitsByType = await database.Movements.AsNoTracking().GroupBy(movement => movement.MovementType)
            .Select(group => new { Type = group.Key, Units = group.Sum(movement => (long)movement.Quantity) })
            .ToDictionaryAsync(item => item.Type, item => item.Units);

        return (products ?? new DashboardViewModel()) with
        {
            TotalCategories = await database.Categories.CountAsync(),
            TotalSuppliers = await database.Suppliers.CountAsync(),
            Entries = unitsByType.GetValueOrDefault(MovementType.Entry),
            Exits = unitsByType.GetValueOrDefault(MovementType.Exit),
            RecentMovements = await database.Movements.AsNoTracking().Include(movement => movement.Product)
                .Include(movement => movement.Supplier)
                .OrderByDescending(movement => movement.MovementDate).ThenByDescending(movement => movement.MovementId)
                .Take(5).ToListAsync()
        };
    }
}
