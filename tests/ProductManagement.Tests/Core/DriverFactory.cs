using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using ProductManagement.Tests.Configuration;

namespace ProductManagement.Tests.Core;

internal static class DriverFactory
{
    public static IWebDriver Create()
    {
        var options = new ChromeOptions();
        options.AddArgument("--window-size=1440,1000");
        options.AddArgument("--lang=es");

        if (TestSettings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        return new ChromeDriver(options);
    }
}
