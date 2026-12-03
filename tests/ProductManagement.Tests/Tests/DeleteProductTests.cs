using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;

namespace ProductManagement.Tests.Tests;

public class DeleteProductTests : BaseTest
{
    [Test]
    public void CP13_ConfirmedDeletion_RemovesOnlySelectedProduct()
    {
        var page = SignIn();
        var remaining = page.ProductNames().Where(name => name != TestData.Monitor).ToArray();

        page.OpenDelete(1);
        var selected = page.SelectedForDeletion;
        page.ConfirmDelete();

        Assert.That(selected, Is.EqualTo(TestData.Monitor));
        Assert.That(remaining, Has.Length.EqualTo(4));
        Assert.That(page.Success, Is.EqualTo("Producto eliminado correctamente."));
        Assert.That(InspectPersistedListing(list => list.ProductNames()), Is.EquivalentTo(remaining));
    }

    [Test]
    public void CP14_CancelledDeletion_PreservesProduct()
    {
        var page = SignIn();
        var initialProducts = page.ProductNames();

        page.OpenDelete(1);
        var selected = page.SelectedForDeletion;
        page.CancelDelete();

        Assert.That(selected, Is.EqualTo(TestData.Monitor));
        Assert.That(page.HasSuccess, Is.False);
        Assert.That(page.ProductNames(), Is.EquivalentTo(initialProducts));
        Assert.That(InspectPersistedListing(list => list.ReadProduct(TestData.Monitor)), Is.EqualTo(TestData.OriginalMonitor));
    }

    [Test]
    [Property("Dataset", "Single")]
    public void CP15_DeleteLastProduct_ShowsEmptyList()
    {
        var page = SignIn();
        var initialProducts = page.ProductNames();

        page.OpenDelete(1);
        page.ConfirmDelete();

        Assert.That(initialProducts, Is.EqualTo(new[] { TestData.Monitor }));
        Assert.That(page.Success, Is.EqualTo("Producto eliminado correctamente."));
        Assert.That(page.EmptyState, Is.EqualTo("No hay productos registrados."));
        Assert.That(InspectPersistedListing(list => list.ProductNames()), Is.Empty);
    }
}
