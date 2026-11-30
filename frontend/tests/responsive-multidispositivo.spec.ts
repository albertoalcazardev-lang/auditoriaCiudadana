import { expect, test, type Page } from '@playwright/test';

const VIEWPORTS = [
  { name: 'mobile-320', width: 320, height: 568 },
  { name: 'mobile-360', width: 360, height: 800 },
  { name: 'mobile-390', width: 390, height: 844 },
  { name: 'mobile-landscape-844x390', width: 844, height: 390 },
  { name: 'tablet-768', width: 768, height: 1024 },
  { name: 'tablet-820', width: 820, height: 1180 },
  { name: 'tablet-1024', width: 1024, height: 768 },
  { name: 'laptop-1280', width: 1280, height: 800 },
  { name: 'desktop-1440', width: 1440, height: 900 },
  { name: 'monitor-1920', width: 1920, height: 1080 },
  { name: 'ultrawide-2560', width: 2560, height: 1440 },
] as const;

function getMexicoCityDateOffset(offsetDays: number): string {
  const parts = new Intl.DateTimeFormat('en-GB', {
    timeZone: 'America/Mexico_City',
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
  }).formatToParts(new Date());
  const lookup = Object.fromEntries(parts.map((part) => [part.type, part.value]));
  const baseUtc = new Date(
    Date.UTC(Number(lookup.year), Number(lookup.month) - 1, Number(lookup.day) + offsetDays),
  );
  const dd = String(baseUtc.getUTCDate()).padStart(2, '0');
  const mm = String(baseUtc.getUTCMonth() + 1).padStart(2, '0');
  const yyyy = String(baseUtc.getUTCFullYear());
  return `${dd}/${mm}/${yyyy}`;
}

interface BrowserViewportGlobal {
  innerWidth: number;
  document: {
    documentElement: {
      scrollWidth: number;
    };
  };
}

async function assertNoHorizontalOverflow(page: Page, contextLabel: string) {
  const metrics = await page.evaluate(() => {
    const win = globalThis as unknown as BrowserViewportGlobal;
    return {
      scrollWidth: win.document.documentElement.scrollWidth,
      innerWidth: win.innerWidth,
    };
  });
  expect(
    metrics.scrollWidth,
    `Desborde horizontal detectado en ${contextLabel}: scrollWidth=${metrics.scrollWidth} > innerWidth=${metrics.innerWidth}`,
  ).toBeLessThanOrEqual(metrics.innerWidth);
}

