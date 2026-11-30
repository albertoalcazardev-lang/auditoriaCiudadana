using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VyTSystems.API.Contracts.Solicitudes;
using VyTSystems.API.Contracts.Solicitudes.Detalle;
using VyTSystems.API.Extensions;
using VyTSystems.API.Filters;
using VyTSystems.API.Orchestrators.Solicitudes;

namespace VyTSystems.API.Controllers;

[ApiController]
[Route("api/solicitudes")]
[Authorize(Roles = "Administrador")]
[NoStore]
public sealed class SolicitudesController(ISolicitudesOrchestrator orchestrator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<ListadoSolicitudesResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Listar(
        [FromQuery] ListarSolicitudesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await orchestrator.ListarAsync(request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("catalogos")]
    [ProducesResponseType<SolicitudesCatalogosResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ObtenerCatalogos(CancellationToken cancellationToken)
    {
        var result = await orchestrator.ObtenerCatalogosAsync(cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("detalle")]
    [ProducesResponseType<SolicitudDetalleResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ObtenerDetalle(
        [FromQuery] string? folio,
        CancellationToken cancellationToken)
    {
        var result = await orchestrator.ObtenerDetalleAsync(folio, cancellationToken);
        return this.ToActionResultWithETag(result);
    }

    [HttpGet("edicion")]
    [ProducesResponseType<SolicitudEdicionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ObtenerParaEdicion(
        [FromQuery] string? folio,
        CancellationToken cancellationToken)
    {
        var result = await orchestrator.ObtenerParaEdicionAsync(folio, cancellationToken);
        return this.ToActionResultWithETag(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ProducesResponseType<CrearSolicitudResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<CrearSolicitudResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Crear(
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        [FromBody] CrearSolicitudRequest request,
        CancellationToken cancellationToken)
    {
        var result = await orchestrator.CrearAsync(request, idempotencyKey, cancellationToken);
        return this.ToCreatedOrOkResult(result);
    }

    [HttpPut("{id}")]
    [ValidateAntiForgeryToken]
    [ProducesResponseType<SolicitudEdicionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Actualizar(
        [FromRoute] string? id,
        [FromBody] ActualizarSolicitudRequest request,
        CancellationToken cancellationToken)
    {
        var result = await orchestrator.ActualizarAsync(id, request, cancellationToken);
        return this.ToActionResultWithETag(result);
    }

    [HttpDelete("{id}")]
    [ValidateAntiForgeryToken]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status412PreconditionFailed)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status428PreconditionRequired)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Eliminar(
        [FromRoute] string? id,
        CancellationToken cancellationToken)
    {
        var result = await orchestrator.EliminarAsync(id, cancellationToken);
        return this.ToNoContentResult(result);
    }
}
