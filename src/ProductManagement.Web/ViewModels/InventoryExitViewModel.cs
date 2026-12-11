using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Web.ViewModels;

public class InventoryExitViewModel : MovementViewModel
{
    private string _reason = string.Empty;

    [Display(Name = "Motivo")]
    [Required(ErrorMessage = "El motivo es obligatorio.")]
    [StringLength(250, ErrorMessage = "El motivo no puede superar los 250 caracteres.")]
    public string Reason
    {
        get => _reason;
        set => _reason = value?.Trim() ?? string.Empty;
    }
}
