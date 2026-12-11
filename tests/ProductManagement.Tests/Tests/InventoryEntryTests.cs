using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;
using ProductManagement.Tests.Pages;
using ProductManagement.Web.Models;

namespace ProductManagement.Tests.Tests;

public class InventoryEntryTests : BaseTest
{
    [Test]
    [ScenarioCase("CP-011-01", "HU-11", "Registrar una entrada válida", "La aplicación confirma la entrada y muestra el stock actualizado.")]
    public void RegistersEntry()
    {
        SignIn();
        var page = new InventoryMovementPage(Driver);
        page.OpenEntry();

        page.RegisterEntry(1, 1, 3);

        Assert.That(page.Success, Does.Contain("Entrada registrada correctamente."));
        Assert.That(page.UpdatedStock, Is.EqualTo(13));
    }

    [Test]
    [ScenarioCase("CP-011-02", "HU-11", "Rechazar una entrada con cantidad cero", "La validación rechaza cero unidades.")]
    public void RejectsZero()
    {
        SignIn();
        var page = new InventoryMovementPage(Driver);
        page.OpenEntry();

        page.RegisterEntry(1, 1, 0);

        Assert.That(page.Error("quantity"), Is.EqualTo("La cantidad debe ser mayor que cero."));
    }

    [Test]
    [ScenarioCase("CP-011-03", "HU-11", "Rechazar una entrada con cantidad negativa", "La validación rechaza una cantidad negativa.")]
    public void RejectsNegative()
    {
        SignIn();
        var page = new InventoryMovementPage(Driver);
        page.OpenEntry();

        page.RegisterEntry(1, 1, -3);

        Assert.That(page.Error("quantity"), Is.EqualTo("La cantidad debe ser mayor que cero."));
    }

    [Test]
    [ScenarioCase("CP-011-04", "HU-11", "Verificar el incremento exacto de stock", "El listado muestra 17 unidades después de agregar 7 a las 10 existentes.")]
    public void IncrementsStockExactly()
    {
        SignIn();
        var page = new InventoryMovementPage(Driver);
        page.OpenEntry();

        page.RegisterEntry(1, 1, 7);

        Assert.That(page.UpdatedStock, Is.EqualTo(17));
        Assert.That(InspectPersistedListing(list => list.ReadProduct(TestData.Monitor).Stock), Is.EqualTo(17));
    }

    [Test]
    [ScenarioCase("CP-011-05", "HU-11", "Verificar el movimiento de entrada", "El historial persistido contiene el producto, el proveedor, la cantidad y una fecha UTC.")]
    public void ShowsMovementWithSupplierInHistory()
    {
        SignIn();
        var page = new InventoryMovementPage(Driver);
        page.OpenEntry();
        var started = DateTimeOffset.UtcNow.AddSeconds(-1);

        page.RegisterEntry(1, 2, 4);

        Assert.That(page.UpdatedStock, Is.EqualTo(14));
        using var database = TestLifecycle.Database.Open();
        var movement = database.Movements.Single();
        Assert.That((movement.ProductId, movement.SupplierId, movement.Quantity, movement.MovementType),
            Is.EqualTo((1, (int?)2, 4, MovementType.Entry)));
        Assert.That(movement.MovementDate, Is.InRange(started, DateTimeOffset.UtcNow));
        var history = new InventoryHistoryPage(Driver);
        history.Open();
        Assert.That(history.Values("detail"), Is.EqualTo(new[] { "Suministros Digitales" }));
        Assert.That(history.Values("quantity"), Is.EqualTo(new[] { "4" }));
    }

    [Test]
    [ScenarioCase("CP-011-06", "HU-11", "Verificar que una entrada inválida no modifica el inventario", "El stock persiste y no se crea un movimiento.")]
    public void InvalidEntryDoesNotChangeData()
    {
        SignIn();
        var page = new InventoryMovementPage(Driver);
        page.OpenEntry();

        page.RegisterEntry(1, 1, -1);

        Assert.That(page.Error("quantity"), Does.Contain("mayor que cero"));
        Assert.That(InspectPersistedListing(list => list.ReadProduct(TestData.Monitor).Stock), Is.EqualTo(10));
        using var database = TestLifecycle.Database.Open();
        Assert.That(database.Movements.Count(), Is.Zero);
    }
}
