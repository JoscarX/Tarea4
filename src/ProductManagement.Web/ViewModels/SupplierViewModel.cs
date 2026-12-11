using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Web.ViewModels;

public class SupplierViewModel
{
    private string _name = string.Empty;
    private string? _email;

    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Name
    {
        get => _name;
        set => _name = value?.Trim() ?? string.Empty;
    }

    [Display(Name = "Teléfono")]
    [StringLength(30, ErrorMessage = "El teléfono no puede superar los 30 caracteres.")]
    public string? Phone { get; set; }

    [Display(Name = "Correo electrónico")]
    [StringLength(150, ErrorMessage = "El correo no puede superar los 150 caracteres.")]
    [EmailAddress(ErrorMessage = "Introduce un correo electrónico válido.")]
    public string? Email
    {
        get => _email;
        set => _email = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    [Display(Name = "Dirección")]
    [StringLength(250, ErrorMessage = "La dirección no puede superar los 250 caracteres.")]
    public string? Address { get; set; }
}
