using Microsoft.AspNetCore.Builder;
using NUnit.Framework;
using ProductManagement.Tests.Configuration;
using ProductManagement.Tests.Helpers;
using ProductManagement.Web;

[assembly: LevelOfParallelism(1)]
[assembly: NonParallelizable]

[SetUpFixture]
public class TestLifecycle
{
    private WebApplication? _application;

    [OneTimeSetUp]
    public async Task StartSuite()
    {
        ReportManager.Initialize();

        if (TestSettings.ExternalBaseUrl is { } externalUrl)
        {
            TestSettings.BaseUrl = externalUrl;
            return;
        }

        _application = ProductManagementApplication.Build(new WebApplicationOptions
        {
            ApplicationName = typeof(ProductManagementApplication).Assembly.GetName().Name,
            EnvironmentName = "Testing",
            ContentRootPath = Path.Combine(TestSettings.SolutionDirectory, "src", "ProductManagement.Web")
        });

        _application.Urls.Add("http://127.0.0.1:0");
        await _application.StartAsync();
        TestSettings.BaseUrl = new Uri(_application.Urls.Single());
    }

    [OneTimeTearDown]
    public async Task FinishSuite()
    {
        try
        {
            if (_application is not null)
            {
                try
                {
                    await _application.StopAsync();
                }
                finally
                {
                    await _application.DisposeAsync();
                }
            }
        }
        finally
        {
            ReportManager.Complete();
        }
    }
}
