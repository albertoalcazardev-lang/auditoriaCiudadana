namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Resultado operativo de la transacción de eliminación controlada de una solicitud.
/// </summary>
public enum EliminacionSolicitudEstado
{
    Eliminada = 1,
    NoEncontrada = 2,
    PrecondicionFallida = 3,
    ConflictoIntegridad = 4,
    PersistenciaNoDisponible = 5
}
