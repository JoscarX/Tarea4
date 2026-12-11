using System.Globalization;
using OpenQA.Selenium;

namespace ProductManagement.Tests.Pages;

internal sealed class DashboardPage(IWebDriver driver) : BrowserPage(driver)
{
    public string EmptyChart => Visible(By.Id("dashboard-chart-empty")).Text;
    public string EmptyMovements => Visible(By.Id("movements-empty")).Text;

    public void Open()
    {
        OpenPath("/Dashboard");
        Visible(By.Id("dashboard-title"));
    }

    public long Metric(string name) =>
        long.Parse(Visible(By.Id($"dashboard-{name}")).Text, CultureInfo.InvariantCulture);

    public long[] ChartValues()
    {
        var script = (IJavaScriptExecutor)Driver;
        WaitUntil(_ => script.ExecuteScript(
            "return Boolean(window.Chart && Chart.getChart('inventory-chart'));") is true);

        var values = (System.Collections.IEnumerable)script.ExecuteScript(
            "return Chart.getChart('inventory-chart').data.datasets[0].data;")!;
        return values.Cast<object>().Select(value => Convert.ToInt64(value, CultureInfo.InvariantCulture)).ToArray();
    }

    public string[] RecentQuantities() =>
        Driver.FindElements(By.CssSelector("[data-testid='movement-quantity']")).Select(item => item.Text).ToArray();
}
