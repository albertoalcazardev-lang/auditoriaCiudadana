using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using VyTSystems.API.Contracts.Auth;
using VyTSystems.IntegrationTests.Fixtures;

namespace VyTSystems.IntegrationTests.Api;

public sealed class SessionPipelineTests
{
    [Fact]
    public async Task MeYCerrarSesion_UsanLaCookieYExigenCsrf()
    {
        // La consulta y el cierre trabajan con el ticket; no requieren una conexión a Identity.
        await using var app = new VyTSystemsWebAppFactory("Server=localhost;Database=unused;");
        using var client = app.CreateDefaultClient(new Uri("https://localhost"));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);

        var scheme = IdentityConstants.ApplicationScheme;
        var options = app.Services.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>().Get(scheme);
        var principal = new ClaimsPrincipal(new ClaimsIdentity([
            new Claim(ClaimTypes.NameIdentifier, "id-prueba"),
            new Claim(ClaimTypes.Name, "consulta-prueba"),
            new Claim(ClaimTypes.Role, "Consulta")
        ], scheme));
        var now = DateTimeOffset.UtcNow;
        var ticket = new AuthenticationTicket(principal, new AuthenticationProperties
        {
            IssuedUtc = now, ExpiresUtc = now.AddMinutes(5)
        }, scheme);
        var cookie = $"{options.Cookie.Name}={options.TicketDataFormat.Protect(ticket)}";
        client.DefaultRequestHeaders.Add("Cookie", cookie);

        var me = await client.GetFromJsonAsync<SessionResponse>("/api/auth/me");
        Assert.Equal("id-prueba", me!.UserId);
        Assert.Equal("consulta-prueba", me.UserName);
        Assert.Equal("Consulta", Assert.Single(me.Roles));
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsync("/api/auth/logout", null)).StatusCode);

        var csrfResponse = await client.GetAsync("/api/auth/csrf");
        csrfResponse.EnsureSuccessStatusCode();
        var token = await csrfResponse.Content.ReadFromJsonAsync<JsonElement>();
        var csrfCookie = csrfResponse.Headers.GetValues("Set-Cookie").Single(v => v.StartsWith("__Host-VyTSystems.Csrf=")).Split(';')[0];
        client.DefaultRequestHeaders.Remove("Cookie");
        client.DefaultRequestHeaders.Add("Cookie", $"{cookie}; {csrfCookie}");
        client.DefaultRequestHeaders.Add("X-CSRF-TOKEN", token.GetProperty("requestToken").GetString());
        var logout = await client.PostAsync("/api/auth/logout", null);
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Contains(logout.Headers.GetValues("Set-Cookie"), value => value.StartsWith($"{options.Cookie.Name}=;", StringComparison.Ordinal));
    }
}
