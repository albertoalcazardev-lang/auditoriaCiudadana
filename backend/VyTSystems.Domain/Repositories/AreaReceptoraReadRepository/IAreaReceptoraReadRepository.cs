using VyTSystems.Domain.Entities;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Contrato de solo lectura para obtener las áreas receptoras activas ordenadas para catálogos.
/// </summary>
public interface IAreaReceptoraReadRepository
{
    Task<LecturaAreasReceptorasResult> ListarActivasAsync(CancellationToken cancellationToken = default);
}
