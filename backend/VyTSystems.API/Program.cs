using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VyTSystems.Application.Abstractions.Authentication;
using VyTSystems.API.Extensions;
using VyTSystems.API.Middleware;
using VyTSystems.API.Services.Authentication;
using VyTSystems.Application;
using VyTSystems.Infrastructure;
using VyTSystems.Infrastructure.Seed;

var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsDevelopment() && string.IsNullOrEmpty(builder.Configuration["urls"]))
{
    builder.WebHost.UseUrls("https://localhost:7080", "http://localhost:5080");
}

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// El filtro MVC ValidateAntiForgeryToken se registra con los servicios de MVC ViewFeatures.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options => options.AllowInputFormatterExceptionMessages = false);
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.SuppressReadingTokenFromFormBody = true;
    options.Cookie.Name = "__Host-VyTSystems.Csrf";
    options.Cookie.Path = "/";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});
builder.Services.AddSp1OpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddConfiguredCors(builder.Configuration);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "__Host-VyTSystems.Auth";
    options.Cookie.Path = "/";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.Events.OnRedirectToLogin = context =>
        EscribirProblemaAuthAsync(
            context,
            StatusCodes.Status401Unauthorized,
            "No autenticado",
            "Debes iniciar sesión para acceder a este recurso.",
            "Auth.Unauthenticated",
            () => context.Response.Redirect(context.RedirectUri));
    options.Events.OnRedirectToAccessDenied = context =>
        EscribirProblemaAuthAsync(
            context,
            StatusCodes.Status403Forbidden,
            "Acceso denegado",
            "No cuentas con permisos para realizar esta acción.",
            "Auth.Forbidden",
            () => context.Response.Redirect(context.RedirectUri));
});
builder.Services.AddAuthorization();
builder.Services.AddScoped<IAuthenticatedSessionService, AuthenticatedSessionService>();
builder.Services.AddApiLayer();

var app = builder.Build();

await app.Services.InitializeDatabaseAsync();

app.UseForwardedHeaders();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCors(CorsExtensions.FrontendPolicyName);
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/healthz", () => Results.Ok(new { status = "ok" })).AllowAnonymous();
app.MapControllers();
app.MapFallbackToFile("/admin/solicitudes/{*folio}", "index.html");
foreach (var route in new[] { "/", "/admin/{*path:nonfile}", "/consulta/{*path:nonfile}", "/registro" })
{
    app.MapFallbackToFile(route, "index.html");
}

app.Run();

static Task EscribirProblemaAuthAsync(
    RedirectContext<CookieAuthenticationOptions> context,
    int statusCode,
    string title,
    string detail,
    string code,
    Action fallbackRedirect)
{
    if (!context.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase))
    {
        fallbackRedirect();
        return Task.CompletedTask;
    }

    context.Response.StatusCode = statusCode;
    context.Response.Headers.CacheControl = "no-cache, no-store";

    var problem = new ProblemDetails
    {
        Status = statusCode,
        Title = title,
        Detail = detail,
        Instance = context.Request.Path
    };
    problem.Extensions["code"] = code;

    return Results.Problem(problem).ExecuteAsync(context.HttpContext);
}

public partial class Program;
