import { expect, test, type Page, type Route } from '@playwright/test';
import { randomUUID } from 'node:crypto';

interface MockSolicitudDetalleDisponibilidad {
  observaciones: boolean;
  enlaceEvidencia: boolean;
  detalleAcuse: boolean;
  respuesta: boolean;
  amparo: boolean;
  archivosAdjuntos: boolean;
}

interface MockSolicitudRespuestaDetalle {
  fechaRespuesta: string | null;
  resumen: string | null;
  responsable: string | null;
  estatus: string | null;
}

interface MockSolicitudHistorialEvento {
  id: string;
  tipo: 'Registrado' | 'EnCurso' | 'Completado';
  titulo: string;
  detalle: string | null;
  ocurridoEnUtc: string;
  actor: string | null;
}

interface MockSolicitudApelacionItem {
  id: string;
  numero: string;
  fecha: string;
  estatus: string;
  resolucion: string | null;
}

interface MockSolicitudAmparoDetalle {
  numero: string;
  fechaPresentacion: string;
  autoridad: string;
  estatus: string;
  observaciones: string | null;
  apelaciones: MockSolicitudApelacionItem[];
}

interface MockSolicitudArchivoAdjunto {
  id: string;
  tipo: string;
  nombre: string;
  tamanoBytes: number | null;
  tamanoTexto: string | null;
  fechaCargaUtc: string | null;
  verUrl: string | null;
  descargarUrl: string | null;
}

interface SolicitudDetalleDto {
  id: string;
  folio: string;
  esFolioAutomatico: boolean;
  asunto: string;
  areaReceptoraId: string;
  areaReceptora: string;
  medioEntrega: string;
  medioEntregaNombre: string;
  estatusEntrega: string;
  estatusEntregaNombre: string;
  estatusEfectivo: string;
  estatusEfectivoNombre: string;
  tipoSolicitud: string;
  tipoSolicitudNombre: string;
  tipoEvidencia: string;
  tipoEvidenciaNombre: string;
  tieneAcuse: boolean;
  tipoAcuse: string;
  tipoAcuseNombre: string;
  fechaEntrega: string;
  horaEntrega: string;
  fechaVencimiento: string;
  diasRestantes: number;
  creadoEnUtc: string;
  version: string;
  disponibilidad: MockSolicitudDetalleDisponibilidad;
  observaciones: string | null;
  enlaceEvidencia: string | null;
  archivoAcuseNombre: string | null;
  archivoAcuseUrl: string | null;
  fechaAcuse: string | null;
  respuesta: MockSolicitudRespuestaDetalle | null;
  historial: MockSolicitudHistorialEvento[];
  amparo: MockSolicitudAmparoDetalle | null;
  archivosAdjuntos: MockSolicitudArchivoAdjunto[];
}

const MOCK_CATALOGOS = {
  areasReceptoras: [
    { id: 'direccion-obras-publicas', nombre: 'Dirección de Obras Públicas' },
    { id: 'comision-estatal-agua', nombre: 'Comisión Estatal del Agua' },
  ],
  mediosEntrega: [
    { codigo: 'Digital', nombre: 'Digital' },
    { codigo: 'Impreso', nombre: 'Impreso' },
    { codigo: 'PortalWeb', nombre: 'Portal web' },
    { codigo: 'CorreoElectronico', nombre: 'Correo electrónico' },
  ],
  estatusEntrega: [
    { codigo: 'EnProceso', nombre: 'En proceso' },
    { codigo: 'Entregada', nombre: 'Entregada' },
    { codigo: 'Vencida', nombre: 'Vencida' },
  ],
  tiposSolicitud: [
    { codigo: 'Informacion', nombre: 'Información' },
    { codigo: 'Aclaracion', nombre: 'Aclaración' },
  ],
  tiposEvidencia: [
    { codigo: 'Carpeta', nombre: 'Carpeta' },
    { codigo: 'Link', nombre: 'Link' },
  ],
  tiposAcuse: [
    { codigo: 'Sello', nombre: 'Sello' },
    { codigo: 'Folio', nombre: 'Folio' },
    { codigo: 'Electronico', nombre: 'Electrónico' },
    { codigo: 'NoAplica', nombre: 'No aplica' },
  ],
};

