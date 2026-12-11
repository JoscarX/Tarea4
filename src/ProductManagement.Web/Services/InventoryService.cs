using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Data;
using ProductManagement.Web.Models;
using ProductManagement.Web.ViewModels;

namespace ProductManagement.Web.Services;

public class InventoryService(InventoryDbContext database, TimeProvider time, ILogger<InventoryService> logger)
{
    public async Task<InventoryResult> RegisterEntryAsync(InventoryEntryViewModel input)
    {
        if (!await database.Suppliers.AnyAsync(supplier => supplier.SupplierId == input.SupplierId))
        {
            return new(null, nameof(input.SupplierId), "El proveedor seleccionado no existe.");
        }

        return await RegisterAsync(input, MovementType.Entry, input.SupplierId, null);
    }

    public Task<InventoryResult> RegisterExitAsync(InventoryExitViewModel input)
    {
        if (string.IsNullOrWhiteSpace(input.Reason))
        {
            return Task.FromResult(new InventoryResult(null, nameof(input.Reason), "El motivo es obligatorio."));
        }

        return RegisterAsync(input, MovementType.Exit, null, input.Reason);
    }

    private async Task<InventoryResult> RegisterAsync(
        MovementViewModel input, MovementType type, int? supplierId, string? reason)
    {
        var product = await database.Products.SingleOrDefaultAsync(
            item => item.Id == input.ProductId && item.IsActive);

        if (product is null)
        {
            return new(null, nameof(input.ProductId), "El producto seleccionado no está disponible.");
        }

        if (input.Quantity is not int quantity || quantity <= 0)
        {
            return new(null, nameof(input.Quantity), "La cantidad debe ser mayor que cero.");
        }

        var newStock = type == MovementType.Entry ? (long)product.Stock + quantity : (long)product.Stock - quantity;

        if (newStock < 0)
        {
            return new(null, nameof(input.Quantity), $"Stock insuficiente. Unidades disponibles: {product.Stock}.");
        }

        if (newStock > int.MaxValue)
        {
            return new(null, nameof(input.Quantity), "La entrada supera el stock máximo permitido.");
        }

        product.Stock = (int)newStock;
        database.Movements.Add(new InventoryMovement
        {
            ProductId = product.Id,
            SupplierId = supplierId,
            MovementType = type,
            Quantity = quantity,
            MovementDate = time.GetUtcNow(),
            Reason = reason
        });

        try
        {
            await database.SaveChangesAsync();
            return new(product.Stock);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new(null, string.Empty, "El stock cambió durante la operación. Revisa las existencias e intenta de nuevo.");
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Could not register inventory movement for product {ProductId}.", product.Id);
            return new(null, string.Empty, "No se pudo registrar el movimiento. Intenta de nuevo.");
        }
    }

    public async Task<IReadOnlyList<InventoryMovement>> GetMovementsAsync(MovementFilterViewModel filter)
    {
        var query = database.Movements.AsNoTracking()
            .Include(movement => movement.Product).Include(movement => movement.Supplier).AsQueryable();

        if (filter.ProductId is int productId)
        {
            query = query.Where(movement => movement.ProductId == productId);
        }

        if (filter.Type is MovementType type)
        {
            query = query.Where(movement => movement.MovementType == type);
        }

        if (filter.From is DateOnly from)
        {
            var first = new DateTimeOffset(from.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            query = query.Where(movement => movement.MovementDate >= first);
        }

        if (filter.To is DateOnly to && to < DateOnly.MaxValue)
        {
            var next = new DateTimeOffset(to.AddDays(1).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            query = query.Where(movement => movement.MovementDate < next);
        }

        return await query.OrderByDescending(movement => movement.MovementDate)
            .ThenByDescending(movement => movement.MovementId).ToListAsync();
    }

    public async Task<IReadOnlyList<LowStockProductViewModel>> GetLowStockProductsAsync() =>
        await database.Products.AsNoTracking()
            .Where(product => product.IsActive && product.Stock <= product.MinimumStock)
            .OrderBy(product => product.Stock).ThenBy(product => product.Name)
            .Select(product => new LowStockProductViewModel(
                product.Id, product.Name, product.Category.Name, product.Stock, product.MinimumStock))
            .ToListAsync();
}
