using System.Reflection;
using AventStack.ExtentReports;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using ProductManagement.Tests.Helpers;
using ProductManagement.Tests.Pages;

namespace ProductManagement.Tests.Core;

public abstract class BaseTest
{
    private IWebDriver? _driver;
    private ExtentTest? _report;
    private Scenario? _scenario;

    protected IWebDriver Driver => _driver ?? throw new InvalidOperationException("Chrome no está disponible.");



    protected virtual bool UseBrowser => true;

    [SetUp]
    public async Task SetUpScenario()
    {
        var name = TestContext.CurrentContext.Test.MethodName!;
        _scenario = GetType().GetMethod(name)?.GetCustomAttribute<ScenarioCaseAttribute>()?.Describe(name)
            ?? TestData.GetScenario(name);
        _report = ReportManager.StartScenario(_scenario);

        var dataset = TestContext.CurrentContext.Test.Properties.Get("Dataset") as string ?? "Seeded";
        await TestLifecycle.Database.ResetAsync(dataset);

        if (UseBrowser)
        {
            _driver = DriverFactory.Create();
        }
    }

    [TearDown]
    public void FinishScenario()
    {
        var result = TestContext.CurrentContext.Result;
        string? screenshot = null;
        Exception? evidenceError = null;

        try
        {
            if (_driver is not null && _scenario is not null)
            {
                screenshot = ScreenshotHelper.Capture(_driver, _scenario.ScreenshotName);
            }
        }
        catch (Exception exception)
        {
            evidenceError = exception;
            TestContext.Error.WriteLine(exception);
        }
        finally
        {
            try
            {
                _driver?.Dispose();
            }
            catch (Exception exception)
            {
                TestContext.Error.WriteLine(exception);
                evidenceError = evidenceError is null ? exception : new AggregateException(evidenceError, exception);
            }
            finally
            {
                _driver = null;
            }
        }

        if (_report is not null && _scenario is not null)
        {
            ReportManager.FinishScenario(_report, _scenario, result, screenshot, evidenceError);
            _report = null;
            _scenario = null;
        }

        if (evidenceError is not null && result.Outcome.Status != TestStatus.Failed)
        {
            throw new InvalidOperationException("Error al guardar la evidencia o cerrar Chrome.", evidenceError);
        }
    }

    private protected ProductPage SignIn()
    {
        var login = new LoginPage(Driver);
        login.Open();
        login.Submit(TestData.AdminEmail, TestData.AdminPassword);

        var products = new ProductPage(Driver);
        products.WaitForListing();
        return products;
    }

    private protected T InspectPersistedListing<T>(Func<ProductPage, T> inspect) => InNewTab(() =>
    {
        ProductPage.OpenListing(Driver);
        var page = new ProductPage(Driver);
        page.WaitForListing();
        Driver.Navigate().Refresh();
        return inspect(page);
    });

    protected T InNewTab<T>(Func<T> inspect)
    {
        var originalWindow = Driver.CurrentWindowHandle;
        Driver.SwitchTo().NewWindow(WindowType.Tab);

        try
        {
            return inspect();
        }
        finally
        {
            Driver.Close();
            Driver.SwitchTo().Window(originalWindow);
        }
    }
}
