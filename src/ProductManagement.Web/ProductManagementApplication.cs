using System.Globalization;
using System.Net;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using ProductManagement.Web.Models;
using ProductManagement.Web.Services;
using ProductManagement.Web.Services.Interfaces;

namespace ProductManagement.Web;

public static class ProductManagementApplication
{
    public static WebApplication Build(WebApplicationOptions options)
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
        builder.Services.AddSingleton<ProductService>();
        builder.Services.AddSingleton<IProductService>(services => services.GetRequiredService<ProductService>());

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

        if (app.Environment.IsEnvironment("Testing"))
        {
            app.MapPost("/testing/products/reset", ResetProducts);
        }

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Product}/{action=Index}/{id?}");

        return app;
    }

    private static IResult ResetProducts(HttpContext context, string? dataset, ProductService products)
    {
        var address = context.Connection.RemoteIpAddress;

        if (address is null || !IPAddress.IsLoopback(address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address))
        {
            return Results.NotFound();
        }

        if (!Enum.TryParse<ProductDataset>(dataset, ignoreCase: false, out var parsed)
            || parsed.ToString() != dataset)
        {
            return Results.BadRequest();
        }

        products.Reset(parsed);
        return Results.NoContent();
    }
}
