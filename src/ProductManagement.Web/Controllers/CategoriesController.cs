using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Services;
using ProductManagement.Web.ViewModels;

namespace ProductManagement.Web.Controllers;

[Authorize]
public class CategoriesController(CategoryService categories, ILogger<CategoriesController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        var term = search?.Trim();
        ViewData["Search"] = term;
        return View(await categories.GetAllAsync(term));
    }

    [HttpGet]
    public IActionResult Create() => View(new CategoryViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryViewModel input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        try
        {
            if (await categories.CreateAsync(input))
            {
                TempData["Success"] = "Categoría registrada correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(nameof(input.Name), "Ya existe una categoría con ese nombre.");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Could not create category.");
            ModelState.AddModelError(string.Empty, "No se pudo registrar la categoría. Intenta de nuevo.");
        }

        return View(input);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await categories.GetByIdAsync(id);
        return category is null ? NotFound() : View(new CategoryViewModel
        {
            Name = category.Name,
            Description = category.Description
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryViewModel input)
    {
        if (await categories.GetByIdAsync(id) is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        try
        {
            if (await categories.UpdateAsync(id, input))
            {
                TempData["Success"] = "Categoría actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(nameof(input.Name), "Ya existe una categoría con ese nombre.");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Could not update category {CategoryId}.", id);
            ModelState.AddModelError(string.Empty, "No se pudo actualizar la categoría. Intenta de nuevo.");
        }

        return View(input);
    }
}