async function setupFullMockApi(page: Page, role: 'Administrador' | 'Consulta' | null = 'Administrador') {
  let currentRole = role;

  await page.route('https://localhost:5173/api/**', async (route) => {
    const url = new URL(route.request().url());
    const path = url.pathname;
    const method = route.request().method();

    if (path.endsWith('/auth/csrf')) {
      return route.fulfill({ json: { requestToken: 'csrf-responsive-token' } });
    }

    if (path.endsWith('/auth/me')) {
      if (!currentRole) {
        return route.fulfill({ status: 401, json: { code: 'Auth.Unauthenticated' } });
      }
      return route.fulfill({
        json: {
          userId: 'user-resp-01',
          userName: 'administrador.general@obraspublicas.gob.mx',
          roles: [currentRole],
        },
      });
    }

    if (path.endsWith('/auth/logout') && method === 'POST') {
      currentRole = null;
      return route.fulfill({ status: 204 });
    }

    if (path.endsWith('/dashboard')) {
      return route.fulfill({
        json: {
          periodo: url.searchParams.get('periodo') ?? 'este-mes',
          fechaReferencia: '2026-06-15',
          fechaInicio: '2026-06-01',
          fechaFin: '2026-06-30',
          actualizadoEnUtc: '2026-06-15T18:30:00Z',
          disponibilidad: {
            indicadores: true,
            porArea: true,
            proximosVencimientos: true,
            actividadReciente: true,
          },
          indicadores: {
            total: 128,
            enProceso: 48,
            entregadas: 62,
            vencidas: 18,
            proximasAVencer: 9,
            variacionTotalPorcentaje: 14.2,
          },
          porArea: [
            { area: 'Obras Públicas', cantidad: 42 },
            { area: 'Finanzas', cantidad: 31 },
            { area: 'Jurídico', cantidad: 24 },
            { area: 'Desarrollo Urbano', cantidad: 19 },
            { area: 'Contraloría', cantidad: 12 },
          ],
          proximosVencimientos: [
            {
              folio: 'SOL-2026-001',
              asunto: 'Rehabilitación integral de red hidráulica en sector norte',
              fechaVencimiento: '2026-06-18',
              diasRestantes: 3,
            },
            {
              folio: 'SOL-2026-002',
              asunto: 'Supervisión de pavimentación con concreto hidráulico',
              fechaVencimiento: '2026-06-21',
              diasRestantes: 6,
            },
          ],
          actividadReciente: [
            {
              tipo: 'NuevaSolicitud',
              folio: 'SOL-2026-001',
              descripcion: 'Nueva solicitud registrada para Obras Públicas',
              ocurridoEnUtc: '2026-06-15T17:15:00Z',
            },
          ],
        },
      });
    }

    if (path.endsWith('/solicitudes/catalogos')) {
      return route.fulfill({
        json: {
          areasReceptoras: [
            { id: '11111111-1111-1111-1111-111111111111', nombre: 'Secretaría de Obras Públicas' },
            { id: '22222222-2222-2222-2222-222222222222', nombre: 'Dirección de Finanzas y Tesorería' },
          ],
          mediosEntrega: [
            { codigo: 'Impreso', nombre: 'Impreso' },
            { codigo: 'Digital', nombre: 'Digital' },
          ],
          estatusEntrega: [
            { codigo: 'EnProceso', nombre: 'En proceso' },
            { codigo: 'Entregada', nombre: 'Entregada' },
            { codigo: 'Vencida', nombre: 'Vencida' },
          ],
          tiposSolicitud: [{ codigo: 'Informacion', nombre: 'Información' }],
          tiposEvidencia: [{ codigo: 'Carpeta', nombre: 'Carpeta' }],
          tiposAcuse: [
            { codigo: 'Sello', nombre: 'Sello' },
            { codigo: 'NoAplica', nombre: 'No aplica' },
          ],
        },
      });
    }

    if (path.endsWith('/solicitudes/edicion')) {
      return route.fulfill({
        status: 200,
        headers: { ETag: '"10"' },
        json: {
          id: 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa',
          folio: 'SOL-2026-001',
          fechaEntrega: '2026-06-10',
          horaEntrega: '10:30',
          areaReceptoraId: '11111111-1111-1111-1111-111111111111',
          asunto: 'Rehabilitación integral de red hidráulica en sector norte',
          medioEntrega: 'Digital',
          estatus: 'EnProceso',
          tipoSolicitud: 'Informacion',
          tipoEvidencia: 'Carpeta',
          tieneAcuse: true,
          tipoAcuse: 'Sello',
          fechaVencimiento: '2026-06-30',
          diasRestantes: 15,
          version: 10,
        },
      });
    }

    if (path.endsWith('/solicitudes/detalle')) {
      return route.fulfill({
        status: 200,
        json: {
          id: 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa',
          folio: 'SOL-2026-001',
          esFolioAutomatico: false,
          asunto: 'Rehabilitación integral de red hidráulica en sector norte',
          areaReceptoraId: '11111111-1111-1111-1111-111111111111',
          areaReceptora: 'Secretaría de Obras Públicas',
          medioEntrega: 'Digital',
          medioEntregaNombre: 'Digital',
          estatusEntrega: 'EnProceso',
          estatusEntregaNombre: 'En proceso',
          estatusEfectivo: 'EnProceso',
          estatusEfectivoNombre: 'En proceso',
          tipoSolicitud: 'Informacion',
          tipoSolicitudNombre: 'Información',
          tipoEvidencia: 'Carpeta',
          tipoEvidenciaNombre: 'Carpeta',
          tieneAcuse: true,
          tipoAcuse: 'Sello',
          tipoAcuseNombre: 'Sello',
          fechaEntrega: '2026-06-10',
          horaEntrega: '10:30',
          fechaVencimiento: '2026-06-30',
          diasRestantes: 15,
          creadoEnUtc: '2026-06-10T16:30:00Z',
          version: '10',
          disponibilidad: {
            observaciones: true,
            enlaceEvidencia: true,
            detalleAcuse: true,
            respuesta: true,
            amparo: true,
            archivosAdjuntos: true,
          },
          observaciones:
            'Observación extensa de seguimiento técnico en múltiples líneas para validar responsividad.',
          enlaceEvidencia: 'https://evidencias.obras.gob.mx/SOL-2026-001',
          archivoAcuseNombre: 'acuse_SOL_2026_001.pdf',
          archivoAcuseUrl: '/api/solicitudes/archivos/acuse-1',
          fechaAcuse: '2026-06-11',
          respuesta: {
            fechaRespuesta: '2026-06-14',
            responsable: 'Dirección de Finanzas y Tesorería',
            resumen: 'Se remite expediente técnico validado.',
            estatus: 'Atendida',
          },
          historial: [
            {
              id: 'ev-1',
              tipo: 'Completado',
              titulo: 'Solicitud registrada',
              ocurridoEnUtc: '2026-06-10T16:30:00Z',
              detalle: 'Alta inicial en ventanilla digital.',
              actor: 'Ana Administradora',
            },
          ],
          amparo: {
            numero: 'AMP-2026/089-II',
            autoridad: 'Juzgado Segundo Administrativo',
            estatus: 'En trámite',
            fechaPresentacion: '2026-06-12',
            observaciones: 'Suspensión provisional en revisión.',
            apelaciones: [
              {
                id: 'ap-1',
                numero: 'AP-01/2026',
                fecha: '2026-06-13',
                estatus: 'Admitida',
                resolucion: 'Recurso de revisión interpuesto en tiempo y forma.',
              },
            ],
          },
          archivosAdjuntos: [
            {
              id: 'att-1',
              nombre: 'Presupuesto_General_2026_Obras_Hidraulicas.pdf',
              tipo: 'pdf',
              contentType: 'application/pdf',
              tamanoBytes: 1310720,
              fechaCargaUtc: '2026-06-10T16:35:00Z',
              verUrl: '/api/solicitudes/adjuntos/att-1/ver',
              descargarUrl: '/api/solicitudes/adjuntos/att-1/descargar',
            },
          ],
        },
      });
    }

    if (path.endsWith('/solicitudes') && method === 'GET') {
      const items = Array.from({ length: 10 }, (_, i) => ({
        id: `sol-${i + 1}`,
        folio: `SOL-2026-00${i + 1}`,
        asunto: `Rehabilitación de infraestructura urbana tramo ${i + 1}`,
        areaReceptora: 'Secretaría de Obras Públicas',
        medioEntrega: 'Digital',
        estatusEfectivo: i % 3 === 0 ? 'Entregada' : 'EnProceso',
        fechaEntrega: '2026-06-10',
        fechaVencimiento: '2026-06-30',
        diasRestantes: 15,
      }));
      return route.fulfill({
        json: {
          items,
          totalItems: 35,
          page: 1,
          pageSize: 10,
          totalPages: 4,
        },
      });
    }

    if (path.endsWith('/solicitudes') && method === 'POST') {
      return route.fulfill({
        status: 201,
        json: {
          id: 'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb',
          folio: 'SOL-2026-099',
          estatus: 'EnProceso',
          fechaVencimiento: '2026-06-30',
          diasRestantes: 15,
        },
      });
    }

    return route.fulfill({ status: 404 });
  });
}

