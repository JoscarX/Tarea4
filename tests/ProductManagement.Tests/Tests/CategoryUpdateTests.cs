using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;
using ProductManagement.Tests.Pages;

namespace ProductManagement.Tests.Tests;

public class CategoryUpdateTests : BaseTest
{
    [Test]
    [ScenarioCase("CP-008-01", "HU-08", "Actualizar una categoría", "El formulario conserva los datos previos y la lista muestra el cambio.")]
    public void SavesChanges()
    {
        SignIn();
        var page = new CategoriesPage(Driver);
        page.OpenEdit(1);
        Assert.That(page.CurrentName, Is.EqualTo("General"));

        page.Save("Equipos", "Categoría actualizada.");

        Assert.That(page.Success, Is.EqualTo("Categoría actualizada correctamente."));
        Assert.That(page.Names(), Does.Contain("Equipos"));
        page.OpenEdit(1);
        Assert.That(page.CurrentDescription, Is.EqualTo("Categoría actualizada."));
    }

    [Test]
    [ScenarioCase("CP-008-02", "HU-08", "Rechazar una actualización sin nombre", "El formulario valida el nombre y la categoría conserva el valor original.")]
    public void RejectsBlankUpdate()
    {
        SignIn();
        var page = new CategoriesPage(Driver);
        page.OpenEdit(1);

        page.Save(string.Empty, "No se debe guardar.");

        Assert.That(page.NameError, Is.EqualTo("El nombre es obligatorio."));
        Assert.That(InNewTab(() =>
        {
            page.OpenEdit(1);
            return page.CurrentName;
        }), Is.EqualTo("General"));
    }

    [Test]
    [ScenarioCase("CP-008-03", "HU-08", "Rechazar un nombre perteneciente a otra categoría", "Se rechaza el duplicado y se conservan los nombres originales.")]
    public void RejectsAnotherCategoryName()
    {
        SignIn();
        var page = new CategoriesPage(Driver);
        page.OpenEdit(1);

        page.Save("PERIFÉRICOS", "Nombre duplicado.");

        Assert.That(page.NameError, Is.EqualTo("Ya existe una categoría con ese nombre."));
        Assert.That(InNewTab(() =>
        {
            page.OpenList();
            return page.Names();
        }), Is.EqualTo(new[] { "General", "Periféricos" }));
    }

    [Test]
    [ScenarioCase("CP-008-04", "HU-08", "Conservar relación entre producto y categoría", "El monitor conserva la categoría editada y muestra su nuevo nombre.")]
    public void PreservesProductAssociation()
    {
        var products = SignIn();
        var page = new CategoriesPage(Driver);
        page.OpenEdit(1);

        page.Save("General renovada", "La relación debe conservarse.");
        Assert.That(page.Success, Does.Contain("actualizada"));
        ProductPage.OpenListing(Driver);

        Assert.That(products.ReadCategory(TestData.Monitor), Is.EqualTo("General renovada"));
    }
}
