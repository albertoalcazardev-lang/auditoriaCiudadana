import {
  Building2,
  CalendarCheck2,
  CalendarClock,
  CircleDot,
  FileText,
  Hash,
  Hourglass,
  Send,
} from 'lucide-react';
import type { DetalleSolicitudViewData } from '../hooks/useDetalleSolicitudViewModel';

export function DetalleResumenStrip({ detalle }: { detalle: DetalleSolicitudViewData }) {
  return (
    <section
      className="v07-resumen-wrapper"
      aria-label="Resumen de la solicitud"
      data-testid="detalle-resumen-strip"
    >
      <div className="v07-resumen-scroll">
        <dl className="v07-resumen-grid">
          {/* 1. Folio */}
          <div className="v07-resumen-cell" data-testid="resumen-cell-folio">
            <dt className="v07-resumen-label">
              <Hash size={18} aria-hidden="true" />
              <span>Folio</span>
            </dt>
            <dd className="v07-resumen-value is-folio">{detalle.folio}</dd>
          </div>

          {/* 2. Asunto */}
          <div className="v07-resumen-cell" data-testid="resumen-cell-asunto">
            <dt className="v07-resumen-label">
              <FileText size={18} aria-hidden="true" />
              <span>Asunto</span>
            </dt>
            <dd className="v07-resumen-value is-asunto" title={detalle.asunto}>
              {detalle.asunto}
            </dd>
          </div>

          {/* 3. Área receptora */}
          <div className="v07-resumen-cell" data-testid="resumen-cell-area">
            <dt className="v07-resumen-label">
              <Building2 size={18} aria-hidden="true" />
              <span>Área receptora</span>
            </dt>
            <dd className="v07-resumen-value">{detalle.areaReceptora}</dd>
          </div>

          {/* 4. Medio */}
          <div className="v07-resumen-cell" data-testid="resumen-cell-medio">
            <dt className="v07-resumen-label">
              <Send size={18} aria-hidden="true" />
              <span>Medio</span>
            </dt>
            <dd className="v07-resumen-value">{detalle.medioEntregaNombre}</dd>
          </div>

          {/* 5. Estatus */}
          <div className="v07-resumen-cell" data-testid="resumen-cell-estatus">
            <dt className="v07-resumen-label">
              <CircleDot size={18} aria-hidden="true" />
              <span>Estatus</span>
            </dt>
            <dd className="v07-resumen-value">
              <span className={`v04-estatus-badge is-${detalle.estatusEfectivoModifier}`}>
                {detalle.estatusEfectivoLabel}
              </span>
            </dd>
          </div>

          {/* 6. Fecha y hora de entrega */}
          <div className="v07-resumen-cell" data-testid="resumen-cell-entrega">
            <dt className="v07-resumen-label">
              <CalendarClock size={18} aria-hidden="true" />
              <span>Fecha y hora de entrega</span>
            </dt>
            <dd className="v07-resumen-value">{detalle.fechaHoraEntregaFormatted}</dd>
          </div>

          {/* 7. Vencimiento */}
          <div className="v07-resumen-cell" data-testid="resumen-cell-vencimiento">
            <dt className="v07-resumen-label">
              <CalendarCheck2 size={18} aria-hidden="true" />
              <span>Vencimiento</span>
            </dt>
            <dd className="v07-resumen-value">{detalle.fechaVencimientoFormatted}</dd>
          </div>

          {/* 8. Días restantes */}
          <div className="v07-resumen-cell" data-testid="resumen-cell-dias">
            <dt className="v07-resumen-label">
              <Hourglass size={18} aria-hidden="true" />
              <span>Días restantes</span>
            </dt>
            <dd className="v07-resumen-value">
              {detalle.dias.isEntregada ? (
                <span className="v04-dias-dash">—</span>
              ) : (
                <span className={`v04-dias-chip is-${detalle.dias.modifier}`}>
                  {detalle.dias.label}
                </span>
              )}
            </dd>
          </div>
        </dl>
      </div>
    </section>
  );
}
