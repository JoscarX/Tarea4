using ProductManagement.Web.Models;

namespace ProductManagement.Web.ViewModels;

public record ProductListViewModel(IReadOnlyList<Product> Products, string Search);
