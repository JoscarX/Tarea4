using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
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
    private bool _reportStarted;

    internal static ProductManagement.Tests.Core.TestDatabase Database { get; private set; } = null!;

    [OneTimeSetUp]
    public async Task StartSuite()
    {
        ReportManager.Initialize();
        _reportStarted = true;
        var webRoot = Path.Combine(TestSettings.SolutionDirectory, "src", "ProductManagement.Web");
        var config = new ConfigurationBuilder().SetBasePath(webRoot).AddJsonFile("appsettings.json").Build();
        var connection = Environment.GetEnvironmentVariable("PRODUCT_MANAGEMENT_TEST_SQL")
            ?? config.GetConnectionString("Inventory")!;
        Database = new(connection);

        await using (var database = Database.Open())
        {
            await database.Database.MigrateAsync();
        }

        _application = ProductManagementApplication.Build(new WebApplicationOptions
        {
            ApplicationName = typeof(ProductManagementApplication).Assembly.GetName().Name,
            EnvironmentName = "Testing",
            ContentRootPath = webRoot
        }, Database.ConnectionString);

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
                await using var app = _application;
                await app.StopAsync();
            }
        }
        finally
        {
            try
            {
                if (Database is not null)
                {
                    await using var database = Database.Open();
                    await database.Database.EnsureDeletedAsync();
                }
            }
            finally
            {
                if (_reportStarted)
                {
                    ReportManager.Complete();
                }
            }
        }
    }
}
