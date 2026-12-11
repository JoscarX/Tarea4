using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Data;
using ProductManagement.Web.Services.Interfaces;
using ProductManagement.Web.ViewModels;

namespace ProductManagement.Web.Controllers;

[Authorize]
public class ProductController(IProductService products, InventoryDbContext database) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        var term = search?.Trim() ?? string.Empty;
        return View(new ProductListViewModel(await products.GetAllAsync(term), term));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View(new CreateProductViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductViewModel input)
    {
        await ValidateCategoryAsync(input.CategoryId);

        if (ModelState.IsValid)
        {
            try
            {
                var product = input.ToProduct();
                product.Stock = input.Stock!.Value;
                await products.CreateAsync(product);
                TempData["Success"] = "Producto registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo registrar el producto. Intenta de nuevo.");
            }
        }

        await LoadCategoriesAsync();
        return View(input);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await products.GetByIdAsync(id);

        if (product is null)
        {
            return NotFound();
        }

        await LoadCategoriesAsync();
        ViewData["CurrentStock"] = product.Stock;
        return View(ProductViewModel.FromProduct(product));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductViewModel input)
    {
        var product = await products.GetByIdAsync(id);

        if (product is null)
        {
            return NotFound();
        }

        await ValidateCategoryAsync(input.CategoryId);

        if (ModelState.IsValid)
        {
            try
            {
                if (!await products.UpdateAsync(id, input.ToProduct()))
                {
                    return NotFound();
                }

                TempData["Success"] = "Producto actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                ModelState.AddModelError(string.Empty, "El producto cambió durante la edición. Recarga la página.");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo actualizar el producto. Intenta de nuevo.");
            }
        }

        await LoadCategoriesAsync();
        ViewData["CurrentStock"] = product.Stock;
        return View(input);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (!await products.DeleteAsync(id))
            {
                return NotFound();
            }

            TempData["Success"] = "Producto eliminado correctamente.";
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = "El producto cambió durante la eliminación. Intenta de nuevo.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateCategoryAsync(int id)
    {
        if (id > 0 && !await database.Categories.AnyAsync(category => category.CategoryId == id))
        {
            ModelState.AddModelError(nameof(ProductViewModel.CategoryId), "La categoría seleccionada no existe.");
        }
    }

    private async Task LoadCategoriesAsync()
    {
        ViewData["Categories"] = await database.Categories.AsNoTracking().OrderBy(category => category.Name)
            .Select(category => new SelectListItem(category.Name, category.CategoryId.ToString()))
            .ToListAsync();
    }
}
