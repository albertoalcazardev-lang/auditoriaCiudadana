namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Estado operativo de la lectura de detalle administrativo de una solicitud.
/// </summary>
public enum LecturaSolicitudDetalleEstado
{
    Encontrada = 1,
    NoEncontrada = 2,
    PersistenciaNoDisponible = 3
}
