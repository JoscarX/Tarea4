using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Data;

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
