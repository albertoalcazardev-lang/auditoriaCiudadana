import { AlertCircle, ArrowLeft, FileX, Pencil, RefreshCw } from 'lucide-react';
import { Link, Navigate, useParams } from 'react-router-dom';
import { AdminShell } from '../../../shared/components/AdminShell';
import { authMessage } from '../../auth/hooks/authMessage';
import { useSessionViewModel } from '../../auth/hooks/useSessionViewModel';
import { loginVariants } from '../../auth/loginVariants';
import { accessRoles, type Session } from '../../auth/types/auth.types';
import { DetalleAmparoApelacionesSeccion } from '../components/DetalleAmparoApelacionesSeccion';
import { DetalleArchivosAdjuntosTabla } from '../components/DetalleArchivosAdjuntosTabla';
import { DetalleRespuestaSeguimientoRow } from '../components/DetalleRespuestaSeguimientoRow';
import { DetalleResumenStrip } from '../components/DetalleResumenStrip';
import { DetalleSolicitudSeccion } from '../components/DetalleSolicitudSeccion';
import { DetalleSolicitudSkeleton } from '../components/DetalleSolicitudSkeleton';
import { useDetalleSolicitudViewModel } from '../hooks/useDetalleSolicitudViewModel';
import '../solicitudes.css';

interface LogoutAction {
  isPending: boolean;
  isError: boolean;
  error: unknown;
  mutate: () => void;
}

function DetalleSolicitudWorkspace({
  session,
  folio,
  logout,
}: {
  session: Session;
  folio: string;
  logout: LogoutAction;
}) {
  const vm = useDetalleSolicitudViewModel(folio);
  const showEditButton = !vm.isNotFound && vm.loadErrorType === 'none';

  return (
    <AdminShell
      session={session}
      title="Detalle de solicitud"
      breadcrumbParent="Solicitudes"
      breadcrumbCurrent="Ver solicitud"
      onNavigateDashboard={vm.irADashboard}
      onNavigateSolicitudes={vm.irASolicitudesMenu}
      logout={logout}
    >
      <div className="v07-workspace">
        {/* Barra de acciones superior */}
        <div className="v07-action-bar" data-testid="detalle-action-bar">
          <p className="v07-action-subtitle">
            Consulta la información registrada de la solicitud.
          </p>

          <div className="v07-action-buttons">
            <button
              type="button"
              className="solicitud-btn solicitud-btn-secondary"
              onClick={vm.volver}
            >
              <ArrowLeft size={16} aria-hidden="true" />
              <span>Volver</span>
            </button>

            {showEditButton && (
              <button
                type="button"
                className="solicitud-btn solicitud-btn-primary"
                disabled={vm.isLoading || !vm.detalle}
                onClick={vm.irAEditar}
              >
                <Pencil size={16} aria-hidden="true" />
                <span>Editar</span>
              </button>
            )}
          </div>
        </div>

        {/* Estado de error transitorio B-04 */}
        {vm.loadErrorType === 'b04' && (
          <div
            role="alert"
            data-testid="detalle-error-b04"
            className="solicitud-banner solicitud-banner-error"
          >
            <div className="solicitud-banner-content">
              <AlertCircle size={18} aria-hidden="true" />
              <span>
                No se pudo cargar el detalle. Verifica tu conexión e inténtalo nuevamente.
              </span>
            </div>
            <button
              type="button"
              className="solicitud-btn solicitud-btn-secondary"
              onClick={vm.retryLoad}
            >
              <RefreshCw size={15} aria-hidden="true" />
              <span>Reintentar</span>
            </button>
          </div>
        )}

        {vm.loadErrorType === 'unauthorized' && (
          <div role="alert" className="solicitud-banner solicitud-banner-error">
            <div className="solicitud-banner-content">
              <AlertCircle size={18} aria-hidden="true" />
              <span>Tu sesión expiró. Inicia sesión nuevamente para continuar.</span>
            </div>
          </div>
        )}

        {vm.loadErrorType === 'forbidden' && (
          <div role="alert" className="solicitud-banner solicitud-banner-error">
            <div className="solicitud-banner-content">
              <AlertCircle size={18} aria-hidden="true" />
              <span>No tienes permisos para consultar esta solicitud.</span>
            </div>
          </div>
        )}

        {/* Skeleton de carga */}
        {vm.isLoading && (
          <DetalleSolicitudSkeleton isMobileViewport={vm.isMobileViewport} />
        )}

        {/* Folio no disponible (404 / 410) */}
        {vm.isNotFound && (
          <section
            className="v07-not-found-card"
            data-testid="detalle-not-found"
            aria-labelledby="detalle-not-found-title"
          >
            <div className="v07-not-found-icon" aria-hidden="true">
              <FileX size={28} />
            </div>
            <h2 id="detalle-not-found-title" className="v07-not-found-title">
              Solicitud no disponible
            </h2>
            <p className="v07-not-found-text">
              {`El folio ${vm.folioTitle} no existe, fue eliminado o no se pudo recuperar.`}
            </p>
            <button
              type="button"
              className="solicitud-btn solicitud-btn-primary"
              onClick={vm.volver}
            >
              <ArrowLeft size={16} aria-hidden="true" />
              <span>Volver a la lista</span>
            </button>
          </section>
        )}

        {/* Contenido completo de V07 */}
        {vm.detalle && (
          <>
            <DetalleResumenStrip detalle={vm.detalle} />

            <DetalleSolicitudSeccion
              detalle={vm.detalle}
              acuseActionError={vm.acuseActionError}
              isAcuseBusy={vm.isAcuseBusy}
              registerAcuseControlRef={vm.registerAcuseControlRef}
              onOpenAcuse={(fromRetry) => void vm.handleOpenAcuse(fromRetry)}
            />

            <DetalleRespuestaSeguimientoRow
              respuesta={vm.detalle.raw.respuesta}
              historial={vm.detalle.raw.historial}
              disponibilidad={vm.detalle.raw.disponibilidad}
            />

            <DetalleAmparoApelacionesSeccion
              amparo={vm.detalle.raw.amparo}
              disponibilidad={vm.detalle.raw.disponibilidad}
            />

            <DetalleArchivosAdjuntosTabla
              archivos={vm.detalle.raw.archivosAdjuntos}
              disponibilidad={vm.detalle.raw.disponibilidad}
              isMobileViewport={vm.isMobileViewport}
              adjuntoErrors={vm.adjuntoErrors}
              adjuntoBusyId={vm.adjuntoBusyId}
              registerAdjuntoControlRef={vm.registerAdjuntoControlRef}
              onAdjuntoAction={vm.handleAdjuntoAction}
              onRetryAdjunto={vm.retryAdjuntoAction}
            />
          </>
        )}
      </div>
    </AdminShell>
  );
}

