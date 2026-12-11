using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;
using ProductManagement.Tests.Pages;
using ProductManagement.Web.Models;

namespace ProductManagement.Tests.Tests;

public class InventoryExitTests : BaseTest
{
    [Test]
    [ScenarioCase("CP-012-01", "HU-12", "Registrar una salida válida", "El stock baja a 7 y se confirma el registro.")]
    public void RegistersExit()
    {
        SignIn();
        var page = new InventoryMovementPage(Driver);
        page.OpenExit();

        page.RegisterExit(1, 3, "Salida de demostración.");

        Assert.That(page.Success, Does.Contain("Salida registrada correctamente."));
        Assert.That(page.UpdatedStock, Is.EqualTo(7));
        Assert.That(InspectPersistedListing(list => list.ReadProduct(TestData.Monitor).Stock), Is.EqualTo(7));
    }

    [Test]
    [ScenarioCase("CP-012-02", "HU-12", "Rechazar una salida mayor al stock", "El mensaje indica las 10 unidades disponibles.")]
    public void RejectsOverdraw()
    {
        SignIn();
        var page = new InventoryMovementPage(Driver);
        page.OpenExit();

        page.RegisterExit(1, 11, "Pedido demasiado grande.");

        Assert.That(page.Error("quantity"), Is.EqualTo("Stock insuficiente. Unidades disponibles: 10."));
    }

    [Test]
    [ScenarioCase("CP-012-03", "HU-12", "Rechazar una salida con cantidad cero", "Se exige una cantidad positiva.")]
    public void RejectsZero()
    {
        SignIn();
        var page = new InventoryMovementPage(Driver);
        page.OpenExit();

        page.RegisterExit(1, 0, "Pedido.");

        Assert.That(page.Error("quantity"), Is.EqualTo("La cantidad debe ser mayor que cero."));
    }

    [Test]
    [ScenarioCase("CP-012-04", "HU-12", "Rechazar una salida sin motivo", "El motivo en blanco se rechaza.")]
    public void RequiresReason()
    {
        SignIn();
        var page = new InventoryMovementPage(Driver);
        page.OpenExit();

        page.RegisterExit(1, 1, " ");

        Assert.That(page.Error("reason"), Is.EqualTo("El motivo es obligatorio."));
    }

    [Test]
    [ScenarioCase("CP-012-05", "HU-12", "Retirar todas las existencias", "El producto queda con stock cero y el movimiento conserva su motivo.")]
    public void AllowsExactStock()
    {
        SignIn();
        var page = new InventoryMovementPage(Driver);
        page.OpenExit();

        page.RegisterExit(1, 10, "Retiro completo.");

        Assert.That(page.UpdatedStock, Is.Zero);
        using var database = TestLifecycle.Database.Open();
        var movement = database.Movements.Single();
        Assert.That((movement.MovementType, movement.Quantity, movement.Reason, movement.SupplierId),
            Is.EqualTo((MovementType.Exit, 10, "Retiro completo.", (int?)null)));
    }

    [Test]
    [ScenarioCase("CP-012-06", "HU-12", "Verificar atomicidad de una salida rechazada", "La salida anterior permanece y la rechazada no altera su stock ni el historial.")]
    public void RejectedExitDoesNotChangeStockOrHistory()
    {
        SignIn();
        var page = new InventoryMovementPage(Driver);
        page.OpenExit();
        page.RegisterExit(1, 3, "Primer retiro.");
        Assert.That(page.UpdatedStock, Is.EqualTo(7));

        page.RegisterExit(1, 8, "Segundo retiro inválido.");

        Assert.That(page.Error("quantity"), Does.Contain("7"));
        Assert.That(InspectPersistedListing(list => list.ReadProduct(TestData.Monitor).Stock), Is.EqualTo(7));
        using var database = TestLifecycle.Database.Open();
        Assert.That(database.Movements.Single().Reason, Is.EqualTo("Primer retiro."));
    }
}