test('vistas públicas y de acceso (/, login, registro, consulta y acceso denegado) son responsivas desde 320px hasta 2560px', async ({
  page,
}) => {
  await setupFullMockApi(page, null);

  for (const vp of [
    { name: 'mobile-320', width: 320, height: 568 },
    { name: 'mobile-landscape', width: 844, height: 390 },
    { name: 'tablet-768', width: 768, height: 1024 },
    { name: 'ultrawide-2560', width: 2560, height: 1440 },
  ]) {
    await page.setViewportSize({ width: vp.width, height: vp.height });

    await page.goto('/');
    await expect(page.getByRole('heading', { name: 'VyT Systems' })).toBeVisible();
    await assertNoHorizontalOverflow(page, `/ @ ${vp.name}`);

    await page.goto('/admin/login');
    await expect(page.getByRole('heading', { name: 'Gestión de Solicitudes' })).toBeVisible();
    await assertNoHorizontalOverflow(page, `/admin/login @ ${vp.name}`);

    if (vp.width <= 768) {
      const inputFontSize = await page
        .locator('#login-identifier')
        .evaluate((el) => parseFloat(el.ownerDocument.defaultView!.getComputedStyle(el).fontSize));
      expect(inputFontSize).toBeGreaterThanOrEqual(16);
    }

    await page.goto('/registro');
    await expect(page.getByRole('heading', { name: 'Crear una cuenta' })).toBeVisible();
    await assertNoHorizontalOverflow(page, `/registro @ ${vp.name}`);
  }

  await setupFullMockApi(page, 'Consulta');
  await page.setViewportSize({ width: 320, height: 568 });
  await page.goto('/consulta/dashboard');
  await expect(page.getByRole('heading', { name: 'Panel de Consulta' })).toBeVisible();
  await assertNoHorizontalOverflow(page, '/consulta/dashboard @ 320px');

  await page.goto('/admin/dashboard');
  await expect(page.getByRole('heading', { name: 'Acceso denegado' })).toBeVisible();
  await assertNoHorizontalOverflow(page, 'Acceso denegado @ 320px');
});

