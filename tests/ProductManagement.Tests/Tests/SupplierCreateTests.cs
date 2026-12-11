using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;
using ProductManagement.Tests.Pages;

namespace ProductManagement.Tests.Tests;

public class SupplierCreateTests : BaseTest
{
    [Test]
    [ScenarioCase("CP-009-01", "HU-09", "Registrar un proveedor válido", "El proveedor se guarda con todos sus datos.")]
    public void SavesSupplier()
    {
        SignIn();
        var page = new SuppliersPage(Driver);
        page.OpenCreate();

        page.Save("  Comercial Aurora  ", "809-555-0101", "ventas@example.com", "Calle Central 12");

        Assert.That(page.Success, Is.EqualTo("Proveedor registrado correctamente."));
        using var database = TestLifecycle.Database.Open();
        var supplier = database.Suppliers.Single(item => item.Name == "Comercial Aurora");
        Assert.That((supplier.Phone, supplier.Email, supplier.Address),
            Is.EqualTo(("809-555-0101", "ventas@example.com", "Calle Central 12")));
    }

    [Test]
    [ScenarioCase("CP-009-02", "HU-09", "Rechazar proveedor sin nombre", "Se muestra la validación de nombre obligatorio.")]
    public void RejectsBlankName()
    {
        SignIn();
        var page = new SuppliersPage(Driver);
        page.OpenCreate();

        page.Save(" ");

        Assert.That(page.Error("name"), Is.EqualTo("El nombre es obligatorio."));
    }

    [Test]
    [ScenarioCase("CP-009-03", "HU-09", "Rechazar correo de proveedor inválido", "La interfaz muestra la validación de formato.")]
    public void RejectsInvalidEmail()
    {
        SignIn();
        var page = new SuppliersPage(Driver);
        page.OpenCreate();

        page.Save("Proveedor con correo inválido", email: "correo-sin-arroba");

        Assert.That(page.Error("email"), Is.EqualTo("Introduce un correo electrónico válido."));
    }

    [Test]
    [ScenarioCase("CP-009-04", "HU-09", "Rechazar proveedor duplicado", "Se rechaza una variante del nombre normalizado.")]
    public void RejectsDuplicate()
    {
        SignIn();
        var page = new SuppliersPage(Driver);
        page.OpenCreate();

        page.Save("  DISTRIBUIDORA central ");

        Assert.That(page.Error("name"), Is.EqualTo("Ya existe un proveedor con ese nombre."));
    }
}
