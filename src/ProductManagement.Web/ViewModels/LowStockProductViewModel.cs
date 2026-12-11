namespace ProductManagement.Web.ViewModels;

public record LowStockProductViewModel(int Id, string Name, string Category, int Stock, int MinimumStock)
{
    public bool IsOutOfStock => Stock == 0;
}
