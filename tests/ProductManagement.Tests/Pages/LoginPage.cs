using OpenQA.Selenium;

namespace ProductManagement.Tests.Pages;

internal sealed class LoginPage(IWebDriver driver) : BrowserPage(driver)
{
    public string Error => Visible(By.Id("login-error")).Text;

    public bool IsAtLogin =>
        new Uri(Driver.Url).AbsolutePath.Equals("/Auth/Login", StringComparison.OrdinalIgnoreCase);

    public int PasswordLength => (Visible(By.Id("login-password")).GetDomProperty("value") ?? string.Empty).Length;

    public void Open()
    {
        OpenPath("/Auth/Login");
        Visible(By.Id("login-title"));
    }

    public void FillCredentials(string email, string password)
    {
        Fill("login-email", email);
        Fill("login-password", password);
    }

    public void Submit()
    {
        Visible(By.Id("btn-login")).Click();
    }

    public void Submit(string email, string password)
    {
        FillCredentials(email, password);
        Submit();
    }
}
