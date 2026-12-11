using ProductManagement.Web.Models;

namespace ProductManagement.Web.ViewModels;

public record DashboardViewModel
{
    public int TotalProducts { get; init; }
    public long TotalUnits { get; init; }
    public int TotalCategories { get; init; }
    public int TotalSuppliers { get; init; }
    public int LowStock { get; init; }
    public int OutOfStock { get; init; }
    public long Entries { get; init; }
    public long Exits { get; init; }
    public IReadOnlyList<InventoryMovement> RecentMovements { get; init; } = [];
}
