using NUnit.Framework;
using ProductManagement.Tests.Core;

namespace ProductManagement.Tests.Tests;

public class ReadProductTests : BaseTest
{
    [Test]
    public void CP07_PartialName_ReturnsMatchingProducts()
    {
        var page = SignIn();

        page.Search("LOGI");

        Assert.That(page.SearchTerm, Is.EqualTo("LOGI"));
        Assert.That(page.ProductNames(), Is.EquivalentTo(new[] { "Teclado Logitech", "Mouse Logitech" }));
    }

    [Test]
    public void CP08_UnknownProduct_ShowsNoMatches()
    {
        var page = SignIn();

        page.Search("Proyector de prueba");

        Assert.That(page.EmptyState, Is.EqualTo("No se encontraron productos para la búsqueda."));
        Assert.That(page.ProductNames(), Is.Empty);
    }

    [Test]
    [Property("Dataset", "Empty")]
    public void CP09_EmptyDataset_ShowsEmptyList()
    {
        var page = SignIn();

        page.Search(string.Empty);

        Assert.That(page.SearchTerm, Is.Empty);
        Assert.That(page.EmptyState, Is.EqualTo("No hay productos registrados."));
        Assert.That(page.ProductNames(), Is.Empty);
    }
}
