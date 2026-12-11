using OpenQA.Selenium;

namespace ProductManagement.Tests.Pages;

internal sealed class CategoriesPage(IWebDriver driver) : BrowserPage(driver)
{
    public string Success => Visible(By.Id("catalog-success")).Text;
    public string NameError => Visible(By.Id("category-name-error")).Text;

    public void OpenCreate() => OpenPath("/Categories/Create");

    public void Save(string name, string description)
    {
        Fill("category-name", name);
        Fill("category-description", description);
        Visible(By.Id("category-save-button")).Click();
    }

    public string Empty => Visible(By.Id("catalog-empty")).Text;

    public void OpenList()
    {
        OpenPath("/Categories");
        Visible(By.Id("categories-title"));
    }

    public void Search(string term)
    {
        Fill("catalog-search", term);
        SubmitListingAction("catalog-search-button");
    }

    public void ClearSearch() => SubmitListingAction("catalog-clear");

    public string[] Names() => Driver.FindElements(By.CssSelector("[data-testid='catalog-name']"))
        .Select(element => element.Text).ToArray();

    private void SubmitListingAction(string id)
    {
        var locator = By.Id("categories-title");
        var original = Visible(locator);
        Visible(By.Id(id)).Click();
        WaitUntil(browser => browser.FindElements(locator)
            .Any(title => title.Displayed && !title.Equals(original)));
    }

    public string CurrentName => Visible(By.Id("category-name")).GetDomProperty("value") ?? string.Empty;
    public string CurrentDescription => Visible(By.Id("category-description")).GetDomProperty("value") ?? string.Empty;

    public void OpenEdit(int id)
    {
        OpenList();
        Visible(By.CssSelector($"[data-testid='category-edit-{id}']")).Click();
        Visible(By.Id("category-form"));
    }
}
