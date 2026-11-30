import { BrowserRouter, Link, Navigate, Route, Routes } from 'react-router-dom';
import { SessionRoute } from '../../features/auth/pages/SessionRoute';
import { RegisterPage } from '../../features/auth/pages/RegisterPage';
import { DashboardPage } from '../../features/dashboard/pages/DashboardPage';
import { NuevaSolicitudPage } from '../../features/solicitudes/pages/NuevaSolicitudPage';
import { EditarSolicitudPage } from '../../features/solicitudes/pages/EditarSolicitudPage';
import { SolicitudesListadoPage } from '../../features/solicitudes/pages/SolicitudesListadoPage';
import { DetalleSolicitudPage } from '../../features/solicitudes/pages/DetalleSolicitudPage';

function BaseWelcomeView() {
  return (
    <main className="app-status-screen">
      <div className="app-status-card">
        <h1>VyT Systems</h1>
        <p>Selecciona el acceso correspondiente a tu cuenta.</p>
        <nav aria-label="Iniciar sesión" className="app-status-actions">
          <Link to="/admin/login" className="app-status-link-btn app-status-link-btn-primary">
            Administrador
          </Link>
          <Link to="/consulta/login" className="app-status-link-btn app-status-link-btn-secondary">
            Consulta
          </Link>
        </nav>
      </div>
    </main>
  );
}

export function AppRouter() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<BaseWelcomeView />} />
        <Route path="/admin/login" element={<SessionRoute access="admin" login />} />
        <Route path="/consulta/login" element={<SessionRoute access="consulta" login />} />
        <Route path="/admin" element={<Navigate to="/admin/dashboard" replace />} />
        <Route path="/admin/dashboard" element={<DashboardPage />} />
        <Route path="/admin/solicitudes" element={<SolicitudesListadoPage />} />
        <Route path="/admin/solicitudes/nueva" element={<NuevaSolicitudPage />} />
        <Route path="/admin/solicitudes/:folio/editar" element={<EditarSolicitudPage />} />
        <Route path="/admin/solicitudes/:folio" element={<DetalleSolicitudPage />} />
        <Route path="/consulta/dashboard" element={<SessionRoute access="consulta" />} />
        <Route path="/registro" element={<RegisterPage />} />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  );
}
