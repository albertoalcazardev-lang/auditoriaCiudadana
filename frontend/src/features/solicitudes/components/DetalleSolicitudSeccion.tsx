import {
  AlertCircle,
  AlignLeft,
  Clock,
  ExternalLink,
  FileText,
  Paperclip,
  RefreshCw,
} from 'lucide-react';
import type { DetalleSolicitudViewData } from '../hooks/useDetalleSolicitudViewModel';

interface DetalleSolicitudSeccionProps {
  detalle: DetalleSolicitudViewData;
  acuseActionError: string | null;
  isAcuseBusy: boolean;
  registerAcuseControlRef: (el: HTMLButtonElement | null) => void;
  onOpenAcuse: (fromRetry?: boolean) => void;
}

export function DetalleSolicitudSeccion({
  detalle,
  acuseActionError,
  isAcuseBusy,
  registerAcuseControlRef,
  onOpenAcuse,
}: DetalleSolicitudSeccionProps) {
  const { enlaceEvidenciaState, archivoAcuseState } = detalle;

  return (
    <section
      className="v07-section"
      aria-labelledby="seccion-solicitud-titulo"
      data-testid="seccion-solicitud"
    >
      <div className="v07-section-header">
        <span className="v07-section-accent" aria-hidden="true" />
        <h2 id="seccion-solicitud-titulo" className="v07-section-title">
          Solicitud
        </h2>
      </div>

      <div className="v07-solicitud-grid">
        {/* Tarjeta 1: Información general */}
        <article className="v07-card v07-col-4">
          <header className="v07-card-header">
            <span className="v07-card-icon" aria-hidden="true">
              <FileText size={16} />
            </span>
            <h3 className="v07-card-title">Información general</h3>
          </header>

          <dl className="v07-kv-list">
            <div className="v07-kv-item">
              <dt>Fecha de entrega</dt>
              <dd>{detalle.fechaEntregaFormatted}</dd>
            </div>
            <div className="v07-kv-item">
              <dt>Hora de entrega</dt>
              <dd>{detalle.horaEntrega}</dd>
            </div>
            <div className="v07-kv-item">
              <dt>Área o dependencia receptora</dt>
              <dd>{detalle.areaReceptora}</dd>
            </div>
            <div className="v07-kv-item">
              <dt>Asunto corto</dt>
              <dd>{detalle.asunto}</dd>
            </div>
            <div className="v07-kv-item">
              <dt>Tipo de solicitud</dt>
              <dd>{detalle.tipoSolicitudNombre}</dd>
            </div>
            <div className="v07-kv-item">
              <dt>Medio de entrega</dt>
              <dd>{detalle.medioEntregaNombre}</dd>
            </div>
            <div className="v07-kv-item">
              <dt>Estatus de entrega</dt>
              <dd>
                <span className={`v04-estatus-badge is-${detalle.estatusEntregaModifier}`}>
                  {detalle.estatusEntregaLabel}
                </span>
              </dd>
            </div>
          </dl>
        </article>

        {/* Tarjeta 2: Detalles de entrega */}
        <article className="v07-card v07-col-4">
          <header className="v07-card-header">
            <span className="v07-card-icon" aria-hidden="true">
              <Clock size={16} />
            </span>
            <h3 className="v07-card-title">Detalles de entrega</h3>
          </header>

          <dl className="v07-kv-list">
            <div className="v07-kv-item">
              <dt>Plazo de vencimiento</dt>
              <dd>{detalle.fechaVencimientoFormatted}</dd>
            </div>
            <div className="v07-kv-item">
              <dt>Días restantes</dt>
              <dd>
                {detalle.dias.isEntregada ? (
                  <span className="v04-dias-dash">—</span>
                ) : (
                  <span className={`v04-dias-chip is-${detalle.dias.modifier}`}>
                    {detalle.dias.label}
                  </span>
                )}
              </dd>
            </div>
            <div className="v07-kv-item">
              <dt>¿Tiene acuse?</dt>
              <dd>{detalle.tieneAcuseTexto}</dd>
            </div>
            <div className="v07-kv-item">
              <dt>Tipo de acuse</dt>
              <dd>{detalle.tipoAcuseTexto}</dd>
            </div>
          </dl>
        </article>

        {/* Tarjeta 3: Evidencia y acuse */}
        <article className="v07-card v07-col-4">
          <header className="v07-card-header">
            <span className="v07-card-icon" aria-hidden="true">
              <Paperclip size={16} />
            </span>
            <h3 className="v07-card-title">Evidencia y acuse</h3>
          </header>

          <dl className="v07-kv-list">
            <div className="v07-kv-item">
              <dt>Tipo de evidencia</dt>
              <dd>{detalle.tipoEvidenciaNombre}</dd>
            </div>

            <div className="v07-kv-item">
              <dt>Enlace de evidencia</dt>
              <dd>
                {enlaceEvidenciaState.status === 'valid' && (
                  <a
                    href={enlaceEvidenciaState.url}
                    target="_blank"
                    rel="noopener noreferrer"
                    className="v07-safe-link"
                  >
                    <span className="v07-safe-link-text">{enlaceEvidenciaState.url}</span>
                    <ExternalLink size={14} aria-hidden="true" />
                  </a>
                )}

                {enlaceEvidenciaState.status === 'empty' && (
                  <span className="v07-muted-value">{enlaceEvidenciaState.label}</span>
                )}

                {enlaceEvidenciaState.status === 'invalid' && (
                  <>
                    <span className="v07-muted-value">No disponible</span>
                    <div
                      role="alert"
                      data-testid="enlace-evidencia-error"
                      className="v07-inline-error-strip"
                    >
                      <div className="v07-inline-error-content">
                        <AlertCircle size={14} aria-hidden="true" />
                        <span>{enlaceEvidenciaState.errorMessage}</span>
                      </div>
                    </div>
                  </>
                )}
              </dd>
            </div>

            <div className="v07-kv-item">
              <dt>Archivo del acuse</dt>
              <dd>
                {archivoAcuseState.status === 'external-link' && (
                  <a
                    href={archivoAcuseState.url}
                    target="_blank"
                    rel="noopener noreferrer"
                    className="v07-safe-link"
                  >
                    <span className="v07-safe-link-text">{archivoAcuseState.label}</span>
                    <ExternalLink size={14} aria-hidden="true" />
                  </a>
                )}

                {archivoAcuseState.status === 'internal-api' && (
                  <>
                    <button
                      ref={registerAcuseControlRef}
                      type="button"
                      aria-busy={isAcuseBusy}
                      className="v07-inline-link-btn"
                      onClick={() => onOpenAcuse(false)}
                    >
                      <span>{archivoAcuseState.label}</span>
                      <ExternalLink size={14} aria-hidden="true" />
                    </button>
                    {acuseActionError && (
                      <div
                        role="alert"
                        data-testid="archivo-acuse-error"
                        className="v07-inline-error-strip"
                      >
                        <div className="v07-inline-error-content">
                          <AlertCircle size={14} aria-hidden="true" />
                          <span>{acuseActionError}</span>
                        </div>
                        <button
                          type="button"
                          className="v07-inline-retry-btn"
                          aria-busy={isAcuseBusy}
                          onClick={() => onOpenAcuse(true)}
                        >
                          <RefreshCw size={12} aria-hidden="true" />
                          Reintentar
                        </button>
                      </div>
                    )}
                  </>
                )}

                {archivoAcuseState.status === 'text-only' && (
                  <span>{archivoAcuseState.label}</span>
                )}

                {(archivoAcuseState.status === 'not-applicable' ||
                  archivoAcuseState.status === 'empty') && (
                  <span className="v07-muted-value">{archivoAcuseState.label}</span>
                )}

                {archivoAcuseState.status === 'invalid-url' && (
                  <>
                    <span className="v07-muted-value">{archivoAcuseState.label}</span>
                    <div
                      role="alert"
                      data-testid="archivo-acuse-error"
                      className="v07-inline-error-strip"
                    >
                      <div className="v07-inline-error-content">
                        <AlertCircle size={14} aria-hidden="true" />
                        <span>{archivoAcuseState.errorMessage}</span>
                      </div>
                    </div>
                  </>
                )}
              </dd>
            </div>

            <div className="v07-kv-item">
              <dt>Fecha del acuse</dt>
              <dd>
                {detalle.tieneAcuse && detalle.raw.fechaAcuse ? (
                  detalle.fechaAcuseTexto
                ) : (
                  <span className="v07-muted-value">{detalle.fechaAcuseTexto}</span>
                )}
              </dd>
            </div>
          </dl>
        </article>

        {/* Tarjeta 4: Observaciones (12 columnas) */}
        <article className="v07-card v07-col-12" data-testid="card-observaciones">
          <header className="v07-card-header">
            <span className="v07-card-icon" aria-hidden="true">
              <AlignLeft size={16} />
            </span>
            <h3 className="v07-card-title">Observaciones</h3>
          </header>

          <p
            className={`v07-observaciones-text ${
              detalle.observacionesState.hasContent ? '' : 'is-empty'
            }`}
          >
            {detalle.observacionesState.text}
          </p>
        </article>
      </div>
    </section>
  );
}
