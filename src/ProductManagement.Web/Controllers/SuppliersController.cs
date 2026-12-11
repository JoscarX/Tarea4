using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Services;
using ProductManagement.Web.ViewModels;

namespace ProductManagement.Web.Controllers;

[Authorize]
public class SuppliersController(SupplierService suppliers, ILogger<SuppliersController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        var term = search?.Trim();
        ViewData["Search"] = term;
        return View(await suppliers.GetAllAsync(term));
    }

    [HttpGet]
    public IActionResult Create() => View(new SupplierViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupplierViewModel input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        try
        {
            if (await suppliers.CreateAsync(input))
            {
                TempData["Success"] = "Proveedor registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(nameof(input.Name), "Ya existe un proveedor con ese nombre.");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Could not create supplier.");
            ModelState.AddModelError(string.Empty, "No se pudo registrar el proveedor. Intenta de nuevo.");
        }

        return View(input);
    }
}
