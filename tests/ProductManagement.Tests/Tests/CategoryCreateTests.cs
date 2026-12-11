using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;
using ProductManagement.Tests.Pages;

namespace ProductManagement.Tests.Tests;

public class CategoryCreateTests : BaseTest
{
    [Test]
    [ScenarioCase("CP-006-01", "HU-06", "Registrar una categoría válida", "La categoría normalizada se guarda y aparece la confirmación.")]
    public void SavesCategory()
    {
        var products = SignIn();
        var categories = new CategoriesPage(Driver);
        categories.OpenCreate();

        categories.Save("  Monitores  ", "Pantallas para computadoras.");

        Assert.That(categories.Success, Is.EqualTo("Categoría registrada correctamente."));
        Assert.That(InNewTab(() =>
        {
            ProductPage.OpenListing(Driver);
            products.OpenCreate();
            return products.CategoryOptions;
        }), Does.Contain("Monitores"));
    }

    [Test]
    [ScenarioCase("CP-006-02", "HU-06", "Rechazar una categoría sin nombre", "El nombre en blanco se rechaza como obligatorio.")]
    public void RejectsBlankName()
    {
        SignIn();
        var page = new CategoriesPage(Driver);
        page.OpenCreate();

        page.Save("  ", "Categoría sin nombre.");

        Assert.That(page.NameError, Is.EqualTo("El nombre es obligatorio."));
    }

    [Test]
    [ScenarioCase("CP-006-03", "HU-06", "Rechazar una categoría duplicada", "La variante de mayúsculas y espacios se rechaza.")]
    public void RejectsNormalizedDuplicate()
    {
        SignIn();
        var page = new CategoriesPage(Driver);
        page.OpenCreate();

        page.Save("  gEnErAl  ", "No debe duplicarse.");

        Assert.That(page.NameError, Is.EqualTo("Ya existe una categoría con ese nombre."));
    }

    [Test]
    [ScenarioCase("CP-006-04", "HU-06", "Seleccionar una categoría nueva en productos", "El producto se guarda con la nueva categoría seleccionada.")]
    public void AssignsNewCategoryToProduct()
    {
        var products = SignIn();
        var categories = new CategoriesPage(Driver);
        categories.OpenCreate();
        categories.Save("Audio doméstico", "Equipo doméstico.");
        Assert.That(categories.Success, Does.Contain("registrada"));

        ProductPage.OpenListing(Driver);
        products.OpenCreate();
        products.ChooseCategory("Audio doméstico");
        products.FillProduct(new ProductInput("Altavoz compacto", "Altavoz de prueba.", 500m, 0));
        products.Save();

        Assert.That(products.ReadCategory("Altavoz compacto"), Is.EqualTo("Audio doméstico"));
    }
}
