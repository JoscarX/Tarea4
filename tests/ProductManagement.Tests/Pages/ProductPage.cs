using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ProductManagement.Tests.Helpers;

namespace ProductManagement.Tests.Pages;

internal sealed class ProductPage(IWebDriver driver) : BrowserPage(driver)
{
    private static readonly CultureInfo DisplayCulture = CultureInfo.GetCultureInfo("es-CL");
    private static readonly By RowLocator = By.CssSelector("#products-table [data-testid^='product-row-']");

    public string Heading => Visible(By.Id("products-title")).Text;

    public bool CanLogout => Driver.FindElements(By.Id("btn-logout")).Any(element => element.Displayed);

    public string Success => Visible(By.Id("success-message")).Text;

    public bool HasSuccess => Driver.FindElements(By.Id("success-message")).Any(element => element.Displayed);

    public string EmptyState => Visible(By.Id("empty-state")).Text;

    public string SelectedForDeletion => Visible(By.Id("delete-product-name")).Text;

    public int NameLength => ReadField("product-name").Length;

    public string SearchTerm => ReadField("product-search");

    public static void OpenListing(IWebDriver driver)
    {
        var page = new ProductPage(driver);
        page.OpenPath("/Product/Index");
    }

    public void WaitForListing()
    {
        Visible(By.Id("products-title"));
    }

    public void OpenCreate()
    {
        Visible(By.Id("btn-new-product")).Click();
        new SelectElement(Visible(By.Id("product-category"))).SelectByText("General");
        Visible(By.Id("product-form"));
    }

    public string[] CategoryOptions => new SelectElement(Visible(By.Id("product-category"))).Options
        .Select(option => option.Text).ToArray();

    public void ChooseCategory(string name) =>
        new SelectElement(Visible(By.Id("product-category"))).SelectByText(name);

    public string ReadCategory(string name)
    {
        WaitForListing();
        return Cell(Driver.FindElements(RowLocator).Single(row => Cell(row, "name") == name), "category");
    }

    public void OpenEdit(int id)
    {
        Visible(By.CssSelector($"[data-testid='product-edit-{id}']")).Click();
        Visible(By.Id("product-form"));
    }

    public void FillProduct(ProductInput product)
    {
        Fill("product-name", product.Name);
        Fill("product-description", product.Description);
        Fill("product-price", product.Price.ToString(CultureInfo.InvariantCulture));
        if (Visible(By.Id("product-stock")).GetDomAttribute("readonly") is null)
        {
            Fill("product-stock", product.Stock.ToString(CultureInfo.InvariantCulture));
        }
    }

    public void Save()
    {
        Visible(By.Id("btn-save-product")).Click();
    }

    public string ValidationMessage(string field) => Visible(By.Id($"product-{field}-error")).Text;

    public ProductInput ReadForm() => new(
        ReadField("product-name"),
        ReadField("product-description"),
        decimal.Parse(ReadField("product-price"), CultureInfo.InvariantCulture),
        int.Parse(ReadField("product-stock"), CultureInfo.InvariantCulture));

    public void Search(string term)
    {
        Fill("product-search", term);
        SubmitListingAction("btn-search");
    }

    public string[] ProductNames()
    {
        WaitForListing();

        return Driver.FindElements(RowLocator)
            .Select(row => Cell(row, "name"))
            .ToArray();
    }

    public ProductInput ReadProduct(string name)
    {
        WaitForListing();
        var row = Driver.FindElements(RowLocator).Single(element => Cell(element, "name") == name);

        return new ProductInput(
            Cell(row, "name"),
            Cell(row, "description"),
            decimal.Parse(Cell(row, "price"), DisplayCulture),
            int.Parse(Cell(row, "stock"), CultureInfo.InvariantCulture));
    }

    public void OpenDelete(int id)
    {
        Visible(By.CssSelector($"[data-testid='product-delete-{id}']")).Click();
        Visible(By.Id("delete-modal"));
    }

    public void ConfirmDelete()
    {
        SubmitListingAction("btn-confirm-delete");
    }

    public void CancelDelete()
    {
        Visible(By.Id("btn-cancel-delete")).Click();
        WaitUntil(browser => browser.FindElements(By.Id("delete-modal")).All(modal => !modal.Displayed));
    }

    private void SubmitListingAction(string buttonId)
    {
        var listingTitle = By.Id("products-title");
        var previousTitle = Visible(listingTitle);
        Visible(By.Id(buttonId)).Click();
        WaitUntil(browser => browser.FindElements(listingTitle)
            .Any(title => title.Displayed && !title.Equals(previousTitle)));
    }


    private string ReadField(string id) => Visible(By.Id(id)).GetDomProperty("value") ?? string.Empty;

    private static string Cell(IWebElement row, string field) =>
        row.FindElement(By.CssSelector($"[data-testid='product-{field}']")).Text;

    public void SetMinimumStock(int minimum) =>
        Fill("product-minimum", minimum.ToString(CultureInfo.InvariantCulture));
}
