namespace ProductManagement.Tests.Helpers;

internal sealed record Scenario(
    string Id,
    string Story,
    string Type,
    string Description,
    string Expected,
    string Observed,
    string ScreenshotName);
