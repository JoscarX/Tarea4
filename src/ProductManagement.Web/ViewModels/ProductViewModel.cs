using System.ComponentModel.DataAnnotations;
using ProductManagement.Web.Models;

namespace ProductManagement.Web.ViewModels;

public class ProductViewModel
{
    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Descripción")]
    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(250, ErrorMessage = "La descripción no puede superar los 250 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Precio")]
    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(typeof(decimal), "0.01", "1000000", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "El precio debe estar entre 0,01 y 1.000.000.")]
    public decimal? Price { get; set; }

    [Display(Name = "Existencia")]
    [Required(ErrorMessage = "La existencia es obligatoria.")]
    [Range(0, 100000, ErrorMessage = "La existencia debe estar entre 0 y 100.000.")]
    public int? Stock { get; set; }

    public Product ToProduct() => new()
    {
        Name = Name.Trim(),
        Description = Description.Trim(),
        Price = Price!.Value,
        Stock = Stock!.Value
    };

    public static ProductViewModel FromProduct(Product product) => new()
    {
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        Stock = product.Stock
    };
}
