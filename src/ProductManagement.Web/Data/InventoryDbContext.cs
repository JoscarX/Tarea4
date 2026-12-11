using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Models;

namespace ProductManagement.Web.Data;

public class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<InventoryMovement> Movements => Set<InventoryMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Latin1_General_100_CI_AS_SC");

        var categories = modelBuilder.Entity<Category>();
        categories.Property(category => category.Name).HasMaxLength(100).IsRequired();
        categories.Property(category => category.NormalizedName).HasMaxLength(100).IsRequired();
        categories.Property(category => category.Description).HasMaxLength(250);
        categories.HasIndex(category => category.NormalizedName).IsUnique();
        categories.HasData(DemoData.Categories());

        var suppliers = modelBuilder.Entity<Supplier>();
        suppliers.Property(supplier => supplier.Name).HasMaxLength(100).IsRequired();
        suppliers.Property(supplier => supplier.NormalizedName).HasMaxLength(100).IsRequired();
        suppliers.Property(supplier => supplier.Phone).HasMaxLength(30);
        suppliers.Property(supplier => supplier.Email).HasMaxLength(150);
        suppliers.Property(supplier => supplier.Address).HasMaxLength(250);
        suppliers.HasIndex(supplier => supplier.NormalizedName).IsUnique();
        suppliers.HasData(DemoData.Suppliers());

        var products = modelBuilder.Entity<Product>();
        products.ToTable("Products", table =>
        {
            table.HasCheckConstraint("CK_Products_Stock", "[Stock] >= 0 AND [MinimumStock] >= 0");
            table.HasCheckConstraint("CK_Products_Price", "[Price] >= 0.01 AND [Price] <= 1000000");
        });
        products.Property(product => product.Id).HasColumnName("ProductId");
        products.Property(product => product.Name).HasMaxLength(100).IsRequired();
        products.Property(product => product.Description).HasMaxLength(250).IsRequired();
        products.Property(product => product.Price).HasPrecision(19, 8);
        products.Property(product => product.RowVersion).IsRowVersion();
        products.HasOne(product => product.Category).WithMany().OnDelete(DeleteBehavior.NoAction);
        products.HasIndex(product => new { product.IsActive, product.Stock });
        products.HasData(DemoData.Products());

        var movements = modelBuilder.Entity<InventoryMovement>();
        movements.HasKey(movement => movement.MovementId);
        movements.ToTable("InventoryMovements", table =>
        {
            table.HasCheckConstraint("CK_InventoryMovements_Quantity", "[Quantity] > 0");
            table.HasCheckConstraint("CK_InventoryMovements_Type",
                "([MovementType] = 1 AND [SupplierId] IS NOT NULL) OR " +
                "([MovementType] = 2 AND [SupplierId] IS NULL AND [Reason] IS NOT NULL AND LEN([Reason]) > 0)");
        });
        movements.Property(movement => movement.Reason).HasMaxLength(250);
        movements.HasOne(movement => movement.Product).WithMany().OnDelete(DeleteBehavior.NoAction);
        movements.HasOne(movement => movement.Supplier).WithMany().OnDelete(DeleteBehavior.NoAction);
        movements.HasIndex(movement => new { movement.MovementDate, movement.MovementId });
    }
}
