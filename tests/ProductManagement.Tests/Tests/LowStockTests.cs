using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;
using ProductManagement.Tests.Pages;

namespace ProductManagement.Tests.Tests;

public class LowStockTests : BaseTest
{
    [Test]
    [ScenarioCase("CP-014-01", "HU-14", "Identificar stock por debajo del mínimo", "Se muestran 2 unidades y el estado Bajo stock.")]
    [Property("Dataset", "LowStock")]
    public void IncludesProductBelowMinimum()
    {
        SignIn();
        var page = new LowStockPage(Driver);

        page.Open();

        Assert.That(page.Value(1, "units"), Is.EqualTo("2"));
        Assert.That(page.Value(1, "minimum"), Is.EqualTo("5"));
        Assert.That(page.Value(1, "status"), Is.EqualTo("Bajo stock"));
    }

    [Test]
    [ScenarioCase("CP-014-02", "HU-14", "Identificar stock igual al mínimo", "Cambiar el mínimo a 6 activa la alerta al quedar exactamente en 6 unidades.")]
    [Property("Dataset", "LowStock")]
    public void IncludesProductEqualToConfiguredMinimum()
    {
        var products = SignIn();
        var page = new LowStockPage(Driver);
        products.OpenEdit(3);
        products.SetMinimumStock(6);

        products.Save();
        Assert.That(products.Success, Does.Contain("actualizado"));
        page.Open();

        Assert.That(page.Value(3, "units"), Is.EqualTo("6"));
        Assert.That(page.Value(3, "minimum"), Is.EqualTo("6"));
        Assert.That(page.Value(3, "status"), Is.EqualTo("Bajo stock"));
    }

    [Test]
    [ScenarioCase("CP-014-03", "HU-14", "Excluir productos por encima del mínimo", "Solo se muestran los tres productos con alerta y se ordenan por stock.")]
    [Property("Dataset", "LowStock")]
    public void ExcludesAvailableProducts()
    {
        SignIn();
        var page = new LowStockPage(Driver);

        page.Open();

        Assert.That(page.Values("name"), Is.EqualTo(new[] { "Audífonos HyperX", TestData.Monitor, "Teclado Logitech" }));
        Assert.That(page.Values("units"), Is.EqualTo(new[] { "0", "2", "5" }));
    }

    [Test]
    [ScenarioCase("CP-014-04", "HU-14", "Identificar productos agotados", "El producto de stock cero se distingue como Agotado.")]
    [Property("Dataset", "LowStock")]
    public void DistinguishesOutOfStock()
    {
        SignIn();
        var page = new LowStockPage(Driver);

        page.Open();

        Assert.That(page.Value(4, "units"), Is.EqualTo("0"));
        Assert.That(page.Value(4, "status"), Is.EqualTo("Agotado"));
    }

    [Test]
    [ScenarioCase("CP-014-05", "HU-14", "Actualizar las alertas después de un movimiento", "Al reponer el monitor sale del listado y permanecen las otras alertas.")]
    [Property("Dataset", "LowStock")]
    public void UpdatesAfterEntry()
    {
        SignIn();
        var alerts = new LowStockPage(Driver);
        var movement = new InventoryMovementPage(Driver);
        alerts.Open();
        Assert.That(alerts.Values("name"), Does.Contain(TestData.Monitor));

        movement.OpenEntry();
        movement.RegisterEntry(1, 1, 6);
        Assert.That(movement.UpdatedStock, Is.EqualTo(8));
        alerts.Open();

        Assert.That(alerts.Values("name"), Is.EqualTo(new[] { "Audífonos HyperX", "Teclado Logitech" }));
    }
}
