using VyTSystems.Domain.Entities;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Parámetros requeridos para ejecutar la actualización atómica con control de concurrencia optimista.
/// </summary>
public sealed record EdicionSolicitudPersistRequest(
    Guid SolicitudId,
    string VersionConcurrenciaEsperada,
    Guid AreaReceptoraId);