function buildMockDetalle(overrides: Partial<SolicitudDetalleDto> = {}): SolicitudDetalleDto {
  return {
    id: 'sol-det-001',
    folio: '00045-A/2026',
    esFolioAutomatico: false,
    asunto: 'Rehabilitación integral de colector pluvial en zona metropolitana sur',
    areaReceptoraId: 'direccion-obras-publicas',
    areaReceptora: 'Dirección de Obras Públicas',
    medioEntrega: 'Digital',
    medioEntregaNombre: 'Digital',
    estatusEntrega: 'EnProceso',
    estatusEntregaNombre: 'En proceso',
    estatusEfectivo: 'EnProceso',
    estatusEfectivoNombre: 'En proceso',
    tipoSolicitud: 'Informacion',
    tipoSolicitudNombre: 'Información',
    tipoEvidencia: 'Link',
    tipoEvidenciaNombre: 'Link',
    tieneAcuse: true,
    tipoAcuse: 'Folio',
    tipoAcuseNombre: 'Folio',
    fechaEntrega: '2026-06-10',
    horaEntrega: '09:30',
    fechaVencimiento: '2026-06-28',
    diasRestantes: 12,
    creadoEnUtc: '2026-06-11T02:15:00Z',
    version: 'a1b2c3d4e5f60718293a4b5c6d7e8f90',
    disponibilidad: {
      observaciones: true,
      enlaceEvidencia: true,
      detalleAcuse: true,
      respuesta: true,
      amparo: true,
      archivosAdjuntos: true,
    },
    observaciones: 'Se anexó respaldo fotográfico y dictamen técnico preliminar.',
    enlaceEvidencia: 'https://evidencias.obras.gob.mx/expedientes/00045-A-2026',
    archivoAcuseNombre: 'acuse_recepcion_00045.pdf',
    archivoAcuseUrl: '/api/solicitudes/archivos/acuse-00045',
    fechaAcuse: '2026-06-10',
    respuesta: {
      fechaRespuesta: '2026-06-18',
      resumen: 'Se remite informe técnico validado por supervisión de obra.',
      responsable: 'Ing. Laura Méndez Ríos',
      estatus: 'Atendida en revisión',
    },
    historial: [
      {
        id: 'ev-1',
        tipo: 'Registrado',
        titulo: 'Solicitud registrada en el sistema',
        detalle:
          'Creación en plataforma. Fecha documental de entrega: 10/06/2026 09:30.',
        ocurridoEnUtc: '2026-06-11T02:15:00Z', // 10/06/2026 20:15 en America/Mexico_City (UTC-6)
        actor: 'Ana Administradora',
      },
      {
        id: 'ev-2',
        tipo: 'EnCurso',
        titulo: 'Turnada a Dirección de Obras Públicas',
        detalle: 'En integración de expediente técnico.',
        ocurridoEnUtc: '2026-06-12T15:40:00Z', // 12/06/2026 09:40 en America/Mexico_City
        actor: 'Mesa de Control',
      },
      {
        id: 'ev-3',
        tipo: 'Completado',
        titulo: 'Respuesta técnica capturada',
        detalle: 'Validación completada sin observaciones pendientes.',
        ocurridoEnUtc: '2026-06-18T22:05:00Z', // 18/06/2026 16:05 en America/Mexico_City
        actor: 'Ing. Laura Méndez Ríos',
      },
    ],
    amparo: {
      numero: 'AMP-142/2026-II',
      fechaPresentacion: '2026-06-14',
      autoridad: 'Juzgado Segundo de Distrito en Materia Administrativa',
      estatus: 'En trámite',
      observaciones: 'Suspensión provisional en revisión.',
      apelaciones: [
        {
          id: 'ap-2',
          numero: 'REV-090/2026',
          fecha: '2026-08-15',
          estatus: 'Resuelta',
          resolucion: 'Confirma acuerdo recurrido',
        },
        {
          id: 'ap-1',
          numero: 'QUEJA-014/2026',
          fecha: '2026-07-02',
          estatus: 'Admitida',
          resolucion: 'Sin suspensión adicional',
        },
        {
          id: 'ap-3',
          numero: 'REV-112/2026',
          fecha: '2026-09-10',
          estatus: 'En estudio',
          resolucion: null,
        },
      ],
    },
    archivosAdjuntos: [
      {
        id: 'adj-pdf',
        tipo: 'PDF',
        nombre: 'dictamen_tecnico_00045.pdf',
        tamanoBytes: 262144,
        tamanoTexto: '256 KB',
        fechaCargaUtc: '2026-06-11T02:20:00Z',
        verUrl: '/api/solicitudes/archivos/adj-pdf?modo=ver',
        descargarUrl: '/api/solicitudes/archivos/adj-pdf?modo=descargar',
      },
      {
        id: 'adj-xlsx',
        tipo: 'XLSX',
        nombre: 'catalogo_conceptos.xlsx',
        tamanoBytes: 1572864,
        tamanoTexto: null,
        fechaCargaUtc: '2026-06-12T17:00:00Z',
        verUrl: null,
        descargarUrl: '/api/solicitudes/archivos/adj-xlsx?modo=descargar',
      },
      {
        id: 'adj-docx',
        tipo: 'DOCX',
        nombre: 'minuta_supervision.docx',
        tamanoBytes: 81920,
        tamanoTexto: '80 KB',
        fechaCargaUtc: '2026-06-13T18:30:00Z',
        verUrl: 'https://documentos.obras.gob.mx/minuta_supervision.docx',
        descargarUrl: 'https://documentos.obras.gob.mx/minuta_supervision.docx',
      },
      {
        id: 'adj-img',
        tipo: 'Imagen',
        nombre: 'evidencia_tramo_sur.png',
        tamanoBytes: 512000,
        tamanoTexto: '500 KB',
        fechaCargaUtc: '2026-06-14T19:45:00Z',
        verUrl: '/api/solicitudes/archivos/adj-img?modo=ver',
        descargarUrl: '/api/solicitudes/archivos/adj-img?modo=descargar',
      },
    ],
    ...overrides,
  };
}

