using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Web.ViewModels;

public class InventoryEntryViewModel : MovementViewModel
{
    [Display(Name = "Proveedor")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un proveedor.")]
    public int SupplierId { get; set; }
}
