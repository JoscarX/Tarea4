using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;
using ProductManagement.Tests.Pages;

namespace ProductManagement.Tests.Tests;

public class InventoryHistoryTests : BaseTest
{
    [Test]
    [ScenarioCase("CP-013-01", "HU-13", "Consultar las entradas y salidas", "Las 3 filas aparecen de la más reciente a la más antigua.")]
    [Property("Dataset", "History")]
    public void ListsBothTypesInRecentOrder()
    {
        SignIn();
        var page = new InventoryHistoryPage(Driver);

        page.Open();

        Assert.That(page.Values("type"), Is.EqualTo(new[] { "Salida", "Salida", "Entrada" }));
        Assert.That(page.Values("detail"), Is.EqualTo(new[] { "Muestra", "Pedido", "Distribuidora Central" }));
    }

    [Test]
    [ScenarioCase("CP-013-02", "HU-13", "Filtrar movimientos por producto", "Solo aparecen los dos movimientos del monitor.")]
    [Property("Dataset", "History")]
    public void FiltersByProduct()
    {
        SignIn();
        var page = new InventoryHistoryPage(Driver);
        page.Open();

        page.Filter(product: 1);

        Assert.That(page.Values("product"), Is.EqualTo(new[] { TestData.Monitor, TestData.Monitor }));
    }

    [Test]
    [ScenarioCase("CP-013-03", "HU-13", "Filtrar movimientos por tipo", "Solo se muestra la entrada.")]
    [Property("Dataset", "History")]
    public void FiltersByType()
    {
        SignIn();
        var page = new InventoryHistoryPage(Driver);
        page.Open();

        page.Filter(type: "Entry");

        Assert.That(page.Values("type"), Is.EqualTo(new[] { "Entrada" }));
    }

    [Test]
    [ScenarioCase("CP-013-04", "HU-13", "Filtrar un rango UTC combinado", "El límite superior incluye el día indicado y conserva los demás filtros.")]
    [Property("Dataset", "History")]
    public void CombinesDateProductAndType()
    {
        SignIn();
        var page = new InventoryHistoryPage(Driver);
        page.Open();

        page.Filter(product: 1, type: "Exit", from: "2026-12-09", to: "2026-12-09");

        Assert.That(page.Values("detail"), Is.EqualTo(new[] { "Muestra" }));
        Assert.That(page.Values("date").Single(), Does.StartWith("2026-12-09"));
    }

    [Test]
    [ScenarioCase("CP-013-05", "HU-13", "Rechazar rango invertido", "Aparece el error y no se muestran movimientos.")]
    [Property("Dataset", "History")]
    public void RejectsReversedDateRange()
    {
        SignIn();
        var page = new InventoryHistoryPage(Driver);
        page.Open();

        page.Filter(from: "2026-12-10", to: "2026-12-08");

        Assert.That(page.Error, Is.EqualTo("La fecha inicial debe ser anterior o igual a la fecha final."));
        Assert.That(page.Values("product"), Is.Empty);
    }
}
