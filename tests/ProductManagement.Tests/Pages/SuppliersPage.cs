using OpenQA.Selenium;

namespace ProductManagement.Tests.Pages;

internal sealed class SuppliersPage(IWebDriver driver) : BrowserPage(driver)
{
    public string Success => Visible(By.Id("catalog-success")).Text;
    public string Error(string field) => Visible(By.Id($"supplier-{field}-error")).Text;

    public void OpenCreate() => OpenPath("/Suppliers/Create");

    public void Save(string name, string phone = "", string email = "", string address = "")
    {
        Fill("supplier-name", name);
        Fill("supplier-phone", phone);
        Fill("supplier-email", email);
        Fill("supplier-address", address);
        Visible(By.Id("supplier-save-button")).Click();
    }
}
