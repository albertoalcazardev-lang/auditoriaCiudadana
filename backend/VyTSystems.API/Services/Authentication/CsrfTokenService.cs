using Microsoft.AspNetCore.Antiforgery;
using VyTSystems.API.Contracts.Auth;

namespace VyTSystems.API.Services.Authentication;

public sealed class CsrfTokenService(
    IAntiforgery antiforgery,
    IHttpContextAccessor httpContextAccessor) : ICsrfTokenService
{
    public CsrfTokenResponse EmitirToken()
    {
        var context = httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("La emisión del token CSRF requiere una petición HTTP activa.");
        var tokens = antiforgery.GetAndStoreTokens(context);
        return new CsrfTokenResponse(tokens.RequestToken ?? string.Empty);
    }
}
