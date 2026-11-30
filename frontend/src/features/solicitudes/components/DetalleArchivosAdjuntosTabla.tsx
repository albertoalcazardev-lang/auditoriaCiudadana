import { Fragment } from 'react';
import { AlertCircle, Download, Eye, FolderOpen, RefreshCw } from 'lucide-react';
import {
  formatArchivoTamano,
  formatUtcToMexicoCityDateTime,
  getArchivoTipoBadge,
} from '../hooks/solicitudesDetalleUtils';
import type {
  AdjuntoActionMode,
  AdjuntoInlineErrorState,
  SolicitudArchivoAdjuntoDto,
  SolicitudDetalleDisponibilidadDto,
} from '../types/solicitudes.types';

interface DetalleArchivosAdjuntosTablaProps {
  archivos: SolicitudArchivoAdjuntoDto[];
  disponibilidad: SolicitudDetalleDisponibilidadDto;
  isMobileViewport: boolean;
  adjuntoErrors: Record<string, AdjuntoInlineErrorState>;
  adjuntoBusyId: string | null;
  registerAdjuntoControlRef: (
    adjuntoId: string,
    mode: AdjuntoActionMode,
  ) => (el: HTMLButtonElement | null) => void;
  onAdjuntoAction: (archivo: SolicitudArchivoAdjuntoDto, mode: AdjuntoActionMode) => void;
  onRetryAdjunto: (archivo: SolicitudArchivoAdjuntoDto) => void;
}