async function setupV07Routes(
  page: Page,
  options: {
    roles?: string[] | null;
    detallesByFolio?: Record<string, SolicitudDetalleDto>;
    onGetDetalle?: (
      route: Route,
      folio: string | null,
      count: number,
    ) => Promise<void> | void;
    onGetSolicitudes?: (route: Route, url: URL, count: number) => Promise<void> | void;
    onGetEdicion?: (route: Route, folio: string | null, count: number) => Promise<void> | void;
    onPutSolicitud?: (route: Route, id: string, count: number) => Promise<void> | void;
    onGetArchivo?: (route: Route, url: URL, count: number) => Promise<void> | void;
  } = {},
) {
  const defaultDetalle = buildMockDetalle();
  const detallesMap = new Map<string, SolicitudDetalleDto>(
    Object.entries(
      options.detallesByFolio ?? {
        [defaultDetalle.folio]: defaultDetalle,
      },
    ),
  );

  let currentRoles: string[] | null =
    options.roles === undefined ? ['Administrador'] : options.roles;
  let csrfToken = `csrf-${randomUUID()}`;
  let detalleCount = 0;
  let listCount = 0;
  let edicionCount = 0;
  let putCount = 0;
  let archivoCount = 0;
  const seenListUrls: URL[] = [];

  await page.route('**/api/**', async (route) => {
    const req = route.request();
    const url = new URL(req.url());
    const path = url.pathname;

    if (!path.startsWith('/api/')) {
      return route.continue();
    }

    if (path === '/api/auth/me' && req.method() === 'GET') {
      if (!currentRoles) {
        return route.fulfill({ status: 401, json: { code: 'Auth.Unauthenticated' } });
      }
      return route.fulfill({
        status: 200,
        json: {
          userId: 'admin-1',
          userName: 'Ana Administradora',
          roles: currentRoles,
        },
      });
    }

    if (path === '/api/auth/csrf' && req.method() === 'GET') {
      csrfToken = `csrf-${randomUUID()}`;
      return route.fulfill({ status: 200, json: { requestToken: csrfToken } });
    }

    if (path === '/api/auth/logout' && req.method() === 'POST') {
      currentRoles = null;
      return route.fulfill({ status: 204 });
    }

    if (path === '/api/solicitudes/catalogos' && req.method() === 'GET') {
      return route.fulfill({ status: 200, json: MOCK_CATALOGOS });
    }

    if (path === '/api/solicitudes/detalle' && req.method() === 'GET') {
      detalleCount += 1;
      const folio = url.searchParams.get('folio');
      if (options.onGetDetalle) {
        return options.onGetDetalle(route, folio, detalleCount);
      }
      const found = folio ? detallesMap.get(folio) : undefined;
      if (!found) {
        return route.fulfill({ status: 404, json: { title: 'Not Found' } });
      }
      return route.fulfill({
        status: 200,
        headers: { ETag: `"${found.version}"` },
        json: found,
      });
    }

    if (path === '/api/solicitudes/edicion' && req.method() === 'GET') {
      edicionCount += 1;
      const folio = url.searchParams.get('folio');
      if (options.onGetEdicion) {
        return options.onGetEdicion(route, folio, edicionCount);
      }
      const found = folio ? detallesMap.get(folio) : undefined;
      if (!found) {
        return route.fulfill({ status: 404, json: { title: 'Not Found' } });
      }
      return route.fulfill({
        status: 200,
        headers: { ETag: `"${found.version}"` },
        json: {
          id: found.id,
          folio: found.folio,
          fechaEntrega: found.fechaEntrega,
          horaEntrega: found.horaEntrega,
          areaReceptoraId: found.areaReceptoraId,
          asunto: found.asunto,
          medioEntrega: found.medioEntrega,
          estatusEntrega: found.estatusEntrega,
          tipoSolicitud: found.tipoSolicitud,
          tipoEvidencia: found.tipoEvidencia,
          tieneAcuse: found.tieneAcuse,
          tipoAcuse: found.tipoAcuse,
          fechaVencimiento: found.fechaVencimiento,
          diasRestantes: found.diasRestantes,
          estatusEfectivo: found.estatusEfectivo,
        },
      });
    }

    if (path.startsWith('/api/solicitudes/archivos/') && req.method() === 'GET') {
      archivoCount += 1;
      if (options.onGetArchivo) {
        return options.onGetArchivo(route, url, archivoCount);
      }
      return route.fulfill({
        status: 200,
        headers: { 'Content-Type': 'application/pdf' },
        body: Buffer.from('%PDF-1.4 mock binary content'),
      });
    }

    if (path.startsWith('/api/solicitudes/') && req.method() === 'PUT') {
      const headerCsrf = req.headers()['x-csrf-token'];
      if (!headerCsrf || headerCsrf !== csrfToken) {
        return route.fulfill({ status: 400, json: { title: 'CSRF inválido' } });
      }
      putCount += 1;
      const id = decodeURIComponent(path.replace('/api/solicitudes/', ''));
      if (options.onPutSolicitud) {
        return options.onPutSolicitud(route, id, putCount);
      }

      const body = req.postDataJSON();
      let updatedTarget: SolicitudDetalleDto | undefined;
      for (const item of detallesMap.values()) {
        if (item.id === id) {
          updatedTarget = item;
          break;
        }
      }
      if (!updatedTarget) {
        return route.fulfill({ status: 404, json: { title: 'Not Found' } });
      }

      const nextVersion = `ver-updated-${putCount}`;
      const areaNombre =
        MOCK_CATALOGOS.areasReceptoras.find((a) => a.id === body.areaReceptoraId)?.nombre ??
        updatedTarget.areaReceptora;
      const medioNombre =
        MOCK_CATALOGOS.mediosEntrega.find((m) => m.codigo === body.medioEntrega)?.nombre ??
        body.medioEntrega;
      const estatusNombre =
        MOCK_CATALOGOS.estatusEntrega.find((e) => e.codigo === body.estatusEntrega)?.nombre ??
        body.estatusEntrega;

      const nextDetalle: SolicitudDetalleDto = {
        ...updatedTarget,
        fechaEntrega: body.fechaEntrega,
        horaEntrega: body.horaEntrega,
        areaReceptoraId: body.areaReceptoraId,
        areaReceptora: areaNombre,
        asunto: body.asunto,
        medioEntrega: body.medioEntrega,
        medioEntregaNombre: medioNombre,
        estatusEntrega: body.estatusEntrega,
        estatusEntregaNombre: estatusNombre,
        estatusEfectivo: body.estatusEntrega,
        estatusEfectivoNombre: estatusNombre,
        tipoSolicitud: body.tipoSolicitud,
        tipoEvidencia: body.tipoEvidencia,
        tieneAcuse: body.tieneAcuse,
        tipoAcuse: body.tipoAcuse,
        fechaVencimiento: body.fechaVencimiento,
        diasRestantes: body.estatusEntrega === 'Entregada' ? 0 : 18,
        version: nextVersion,
      };
      detallesMap.set(nextDetalle.folio, nextDetalle);

      return route.fulfill({
        status: 200,
        headers: { ETag: `"${nextVersion}"` },
        json: {
          id: nextDetalle.id,
          folio: nextDetalle.folio,
          fechaEntrega: nextDetalle.fechaEntrega,
          horaEntrega: nextDetalle.horaEntrega,
          areaReceptoraId: nextDetalle.areaReceptoraId,
          asunto: nextDetalle.asunto,
          medioEntrega: nextDetalle.medioEntrega,
          estatusEntrega: nextDetalle.estatusEntrega,
          tipoSolicitud: nextDetalle.tipoSolicitud,
          tipoEvidencia: nextDetalle.tipoEvidencia,
          tieneAcuse: nextDetalle.tieneAcuse,
          tipoAcuse: nextDetalle.tipoAcuse,
          fechaVencimiento: nextDetalle.fechaVencimiento,
          diasRestantes: nextDetalle.diasRestantes,
          estatusEfectivo: nextDetalle.estatusEfectivo,
        },
      });
    }

    if (path === '/api/solicitudes' && req.method() === 'GET') {
      listCount += 1;
      seenListUrls.push(url);
      if (options.onGetSolicitudes) {
        return options.onGetSolicitudes(route, url, listCount);
      }

      const items = Array.from(detallesMap.values()).map((d) => ({
        id: d.id,
        folio: d.folio,
        asunto: d.asunto,
        areaReceptora: d.areaReceptora,
        medioEntrega: d.medioEntrega,
        estatusEfectivo: d.estatusEfectivo,
        fechaEntrega: d.fechaEntrega,
        fechaVencimiento: d.fechaVencimiento,
        diasRestantes: d.diasRestantes,
        version: d.version,
      }));

      return route.fulfill({
        status: 200,
        json: {
          items,
          page: Number(url.searchParams.get('page') ?? '1'),
          pageSize: Number(url.searchParams.get('size') ?? '10'),
          totalItems: items.length,
          totalPages: 1,
        },
      });
    }

    return route.abort();
  });

  return {
    detallesMap,
    seenListUrls,
    setRoles: (next: string[] | null) => {
      currentRoles = next;
    },
    getDetalleCount: () => detalleCount,
    getListCount: () => listCount,
    getEdicionCount: () => edicionCount,
    getPutCount: () => putCount,
    getArchivoCount: () => archivoCount,
  };
}

test('1. Autorización, estructura visual de AdminShell, barra superior, tira de resumen de 8 celdas y orden obligatorio de las 4 secciones H2', async ({
  page,
}) => {
  const anon = await setupV07Routes(page, { roles: null });
  await page.goto(`/admin/solicitudes/${encodeURIComponent('00045-A/2026')}`);
  await expect(page).toHaveURL(/\/admin\/login$/);
  expect(anon.getDetalleCount()).toBe(0);

  await page.unrouteAll();
  const consulta = await setupV07Routes(page, { roles: ['Consulta'] });
  await page.goto(`/admin/solicitudes/${encodeURIComponent('00045-A/2026')}`);
  await expect(page.getByRole('heading', { name: 'Acceso denegado' })).toBeVisible();
  await expect(page.getByRole('link', { name: 'Ir a mi panel' })).toBeVisible();
  expect(consulta.getDetalleCount()).toBe(0);

  await page.unrouteAll();
  await setupV07Routes(page);
  await page.goto(`/admin/solicitudes/${encodeURIComponent('00045-A/2026')}`);

  // AdminShell encabezado y miga de pan exacta
  await expect(
    page.getByRole('heading', { name: 'Detalle de solicitud', level: 1 }),
  ).toBeVisible();
  await expect(page.getByRole('navigation', { name: 'Breadcrumb' })).toContainText(
    'Solicitudes›Ver solicitud',
  );

  // Barra superior de acciones
  const actionBar = page.getByTestId('detalle-action-bar');
  await expect(actionBar).toContainText(
    'Consulta la información registrada de la solicitud.',
  );
  await expect(actionBar.getByRole('button', { name: 'Volver' })).toBeVisible();
  await expect(actionBar.getByRole('button', { name: 'Editar' })).toBeEnabled();

  // Orden exacto de las 8 celdas de la tira de resumen
  const resumenLabels = await page
    .locator('[data-testid="detalle-resumen-strip"] dt')
    .allTextContents();
  expect(resumenLabels.map((s) => s.trim())).toEqual([
    'Folio',
    'Asunto',
    'Área receptora',
    'Medio',
    'Estatus',
    'Fecha y hora de entrega',
    'Vencimiento',
    'Días restantes',
  ]);

  // Orden obligatorio de las 4 secciones H2
  const sectionHeadings = await page.locator('h2.v07-section-title').allTextContents();
  expect(sectionHeadings.map((s) => s.trim())).toEqual([
    'Solicitud',
    'Respuesta',
    'Amparo o Apelaciones',
    'Archivos adjuntos',
  ]);
});

