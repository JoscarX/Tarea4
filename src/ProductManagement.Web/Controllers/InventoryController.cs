using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Data;
using ProductManagement.Web.Services;
using ProductManagement.Web.ViewModels;

namespace ProductManagement.Web.Controllers;

[Authorize]
public class InventoryController(InventoryService inventory, InventoryDbContext database) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Entry(int? productId)
    {
        await LoadOptionsAsync(includeSuppliers: true);
        return View(new InventoryEntryViewModel { ProductId = productId ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Entry(InventoryEntryViewModel input)
    {
        if (ModelState.IsValid)
        {
            var result = await inventory.RegisterEntryAsync(input);

            if (result.Stock is int stock)
            {
                TempData["Success"] = "Entrada registrada correctamente.";
                TempData["MovementStock"] = stock;
                return RedirectToAction(nameof(Entry), new { input.ProductId });
            }

            ModelState.AddModelError(result.ErrorField!, result.Error!);
        }

        await LoadOptionsAsync(includeSuppliers: true);
        return View(input);
    }

    [HttpGet]
    public async Task<IActionResult> Exit(int? productId)
    {
        await LoadOptionsAsync(includeSuppliers: false);
        return View(new InventoryExitViewModel { ProductId = productId ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Exit(InventoryExitViewModel input)
    {
        if (ModelState.IsValid)
        {
            var result = await inventory.RegisterExitAsync(input);

            if (result.Stock is int stock)
            {
                TempData["Success"] = "Salida registrada correctamente.";
                TempData["MovementStock"] = stock;
                return RedirectToAction(nameof(Exit), new { input.ProductId });
            }

            ModelState.AddModelError(result.ErrorField!, result.Error!);
        }

        await LoadOptionsAsync(includeSuppliers: false);
        return View(input);
    }

    [HttpGet]
    public async Task<IActionResult> History(MovementFilterViewModel filter)
    {
        ViewData["Products"] = await database.Products.AsNoTracking().OrderBy(product => product.Name)
            .Select(product => new SelectListItem(product.Name, product.Id.ToString())).ToListAsync();

        if (ModelState.IsValid)
        {
            filter.Movements = await inventory.GetMovementsAsync(filter);
        }

        return View(filter);
    }

    [HttpGet]
    public async Task<IActionResult> LowStock() => View(await inventory.GetLowStockProductsAsync());

    private async Task LoadOptionsAsync(bool includeSuppliers)
    {
        var products = await database.Products.AsNoTracking()
            .Where(product => product.IsActive).OrderBy(product => product.Name)
            .Select(product => new { product.Id, product.Name, product.Stock })
            .ToListAsync();

        ViewData["Products"] = products.Select(product =>
            new SelectListItem($"{product.Name} · {product.Stock} en stock", product.Id.ToString())).ToList();

        if (includeSuppliers)
        {
            ViewData["Suppliers"] = await database.Suppliers.AsNoTracking().OrderBy(supplier => supplier.Name)
                .Select(supplier => new SelectListItem(supplier.Name, supplier.SupplierId.ToString()))
                .ToListAsync();
        }
    }
}
