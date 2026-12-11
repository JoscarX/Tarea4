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

    [Display(Name = "Categoría")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría.")]
    public int CategoryId { get; set; }

    [Display(Name = "Stock mínimo")]
    [Range(0, int.MaxValue, ErrorMessage = "El stock mínimo debe ser mayor o igual a cero.")]
    public int MinimumStock { get; set; } = 5;

    public Product ToProduct() => new()
    {
        Name = Name.Trim(),
        Description = Description.Trim(),
        Price = Price!.Value,
        CategoryId = CategoryId,
        MinimumStock = MinimumStock
    };

    public static ProductViewModel FromProduct(Product product) => new()
    {
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        CategoryId = product.CategoryId,
        MinimumStock = product.MinimumStock
    };
}
