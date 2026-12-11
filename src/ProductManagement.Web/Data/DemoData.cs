using ProductManagement.Web.Models;

namespace ProductManagement.Web.Data;

public static class DemoData
{
    public static Category[] Categories() =>
    [
        new() { CategoryId = 1, Name = "General", NormalizedName = "GENERAL", Description = "Categoría general." },
        new() { CategoryId = 2, Name = "Periféricos", NormalizedName = "PERIFÉRICOS", Description = "Accesorios de computador." }
    ];

    public static Supplier[] Suppliers() =>
    [
        new() { SupplierId = 1, Name = "Distribuidora Central", NormalizedName = "DISTRIBUIDORA CENTRAL",
            Email = "contacto@example.com", Address = "Avenida Central 100" },
        new() { SupplierId = 2, Name = "Suministros Digitales", NormalizedName = "SUMINISTROS DIGITALES" }
    ];

    public static Product[] Products() =>
    [
        new() { Id = 1, Name = "Monitor Samsung", Description = "Monitor de 24 pulgadas.", Price = 12500m, Stock = 10, CategoryId = 1 },
        new() { Id = 2, Name = "Teclado Logitech", Description = "Teclado USB.", Price = 2500m, Stock = 20, CategoryId = 2 },
        new() { Id = 3, Name = "Mouse Logitech", Description = "Mouse óptico.", Price = 1500m, Stock = 25, CategoryId = 2 },
        new() { Id = 4, Name = "Audífonos HyperX", Description = "Audífonos con micrófono.", Price = 4500m, Stock = 15, CategoryId = 2 },
        new() { Id = 5, Name = "SSD Kingston", Description = "Unidad de estado sólido.", Price = 3500m, Stock = 12, CategoryId = 1 }
    ];
}
