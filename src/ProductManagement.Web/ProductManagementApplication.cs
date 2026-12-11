using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using ProductManagement.Web.Models;
using ProductManagement.Web.Data;
using ProductManagement.Web.Services;
using ProductManagement.Web.Services.Interfaces;

namespace ProductManagement.Web;

public static class ProductManagementApplication
{
    public static WebApplication Build(WebApplicationOptions options, string? databaseConnection = null)
    {
        var builder = WebApplication.CreateBuilder(options);
        var urls = Environment.GetEnvironmentVariable("ASPNETCORE_URLS");

        if (!string.IsNullOrWhiteSpace(urls))
        {
            builder.WebHost.UseUrls(urls);
        }

        builder.Services.AddControllersWithViews(options =>
        {
            var messages = options.ModelBindingMessageProvider;
            messages.SetAttemptedValueIsInvalidAccessor((_, field) => $"Introduce un valor válido para {field}.");
            messages.SetValueMustBeANumberAccessor(field => $"Introduce un número válido para {field}.");
            messages.SetValueMustNotBeNullAccessor(_ => "Introduce un valor.");
        }).AddViewOptions(options => options.HtmlHelperOptions.ClientValidationEnabled = false);

        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options => options.LoginPath = "/Auth/Login");
        builder.Services.AddAuthorization();

        builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
        builder.Services.AddSingleton<IAuthService, AuthService>();
        var connection = databaseConnection ?? builder.Configuration.GetConnectionString("Inventory")
            ?? throw new InvalidOperationException("Falta ConnectionStrings:Inventory.");
        builder.Services.AddDbContext<InventoryDbContext>(options => options.UseSqlServer(connection));
        builder.Services.AddScoped<IProductService, ProductService>();
        builder.Services.AddScoped<CategoryService>();
        builder.Services.AddScoped<SupplierService>();
        builder.Services.AddScoped<InventoryService>();
        builder.Services.AddScoped<DashboardService>();
        builder.Services.AddSingleton(TimeProvider.System);

        var app = builder.Build();
        var spanish = CultureInfo.GetCultureInfo("es-CL");

        app.UseRequestLocalization(new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture(CultureInfo.InvariantCulture, spanish),
            SupportedCultures = [CultureInfo.InvariantCulture],
            SupportedUICultures = [spanish],
            RequestCultureProviders = []
        });

        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Product}/{action=Index}/{id?}");

        return app;
    }
}