test('Dashboard, Listado (+ Filtros y Modal), Nueva (+ Confirmación), Editar y Detalle V07 escalan sin desbordes de 320px a 2560px', async ({
  page,
}) => {
  await setupFullMockApi(page, 'Administrador');

  // 1. Dashboard en todos los tamaños clave
  await page.goto('/admin/dashboard');
  await expect(page.getByTestId('kpi-value-total')).toHaveText('128');

  for (const vp of VIEWPORTS) {
    await page.setViewportSize({ width: vp.width, height: vp.height });
    await assertNoHorizontalOverflow(page, `Dashboard @ ${vp.name}`);
  }

  // En monitor 2560px el contenedor se centra con max-width controlado
  const dashBox2560 = await page.locator('.dashboard-page').boundingBox();
  expect(dashBox2560!.width).toBeLessThanOrEqual(1720);
  expect(dashBox2560!.x).toBeGreaterThan(280);

  // 2. Listado V04 + Popover de Filtros + Modal Eliminar en móvil estrecho (320px), tablet y 2560px
  await page.goto('/admin/solicitudes');
  await expect(page.getByText('SOL-2026-001', { exact: true })).toBeVisible();

  for (const vp of VIEWPORTS) {
    await page.setViewportSize({ width: vp.width, height: vp.height });
    await assertNoHorizontalOverflow(page, `Listado V04 @ ${vp.name}`);
  }

  await page.setViewportSize({ width: 320, height: 568 });
  await page.getByRole('button', { name: /^Filtros/ }).click();
  const popover = page.getByRole('dialog', { name: 'Filtros de solicitudes' });
  await expect(popover).toBeVisible();
  await popover.getByLabel('Días restantes').selectOption('custom');
  const popoverBox = await popover.boundingBox();
  expect(popoverBox!.x).toBeGreaterThanOrEqual(8);
  expect(popoverBox!.x + popoverBox!.width).toBeLessThanOrEqual(320);
  await assertNoHorizontalOverflow(page, 'Popover de filtros @ 320px');
  await page.keyboard.press('Escape');

  await page.getByRole('button', { name: 'Eliminar solicitud SOL-2026-001', exact: true }).click();
  await expect(page.getByRole('dialog')).toContainText('¿Eliminar solicitud?');
  await assertNoHorizontalOverflow(page, 'Modal Eliminar @ 320px');
  await page.keyboard.press('Escape');

  // 3. Nueva solicitud + Confirmación en móvil 320px y rotación de drawer móvil -> tablet
  await page.setViewportSize({ width: 390, height: 844 });
  await page.goto('/admin/solicitudes/nueva');
  await expect(page.getByLabel(/Asunto corto/i)).toBeVisible();

  // Abrir drawer móvil y rotar a tablet (1024x768): debe cerrar drawer y liberar inert automáticamente
  await page.getByRole('button', { name: 'Abrir menú lateral' }).click();
  await expect(page.locator('.admin-main-wrapper')).toHaveAttribute('inert', '');
  await page.setViewportSize({ width: 1024, height: 768 });
  await expect(page.locator('.admin-main-wrapper')).not.toHaveAttribute('inert', '');

  // Verificar 320px en formulario y pantalla de confirmación
  await page.setViewportSize({ width: 320, height: 568 });
  const asuntoFontSize = await page
    .getByLabel(/Asunto corto/i)
    .evaluate((el) => parseFloat(el.ownerDocument.defaultView!.getComputedStyle(el).fontSize));
  expect(asuntoFontSize).toBeGreaterThanOrEqual(16);
  await assertNoHorizontalOverflow(page, 'Nueva Solicitud @ 320px');

  await page.getByRole('button', { name: 'Generar folio automático' }).click();
  await page.getByLabel(/Fecha de entrega/i).fill(getMexicoCityDateOffset(-1));
  await page.getByLabel(/Hora de entrega/i).fill('10:30');
  await page.getByRole('combobox', { name: /Área o dependencia receptora/i }).click();
  await page.getByRole('option', { name: 'Secretaría de Obras Públicas' }).click();
  await page.getByLabel(/Asunto corto/i).fill('Solicitud de prueba responsiva');
  await page.getByLabel(/Medio de entrega/i).selectOption('Digital');
  await page.getByLabel(/Estatus de entrega/i).selectOption('EnProceso');
  await page.getByLabel(/Tipo de solicitud/i).selectOption('Informacion');
  await page.getByLabel(/Evidencia que se lleva a cabo/i).selectOption('Carpeta');
  await page.getByLabel(/¿Tiene acuse\?/i).selectOption('si');
  await page.getByLabel(/Tipo de acuse/i).selectOption('Sello');
  await page.getByLabel(/Plazo de vencimiento/i).fill(getMexicoCityDateOffset(10));
  await page.getByRole('button', { name: 'Guardar' }).click();
  await page.getByRole('dialog').getByRole('button', { name: 'Registrar' }).click();

  await expect(page.getByText('Resumen de solicitud registrada')).toBeVisible();
  await assertNoHorizontalOverflow(page, 'Confirmación Nueva Solicitud @ 320px');

  // 4. Editar solicitud en 320px (3 botones sin desbordar), 1024px y 2560px
  await page.goto('/admin/solicitudes/SOL-2026-001/editar');
  await expect(page.getByLabel(/Asunto corto/i)).toHaveValue(
    'Rehabilitación integral de red hidráulica en sector norte',
  );
  for (const vp of VIEWPORTS) {
    await page.setViewportSize({ width: vp.width, height: vp.height });
    await assertNoHorizontalOverflow(page, `Editar Solicitud @ ${vp.name}`);
  }

  // En 2560px la tarjeta de formulario queda centrada
  const editCard2560 = await page.locator('.solicitud-card').boundingBox();
  expect(editCard2560!.x).toBeGreaterThan(400);

  // 5. Detalle V07 completo con apelaciones desplegadas en todos los tamaños
  await page.goto('/admin/solicitudes/SOL-2026-001');
  await expect(page.getByRole('heading', { name: 'Detalle de solicitud' })).toBeVisible();
  await expect(page.getByText('AP-01/2026')).toBeVisible();

  for (const vp of VIEWPORTS) {
    await page.setViewportSize({ width: vp.width, height: vp.height });
    await assertNoHorizontalOverflow(page, `Detalle V07 @ ${vp.name}`);
  }
});
