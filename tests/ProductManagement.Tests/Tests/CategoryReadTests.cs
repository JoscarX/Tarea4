using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;
using ProductManagement.Tests.Pages;

namespace ProductManagement.Tests.Tests;

public class CategoryReadTests : BaseTest
{
    [Test]
    [ScenarioCase("CP-007-01", "HU-07", "Consultar categorías en orden alfabético", "Se muestran General y Periféricos en orden.")]
    public void ListsAlphabetically()
    {
        SignIn();
        var page = new CategoriesPage(Driver);

        page.OpenList();

        Assert.That(page.Names(), Is.EqualTo(new[] { "General", "Periféricos" }));
    }

    [Test]
    [ScenarioCase("CP-007-02", "HU-07", "Filtrar categorías por nombre parcial", "La búsqueda sin distinguir mayúsculas devuelve Periféricos.")]
    public void FiltersPartialName()
    {
        SignIn();
        var page = new CategoriesPage(Driver);
        page.OpenList();

        page.Search("FÉRI");

        Assert.That(page.Names(), Is.EqualTo(new[] { "Periféricos" }));
        page.ClearSearch();
        Assert.That(page.Names(), Has.Length.EqualTo(2));
    }

    [Test]
    [ScenarioCase("CP-007-03", "HU-07", "Consultar una búsqueda sin coincidencias", "Se muestra el estado vacío y no hay filas.")]
    public void ShowsNoMatches()
    {
        SignIn();
        var page = new CategoriesPage(Driver);
        page.OpenList();

        page.Search("Categoría inexistente");

        Assert.That(page.Empty, Is.EqualTo("No se encontraron categorías."));
        Assert.That(page.Names(), Is.Empty);
    }
}
