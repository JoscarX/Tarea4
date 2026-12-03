using NUnit.Framework;
using ProductManagement.Tests.Core;
using ProductManagement.Tests.Helpers;
using ProductManagement.Tests.Pages;

namespace ProductManagement.Tests.Tests;

public class LoginTests : BaseTest
{
    [Test]
    public void CP01_ValidCredentials_OpenProductList()
    {
        var login = new LoginPage(Driver);
        login.Open();

        login.Submit(TestData.AdminEmail, TestData.AdminPassword);

        var products = new ProductPage(Driver);
        Assert.That(products.Heading, Is.EqualTo("Productos"));
        Assert.That(products.CanLogout, Is.True);
        Assert.That(login.IsAtLogin, Is.False);
    }

    [Test]
    public void CP02_InvalidCredentials_KeepListProtected()
    {
        var login = new LoginPage(Driver);
        login.Open();

        login.Submit(TestData.AdminEmail, "ClaveIncorrecta123");

        Assert.That(login.Error, Is.EqualTo("El correo o la contraseña son incorrectos."));
        Assert.That(login.IsAtLogin, Is.True);
        Assert.That(InNewTab(() =>
        {
            ProductPage.OpenListing(Driver);
            return login.IsAtLogin;
        }), Is.True);
    }

    [Test]
    public void CP03_MaximumPasswordLength_AllowsLogin()
    {
        var login = new LoginPage(Driver);
        login.Open();

        login.FillCredentials(TestData.LimitEmail, TestData.LimitPassword);
        var enteredLength = login.PasswordLength;
        login.Submit();

        var products = new ProductPage(Driver);
        Assert.That(TestData.LimitPassword, Has.Length.EqualTo(64));
        Assert.That(enteredLength, Is.EqualTo(64));
        Assert.That(products.Heading, Is.EqualTo("Productos"));
        Assert.That(products.CanLogout, Is.True);
    }
}