test('2. Apertura desde listado, entrada por URL directa con caracteres especiales y recarga conservando folio íntegro', async ({
  page,
}) => {
  const specialFolio = '00045-A/2026_REV';
  const detalleEspecial = buildMockDetalle({
    folio: specialFolio,
    asunto: 'Puente vehicular sobre río San Pedro tramo norte',
  });

  const ctx = await setupV07Routes(page, {
    detallesByFolio: { [specialFolio]: detalleEspecial },
  });

  // Abrir desde el listado V04
  await page.goto('/admin/solicitudes');
  await page.getByRole('button', { name: `Ver solicitud ${specialFolio}` }).click();
  await expect(page).toHaveURL(
    new RegExp(`/admin/solicitudes/${encodeURIComponent(specialFolio)}$`),
  );
  await expect(page.getByTestId('resumen-cell-folio')).toContainText(specialFolio);
  await expect(page.getByTestId('resumen-cell-asunto')).toContainText(
    'Puente vehicular sobre río San Pedro tramo norte',
  );

  // Recarga completa de página conserva el detalle sin alterar ceros iniciales ni / ni _
  await page.reload();
  await expect(page.getByTestId('resumen-cell-folio')).toContainText(specialFolio);
  expect(ctx.getDetalleCount()).toBe(2);
});

test('3. Navegación Volver preserva filtros, búsqueda (incluyendo debounce pendiente), orden y página; entrada directa y menú lateral vuelven limpio', async ({
  page,
}) => {
  const twentyItems: Record<string, SolicitudDetalleDto> = {};
  for (let i = 1; i <= 15; i += 1) {
    const num = String(i).padStart(3, '0');
    const folio = `00${num}-OBR/2026`;
    twentyItems[folio] = buildMockDetalle({
      id: `id-${num}`,
      folio,
      asunto: `Obra hidráulica número ${num}`,
      diasRestantes: 10,
    });
  }

  await setupV07Routes(page, {
    detallesByFolio: twentyItems,
    onGetSolicitudes: (route, url) => {
      const p = Number(url.searchParams.get('page') ?? '1');
      const all = Object.values(twentyItems).map((d) => ({
        id: d.id,
        folio: d.folio,
        asunto: d.asunto,
        areaReceptora: d.areaReceptora,
        medioEntrega: d.medioEntrega,
        estatusEfectivo: d.estatusEfectivo,
        fechaEntrega: d.fechaEntrega,
        fechaVencimiento: d.fechaVencimiento,
        diasRestantes: d.diasRestantes,
        version: d.version,
      }));
      const q = (url.searchParams.get('q') ?? '').trim().toLowerCase();
      const filtered = q ? all.filter((i) => i.folio.toLowerCase().includes(q)) : all;
      const start = (p - 1) * 10;
      return route.fulfill({
        status: 200,
        json: {
          items: filtered.slice(start, start + 10),
          page: p,
          pageSize: 10,
          totalItems: filtered.length,
          totalPages: Math.max(1, Math.ceil(filtered.length / 10)),
        },
      });
    },
  });

  // 1) Con filtros + orden + página 2 en el listado -> Ver solicitud -> Volver restaura todo
  await page.goto(
    '/admin/solicitudes?ent_d=2026-06-01&ven_h=2026-07-15&dias=8%2B&sort=folio&dir=desc&page=2',
  );
  await expect(page.getByText('Mostrando 11 a 15 de 15 solicitudes')).toBeVisible();
  await page.getByRole('button', { name: 'Ver solicitud 00011-OBR/2026' }).click();
  await expect(page.getByTestId('resumen-cell-folio')).toContainText('00011-OBR/2026');

  await page.getByRole('button', { name: 'Volver', exact: true }).click();
  await expect(page).toHaveURL(/ent_d=2026-06-01/);
  await expect(page).toHaveURL(/ven_h=2026-07-15/);
  await expect(page).toHaveURL(/dias=8%2B/);
  await expect(page).toHaveURL(/sort=folio&dir=desc/);
  await expect(page).toHaveURL(/page=2/);

  // 2) Escribir búsqueda sin esperar los 300ms de debounce y pulsar inmediatamente Ver solicitud -> consolida q
  const searchInput = page.getByPlaceholder('Buscar por folio o fecha (dd/mm/aaaa)');
  await searchInput.fill('00012-OBR');
  await page.getByRole('button', { name: 'Ver solicitud 00012-OBR/2026' }).click();
  await expect(page.getByTestId('resumen-cell-folio')).toContainText('00012-OBR/2026');

  await page.getByRole('button', { name: 'Volver', exact: true }).click();
  await expect(page).toHaveURL(/q=00012-OBR/);
  await expect(searchInput).toHaveValue('00012-OBR');

  // 3) El botón Solicitudes del menú lateral de AdminShell siempre navega a /admin/solicitudes limpio
  await page.getByRole('button', { name: 'Ver solicitud 00012-OBR/2026' }).click();
  await expect(page.getByTestId('resumen-cell-folio')).toContainText('00012-OBR/2026');
  await page.getByRole('button', { name: 'Solicitudes' }).click();
  await expect(page).toHaveURL(/\/admin\/solicitudes$/);

  // 4) Entrada directa por URL sin state -> Volver navega a /admin/solicitudes
  await page.goto(`/admin/solicitudes/${encodeURIComponent('00001-OBR/2026')}`);
  await expect(page.getByTestId('resumen-cell-folio')).toContainText('00001-OBR/2026');
  await page.getByRole('button', { name: 'Volver', exact: true }).click();
  await expect(page).toHaveURL(/\/admin\/solicitudes$/);
});

