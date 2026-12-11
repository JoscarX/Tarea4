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
}
