using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;
using ProductManagement.Tests.Pages;

namespace ProductManagement.Tests.Tests;

public class SupplierReadTests : BaseTest
{
    [Test]
    [ScenarioCase("CP-010-01", "HU-10", "Consultar proveedores registrados", "Se ordenan por nombre y se señalan los campos opcionales vacíos.")]
    public void ListsSuppliersWithOptionalFields()
    {
        SignIn();
        var page = new SuppliersPage(Driver);

        page.OpenList();

        Assert.That(page.Names(), Is.EqualTo(new[] { "Distribuidora Central", "Suministros Digitales" }));
        Assert.That(page.Contact(1, "email"), Is.EqualTo("contacto@example.com"));
        Assert.That(page.Contact(2, "phone"), Is.EqualTo("—"));
    }

    [Test]
    [ScenarioCase("CP-010-02", "HU-10", "Buscar proveedores por nombre", "El filtro parcial devuelve la coincidencia y limpiar restaura la lista.")]
    public void FiltersAndResets()
    {
        SignIn();
        var page = new SuppliersPage(Driver);
        page.OpenList();

        page.Search("CENTRAL");

        Assert.That(page.Names(), Is.EqualTo(new[] { "Distribuidora Central" }));
        page.ClearSearch();
        Assert.That(page.Names(), Has.Length.EqualTo(2));
    }

    [Test]
    [ScenarioCase("CP-010-03", "HU-10", "Mostrar búsqueda de proveedores sin coincidencias", "El estado vacío indica que no hay proveedores coincidentes.")]
    public void ShowsNoMatches()
    {
        SignIn();
        var page = new SuppliersPage(Driver);
        page.OpenList();

        page.Search("Proveedor inexistente");

        Assert.That(page.Empty, Is.EqualTo("No se encontraron proveedores."));
        Assert.That(page.Names(), Is.Empty);
    }
}
