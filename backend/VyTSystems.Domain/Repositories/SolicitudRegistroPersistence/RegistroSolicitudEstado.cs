using VyTSystems.Domain.Entities;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Resultado operativo de la transacción de registro de una solicitud.
/// </summary>
public enum RegistroSolicitudEstado
{
    Creada = 1,
    RecuperadaPorIdempotencia = 2,
    IdempotenciaConflicto = 3,
    FolioDuplicado = 4,
    AreaReceptoraInvalida = 5,
    PersistenciaNoDisponible = 6,
    IdempotenciaSolicitudEliminada = 7
}
