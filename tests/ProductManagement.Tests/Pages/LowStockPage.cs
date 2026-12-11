using OpenQA.Selenium;

namespace ProductManagement.Tests.Pages;

internal sealed class LowStockPage(IWebDriver driver) : BrowserPage(driver)
{
    public string Empty => Visible(By.Id("low-stock-empty")).Text;

    public void Open()
    {
        OpenPath("/Inventory/LowStock");
        Visible(By.Id("low-stock-title"));
    }

    public string[] Values(string field) =>
        Driver.FindElements(By.CssSelector($"[data-testid='low-stock-{field}']")).Select(item => item.Text).ToArray();

    public string Value(int id, string field) =>
        Visible(By.CssSelector($"[data-testid='low-stock-row-{id}'] [data-testid='low-stock-{field}']")).Text;
}
