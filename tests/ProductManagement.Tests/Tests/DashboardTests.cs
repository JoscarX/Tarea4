using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;
using ProductManagement.Tests.Pages;

namespace ProductManagement.Tests.Tests;

public class DashboardTests : BaseTest
{
    [Test]
    [ScenarioCase("CP-015-01", "HU-15", "Calcular indicadores con datos conocidos", "Se muestran cinco productos, 25 unidades, 2 categorías, 2 proveedores, 2 alertas y 1 agotado.")]
    [Property("Dataset", "LowStock")]
    public void ShowsKnownMetrics()
    {
        SignIn();
        var page = new DashboardPage(Driver);

        page.Open();

        Assert.That(page.Metric("total-products"), Is.EqualTo(5));
        Assert.That(page.Metric("total-units"), Is.EqualTo(25));
        Assert.That(page.Metric("total-categories"), Is.EqualTo(2));
        Assert.That(page.Metric("total-suppliers"), Is.EqualTo(2));
        Assert.That(page.Metric("low-stock"), Is.EqualTo(2));
        Assert.That(page.Metric("out-of-stock"), Is.EqualTo(1));
    }

    [Test]
    [ScenarioCase("CP-015-02", "HU-15", "Actualizar indicadores después de una entrada", "Las unidades suben a 86 y el gráfico representa cuatro entradas.")]
    public void RefreshesAfterEntry()
    {
        SignIn();
        var movement = new InventoryMovementPage(Driver);
        var page = new DashboardPage(Driver);
        movement.OpenEntry();

        movement.RegisterEntry(1, 1, 4);
        Assert.That(movement.UpdatedStock, Is.EqualTo(14));
        page.Open();

        Assert.That(page.Metric("total-units"), Is.EqualTo(86));
        Assert.That(page.ChartValues(), Is.EqualTo(new long[] { 4, 0 }));
    }

    [Test]
    [ScenarioCase("CP-015-03", "HU-15", "Actualizar indicadores después de una salida", "Las existencias bajan a 17, se actualizan las alertas y el gráfico muestra ocho salidas.")]
    [Property("Dataset", "LowStock")]
    public void RefreshesAfterExit()
    {
        SignIn();
        var movement = new InventoryMovementPage(Driver);
        var page = new DashboardPage(Driver);
        movement.OpenExit();

        movement.RegisterExit(5, 8, "Entrega para evaluación.");
        Assert.That(movement.UpdatedStock, Is.EqualTo(4));
        page.Open();

        Assert.That(page.Metric("total-units"), Is.EqualTo(17));
        Assert.That(page.Metric("low-stock"), Is.EqualTo(3));
        Assert.That(page.Metric("out-of-stock"), Is.EqualTo(1));
        Assert.That(page.ChartValues(), Is.EqualTo(new long[] { 0, 8 }));
    }

    [Test]
    [ScenarioCase("CP-015-04", "HU-15", "Mostrar los cinco movimientos más recientes", "Aparecen únicamente las cinco últimas entradas en orden descendente.")]
    public void ShowsOnlyFiveRecentMovements()
    {
        SignIn();
        var movement = new InventoryMovementPage(Driver);
        var page = new DashboardPage(Driver);
        movement.OpenEntry();

        for (var quantity = 1; quantity <= 6; quantity++)
        {
            movement.RegisterEntry(1, 1, quantity);
            Assert.That(movement.Success, Does.Contain("registrada"));
        }
        page.Open();

        Assert.That(page.RecentQuantities(), Is.EqualTo(new[] { "6", "5", "4", "3", "2" }));
        Assert.That(page.ChartValues(), Is.EqualTo(new long[] { 21, 0 }));
    }

    [Test]
    [ScenarioCase("CP-015-05", "HU-15", "Consultar un dashboard sin registros", "Los indicadores son cero y se muestran ambos estados vacíos.")]
    [Property("Dataset", "Empty")]
    public void ShowsEmptyDashboard()
    {
        SignIn();
        var page = new DashboardPage(Driver);

        page.Open();

        foreach (var metric in new[] { "total-products", "total-units", "total-categories", "total-suppliers", "low-stock", "out-of-stock" })
        {
            Assert.That(page.Metric(metric), Is.Zero);
        }
        Assert.That(page.EmptyChart, Is.EqualTo("No hay movimientos para graficar."));
        Assert.That(page.EmptyMovements, Is.EqualTo("No hay movimientos para mostrar."));
    }
}
