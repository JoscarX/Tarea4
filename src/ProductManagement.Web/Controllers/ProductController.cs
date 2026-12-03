using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Web.Services.Interfaces;
using ProductManagement.Web.ViewModels;

namespace ProductManagement.Web.Controllers;

[Authorize]
public class ProductController(IProductService products) : Controller
{
    [HttpGet]
    public IActionResult Index(string? search)
    {
        var term = search?.Trim() ?? string.Empty;
        return View(new ProductListViewModel(products.GetAll(term), term));
    }

    [HttpGet]
    public IActionResult Create() => View(new ProductViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ProductViewModel input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        products.Create(input.ToProduct());
        TempData["Success"] = "Producto registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var product = products.GetById(id);
        return product is null ? NotFound() : View(ProductViewModel.FromProduct(product));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, ProductViewModel input)
    {
        if (!ModelState.IsValid)
        {
            return products.GetById(id) is null ? NotFound() : View(input);
        }

        if (!products.Update(id, input.ToProduct()))
        {
            return NotFound();
        }

        TempData["Success"] = "Producto actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (!products.Delete(id))
        {
            return NotFound();
        }

        TempData["Success"] = "Producto eliminado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
