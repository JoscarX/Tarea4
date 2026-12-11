using System.ComponentModel.DataAnnotations;
using ProductManagement.Web.Models;

namespace ProductManagement.Web.ViewModels;

public class MovementFilterViewModel : IValidatableObject
{
    [Display(Name = "Producto")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un producto válido.")]
    public int? ProductId { get; set; }

    [Display(Name = "Tipo de movimiento")]
    [EnumDataType(typeof(MovementType), ErrorMessage = "Selecciona un tipo de movimiento válido.")]
    public MovementType? Type { get; set; }

    [Display(Name = "Desde (UTC)")]
    public DateOnly? From { get; set; }

    [Display(Name = "Hasta (UTC)")]
    public DateOnly? To { get; set; }

    public IReadOnlyList<InventoryMovement> Movements { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (From > To)
        {
            yield return new ValidationResult("La fecha inicial debe ser anterior o igual a la fecha final.", [nameof(From)]);
        }
    }
}
