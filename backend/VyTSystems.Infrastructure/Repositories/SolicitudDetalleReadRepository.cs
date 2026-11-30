using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VyTSystems.Domain.Repositories;
using VyTSystems.Infrastructure.Persistence;

namespace VyTSystems.Infrastructure.Repositories;

/// <summary>
/// Repositorio de solo lectura proyectado sobre MySQL 8.4 para recuperar el detalle administrativo de una solicitud por folio normalizado.
/// </summary>
internal sealed class SolicitudDetalleReadRepository(
    VyTSystemsDbContext dbContext,
    ILogger<SolicitudDetalleReadRepository> logger) : ISolicitudDetalleReadRepository
{
    public async Task<LecturaSolicitudDetalleOutcome> ObtenerPorFolioNormalizadoAsync(
        string folioNormalizado,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var fila = await dbContext.Solicitudes
                .AsNoTracking()
                .Where(s => s.FolioNormalizado == folioNormalizado)
                .Select(s => new
                {
                    s.Id,
                    s.Folio,
                    s.EsFolioAutomatico,
                    s.FechaEntrega,
                    s.HoraEntrega,
                    s.AreaReceptoraId,
                    AreaReceptoraNombre = s.AreaReceptora!.Nombre,
                    s.Asunto,
                    s.MedioEntrega,
                    s.EstatusEntrega,
                    s.TipoSolicitud,
                    s.TipoEvidencia,
                    s.TieneAcuse,
                    s.TipoAcuse,
                    s.FechaVencimiento,
                    s.CreadoEnUtc,
                    VersionConcurrencia = EF.Property<string>(s, "ConcurrencyToken")
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (fila is null)
            {
                return LecturaSolicitudDetalleOutcome.NoEncontrada();
            }

            return LecturaSolicitudDetalleOutcome.Encontrada(new SolicitudDetalleProyeccion(
                fila.Id,
                fila.Folio,
                fila.EsFolioAutomatico,
                fila.FechaEntrega,
                fila.HoraEntrega,
                fila.AreaReceptoraId,
                fila.AreaReceptoraNombre,
                fila.Asunto,
                fila.MedioEntrega,
                fila.EstatusEntrega,
                fila.TipoSolicitud,
                fila.TipoEvidencia,
                fila.TieneAcuse,
                fila.TipoAcuse,
                fila.FechaVencimiento,
                DateTime.SpecifyKind(fila.CreadoEnUtc, DateTimeKind.Utc),
                fila.VersionConcurrencia));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex) when (PersistenceExceptionClassifier.EsFalloDisponibilidadORed(ex))
        {
            var cause = ex.GetBaseException();
            var mysqlNumber = PersistenceExceptionClassifier.ObtenerMySqlException(ex)?.Number;
            logger.LogError(
                "Error de disponibilidad al consultar detalle de solicitud: {Tipo}, código {Codigo}.",
                cause.GetType().Name,
                mysqlNumber);
            return LecturaSolicitudDetalleOutcome.PersistenciaNoDisponible();
        }
    }
}