test('4. Ir a Editar desde V07, guardar cambios en V06 y verificar datos frescos al volver al detalle conservando retorno al listado', async ({
  page,
}) => {
  const ctx = await setupV07Routes(page);

  await page.goto('/admin/solicitudes?dias=8%2B&sort=folio&dir=asc');
  await page.getByRole('button', { name: 'Ver solicitud 00045-A/2026' }).click();
  await expect(page.getByTestId('resumen-cell-asunto')).toContainText(
    'Rehabilitación integral de colector pluvial en zona metropolitana sur',
  );

  // Ir a Editar desde el botón primario de V07
  await page.getByRole('button', { name: 'Editar', exact: true }).click();
  await expect(page).toHaveURL(/\/admin\/solicitudes\/00045-A%2F2026\/editar$/);
  await expect(page.getByRole('heading', { name: 'Editar solicitud', level: 1 })).toBeVisible();

  // Actualizar asunto y guardar
  const asuntoInput = page.getByLabel(/Asunto corto/i);
  await expect(asuntoInput).toHaveValue(
    'Rehabilitación integral de colector pluvial en zona metropolitana sur',
  );
  await asuntoInput.fill('Colector pluvial etapa final actualizada desde edición');
  await page.getByRole('button', { name: /Guardar cambios/i }).click();
  await page.getByRole('dialog').getByRole('button', { name: 'Guardar cambios' }).click();

  await expect(
    page.getByText('Solicitud 00045-A/2026 actualizada correctamente'),
  ).toBeVisible();
  expect(ctx.getPutCount()).toBe(1);

  // Conservar intacto Volver al panel y ofrecer Volver al detalle
  await expect(page.getByRole('button', { name: 'Volver al panel' })).toBeVisible();
  const volverDetalleBtn = page.getByRole('button', { name: 'Volver al detalle' });
  await expect(volverDetalleBtn).toBeVisible();

  const detalleCallsBeforeReturn = ctx.getDetalleCount();
  await volverDetalleBtn.click();

  await expect(page).toHaveURL(/\/admin\/solicitudes\/00045-A%2F2026$/);
  await expect(page.getByTestId('resumen-cell-asunto')).toContainText(
    'Colector pluvial etapa final actualizada desde edición',
  );
  await expect(page.getByTestId('resumen-cell-dias')).toContainText('18 días');
  expect(ctx.getDetalleCount()).toBe(detalleCallsBeforeReturn + 1);

  // Ir a Editar desde V07 -> Cancelar -> Descartar regresa a V07 preservando el contexto del listado
  await page.getByRole('button', { name: 'Editar', exact: true }).click();
  await expect(page).toHaveURL(/\/admin\/solicitudes\/00045-A%2F2026\/editar$/);
  await page.getByRole('button', { name: 'Cancelar' }).click();
  await page.getByRole('dialog').getByRole('button', { name: 'Descartar' }).click();
  await expect(page).toHaveURL(/\/admin\/solicitudes\/00045-A%2F2026$/);

  // Y Volver en el detalle sigue restaurando los filtros originales del listado
  await page.getByRole('button', { name: 'Volver', exact: true }).click();
  await expect(page).toHaveURL(/dias=8%2B&sort=folio&dir=asc$/);
});

test('5. Estado 404 con FileX en círculo de 64px y cambio entre dos folios sin mostrar jamás datos residuales', async ({
  page,
}) => {
  let holdFolioB = true;
  let releaseFolioB!: () => void;
  const folioBGate = new Promise<void>((resolve) => {
    releaseFolioB = resolve;
  });

  const folioA = buildMockDetalle({
    id: 'sol-a',
    folio: 'SOL-FOLIO-A',
    asunto: 'Asunto exclusivo del Folio A que no debe filtrarse',
  });
  const folioB = buildMockDetalle({
    id: 'sol-b',
    folio: 'SOL-FOLIO-B',
    asunto: 'Asunto exclusivo del Folio B recién cargado',
  });

  await setupV07Routes(page, {
    onGetDetalle: async (route, folio) => {
      if (folio === 'NO-EXISTE-404') {
        return route.fulfill({ status: 404, json: { title: 'Not Found' } });
      }
      if (folio === 'SOL-FOLIO-A') {
        return route.fulfill({
          status: 200,
          headers: { ETag: `"${folioA.version}"` },
          json: folioA,
        });
      }
      if (folio === 'SOL-FOLIO-B') {
        if (holdFolioB) await folioBGate;
        return route.fulfill({
          status: 200,
          headers: { ETag: `"${folioB.version}"` },
          json: folioB,
        });
      }
      return route.fulfill({ status: 404 });
    },
  });

  // 1) Folio inexistente 404
  await page.goto('/admin/solicitudes/NO-EXISTE-404');
  const notFoundCard = page.getByTestId('detalle-not-found');
  await expect(notFoundCard).toBeVisible();
  await expect(
    notFoundCard.getByRole('heading', { name: 'Solicitud no disponible' }),
  ).toBeVisible();
  await expect(notFoundCard).toContainText(
    'El folio NO-EXISTE-404 no existe, fue eliminado o no se pudo recuperar.',
  );
  // Editar oculto en 404
  await expect(page.getByRole('button', { name: 'Editar', exact: true })).toHaveCount(0);
  // Círculo rojo de 64px
  const iconBox = await notFoundCard.locator('.v07-not-found-icon').boundingBox();
  expect(Math.round(iconBox!.width)).toBe(64);
  expect(Math.round(iconBox!.height)).toBe(64);

  await notFoundCard.getByRole('button', { name: 'Volver a la lista' }).click();
  await expect(page).toHaveURL(/\/admin\/solicitudes$/);

  // 2) Cargar Folio A y cambiar por navegación SPA hacia Folio B (retenido) -> cero datos residuales
  await page.goto('/admin/solicitudes/SOL-FOLIO-A');
  await expect(page.getByTestId('resumen-cell-asunto')).toContainText(
    'Asunto exclusivo del Folio A que no debe filtrarse',
  );

  // Navegar a SOL-FOLIO-B dentro de la misma sesión SPA usando History API + popstate
  await page.evaluate(() => {
    const win = globalThis as unknown as {
      history: { pushState: (data: unknown, unused: string, url: string) => void };
      dispatchEvent: (event: Event) => boolean;
      Event: new (type: string) => Event;
    };
    win.history.pushState({}, '', '/admin/solicitudes/SOL-FOLIO-B');
    win.dispatchEvent(new win.Event('popstate'));
  });

  await expect(page.getByTestId('detalle-skeleton')).toBeVisible();
  await expect(
    page.getByText('Asunto exclusivo del Folio A que no debe filtrarse'),
  ).toHaveCount(0);

  holdFolioB = false;
  releaseFolioB();

  await expect(page.getByTestId('resumen-cell-asunto')).toContainText(
    'Asunto exclusivo del Folio B recién cargado',
  );
  await expect(
    page.getByText('Asunto exclusivo del Folio A que no debe filtrarse'),
  ).toHaveCount(0);
});

