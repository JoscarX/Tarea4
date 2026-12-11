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

    public string Empty => Visible(By.Id("catalog-empty")).Text;

    public void OpenList()
    {
        OpenPath("/Suppliers");
        Visible(By.Id("suppliers-title"));
    }

    public void Search(string term)
    {
        Fill("catalog-search", term);
        SubmitListingAction("catalog-search-button");
    }

    public void ClearSearch() => SubmitListingAction("catalog-clear");

    public string[] Names() => Driver.FindElements(By.CssSelector("[data-testid='catalog-name']"))
        .Select(element => element.Text).ToArray();

    public string Contact(int id, string field) =>
        Visible(By.CssSelector($"[data-testid='supplier-row-{id}'] [data-testid='supplier-{field}']")).Text;

    private void SubmitListingAction(string id)
    {
        var locator = By.Id("suppliers-title");
        var original = Visible(locator);
        Visible(By.Id(id)).Click();
        WaitUntil(browser => browser.FindElements(locator)
            .Any(title => title.Displayed && !title.Equals(original)));
    }
}
