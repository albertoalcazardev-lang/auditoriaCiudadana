using VyTSystems.Domain.Entities;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Datos normalizados requeridos por la capa de persistencia para registrar una solicitud de forma idempotente y transaccional.
/// </summary>
public sealed record RegistroSolicitudPersistRequest(
    string CreadoPorUsuarioId,
    string IdempotencyKey,
    string IdempotencyPayloadHash,
    bool GenerarFolioAutomatico,
    string? FolioManual,
    Guid AreaReceptoraId,
    int AnioFolioAutomatico);
