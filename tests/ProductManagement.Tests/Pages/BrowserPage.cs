using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ProductManagement.Tests.Configuration;

namespace ProductManagement.Tests.Pages;

internal abstract class BrowserPage(IWebDriver driver)
{
    protected IWebDriver Driver { get; } = driver;

    protected IWebElement Visible(By locator)
    {
        var wait = new WebDriverWait(Driver, TestSettings.WaitTimeout);
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));

        return wait.Until(browser => browser.FindElements(locator).FirstOrDefault(element => element.Displayed))!;
    }

    protected void WaitUntil(Func<IWebDriver, bool> condition)
    {
        var wait = new WebDriverWait(Driver, TestSettings.WaitTimeout);
        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
        wait.Until(condition);
    }

    protected void Fill(string id, string value)
    {
        var input = Visible(By.Id(id));
        input.Clear();

        if (value.Length > 0)
        {
            input.SendKeys(value);
        }
    }

    protected void OpenPath(string path)
    {
        Driver.Navigate().GoToUrl(new Uri(TestSettings.BaseUrl, path));
    }
}
