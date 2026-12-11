using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;

namespace ProductManagement.Tests.Tests;

public class UpdateProductTests : BaseTest
{
    [Test]
    public void CP10_ValidChanges_AreSaved()
    {
        var page = SignIn();
        var updated = new ProductInput("Monitor Samsung actualizado", "Monitor con base regulable.", 13500.5m, TestData.OriginalMonitor.Stock);
        page.OpenEdit(1);
        var initialValues = page.ReadForm();

        page.FillProduct(updated);
        page.Save();

        Assert.That(initialValues, Is.EqualTo(TestData.OriginalMonitor));
        Assert.That(page.Success, Is.EqualTo("Producto actualizado correctamente."));
        Assert.That(page.ProductNames(), Has.None.EqualTo(TestData.Monitor));
        Assert.That(InspectPersistedListing(list => list.ReadProduct(updated.Name)), Is.EqualTo(updated));
    }

    [Test]
    public void CP11_EmptyName_LeavesOriginalData()
    {
        var page = SignIn();
        var invalid = new ProductInput(string.Empty, "Descripción que no debe guardarse.", 9900m, 0);
        page.OpenEdit(1);

        page.FillProduct(invalid);
        page.Save();

        Assert.That(page.ValidationMessage("name"), Is.EqualTo("El nombre es obligatorio."));
        Assert.That(InspectPersistedListing(list => list.ReadProduct(TestData.Monitor)), Is.EqualTo(TestData.OriginalMonitor));
    }

    [Test]
    public void CP12_NameOverMaximum_LeavesOriginalData()
    {
        var page = SignIn();
        var invalid = new ProductInput(new string('X', 101), "Descripción que no debe guardarse.", 9900m, 0);
        page.OpenEdit(1);

        page.FillProduct(invalid);
        var enteredLength = page.NameLength;
        page.Save();

        Assert.That(enteredLength, Is.EqualTo(101));
        Assert.That(page.NameLength, Is.EqualTo(101));
        Assert.That(page.ValidationMessage("name"), Is.EqualTo("El nombre no puede superar los 100 caracteres."));
        Assert.That(InspectPersistedListing(list => list.ReadProduct(TestData.Monitor)), Is.EqualTo(TestData.OriginalMonitor));
    }
}
