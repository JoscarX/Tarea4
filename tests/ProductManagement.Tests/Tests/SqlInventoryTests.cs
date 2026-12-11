using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;
using ProductManagement.Web.Models;
using ProductManagement.Web.Services;
using ProductManagement.Web.ViewModels;

namespace ProductManagement.Tests.Tests;

public class SqlInventoryTests : BaseTest
{
    protected override bool UseBrowser => false;

    [Test]
    [ScenarioCase("IT-01", "HU-12", "Conflicto con dos lecturas del mismo stock",
        "La segunda escritura recibe el conflicto, conserva las tres unidades y no agrega un movimiento.")]
    public async Task RejectsStaleWithdrawalAtomically()
    {
        await using var stale = TestLifecycle.Database.Open();
        await using var current = TestLifecycle.Database.Open();
        var staleProduct = await stale.Products.SingleAsync(product => product.Id == 1);
        Assert.That(staleProduct.Stock, Is.EqualTo(10));

        var first = await new InventoryService(current, TimeProvider.System, NullLogger<InventoryService>.Instance)
            .RegisterExitAsync(new InventoryExitViewModel { ProductId = 1, Quantity = 7, Reason = "Primer pedido." });
        var second = await new InventoryService(stale, TimeProvider.System, NullLogger<InventoryService>.Instance)
            .RegisterExitAsync(new InventoryExitViewModel { ProductId = 1, Quantity = 6, Reason = "Pedido en conflicto." });

        Assert.That(first.Stock, Is.EqualTo(3));
        Assert.That(second.Error, Does.Contain("El stock cambió"));
        await using var verification = TestLifecycle.Database.Open();
        Assert.That(await verification.Products.Where(product => product.Id == 1).Select(product => product.Stock).SingleAsync(),
            Is.EqualTo(3));
        Assert.That(await verification.Movements.Select(movement => movement.Reason).ToListAsync(),
            Is.EqualTo(new[] { "Primer pedido." }));
    }

    [Test]
    [ScenarioCase("IT-02", "HU-11", "Revertir actualización con movimiento inválido",
        "La clave foránea inválida revierte la actualización del producto y deja el historial vacío.")]
    public async Task RollsBackStockWhenMovementViolatesForeignKey()
    {
        await using var database = TestLifecycle.Database.Open();
        var product = await database.Products.SingleAsync(item => item.Id == 1);

        product.Stock += 4;
        database.Movements.Add(new InventoryMovement
        {
            ProductId = product.Id,
            SupplierId = int.MaxValue,
            MovementType = MovementType.Entry,
            Quantity = 4,
            MovementDate = DateTimeOffset.UtcNow
        });
        var error = Assert.ThrowsAsync<DbUpdateException>(async () => await database.SaveChangesAsync());

        Assert.That(error!.InnerException!.Message, Does.Contain("FK_InventoryMovements_Suppliers_SupplierId"));
        await using var verification = TestLifecycle.Database.Open();
        Assert.That(await verification.Products.Where(item => item.Id == 1).Select(item => item.Stock).SingleAsync(),
            Is.EqualTo(10));
        Assert.That(await verification.Movements.CountAsync(), Is.Zero);
    }

    [Test]
    [ScenarioCase("IT-03", "HU-06", "Índice único de nombres normalizados",
        "SQL Server rechaza un nombre normalizado que ya existe.")]
    public async Task EnforcesCategoryUniquenessInSqlServer()
    {
        await using var database = TestLifecycle.Database.Open();

        database.Categories.Add(new Category { Name = "general", NormalizedName = "GENERAL" });
        var error = Assert.ThrowsAsync<DbUpdateException>(async () => await database.SaveChangesAsync());

        Assert.That(error!.InnerException!.Message, Does.Contain("IX_Categories_NormalizedName"));
    }

    [Test]
    [ScenarioCase("IT-04", "HU-12", "Restricción de stock no negativo",
        "SQL Server rechaza una modificación directa por debajo de cero.")]
    public async Task EnforcesNonnegativeStockInSqlServer()
    {
        await using var database = TestLifecycle.Database.Open();
        var product = await database.Products.SingleAsync(item => item.Id == 1);

        product.Stock = -1;
        var error = Assert.ThrowsAsync<DbUpdateException>(async () => await database.SaveChangesAsync());

        Assert.That(error!.InnerException!.Message, Does.Contain("CK_Products_Stock"));
    }
}
