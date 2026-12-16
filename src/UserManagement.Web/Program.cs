using Microsoft.AspNetCore.Mvc.Authorization;
using Serilog;
using UserManagement.Application;
using UserManagement.Infrastructure;
using UserManagement.Infrastructure.Seeding;
using UserManagement.Web.Infrastructure;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    // Composition root: each layer registers its own services.
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // Every page requires a signed-in user unless marked [AllowAnonymous].
    builder.Services.AddControllersWithViews(
        options => options.Filters.Add(new AuthorizeFilter()));

    builder.Services.ConfigureApplicationCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    WebApplication app = builder.Build();

    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseSerilogRequestLogging();
    app.UseRouting();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapStaticAssets();
    app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
        .WithStaticAssets();

    // Integration tests use the "Testing" environment and create their own database.
    if (!app.Environment.IsEnvironment("Testing"))
    {
        await app.Services.SeedDatabaseAsync();
    }

    await app.RunAsync();
}
catch (Exception exception) when (exception is not HostAbortedException)
{
    Log.Fatal(exception, "Application terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}

/// <summary>
/// Application entry point, public so integration tests can use WebApplicationFactory.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public partial class Program
{
}
