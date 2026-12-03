using ProductManagement.Web.Models;
using ProductManagement.Web.Services.Interfaces;

namespace ProductManagement.Web.Services;

public class ProductService : IProductService
{
    private readonly object _syncRoot = new();
    private readonly Dictionary<int, Product> _products = new();
    private int _nextId = 1;

    public ProductService()
    {
        Reset(ProductDataset.Seeded);
    }

    public IReadOnlyList<Product> GetAll(string? search)
    {
        lock (_syncRoot)
        {
            var term = search?.Trim();

            return _products.Values
                .Where(product => string.IsNullOrEmpty(term)
                    || product.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
                .OrderBy(product => product.Id)
                .Select(product => Copy(product, product.Id))
                .ToArray();
        }
    }

    public Product? GetById(int id)
    {
        lock (_syncRoot)
        {
            return _products.TryGetValue(id, out var product) ? Copy(product, id) : null;
        }
    }

    public Product Create(Product product)
    {
        lock (_syncRoot)
        {
            var created = Copy(product, _nextId++);
            _products.Add(created.Id, created);
            return Copy(created, created.Id);
        }
    }

    public bool Update(int id, Product product)
    {
        lock (_syncRoot)
        {
            if (!_products.ContainsKey(id))
            {
                return false;
            }

            _products[id] = Copy(product, id);
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_syncRoot)
        {
            return _products.Remove(id);
        }
    }

    internal void Reset(ProductDataset dataset)
    {
        lock (_syncRoot)
        {
            _products.Clear();
            _nextId = 1;

            if (dataset == ProductDataset.Empty)
            {
                return;
            }

            Seed("Monitor Samsung", "Monitor de 24 pulgadas.", 12500, 10);

            if (dataset == ProductDataset.Single)
            {
                return;
            }

            Seed("Teclado Logitech", "Teclado USB.", 2500, 20);
            Seed("Mouse Logitech", "Mouse óptico.", 1500, 25);
            Seed("Audífonos HyperX", "Audífonos con micrófono.", 4500, 15);
            Seed("SSD Kingston", "Unidad de estado sólido.", 3500, 12);
        }
    }

    private void Seed(string name, string description, decimal price, int stock)
    {
        var id = _nextId++;
        _products.Add(id, new Product
        {
            Id = id,
            Name = name,
            Description = description,
            Price = price,
            Stock = stock
        });
    }

    private static Product Copy(Product product, int id) => new()
    {
        Id = id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        Stock = product.Stock
    };
}