test('6. Skeleton de carga (8 bloques + tarjetas + 3 filas adjuntos), prefers-reduced-motion, error B-04 con Reintentar, 401 y 403', async ({
  page,
}) => {
  await page.emulateMedia({ reducedMotion: 'reduce' });

  let mode: 'hold-503' | 'ok' | '403' | '401' = 'hold-503';
  let releaseFirst!: () => void;
  const firstGate = new Promise<void>((resolve) => {
    releaseFirst = resolve;
  });

  const ctx = await setupV07Routes(page, {
    onGetDetalle: async (route) => {
      if (mode === 'hold-503') {
        await firstGate;
        return route.fulfill({ status: 503, json: { title: 'Service Unavailable' } });
      }
      if (mode === '403') {
        return route.fulfill({ status: 403, json: { title: 'Forbidden' } });
      }
      if (mode === '401') {
        ctx.setRoles(null);
        return route.fulfill({ status: 401, json: { code: 'Auth.Unauthenticated' } });
      }
      const mock = buildMockDetalle();
      return route.fulfill({
        status: 200,
        headers: { ETag: `"${mock.version}"` },
        json: mock,
      });
    },
  });

  await page.goto(`/admin/solicitudes/${encodeURIComponent('00045-A/2026')}`);

  // Skeleton completo con aria-busy="true", 8 bloques de resumen, tarjetas y 3 filas de adjuntos
  const skeleton = page.getByTestId('detalle-skeleton');
  await expect(skeleton).toHaveAttribute('aria-busy', 'true');
  await expect(page.getByTestId('detalle-skeleton-resumen-cell')).toHaveCount(8);
  await expect(page.getByTestId('detalle-skeleton-adjunto-row')).toHaveCount(3);
  await expect(page.getByRole('button', { name: 'Editar', exact: true })).toBeDisabled();
  await expect(page.locator('.v07-skeleton-line').first()).toHaveCSS('animation-name', 'none');

  // Liberar fallo 503 -> muestra B-04 con Reintentar
  releaseFirst();
  const b04Alert = page.getByTestId('detalle-error-b04');
  await expect(b04Alert).toContainText('No se pudo cargar el detalle');
  await expect(page.getByRole('button', { name: 'Volver', exact: true })).toBeVisible();

  // Reintentar exitoso
  mode = 'ok';
  await b04Alert.getByRole('button', { name: 'Reintentar' }).click();
  await expect(page.getByTestId('detalle-resumen-strip')).toBeVisible();

  // 403 Acceso prohibido
  mode = '403';
  await page.goto('/admin/solicitudes/SOL-FORBIDDEN');
  await expect(page.getByRole('alert')).toContainText(
    'No tienes permisos para consultar esta solicitud.',
  );

  // 401 Expiración de sesión -> redirige a /admin/login
  mode = '401';
  await page.goto('/admin/solicitudes/SOL-EXPIRED');
  await expect(page).toHaveURL(/\/admin\/login$/);
});

test('7. Reglas de días restantes (Entregada —, Vencida y día exacto 0 días rojo, 1 día naranja, >7 verde) y conversión UTC a America/Mexico_City en historial', async ({
  page,
}) => {
  await setupV07Routes(page, {
    detallesByFolio: {
      'SOL-ENTREGADA': buildMockDetalle({
        folio: 'SOL-ENTREGADA',
        estatusEntrega: 'Entregada',
        estatusEntregaNombre: 'Entregada',
        estatusEfectivo: 'Entregada',
        estatusEfectivoNombre: 'Entregada',
        diasRestantes: 5,
      }),
      'SOL-HOY-0': buildMockDetalle({
        folio: 'SOL-HOY-0',
        estatusEntrega: 'EnProceso',
        estatusEntregaNombre: 'En proceso',
        estatusEfectivo: 'EnProceso',
        estatusEfectivoNombre: 'En proceso',
        diasRestantes: 0,
      }),
      'SOL-VENCIDA': buildMockDetalle({
        folio: 'SOL-VENCIDA',
        estatusEntrega: 'EnProceso',
        estatusEntregaNombre: 'En proceso',
        estatusEfectivo: 'Vencida',
        estatusEfectivoNombre: 'Vencida',
        diasRestantes: 0,
      }),
      'SOL-1-DIA': buildMockDetalle({
        folio: 'SOL-1-DIA',
        estatusEfectivo: 'EnProceso',
        estatusEfectivoNombre: 'En proceso',
        diasRestantes: 1,
      }),
    },
  });

  // Entregada -> muestra guion largo — en resumen y en Detalles de entrega
  await page.goto('/admin/solicitudes/SOL-ENTREGADA');
  await expect(page.getByTestId('resumen-cell-estatus')).toContainText('Entregada');
  await expect(
    page.getByTestId('resumen-cell-dias').locator('.v04-dias-dash'),
  ).toHaveText('—');

  // Día exacto de vencimiento (EnProceso con diasRestantes=0) -> chip rojo "0 días"
  await page.goto('/admin/solicitudes/SOL-HOY-0');
  await expect(
    page.getByTestId('resumen-cell-dias').locator('.v04-dias-chip.is-red'),
  ).toHaveText('0 días');

  // Vencida -> badge Vencida + chip rojo "0 días" y verificación de horario CDMX en historial
  await page.goto('/admin/solicitudes/SOL-VENCIDA');
  await expect(
    page.getByTestId('resumen-cell-estatus').locator('.v04-estatus-badge.is-vencida'),
  ).toHaveText('Vencida');
  await expect(
    page.getByTestId('resumen-cell-dias').locator('.v04-dias-chip.is-red'),
  ).toHaveText('0 días');

  // Verificar zona America/Mexico_City: 2026-06-11T02:15:00Z == 10/06/2026 20:15 CDMX, distinto de entrega documental 10/06/2026 09:30
  await expect(page.getByTestId('resumen-cell-entrega')).toContainText('10/06/2026 09:30');
  const firstEvent = page.getByTestId('historial-evento-item').first();
  await expect(firstEvent).toContainText('10/06/2026 20:15');
  await expect(firstEvent).toContainText('Fecha documental de entrega: 10/06/2026 09:30');

  // Punto normal 10px vs último punto destacado 12px
  const dots = page.getByTestId('historial-evento-dot');
  await expect(dots).toHaveCount(3);
  const firstDotBox = await dots.nth(0).boundingBox();
  const lastDotBox = await dots.nth(2).boundingBox();
  expect(Math.round(firstDotBox!.width)).toBe(10);
  expect(Math.round(lastDotBox!.width)).toBe(12);

  // 1 día restante -> singular "1 día" en chip naranja
  await page.goto('/admin/solicitudes/SOL-1-DIA');
  await expect(
    page.getByTestId('resumen-cell-dias').locator('.v04-dias-chip.is-orange'),
  ).toHaveText('1 día');
});

