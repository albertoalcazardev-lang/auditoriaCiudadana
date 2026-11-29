using VyTSystems.Domain.Entities;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Resultado operativo de la transacción de edición de una solicitud.
/// </summary>
public enum EdicionSolicitudEstado
{
    Actualizada = 1,
    NoEncontrada = 2,
    ConflictoConcurrencia = 3,
    AreaReceptoraInvalida = 4,
    PersistenciaNoDisponible = 5
}
