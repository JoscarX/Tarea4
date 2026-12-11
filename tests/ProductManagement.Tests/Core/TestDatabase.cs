using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Data;
using ProductManagement.Web.Models;

namespace ProductManagement.Tests.Core;

internal sealed class TestDatabase(string connectionString)
{
    public string ConnectionString { get; } = Isolate(connectionString);

    public InventoryDbContext Open() => new(
        new DbContextOptionsBuilder<InventoryDbContext>().UseSqlServer(ConnectionString).Options);

    public async Task ResetAsync(string dataset)
    {
        await using var database = Open();
        await using var transaction = await database.Database.BeginTransactionAsync();
        await database.Movements.ExecuteDeleteAsync();
        await database.Products.ExecuteDeleteAsync();
        await database.Suppliers.ExecuteDeleteAsync();
        await database.Categories.ExecuteDeleteAsync();

        if (dataset != "Empty")
        {
            await database.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Categories ON");
            database.Categories.AddRange(DemoData.Categories());
            await database.SaveChangesAsync();
            await database.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Categories OFF");

            await database.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Suppliers ON");
            database.Suppliers.AddRange(DemoData.Suppliers());
            await database.SaveChangesAsync();
            await database.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Suppliers OFF");

            var products = DemoData.Products();
            await database.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Products ON");
            database.Products.AddRange(dataset == "Single" ? products.Take(1) : products);
            await database.SaveChangesAsync();
            await database.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Products OFF");
        }

        if (dataset == "History")
        {
            database.Products.Local.Single(product => product.Id == 1).Stock += 2;
            database.Products.Local.Single(product => product.Id == 2).Stock -= 2;
            database.Movements.AddRange(
                new InventoryMovement { ProductId = 1, SupplierId = 1, MovementType = MovementType.Entry,
                    Quantity = 3, MovementDate = new DateTimeOffset(2026, 12, 8, 23, 59, 0, TimeSpan.Zero) },
                new InventoryMovement { ProductId = 2, MovementType = MovementType.Exit,
                    Quantity = 2, Reason = "Pedido", MovementDate = new DateTimeOffset(2026, 12, 9, 10, 0, 0, TimeSpan.Zero) },
                new InventoryMovement { ProductId = 1, MovementType = MovementType.Exit,
                    Quantity = 1, Reason = "Muestra", MovementDate = new DateTimeOffset(2026, 12, 9, 11, 30, 0, TimeSpan.Zero) });
            await database.SaveChangesAsync();
        }

        if (dataset == "LowStock")
        {
            database.Products.Local.Single(product => product.Id == 1).Stock = 2;
            database.Products.Local.Single(product => product.Id == 2).Stock = 5;
            database.Products.Local.Single(product => product.Id == 3).Stock = 6;
            database.Products.Local.Single(product => product.Id == 4).Stock = 0;
            await database.SaveChangesAsync();
        }

        await transaction.CommitAsync();
    }

    private static string Isolate(string connectionString)
    {
        var builder = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = $"ProductManagement_Test_{Guid.NewGuid():N}",
            AttachDBFilename = string.Empty,
            Pooling = false
        };

        return builder.ConnectionString;
    }
}
