import { useMemo } from 'react';
import { History, MessageSquare, MessageSquareOff } from 'lucide-react';
import { formatIsoToDdMmYyyy } from '../hooks/solicitudesDateUtils';
import {
  formatUtcToMexicoCityDateTime,
  sortHistorialAsc,
} from '../hooks/solicitudesDetalleUtils';
import type {
  SolicitudDetalleDisponibilidadDto,
  SolicitudHistorialEventoDto,
  SolicitudRespuestaDetalleDto,
} from '../types/solicitudes.types';

interface DetalleRespuestaSeguimientoRowProps {
  respuesta: SolicitudRespuestaDetalleDto | null;
  historial: SolicitudHistorialEventoDto[];
  disponibilidad: SolicitudDetalleDisponibilidadDto;
}

function getTimelineDotModifier(
  tipo: SolicitudHistorialEventoDto['tipo'],
): 'registrado' | 'en-curso' | 'completado' {
  if (tipo === 'Completado') return 'completado';
  if (tipo === 'EnCurso') return 'en-curso';
  return 'registrado';
}

export function DetalleRespuestaSeguimientoRow({
  respuesta,
  historial,
  disponibilidad,
}: DetalleRespuestaSeguimientoRowProps) {
  const emptyRespuestaText = disponibilidad.respuesta
    ? 'Aún no hay respuesta registrada.'
    : 'Aún no hay respuesta registrada (fuente de respuestas pendiente de integración).';

  const sortedHistorial = useMemo(() => sortHistorialAsc(historial), [historial]);

  return (
    <section
      className="v07-section"
      aria-labelledby="seccion-respuesta-titulo"
      data-testid="seccion-respuesta"
    >
      <div className="v07-section-header">
        <span className="v07-section-accent" aria-hidden="true" />
        <h2 id="seccion-respuesta-titulo" className="v07-section-title">
          Respuesta
        </h2>
      </div>

      <div className="v07-respuesta-grid">
        {/* Izquierda (5 cols): Datos de respuesta */}
        <article className="v07-card v07-col-5" data-testid="card-datos-respuesta">
          <header className="v07-card-header">
            <span className="v07-card-icon" aria-hidden="true">
              <MessageSquare size={16} />
            </span>
            <h3 className="v07-card-title">Datos de respuesta</h3>
          </header>

          {respuesta ? (
            <dl className="v07-kv-list">
              <div className="v07-kv-item">
                <dt>Fecha de respuesta</dt>
                <dd>
                  {respuesta.fechaRespuesta?.trim()
                    ? formatIsoToDdMmYyyy(respuesta.fechaRespuesta)
                    : 'Sin fecha registrada'}
                </dd>
              </div>
              <div className="v07-kv-item">
                <dt>Resumen</dt>
                <dd>{respuesta.resumen?.trim() || 'Sin resumen registrado'}</dd>
              </div>
              <div className="v07-kv-item">
                <dt>Responsable</dt>
                <dd>{respuesta.responsable?.trim() || 'Sin responsable registrado'}</dd>
              </div>
              <div className="v07-kv-item">
                <dt>Estatus</dt>
                <dd>{respuesta.estatus?.trim() || 'Sin estatus registrado'}</dd>
              </div>
            </dl>
          ) : (
            <div className="v07-card-empty" data-testid="respuesta-empty">
              <span className="v07-card-empty-icon" aria-hidden="true">
                <MessageSquareOff size={22} />
              </span>
              <p className="v07-card-empty-text">{emptyRespuestaText}</p>
            </div>
          )}
        </article>

        {/* Derecha (7 cols): Seguimiento e historial */}
        <article className="v07-card v07-col-7" data-testid="card-seguimiento-historial">
          <header className="v07-card-header">
            <span className="v07-card-icon" aria-hidden="true">
              <History size={16} />
            </span>
            <h3 className="v07-card-title">Seguimiento e historial</h3>
          </header>

          {sortedHistorial.length === 0 ? (
            <p className="v07-observaciones-text is-empty">
              Sin eventos registrados en el seguimiento.
            </p>
          ) : (
            <ol className="v07-timeline" data-testid="historial-timeline">
              {sortedHistorial.map((evento, index) => {
                const isLatest = index === sortedHistorial.length - 1;
                const dotMod = getTimelineDotModifier(evento.tipo);
                const formattedTimestamp = formatUtcToMexicoCityDateTime(evento.ocurridoEnUtc);

                return (
                  <li
                    key={evento.id}
                    className={`v07-timeline-item ${isLatest ? 'is-latest' : ''}`}
                    data-testid="historial-evento-item"
                  >
                    <span
                      className={`v07-timeline-dot is-${dotMod} ${isLatest ? 'is-latest' : ''}`}
                      data-testid="historial-evento-dot"
                      aria-hidden="true"
                    />
                    <div className="v07-timeline-body">
                      <div className="v07-timeline-top">
                        <span className="v07-timeline-title">{evento.titulo}</span>
                        <time
                          dateTime={evento.ocurridoEnUtc}
                          className="v07-timeline-time"
                        >
                          {formattedTimestamp}
                        </time>
                      </div>
                      {evento.detalle && (
                        <p className="v07-timeline-detail">{evento.detalle}</p>
                      )}
                      {evento.actor && (
                        <p className="v07-timeline-actor">{`Actor: ${evento.actor}`}</p>
                      )}
                    </div>
                  </li>
                );
              })}
            </ol>
          )}
        </article>
      </div>
    </section>
  );
}
