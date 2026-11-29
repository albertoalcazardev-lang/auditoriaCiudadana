using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VyTSystems.API.Contracts.Auth;
using VyTSystems.API.Extensions;
using VyTSystems.API.Filters;
using VyTSystems.API.Orchestrators.Auth;

namespace VyTSystems.API.Controllers;

[ApiController]
[Route("api/auth")]
[NoStore]
public sealed class AuthController(IAuthOrchestrator orchestrator) : ControllerBase
{
    [HttpGet("csrf")]
    [AllowAnonymous]
    [ProducesResponseType<CsrfTokenResponse>(StatusCodes.Status200OK)]
    public IActionResult GetCsrf()
    {
        var response = orchestrator.EmitirCsrf();
        return Ok(response);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await orchestrator.LoginAsync(request, cancellationToken);
        return this.ToLoginActionResult(result);
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType<SessionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var result = await orchestrator.ObtenerSesionAsync(cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost("logout")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var result = await orchestrator.CerrarSesionAsync(cancellationToken);
        return this.ToNoContentResult(result);
    }
}
