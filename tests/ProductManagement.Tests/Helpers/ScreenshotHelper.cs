using OpenQA.Selenium;
using ProductManagement.Tests.Configuration;

namespace ProductManagement.Tests.Helpers;

internal static class ScreenshotHelper
{
    public static string Capture(IWebDriver driver, string filename)
    {
        var directory = Path.Combine(TestSettings.ResultsDirectory, "Screenshots");
        Directory.CreateDirectory(directory);

        ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(Path.Combine(directory, filename));

        return $"Screenshots/{filename}";
    }
}
