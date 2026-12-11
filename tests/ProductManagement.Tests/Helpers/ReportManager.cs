using System.Diagnostics;
using System.Net;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using ProductManagement.Tests.Configuration;

namespace ProductManagement.Tests.Helpers;

internal static class ReportManager
{
    private static readonly Stopwatch Duration = new();
    private static ExtentReports _report = null!;
    private static int _passed;
    private static int _failed;
    private static int _skipped;

    public static void Initialize()
    {
        Directory.CreateDirectory(TestSettings.ResultsDirectory);

        var spark = new ExtentSparkReporter(Path.Combine(TestSettings.ResultsDirectory, "Report.html"));
        spark.Config.DocumentTitle = "ProductManagement | Resultados de Selenium";
        spark.Config.ReportName = "ProductManagement";

        _report = new ExtentReports();
        _report.AttachReporter(spark);
        _report.AddSystemInfo("Proyecto", "ProductManagement");
        _report.AddSystemInfo("Versión", "v2.0.0");
        _report.AddSystemInfo("Fecha de ejecución", DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"));
        _passed = _failed = _skipped = 0;
        Duration.Restart();
    }

    public static ExtentTest StartScenario(Scenario scenario)
    {
        var test = _report.CreateTest($"{scenario.Id} · {scenario.Description}");
        test.AssignCategory(scenario.Story);
        test.Info($"Historia de usuario · {scenario.Story}");
        test.Info($"Tipo de escenario · {scenario.Type}");
        test.Info($"Resultado esperado · {scenario.Expected}");
        return test;
    }

    public static void FinishScenario(
        ExtentTest test, Scenario scenario, TestContext.ResultAdapter result, string? screenshot, Exception? evidenceError)
    {
        if (screenshot is not null)
        {
            test.AddScreenCaptureFromPath(screenshot, scenario.Id);
        }

        var status = result.Outcome.Status;

        if (status == TestStatus.Failed || evidenceError is not null)
        {
            _failed++;
            test.Fail($"Resultado obtenido · {FormatError(result.Message ?? evidenceError?.Message)}");

            if (!string.IsNullOrWhiteSpace(result.StackTrace))
            {
                test.Info(FormatError(result.StackTrace));
            }

            if (evidenceError is not null)
            {
                test.Info(FormatError(evidenceError.ToString()));
            }

            return;
        }

        if (status == TestStatus.Passed)
        {
            _passed++;
            test.Pass($"Resultado obtenido · {scenario.Observed}");
            return;
        }

        _skipped++;
        test.Skip($"Resultado obtenido · {FormatError(result.Message ?? result.Outcome.ToString())}");
    }

    public static void Complete()
    {
        Duration.Stop();
        _report.AddSystemInfo("Total de pruebas", (_passed + _failed + _skipped).ToString());
        _report.AddSystemInfo("Aprobadas", _passed.ToString());
        _report.AddSystemInfo("Fallidas", _failed.ToString());
        _report.AddSystemInfo("Omitidas", _skipped.ToString());
        _report.AddSystemInfo("Duración de ejecución", Duration.Elapsed.ToString(@"hh\:mm\:ss\.fff"));
        _report.Flush();
    }

    private static string FormatError(string? message) =>
        WebUtility.HtmlEncode(message)?.ReplaceLineEndings("<br>") ?? "Sin mensaje de NUnit.";
}
