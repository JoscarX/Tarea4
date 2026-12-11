namespace ProductManagement.Web.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public int Stock { get; set; }
    public int MinimumStock { get; set; } = 5;
    public bool IsActive { get; set; } = true;
    public byte[] RowVersion { get; set; } = null!;
}
