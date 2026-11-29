using VyTSystems.Domain.Entities;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Contrato de solo lectura para recuperar una solicitud editable por su folio normalizado.
/// </summary>
public interface ISolicitudEdicionReadRepository
{
    Task<LecturaSolicitudEdicionOutcome> ObtenerPorFolioNormalizadoAsync(
        string folioNormalizado,
        CancellationToken cancellationToken = default);
}