export function DetalleArchivosAdjuntosTabla({
  archivos,
  disponibilidad,
  isMobileViewport,
  adjuntoErrors,
  adjuntoBusyId,
  registerAdjuntoControlRef,
  onAdjuntoAction,
  onRetryAdjunto,
}: DetalleArchivosAdjuntosTablaProps) {
  const emptyAdjuntosText = disponibilidad.archivosAdjuntos
    ? 'No hay archivos adjuntos registrados.'
    : 'No hay archivos adjuntos disponibles (fuente documental pendiente de integración).';

  return (
    <section
      className="v07-section"
      aria-labelledby="seccion-adjuntos-titulo"
      data-testid="seccion-adjuntos"
    >
      <div className="v07-section-header">
        <span className="v07-section-accent" aria-hidden="true" />
        <h2 id="seccion-adjuntos-titulo" className="v07-section-title">
          Archivos adjuntos
        </h2>
      </div>

      {archivos.length === 0 ? (
        <div className="v07-section-empty-card" data-testid="adjuntos-empty">
          <span className="v07-card-empty-icon" aria-hidden="true">
            <FolderOpen size={22} />
          </span>
          <p className="v07-card-empty-text">{emptyAdjuntosText}</p>
        </div>
      ) : isMobileViewport ? (
        <div className="v07-attachments-mobile-list" data-testid="adjuntos-mobile-list">
          {archivos.map((archivo) => {
            const badge = getArchivoTipoBadge(archivo.tipo);
            const tamanoFormatted = formatArchivoTamano(
              archivo.tamanoTexto,
              archivo.tamanoBytes,
            );
            const fechaFormatted = formatUtcToMexicoCityDateTime(archivo.fechaCargaUtc);
            const rowError = adjuntoErrors[archivo.id];
            const isBusy = adjuntoBusyId === archivo.id;
            const hasActions = archivo.verUrl !== null || archivo.descargarUrl !== null;

            return (
              <article
                key={archivo.id}
                className="v07-attachment-mobile-card"
                data-testid="adjunto-mobile-card"
              >
                <div className="v07-attachment-mobile-top">
                  <span className={`v07-file-badge is-${badge.variant}`}>{badge.label}</span>
                  <span className="v07-attachment-mobile-size">{tamanoFormatted}</span>
                </div>

                <p className="v07-attachment-mobile-name">{archivo.nombre}</p>

                <div className="v07-attachment-mobile-meta">
                  <span>{`Cargado: ${fechaFormatted}`}</span>
                </div>

                <div className="v07-attachment-mobile-actions">
                  {archivo.verUrl !== null && (
                    <button
                      ref={registerAdjuntoControlRef(archivo.id, 'ver')}
                      type="button"
                      aria-busy={isBusy}
                      className="v07-att-btn is-mobile"
                      title={`Ver ${archivo.nombre}`}
                      onClick={() => onAdjuntoAction(archivo, 'ver')}
                    >
                      <Eye size={15} aria-hidden="true" />
                      <span>Ver</span>
                    </button>
                  )}

                  {archivo.descargarUrl !== null && (
                    <button
                      ref={registerAdjuntoControlRef(archivo.id, 'descargar')}
                      type="button"
                      aria-busy={isBusy}
                      className="v07-att-btn is-mobile"
                      title={`Descargar ${archivo.nombre}`}
                      onClick={() => onAdjuntoAction(archivo, 'descargar')}
                    >
                      <Download size={15} aria-hidden="true" />
                      <span>Descargar</span>
                    </button>
                  )}

                  {!hasActions && <span className="v07-muted-value">No disponible</span>}
                </div>

                {rowError && (
                  <div
                    role="alert"
                    data-testid={`adjunto-error-${archivo.id}`}
                    className="v07-inline-error-strip is-mobile"
                  >
                    <div className="v07-inline-error-content">
                      <AlertCircle size={14} aria-hidden="true" />
                      <span>{rowError.message}</span>
                    </div>
                    {rowError.canRetry && (
                      <button
                        type="button"
                        aria-busy={isBusy}
                        className="v07-inline-retry-btn is-mobile"
                        onClick={() => onRetryAdjunto(archivo)}
                      >
                        <RefreshCw size={13} aria-hidden="true" />
                        <span>Reintentar</span>
                      </button>
                    )}
                  </div>
                )}
              </article>
            );
          })}
        </div>
      ) : (
        <div className="v07-attachments-card">
          <div className="v07-attachments-scroll">
            <table className="v07-attachments-table" data-testid="adjuntos-table">
              <thead>
                <tr>
                  <th scope="col" className="v07-att-col-tipo">
                    Tipo
                  </th>
                  <th scope="col" className="v07-att-col-nombre">
                    Nombre del archivo
                  </th>
                  <th scope="col" className="v07-att-col-tamano">
                    Tamaño
                  </th>
                  <th scope="col" className="v07-att-col-fecha">
                    Fecha de carga
                  </th>
                  <th scope="col" className="v07-att-col-acciones">
                    Acciones
                  </th>
                </tr>
              </thead>
              <tbody>
                {archivos.map((archivo) => {
                  const badge = getArchivoTipoBadge(archivo.tipo);
                  const tamanoFormatted = formatArchivoTamano(
                    archivo.tamanoTexto,
                    archivo.tamanoBytes,
                  );
                  const fechaFormatted = formatUtcToMexicoCityDateTime(archivo.fechaCargaUtc);
                  const rowError = adjuntoErrors[archivo.id];
                  const isBusy = adjuntoBusyId === archivo.id;
                  const hasActions = archivo.verUrl !== null || archivo.descargarUrl !== null;

                  return (
                    <Fragment key={archivo.id}>
                      <tr
                        data-testid={`adjunto-row-${archivo.id}`}
                        className={rowError ? 'has-row-error' : undefined}
                      >
                        <td className="v07-att-col-tipo">
                          <span className={`v07-file-badge is-${badge.variant}`}>
                            {badge.label}
                          </span>
                        </td>
                        <td className="v07-att-col-nombre">
                          <span className="v07-att-filename">{archivo.nombre}</span>
                        </td>
                        <td className="v07-att-col-tamano">{tamanoFormatted}</td>
                        <td className="v07-att-col-fecha">{fechaFormatted}</td>
                        <td className="v07-att-col-acciones">
                          <div className="v07-att-actions-group">
                            {archivo.verUrl !== null && (
                              <button
                                ref={registerAdjuntoControlRef(archivo.id, 'ver')}
                                type="button"
                                aria-busy={isBusy}
                                className="v07-att-btn"
                                title={`Ver ${archivo.nombre}`}
                                onClick={() => onAdjuntoAction(archivo, 'ver')}
                              >
                                <Eye size={14} aria-hidden="true" />
                                <span>Ver</span>
                              </button>
                            )}

                            {archivo.descargarUrl !== null && (
                              <button
                                ref={registerAdjuntoControlRef(archivo.id, 'descargar')}
                                type="button"
                                aria-busy={isBusy}
                                className="v07-att-btn"
                                title={`Descargar ${archivo.nombre}`}
                                onClick={() => onAdjuntoAction(archivo, 'descargar')}
                              >
                                <Download size={14} aria-hidden="true" />
                                <span>Descargar</span>
                              </button>
                            )}

                            {!hasActions && (
                              <span className="v07-muted-value">No disponible</span>
                            )}
                          </div>
                        </td>
                      </tr>

                      {rowError && (
                        <tr
                          className="v07-attachment-error-row"
                          data-testid={`adjunto-error-${archivo.id}`}
                        >
                          <td colSpan={5}>
                            <div role="alert" className="v07-inline-error-strip">
                              <div className="v07-inline-error-content">
                                <AlertCircle size={14} aria-hidden="true" />
                                <span>{rowError.message}</span>
                              </div>
                              {rowError.canRetry && (
                                <button
                                  type="button"
                                  aria-busy={isBusy}
                                  className="v07-inline-retry-btn"
                                  onClick={() => onRetryAdjunto(archivo)}
                                >
                                  <RefreshCw size={12} aria-hidden="true" />
                                  <span>Reintentar</span>
                                </button>
                              )}
                            </div>
                          </td>
                        </tr>
                      )}
                    </Fragment>
                  );
                })}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </section>
  );
}
