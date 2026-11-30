import { useId, useMemo, useState } from 'react';
import { ChevronDown, Scale } from 'lucide-react';
import { formatIsoToDdMmYyyy } from '../hooks/solicitudesDateUtils';
import { sortApelacionesAsc } from '../hooks/solicitudesDetalleUtils';
import type {
  SolicitudAmparoDetalleDto,
  SolicitudDetalleDisponibilidadDto,
} from '../types/solicitudes.types';

interface DetalleAmparoApelacionesSeccionProps {
  amparo: SolicitudAmparoDetalleDto | null;
  disponibilidad: SolicitudDetalleDisponibilidadDto;
}

export function DetalleAmparoApelacionesSeccion({
  amparo,
  disponibilidad,
}: DetalleAmparoApelacionesSeccionProps) {
  const [isExpanded, setIsExpanded] = useState(true);
  const panelId = useId();

  const sortedApelaciones = useMemo(
    () => (amparo ? sortApelacionesAsc(amparo.apelaciones) : []),
    [amparo],
  );

  const emptyAmparoText = disponibilidad.amparo
    ? 'Esta solicitud no tiene amparo registrado.'
    : 'Esta solicitud no tiene amparo registrado (fuente de amparos pendiente de integración).';

  return (
    <section
      className="v07-section"
      aria-labelledby="seccion-amparo-titulo"
      data-testid="seccion-amparo"
    >
      <div className="v07-section-header">
        <span className="v07-section-accent" aria-hidden="true" />
        <h2 id="seccion-amparo-titulo" className="v07-section-title">
          Amparo o Apelaciones
        </h2>
      </div>

      {!amparo ? (
        <div className="v07-section-empty-card" data-testid="amparo-empty">
          <span className="v07-card-empty-icon" aria-hidden="true">
            <Scale size={22} />
          </span>
          <p className="v07-card-empty-text">{emptyAmparoText}</p>
        </div>
      ) : (
        <article className="v07-card" data-testid="amparo-card">
          <header className="v07-card-header">
            <span className="v07-card-icon" aria-hidden="true">
              <Scale size={16} />
            </span>
            <h3 className="v07-card-title">Datos del amparo</h3>
          </header>

          <dl className="v07-amparo-meta-grid">
            <div className="v07-kv-item">
              <dt>Número</dt>
              <dd>{amparo.numero}</dd>
            </div>
            <div className="v07-kv-item">
              <dt>Fecha de presentación</dt>
              <dd>{formatIsoToDdMmYyyy(amparo.fechaPresentacion)}</dd>
            </div>
            <div className="v07-kv-item">
              <dt>Autoridad</dt>
              <dd>{amparo.autoridad}</dd>
            </div>
            <div className="v07-kv-item">
              <dt>Estatus</dt>
              <dd>{amparo.estatus}</dd>
            </div>
            <div className="v07-kv-item v07-amparo-obs">
              <dt>Observaciones</dt>
              <dd>{amparo.observaciones?.trim() || 'Sin observaciones registradas.'}</dd>
            </div>
          </dl>

          <div className="v07-accordion">
            <button
              type="button"
              className="v07-accordion-trigger"
              aria-expanded={isExpanded}
              aria-controls={panelId}
              onClick={() => setIsExpanded((prev) => !prev)}
            >
              <span>{`Apelaciones (${amparo.apelaciones.length})`}</span>
              <ChevronDown
                size={18}
                aria-hidden="true"
                className={`v07-accordion-chevron ${isExpanded ? 'is-open' : ''}`}
              />
            </button>

            <div
              id={panelId}
              hidden={!isExpanded}
              className="v07-accordion-panel"
              data-testid="apelaciones-panel"
            >
              {sortedApelaciones.length === 0 ? (
                <p className="v07-apelaciones-empty">Este amparo no tiene apelaciones.</p>
              ) : (
                <div className="v07-apelaciones-list" role="list">
                  <div className="v07-apelaciones-header" aria-hidden="true">
                    <span>Número</span>
                    <span>Fecha</span>
                    <span>Estatus</span>
                    <span>Resolución</span>
                  </div>
                  {sortedApelaciones.map((apelacion) => (
                    <div
                      key={apelacion.id}
                      role="listitem"
                      className="v07-apelacion-row"
                      data-testid="apelacion-row"
                    >
                      <div className="v07-apelacion-cell">
                        <span className="v07-apelacion-mobile-label">Número</span>
                        <span className="v07-apelacion-strong">{apelacion.numero}</span>
                      </div>
                      <div className="v07-apelacion-cell">
                        <span className="v07-apelacion-mobile-label">Fecha</span>
                        <span>{formatIsoToDdMmYyyy(apelacion.fecha)}</span>
                      </div>
                      <div className="v07-apelacion-cell">
                        <span className="v07-apelacion-mobile-label">Estatus</span>
                        <span>{apelacion.estatus}</span>
                      </div>
                      <div className="v07-apelacion-cell">
                        <span className="v07-apelacion-mobile-label">Resolución</span>
                        <span>{apelacion.resolucion?.trim() || 'Pendiente de resolución'}</span>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>
        </article>
      )}
    </section>
  );
}
