namespace ProductManagement.Web.Models;

public class InventoryMovement
{
    public int MovementId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    public MovementType MovementType { get; set; }
    public int Quantity { get; set; }
    public DateTimeOffset MovementDate { get; set; }
    public string? Reason { get; set; }
}
