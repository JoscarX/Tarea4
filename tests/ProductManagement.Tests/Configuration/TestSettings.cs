namespace ProductManagement.Tests.Configuration;

internal static class TestSettings
{
    public static Uri? ExternalBaseUrl { get; } =
        Environment.GetEnvironmentVariable("PRODUCT_MANAGEMENT_BASE_URL") is { Length: > 0 } url
            ? new Uri(url, UriKind.Absolute)
            : null;

    public static Uri BaseUrl { get; set; } = null!;

    public static bool Headless { get; } =
        bool.TryParse(Environment.GetEnvironmentVariable("PRODUCT_MANAGEMENT_HEADLESS"), out var value) && value;

    public static TimeSpan WaitTimeout { get; } = TimeSpan.FromSeconds(10);

    public static string SolutionDirectory { get; } = FindSolutionDirectory();

    public static string ResultsDirectory { get; } = Path.Combine(SolutionDirectory, "TestResults");

    private static string FindSolutionDirectory()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory);
             directory is not null;
             directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "ProductManagement.sln")))
            {
                return directory.FullName;
            }
        }

        throw new DirectoryNotFoundException("No se encontró la raíz de ProductManagement.sln.");
    }
}
