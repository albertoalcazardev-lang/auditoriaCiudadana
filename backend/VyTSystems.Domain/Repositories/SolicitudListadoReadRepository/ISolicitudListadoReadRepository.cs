using VyTSystems.Domain.Enums;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Contrato de solo lectura para consultar de forma paginada, filtrada y ordenada el listado de solicitudes.
/// </summary>
public interface ISolicitudListadoReadRepository
{
    Task<LecturaSolicitudesListadoOutcome> ListarAsync(
        FiltroSolicitudesListado filtro,
        CancellationToken cancellationToken = default);
}
