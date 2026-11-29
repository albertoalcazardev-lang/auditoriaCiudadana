using VyTSystems.Domain.Entities;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Resultado de la lectura de áreas receptoras activas desde el repositorio de consulta.
/// </summary>
public sealed record LecturaAreasReceptorasResult(
    bool Disponible,
    IReadOnlyList<AreaReceptora> Areas);
