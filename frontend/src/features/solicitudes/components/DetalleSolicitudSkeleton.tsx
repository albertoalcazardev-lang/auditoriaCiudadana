export function DetalleSolicitudSkeleton({ isMobileViewport }: { isMobileViewport: boolean }) {
  return (
    <div
      role="status"
      aria-busy="true"
      aria-label="Cargando detalle de solicitud"
      data-testid="detalle-skeleton"
      className="v07-skeleton-root"
    >
      <span className="v04-loading-sr">Cargando detalle de solicitud…</span>

      {/* 8 bloques en la tira de resumen */}
      <div className="v07-resumen-wrapper">
        <div className="v07-resumen-scroll">
          <div className="v07-resumen-grid">
            {Array.from({ length: 8 }, (_, idx) => (
              <div
                key={idx}
                data-testid="detalle-skeleton-resumen-cell"
                className="v07-resumen-cell"
              >
                <div className="v07-skeleton-line is-short" />
                <div className="v07-skeleton-line is-value" />
              </div>
            ))}
          </div>
        </div>
      </div>

      {/* Sección 1 — Solicitud */}
      <div className="v07-section">
        <div className="v07-section-header">
          <span className="v07-section-accent" aria-hidden="true" />
          <div className="v07-skeleton-heading" />
        </div>
        <div className="v07-solicitud-grid">
          {Array.from({ length: 3 }, (_, idx) => (
            <div
              key={idx}
              data-testid="detalle-skeleton-card"
              className="v07-card v07-col-4"
            >
              <div className="v07-skeleton-card-header" />
              <div className="v07-skeleton-stack">
                <div className="v07-skeleton-line" />
                <div className="v07-skeleton-line is-medium" />
                <div className="v07-skeleton-line" />
                <div className="v07-skeleton-line is-short" />
              </div>
            </div>
          ))}
          <div data-testid="detalle-skeleton-card" className="v07-card v07-col-12">
            <div className="v07-skeleton-card-header" />
            <div className="v07-skeleton-stack">
              <div className="v07-skeleton-line" />
              <div className="v07-skeleton-line is-medium" />
            </div>
          </div>
        </div>
      </div>

      {/* Sección 2 — Respuesta */}
      <div className="v07-section">
        <div className="v07-section-header">
          <span className="v07-section-accent" aria-hidden="true" />
          <div className="v07-skeleton-heading" />
        </div>
        <div className="v07-respuesta-grid">
          <div data-testid="detalle-skeleton-card" className="v07-card v07-col-5">
            <div className="v07-skeleton-card-header" />
            <div className="v07-skeleton-stack">
              <div className="v07-skeleton-line" />
              <div className="v07-skeleton-line is-medium" />
              <div className="v07-skeleton-line is-short" />
            </div>
          </div>
          <div data-testid="detalle-skeleton-card" className="v07-card v07-col-7">
            <div className="v07-skeleton-card-header" />
            <div className="v07-skeleton-stack">
              <div className="v07-skeleton-line" />
              <div className="v07-skeleton-line is-medium" />
              <div className="v07-skeleton-line" />
            </div>
          </div>
        </div>
      </div>

      {/* Sección 3 — Amparo */}
      <div className="v07-section">
        <div className="v07-section-header">
          <span className="v07-section-accent" aria-hidden="true" />
          <div className="v07-skeleton-heading" />
        </div>
        <div data-testid="detalle-skeleton-card" className="v07-card">
          <div className="v07-skeleton-card-header" />
          <div className="v07-skeleton-stack">
            <div className="v07-skeleton-line is-medium" />
            <div className="v07-skeleton-line is-short" />
          </div>
        </div>
      </div>

      {/* Sección 4 — 3 filas de adjuntos */}
      <div className="v07-section">
        <div className="v07-section-header">
          <span className="v07-section-accent" aria-hidden="true" />
          <div className="v07-skeleton-heading" />
        </div>
        {isMobileViewport ? (
          <div className="v07-attachments-mobile-list">
            {Array.from({ length: 3 }, (_, idx) => (
              <div
                key={idx}
                data-testid="detalle-skeleton-adjunto-row"
                className="v07-attachment-mobile-card"
              >
                <div className="v07-skeleton-line is-short" />
                <div className="v07-skeleton-line" />
                <div className="v07-skeleton-line is-medium" />
              </div>
            ))}
          </div>
        ) : (
          <div className="v07-attachments-card">
            <div className="v07-attachments-scroll">
              <table className="v07-attachments-table" aria-hidden="true">
                <thead>
                  <tr>
                    <th className="v07-att-col-tipo">Tipo</th>
                    <th className="v07-att-col-nombre">Nombre del archivo</th>
                    <th className="v07-att-col-tamano">Tamaño</th>
                    <th className="v07-att-col-fecha">Fecha de carga</th>
                    <th className="v07-att-col-acciones">Acciones</th>
                  </tr>
                </thead>
                <tbody>
                  {Array.from({ length: 3 }, (_, idx) => (
                    <tr key={idx} data-testid="detalle-skeleton-adjunto-row">
                      <td>
                        <div className="v07-skeleton-line is-short" />
                      </td>
                      <td>
                        <div className="v07-skeleton-line" />
                      </td>
                      <td>
                        <div className="v07-skeleton-line is-short" />
                      </td>
                      <td>
                        <div className="v07-skeleton-line is-medium" />
                      </td>
                      <td>
                        <div className="v07-skeleton-line is-medium" />
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}
