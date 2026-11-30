import { Link, Navigate } from 'react-router-dom';
import { authMessage } from '../hooks/authMessage';
import { useSessionViewModel } from '../hooks/useSessionViewModel';
import { loginVariants } from '../loginVariants';
import { accessRoles, type Access } from '../types/auth.types';
import { LoginPage } from './LoginPage';

export function SessionRoute({ access, login = false }: { access: Access; login?: boolean }) {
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
  if (!session.data) return login ? <LoginPage access={access} /> : <Navigate to={`/${access}/login`} replace />;

  const allowed = session.data.roles.includes(accessRoles[access]);
  const other = access === 'admin' ? 'consulta' : 'admin';
  if (login && allowed) return <Navigate to={loginVariants[access].destination} replace />;
  return (
    <main className="app-status-screen">
      <div className="app-status-card">
        {allowed ? (
          <>
            <h1>Panel de {accessRoles[access]}</h1>
            <p>Sesión iniciada: {session.data.userName}</p>
            {access === 'admin' && (
              <nav aria-label="Acciones de administrador" className="app-status-actions">
                <Link
                  to="/admin/solicitudes/nueva"
                  className="app-status-link-btn app-status-link-btn-primary"
                >
                  Nueva solicitud
                </Link>
              </nav>
            )}
          </>
        ) : (
          <>
            <h1>Acceso denegado</h1>
            <p>Tu sesión no tiene permiso para esta sección.</p>
          </>
        )}
        {logout.isError && <p role="alert">{authMessage(logout.error)}</p>}
        <div className="app-status-actions">
          {!allowed && session.data.roles.includes(accessRoles[other]) && (
            <Link
              to={loginVariants[other].destination}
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
