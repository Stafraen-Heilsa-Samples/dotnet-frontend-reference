using System.Text.Json;
using System.Text.Json.Serialization;
using Digital.Health.Library.DependencyInjection;
using Directorate.Health.Library.AspMiddleware;
using Directorate.Health.Library.AspRclExtensions.ExceptionHandlers;
using Directorate.Health.Library.AspRclExtensions.Middleware;
using Directorate.Health.Library.AspRlc.Localization;
using Directorate.Health.Library.CoreAuthentication;
using Directorate.Health.Library.HealthChecks;
using Directorate.Health.Library.IslandIsAuthentication;
using Directorate.Health.Library.Prometheus;
using Directorate.Health.Library.Serilog;
using Htmx.TagHelpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Serilog;
using SerilogTracing;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;

namespace Directorate.Health.AuthorizationUI.Clients.AuthorizationWebClient;

/// <summary>
/// Default entry point
/// </summary>
#pragma warning disable S1118
public class Program
#pragma warning restore S1118
{
    /// <summary>
    /// The name of the application
    /// </summary>
    public static readonly string ApplicationName = "AuthorizationWebUI";

    /// <summary>
    /// Main entry point into the application
    /// </summary>
    /// <param name="args"></param>
    /// <returns>The return code to the console</returns>
    public static async Task<int> Main(string[] args)
    {
        // Start with the logger creation, and create a mutable logger instance
        Log.Logger = new LoggerConfiguration()
                     .WriteTo.Console()
                     .Enrich.WithProperty("Application", ApplicationName)
                     .Enrich.WithSpanTimingMilliseconds() // Adds elapsed information to request logging
                     .CreateBootstrapLogger();

        Log.Information("Starting up");

        try
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Configuration
                   .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                   .AddJsonFile("appsettings.override.json", optional: true, reloadOnChange: false) // Override file comes from the Deployment system and contains the values that should be applied in Prod and PreProd
                   .AddEnvironmentVariables();

            // Disable the built in logging that happens in ASP.NET at startup, this produces unstructured logs written directly with writing to console
            builder.Services.Configure<ConsoleLifetimeOptions>(o => { o.SuppressStatusMessages = true; });

            builder.Configuration.AddUserSecrets<Program>();

            // Configure Serialization of JSON data
            builder.Services.ConfigureHttpJsonOptions();

            // Set up the logging format
            builder.AddLoggingConfiguration();

            // Add localization support
            builder.Services.AddLocalization("is", "en");

            // Adding model validation
            builder.Services.AddFluentValidationAutoValidation();

            // Caching middleware, see: https://learn.microsoft.com/en-us/aspnet/core/performance/caching/output
            builder.Services.AddOutputCache();

            // Register all dependencies
            builder.Services.AddServiceRegistries(builder.Configuration);

            builder.Services.AddTracingMiddleware();

            builder.Services.AddMemoryCache();
            builder.Services.AddHttpClient();
            builder.Services.AddHttpContextAccessor();

            // Use Island.is authentication
            builder.Services
                   .AddIslandIsAuthenticationWithTokenExchange(builder.Configuration, ApplicationName)
                   .AddCookieAuthentication(builder.Configuration);

            builder.Services.Configure<CookiePolicyOptions>(options =>
                                                            {
                                                                options.Secure = CookieSecurePolicy.Always;
                                                            });

            // Enforce authentication for all pages unless they have [AllowAnonymous] on them
            builder.Services
                   .AddAuthorizationBuilder()
                   .SetFallbackPolicy(new AuthorizationPolicyBuilder()
                                      .RequireAuthenticatedUser()
                                      .RequireClaim($"Authorized.{ApplicationName}")
                                      .Build());

            // support assets in other environments than just Development, necessary for projects under Pages/
            builder.WebHost.UseWebRoot("wwwroot");
            builder.WebHost.UseStaticWebAssets();

            builder.Services.AddRazorPages()
                   .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
                   .AddDataAnnotationsLocalization();

            // Add the exception handler that supports HTMX
            builder.Services.AddExceptionHandler<HtmxCompatibleExceptionHandler>();

            // Enable the antiforgery header, NOTE: Use default header, remember: headers must NEVER!! start with underscore or have dots in their names!
            //                                if they do then nginx drops those headers as invalid by default (must be explicitly turned off in nginx.conf).
            builder.Services.AddAntiforgery();

            // Connect metric services and checks
            builder.Services
                   .AddPrometheusMetrics()
                   .AddHealthMonitoring();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseRouting();
            app.UseSession();
            app.UseLogging();

            // Add all trace identifiers to the project, NOte this must come after UseSession()!
            app.UseTracingMiddleware();

            app.UseMiddleware<HtmxAuthenticationMiddleware>();

            app.UseOutputCache(); // Enable caching

            // Add health monitoring endpoints
            app.UseHealthMonitoring();

            // Add metrics
            app.UsePrometheusMetrics();

            app.MapStaticAssets();

            app.UseAuthentication()
               .UseAuthorization();

            // Antiforgery token must be included to enable the use of POST/PATCH operations in HTMX,
            // https://github.com/khalidabuhakmeh/Htmx.Net/blob/main/Readme.md#htmx-and-anti-forgery-tokens
            app.MapHtmxAntiforgeryScript();

            // Use Localization
            app.UseLocalization(app.Services);

            app.MapRazorPages()
               .WithStaticAssets();

            app.UseCookiePolicy();

            app.UseHttpsRedirection();

            await app.RunAsync();
            Log.Information("Shutdown complete");
            return 0;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Unhandled exception occurred and the service must be terminated.");
            return 1;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }
}
