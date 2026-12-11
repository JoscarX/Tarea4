using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Web.ViewModels;

public class CreateProductViewModel : ProductViewModel
{
    [Display(Name = "Stock inicial")]
    [Required(ErrorMessage = "El stock inicial es obligatorio.")]
    [Range(0, 100000, ErrorMessage = "La existencia debe estar entre 0 y 100.000.")]
    public int? Stock { get; set; } = 0;
}
