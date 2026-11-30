namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Contrato de solo lectura para recuperar la proyección de detalle administrativo de una solicitud por su folio normalizado.
/// </summary>
public interface ISolicitudDetalleReadRepository
{
    Task<LecturaSolicitudDetalleOutcome> ObtenerPorFolioNormalizadoAsync(
        string folioNormalizado,
        CancellationToken cancellationToken = default);
}
