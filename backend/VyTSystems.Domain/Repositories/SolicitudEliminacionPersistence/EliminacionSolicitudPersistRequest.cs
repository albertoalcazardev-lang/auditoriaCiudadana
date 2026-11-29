namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Parámetros requeridos para ejecutar la eliminación física controlada de una solicitud bajo concurrencia optimista.
/// </summary>
public sealed record EliminacionSolicitudPersistRequest(
    Guid SolicitudId,
    string VersionConcurrenciaEsperada,
    DateTime EliminadoEnUtc);
