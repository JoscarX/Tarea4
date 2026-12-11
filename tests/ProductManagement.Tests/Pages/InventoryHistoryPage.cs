using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ProductManagement.Tests.Pages;

internal sealed class InventoryHistoryPage(IWebDriver driver) : BrowserPage(driver)
{
    public string Error => Visible(By.Id("history-from-error")).Text;
    public string Empty => Visible(By.Id("movements-empty")).Text;

    public void Open()
    {
        OpenPath("/Inventory/History");
        Visible(By.Id("movement-history-title"));
    }

    public void Filter(int? product = null, string type = "", string from = "", string to = "")
    {
        new SelectElement(Visible(By.Id("history-product")))
            .SelectByValue(product?.ToString(CultureInfo.InvariantCulture) ?? string.Empty);
        new SelectElement(Visible(By.Id("history-type"))).SelectByValue(type);
        SetDate("history-from", from);
        SetDate("history-to", to);

        var title = By.Id("movement-history-title");
        var original = Visible(title);
        Visible(By.Id("history-submit")).Click();
        WaitUntil(browser => browser.FindElements(title).Any(item => item.Displayed && !item.Equals(original)));
    }

    public string[] Values(string field) =>
        Driver.FindElements(By.CssSelector($"[data-testid='movement-{field}']")).Select(item => item.Text).ToArray();

    private void SetDate(string id, string value) =>
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value = arguments[1];", Visible(By.Id(id)), value);
}