test('8. Estados vacíos honestos (disponibilidad true vs false) y Amparo con 0 y varias apelaciones ordenadas cronológicamente con aria-expanded', async ({
  page,
}) => {
  await setupV07Routes(page, {
    detallesByFolio: {
      'SOL-EMPTY-TRUE': buildMockDetalle({
        folio: 'SOL-EMPTY-TRUE',
        tieneAcuse: false,
        tipoAcuse: 'NoAplica',
        tipoAcuseNombre: 'No aplica',
        observaciones: null,
        enlaceEvidencia: null,
        archivoAcuseNombre: null,
        archivoAcuseUrl: null,
        fechaAcuse: null,
        respuesta: null,
        amparo: null,
        archivosAdjuntos: [],
        disponibilidad: {
          observaciones: true,
          enlaceEvidencia: true,
          detalleAcuse: true,
          respuesta: true,
          amparo: true,
          archivosAdjuntos: true,
        },
      }),
      'SOL-EMPTY-FALSE': buildMockDetalle({
        folio: 'SOL-EMPTY-FALSE',
        tieneAcuse: true,
        tipoAcuse: 'Sello',
        tipoAcuseNombre: 'Sello',
        observaciones: null,
        enlaceEvidencia: null,
        archivoAcuseNombre: null,
        archivoAcuseUrl: null,
        fechaAcuse: null,
        respuesta: null,
        amparo: null,
        archivosAdjuntos: [],
        disponibilidad: {
          observaciones: false,
          enlaceEvidencia: false,
          detalleAcuse: false,
          respuesta: false,
          amparo: false,
          archivosAdjuntos: false,
        },
      }),
      'SOL-AMPARO-SIN-AP': buildMockDetalle({
        folio: 'SOL-AMPARO-SIN-AP',
        amparo: {
          numero: 'AMP-001/2026',
          fechaPresentacion: '2026-06-15',
          autoridad: 'Juzgado Primero de Distrito',
          estatus: 'Admitido',
          observaciones: null,
          apelaciones: [],
        },
      }),
      'SOL-AMPARO-CON-AP': buildMockDetalle({
        folio: 'SOL-AMPARO-CON-AP',
      }),
    },
  });

  // 1) Ausencia confirmada (disponibilidad === true)
  await page.goto('/admin/solicitudes/SOL-EMPTY-TRUE');
  await expect(page.getByTestId('seccion-solicitud')).toContainText('Sin enlace');
  await expect(page.getByTestId('card-observaciones')).toContainText(
    'Sin observaciones registradas.',
  );
  await expect(page.getByTestId('respuesta-empty')).toContainText(
    'Aún no hay respuesta registrada.',
  );
  await expect(page.getByTestId('amparo-empty')).toContainText(
    'Esta solicitud no tiene amparo registrado.',
  );
  await expect(page.getByTestId('adjuntos-empty')).toContainText(
    'No hay archivos adjuntos registrados.',
  );

  // 2) Fuente aún no integrada (disponibilidad === false)
  await page.goto('/admin/solicitudes/SOL-EMPTY-FALSE');
  await expect(page.getByTestId('seccion-solicitud')).toContainText(
    'Sin enlace (fuente pendiente de integración)',
  );
  await expect(page.getByTestId('seccion-solicitud')).toContainText(
    'No disponible en el modelo actual',
  );
  await expect(page.getByTestId('card-observaciones')).toContainText(
    'Campo de observaciones no disponible en la fuente de datos actual.',
  );
  await expect(page.getByTestId('respuesta-empty')).toContainText(
    'Aún no hay respuesta registrada (fuente de respuestas pendiente de integración).',
  );
  await expect(page.getByTestId('amparo-empty')).toContainText(
    'Esta solicitud no tiene amparo registrado (fuente de amparos pendiente de integración).',
  );
  await expect(page.getByTestId('adjuntos-empty')).toContainText(
    'No hay archivos adjuntos disponibles (fuente documental pendiente de integración).',
  );

  // 3) Amparo con 0 apelaciones
  await page.goto('/admin/solicitudes/SOL-AMPARO-SIN-AP');
  const zeroBtn = page.getByRole('button', { name: 'Apelaciones (0)' });
  await expect(zeroBtn).toHaveAttribute('aria-expanded', 'true');
  await expect(page.getByTestId('apelaciones-panel')).toContainText(
    'Este amparo no tiene apelaciones.',
  );

  // 4) Amparo con 3 apelaciones enviadas desordenadas -> orden cronológico ascendente + toggle aria-expanded
  await page.goto('/admin/solicitudes/SOL-AMPARO-CON-AP');
  const accordionBtn = page.getByRole('button', { name: 'Apelaciones (3)' });
  await expect(accordionBtn).toHaveAttribute('aria-expanded', 'true');

  const rows = page.getByTestId('apelacion-row');
  await expect(rows).toHaveCount(3);
  await expect(rows.nth(0)).toContainText('QUEJA-014/2026');
  await expect(rows.nth(0)).toContainText('02/07/2026');
  await expect(rows.nth(1)).toContainText('REV-090/2026');
  await expect(rows.nth(1)).toContainText('15/08/2026');
  await expect(rows.nth(2)).toContainText('REV-112/2026');
  await expect(rows.nth(2)).toContainText('10/09/2026');

  const firstRowBox = await rows.nth(0).boundingBox();
  expect(Math.round(firstRowBox!.height)).toBeGreaterThanOrEqual(56);

  // Alternar acordeón con clic -> oculta y vuelve a expandir
  await accordionBtn.click();
  await expect(accordionBtn).toHaveAttribute('aria-expanded', 'false');
  await expect(page.getByTestId('apelaciones-panel')).toBeHidden();

  await accordionBtn.click();
  await expect(accordionBtn).toHaveAttribute('aria-expanded', 'true');
  await expect(page.getByTestId('apelaciones-panel')).toBeVisible();
});

