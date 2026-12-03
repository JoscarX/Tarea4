using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;

namespace ProductManagement.Tests.Tests;

public class CreateProductTests : BaseTest
{
    [Test]
    public void CP04_ValidProduct_IsSaved()
    {
        var page = SignIn();
        var product = new ProductInput("Base para monitor", "Base ajustable.", 1999.95m, 6);

        page.OpenCreate();
        page.FillProduct(product);
        page.Save();

        Assert.That(page.Success, Is.EqualTo("Producto registrado correctamente."));
        Assert.That(page.ReadProduct(product.Name), Is.EqualTo(product));
        Assert.That(InspectPersistedListing(list => list.ReadProduct(product.Name)), Is.EqualTo(product));
    }

    [Test]
    public void CP05_NegativePrice_IsRejected()
    {
        var page = SignIn();
        var product = new ProductInput("Soporte con precio inválido", "Soporte de prueba.", -0.01m, 5);

        page.OpenCreate();
        page.FillProduct(product);
        page.Save();

        Assert.That(page.ValidationMessage("price"), Is.EqualTo("El precio debe estar entre 0,01 y 1.000.000."));
        Assert.That(InspectPersistedListing(list => list.ProductNames()), Has.None.EqualTo(product.Name));
    }

    [Test]
    public void CP06_MaximumNameLength_IsAccepted()
    {
        var page = SignIn();
        var product = new ProductInput(new string('N', 100), "Nombre en el límite permitido.", 1500m, 3);

        page.OpenCreate();
        page.FillProduct(product);
        var enteredLength = page.NameLength;
        page.Save();

        Assert.That(enteredLength, Is.EqualTo(100));
        Assert.That(page.Success, Is.EqualTo("Producto registrado correctamente."));
        Assert.That(InspectPersistedListing(list => list.ReadProduct(product.Name)), Is.EqualTo(product));
    }
}
