using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Web.ViewModels;

public class MovementViewModel
{
    [Display(Name = "Producto")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un producto.")]
    public int ProductId { get; set; }

    [Display(Name = "Cantidad")]
    [Required(ErrorMessage = "La cantidad es obligatoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    public int? Quantity { get; set; }
}
