using MediatR;
using VyTSystems.Application.Common.Results;

namespace VyTSystems.Application.Solicitudes.ObtenerDetalle;

/// <summary>
/// Consulta CQRS para recuperar el detalle administrativo de una solicitud por su folio junto con su versión de concurrencia vigente.
/// </summary>
public sealed record ObtenerDetalleSolicitudQuery(string? Folio)
    : IRequest<Result<ObtenerDetalleSolicitudResult>>;