export function DetalleSolicitudPage() {
  const { folio } = useParams<{ folio: string }>();
  const { session, logout } = useSessionViewModel();

  if (session.isPending) {
    return (
      <main role="status" className="app-status-screen">
        <div className="app-status-card">
          <p>Comprobando sesión…</p>
        </div>
      </main>
    );
  }

  if (session.isError) {
    return (
      <main className="app-status-screen">
        <div className="app-status-card">
          <p role="alert">{authMessage(session.error)}</p>
          <div className="app-status-actions">
            <button
              type="button"
              className="app-status-btn app-status-btn-primary"
              onClick={() => void session.refetch()}
            >
              Volver a comprobar la sesión
            </button>
          </div>
        </div>
      </main>
    );
  }

  if (!session.data) {
    return <Navigate to="/admin/login" replace />;
  }

  const isAdmin = session.data.roles.includes(accessRoles.admin);
  if (!isAdmin) {
    return (
      <main className="app-status-screen">
        <div className="app-status-card">
          <h1>Acceso denegado</h1>
          <p>Tu sesión no tiene permiso para esta sección.</p>
          {logout.isError && <p role="alert">{authMessage(logout.error)}</p>}
          <div className="app-status-actions">
            {session.data.roles.includes(accessRoles.consulta) && (
              <Link
                to={loginVariants.consulta.destination}
                className="app-status-link-btn app-status-link-btn-primary"
              >
                Ir a mi panel
              </Link>
            )}
            <button
              type="button"
              className="app-status-btn app-status-btn-secondary"
              disabled={logout.isPending}
              onClick={() => logout.mutate()}
            >
              {logout.isPending ? 'Cerrando sesión…' : 'Cerrar sesión'}
            </button>
          </div>
        </div>
      </main>
    );
  }

  const normalizedFolio = folio?.trim() ?? '';
  if (!normalizedFolio) {
    return <Navigate to="/admin/solicitudes" replace />;
  }

  return (
    <DetalleSolicitudWorkspace
      key={`${session.data.userId}:${normalizedFolio}`}
      session={session.data}
      folio={normalizedFolio}
      logout={logout}
    />
  );
}