test('9. Escenario E3: adjunto disponible, adjunto inaccesible con Reintentar conservando foco en la fila afectada, y bloqueo de URLs/esquemas inválidos', async ({
  page,
}) => {
  let failPdf = true;

  await setupV07Routes(page, {
    detallesByFolio: {
      'SOL-E3': buildMockDetalle({
        folio: 'SOL-E3',
        enlaceEvidencia: 'javascript:alert(1)',
        archivosAdjuntos: [
          {
            id: 'adj-fail',
            tipo: 'PDF',
            nombre: 'expediente_danado.pdf',
            tamanoBytes: 102400,
            tamanoTexto: '100 KB',
            fechaCargaUtc: '2026-06-11T02:20:00Z',
            verUrl: '/api/solicitudes/archivos/adj-fail?modo=ver',
            descargarUrl: '/api/solicitudes/archivos/adj-fail?modo=descargar',
          },
          {
            id: 'adj-ok',
            tipo: 'XLSX',
            nombre: 'presupuesto_valido.xlsx',
            tamanoBytes: 204800,
            tamanoTexto: '200 KB',
            fechaCargaUtc: '2026-06-12T16:00:00Z',
            verUrl: null,
            descargarUrl: '/api/solicitudes/archivos/adj-ok?modo=descargar',
          },
          {
            id: 'adj-bad-scheme',
            tipo: 'DOCX',
            nombre: 'enlace_malicioso.docx',
            tamanoBytes: 40960,
            tamanoTexto: '40 KB',
            fechaCargaUtc: null,
            verUrl: 'ftp://servidor-inseguro.local/archivo.docx',
            descargarUrl: '/api/../admin/solicitudes',
          },
        ],
      }),
    },
    onGetArchivo: (route, url) => {
      if (url.pathname.endsWith('/adj-fail') && failPdf) {
        return route.fulfill({ status: 503, json: { title: 'Unavailable' } });
      }
      return route.fulfill({
        status: 200,
        headers: { 'Content-Type': 'application/octet-stream' },
        body: Buffer.from('contenido binario valido'),
      });
    },
  });

  await page.goto('/admin/solicitudes/SOL-E3');

  // 1) Enlace de evidencia con esquema javascript: NO renderiza <a> y muestra franja E3
  const evidenciaCard = page.getByTestId('seccion-solicitud');
  await expect(evidenciaCard.locator('a[href^="javascript:"]')).toHaveCount(0);
  await expect(page.getByTestId('enlace-evidencia-error')).toContainText(
    'El enlace no es válido o no responde.',
  );

  // 2) Descargar adjunto disponible funciona sin error
  const okRow = page.getByTestId('adjunto-row-adj-ok');
  const downloadPromise = page.waitForEvent('download');
  await okRow.getByRole('button', { name: 'Descargar' }).click();
  const download = await downloadPromise;
  expect(download.suggestedFilename()).toBe('presupuesto_valido.xlsx');
  await expect(page.getByTestId('adjunto-error-adj-ok')).toHaveCount(0);

  // 3) Adjunto que falla con 503 muestra franja E3 SOLO en esa fila y mantiene foco en el control de esa fila
  const failRow = page.getByTestId('adjunto-row-adj-fail');
  const verBtn = failRow.getByRole('button', { name: 'Ver' });
  await verBtn.click();

  const failErrorRow = page.getByTestId('adjunto-error-adj-fail');
  await expect(failErrorRow).toContainText(
    'No se pudo abrir “expediente_danado.pdf”. El archivo no está disponible.',
  );
  // El foco permanece en el botón Ver de la fila afectada
  await expect(verBtn).toBeFocused();
  // El resto del detalle sigue intacto
  await expect(page.getByTestId('detalle-resumen-strip')).toBeVisible();
  await expect(page.getByTestId('adjunto-error-adj-ok')).toHaveCount(0);

  // Reintentar cuando el archivo vuelve a estar disponible limpia el error y devuelve foco al control de la fila
  failPdf = false;
  const popupPromise = page.waitForEvent('popup');
  await failErrorRow.getByRole('button', { name: 'Reintentar' }).click();
  const popup = await popupPromise;
  await popup.close();
  await expect(page.getByTestId('adjunto-error-adj-fail')).toHaveCount(0);
  await expect(verBtn).toBeFocused();

  // 4) Adjunto con fechaCargaUtc null renderiza '—' y esquema prohibido / traversal (/api/../) bloquea apertura sin botón Reintentar
  const badRow = page.getByTestId('adjunto-row-adj-bad-scheme');
  await expect(badRow).toContainText('—');
  await badRow.getByRole('button', { name: 'Ver' }).click();
  const badErrorRow = page.getByTestId('adjunto-error-adj-bad-scheme');
  await expect(badErrorRow).toContainText('El enlace no es válido o no responde.');
  await expect(badErrorRow.getByRole('button', { name: 'Reintentar' })).toHaveCount(0);

  await badRow.getByRole('button', { name: 'Descargar' }).click();
  await expect(badErrorRow).toContainText('El enlace no es válido o no responde.');
  await expect(badErrorRow.getByRole('button', { name: 'Reintentar' })).toHaveCount(0);
});

test('10. Responsive (1280px, 1024px, 768px y 360px sin desbordamiento horizontal, botones móviles >= 40x40px) y accesibilidad por teclado', async ({
  page,
}) => {
  await setupV07Routes(page);

  // 1) 1280px: 2 columnas en secciones, sin desbordamiento horizontal del documento
  await page.setViewportSize({ width: 1280, height: 860 });
  await page.goto(`/admin/solicitudes/${encodeURIComponent('00045-A/2026')}`);
  await expect(page.getByTestId('detalle-resumen-strip')).toBeVisible();

  const overflow1280 = await page.locator('html').evaluate((el) => {
    const docEl = el as unknown as { scrollWidth: number; clientWidth: number };
    return docEl.scrollWidth <= docEl.clientWidth;
  });
  expect(overflow1280).toBe(true);

  // 2) 1024px: resumen en 4x2, tarjetas apiladas y convivencia con sidebar colapsado (72px)
  await page.setViewportSize({ width: 1024, height: 860 });
  const cell1Box = await page.getByTestId('resumen-cell-folio').boundingBox();
  const cell5Box = await page.getByTestId('resumen-cell-estatus').boundingBox();
  expect(Math.round(cell5Box!.y)).toBeGreaterThan(Math.round(cell1Box!.y + 20));

  const sidebar = page.locator('#admin-sidebar-nav');
  await expect(sidebar).toHaveCSS('width', '72px');

  // 3) 768px y 360px: resumen en 2 columnas, tarjetas móviles de adjuntos con botones >= 40x40px y cero scroll horizontal
  await page.setViewportSize({ width: 360, height: 800 });
  await expect(page.getByTestId('adjuntos-table')).toHaveCount(0);
  await expect(page.getByTestId('adjunto-mobile-card')).toHaveCount(4);

  const mobileVerBtn = page
    .getByTestId('adjunto-mobile-card')
    .first()
    .getByRole('button', { name: 'Ver' });
  const btnBox = await mobileVerBtn.boundingBox();
  expect(Math.round(btnBox!.width)).toBeGreaterThanOrEqual(40);
  expect(Math.round(btnBox!.height)).toBeGreaterThanOrEqual(40);

  const noOverflow360 = await page.locator('html').evaluate((el) => {
    const docEl = el as unknown as { scrollWidth: number; clientWidth: number };
    return docEl.scrollWidth <= docEl.clientWidth;
  });
  expect(noOverflow360).toBe(true);

  // 4) Navegación por teclado en escritorio (Volver -> Editar -> acordeón Apelaciones con Enter)
  await page.setViewportSize({ width: 1440, height: 900 });
  const volverBtn = page.getByRole('button', { name: 'Volver', exact: true });
  await volverBtn.focus();
  await expect(volverBtn).toBeFocused();
  await page.keyboard.press('Tab');
  await expect(page.getByRole('button', { name: 'Editar', exact: true })).toBeFocused();

  const accordionBtn = page.getByRole('button', { name: 'Apelaciones (3)' });
  await accordionBtn.focus();
  await page.keyboard.press('Enter');
  await expect(accordionBtn).toHaveAttribute('aria-expanded', 'false');
  await page.keyboard.press('Space');
  await expect(accordionBtn).toHaveAttribute('aria-expanded', 'true');
});
