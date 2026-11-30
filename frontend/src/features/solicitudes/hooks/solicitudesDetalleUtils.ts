import type {
  ArchivoTipoBadgeVariant,
  SolicitudApelacionItemDto,
  SolicitudDetalleDto,
  SolicitudHistorialEventoDto,
} from '../types/solicitudes.types';
import { formatIsoToDdMmYyyy, MEXICO_CITY_TIMEZONE } from './solicitudesDateUtils';
import {
  formatEstatusEfectivoLabel,
  getEstatusBadgeModifier,
} from './solicitudesListadoUtils';

const mexicoCityUtcFormatter = new Intl.DateTimeFormat('es-MX', {
  timeZone: MEXICO_CITY_TIMEZONE,
  year: 'numeric',
  month: '2-digit',
  day: '2-digit',
  hour: '2-digit',
  minute: '2-digit',
  hourCycle: 'h23',
});

const UNSAFE_INLINE_BLOB_MIMES = new Set([
  'text/html',
  'application/xhtml+xml',
  'image/svg+xml',
  'text/xml',
  'application/xml',
  'text/javascript',
  'application/javascript',
]);

/**
 * Valida estrictamente que una URL sea absoluta y utilice únicamente esquemas http: o https:.
 * Rechaza javascript:, data:, ftp:, vbscript:, rutas relativas o texto malformado.
 */
export function parseSafeHttpUrl(raw: string | null | undefined): string | null {
  if (typeof raw !== 'string') return null;
  const trimmed = raw.trim();
  if (!trimmed) return null;
  if (/[\s\u0000-\u001F\u007F]/.test(trimmed)) return null;

  try {
    const parsed = new URL(trimmed);
    if (parsed.protocol !== 'http:' && parsed.protocol !== 'https:') {
      return null;
    }
    if (!parsed.hostname) {
      return null;
    }
    return parsed.toString();
  } catch {
    return null;
  }
}

export type ResolvedRecursoTarget =
  | { kind: 'internal-api'; url: string }
  | { kind: 'external-http'; url: string }
  | { kind: 'invalid' };

/**
 * Clasifica una URL de adjunto o acuse en:
 * - ruta interna /api/... sin traversal ni barras invertidas (gestionada mediante fetch autenticado)
 * - URL externa http:/https: segura
 * - inválida / esquema prohibido
 */
export function resolveRecursoTarget(rawUrl: string | null | undefined): ResolvedRecursoTarget {
  if (typeof rawUrl !== 'string') return { kind: 'invalid' };
  const trimmed = rawUrl.trim();
  if (!trimmed || /[\s\u0000-\u001F\u007F]/.test(trimmed)) {
    return { kind: 'invalid' };
  }

  if (trimmed.startsWith('/')) {
    if (
      trimmed.startsWith('//') ||
      trimmed.includes('\\') ||
      /(^|\/)\.\.(\/|$|\?|#)/.test(trimmed)
    ) {
      return { kind: 'invalid' };
    }

    try {
      const parsed = new URL(trimmed, 'https://vyt.local');
      if (parsed.pathname === '/api' || parsed.pathname.startsWith('/api/')) {
        return { kind: 'internal-api', url: `${parsed.pathname}${parsed.search}` };
      }
    } catch {
      return { kind: 'invalid' };
    }

    return { kind: 'invalid' };
  }

  const safeHttp = parseSafeHttpUrl(trimmed);
  if (!safeHttp) {
    return { kind: 'invalid' };
  }

  if (typeof window !== 'undefined') {
    try {
      const parsed = new URL(safeHttp);
      if (
        parsed.origin === window.location.origin &&
        (parsed.pathname.startsWith('/api/') || parsed.pathname === '/api') &&
        !/(^|\/)\.\.(\/|$|\?|#)/.test(safeHttp)
      ) {
        return { kind: 'internal-api', url: `${parsed.pathname}${parsed.search}` };
      }
    } catch {
      return { kind: 'invalid' };
    }
  }

  return { kind: 'external-http', url: safeHttp };
}

/**
 * Neutraliza tipos MIME activos ejecutables (HTML/SVG/XML/JS) antes de crear un blob: URL
 * same-origin para impedir ejecución de scripts en la sesión autenticada.
 */
export function toSafeDisplayBlob(blob: Blob, contentType: string): Blob {
  const normalizedMime = (contentType || blob.type || '')
    .split(';')[0]
    .trim()
    .toLowerCase();

  if (!normalizedMime || UNSAFE_INLINE_BLOB_MIMES.has(normalizedMime)) {
    return new Blob([blob], { type: 'application/octet-stream' });
  }

  return blob;
}

/**
 * Convierte un timestamp ISO-8601 UTC a DD/MM/AAAA HH:mm en zona America/Mexico_City.
 */
export function formatUtcToMexicoCityDateTime(isoUtc: string | null | undefined): string {
  if (typeof isoUtc !== 'string') return '—';
  const trimmed = isoUtc.trim();
  if (!trimmed) return '—';
  const parsedMs = Date.parse(trimmed);
  if (Number.isNaN(parsedMs)) return trimmed;

  const parts = mexicoCityUtcFormatter.formatToParts(new Date(parsedMs));
  const lookup = Object.fromEntries(parts.map((part) => [part.type, part.value]));

  const dayStr = (lookup.day ?? '01').padStart(2, '0');
  const monthStr = (lookup.month ?? '01').padStart(2, '0');
  const yearStr = lookup.year ?? '2026';
  const rawHour = lookup.hour ?? '00';
  const hourStr = (rawHour === '24' ? '00' : rawHour).padStart(2, '0');
  const minuteStr = (lookup.minute ?? '00').padStart(2, '0');

  return `${dayStr}/${monthStr}/${yearStr} ${hourStr}:${minuteStr}`;
}

/**
 * Formatea tamaño de archivo priorizando tamanoTexto cuando existe, o calculándolo desde bytes.
 */
export function formatArchivoTamano(
  tamanoTexto: string | null,
  tamanoBytes: number | null,
): string {
  if (tamanoTexto && tamanoTexto.trim()) {
    return tamanoTexto.trim();
  }
  if (typeof tamanoBytes !== 'number' || !Number.isFinite(tamanoBytes) || tamanoBytes < 0) {
    return '—';
  }
  if (tamanoBytes < 1024) {
    return `${Math.round(tamanoBytes)} B`;
  }
  if (tamanoBytes < 1024 * 1024) {
    const kb = (tamanoBytes / 1024).toFixed(1).replace(/\.0$/, '');
    return `${kb} KB`;
  }
  const mb = (tamanoBytes / (1024 * 1024)).toFixed(1).replace(/\.0$/, '');
  return `${mb} MB`;
}

/**
 * Determina variante visual y etiqueta del badge de tipo de archivo adjunto.
 */
export function getArchivoTipoBadge(tipo: string): {
  label: string;
  variant: ArchivoTipoBadgeVariant;
} {
  const raw = tipo.trim();
  const normalized = raw.toUpperCase();

  if (normalized === 'PDF') {
    return { label: 'PDF', variant: 'pdf' };
  }
  if (normalized === 'XLSX' || normalized === 'XLS' || normalized === 'CSV') {
    return { label: normalized === 'CSV' ? 'CSV' : 'XLSX', variant: 'xlsx' };
  }
  if (normalized === 'DOCX' || normalized === 'DOC') {
    return { label: 'DOCX', variant: 'docx' };
  }
  if (
    normalized === 'IMAGEN' ||
    normalized === 'PNG' ||
    normalized === 'JPG' ||
    normalized === 'JPEG' ||
    normalized === 'WEBP' ||
    normalized === 'GIF'
  ) {
    return {
      label: normalized === 'IMAGEN' ? 'Imagen' : normalized,
      variant: 'imagen',
    };
  }

  return { label: raw || 'Archivo', variant: 'other' };
}

export interface DetalleDiasPresentation {
  isEntregada: boolean;
  label: string;
  modifier: 'green' | 'orange' | 'red';
}

export function computeDetalleDiasPresentation(
  estatusEfectivo: string,
  diasRestantes: number,
): DetalleDiasPresentation {
  if (estatusEfectivo === 'Entregada') {
    return { isEntregada: true, label: '—', modifier: 'green' };
  }

  if (estatusEfectivo === 'Vencida' || diasRestantes <= 0) {
    return { isEntregada: false, label: '0 días', modifier: 'red' };
  }

  if (diasRestantes <= 7) {
    return {
      isEntregada: false,
      label: diasRestantes === 1 ? '1 día' : `${diasRestantes} días`,
      modifier: 'orange',
    };
  }

  return {
    isEntregada: false,
    label: `${diasRestantes} días`,
    modifier: 'green',
  };
}

/**
 * Ordena las apelaciones cronológicamente de forma ascendente por fecha (yyyy-MM-dd).
 */
export function sortApelacionesAsc(
  apelaciones: readonly SolicitudApelacionItemDto[],
): SolicitudApelacionItemDto[] {
  return [...apelaciones].sort(
    (a, b) => a.fecha.localeCompare(b.fecha) || a.numero.localeCompare(b.numero),
  );
}

/**
 * Ordena los eventos del seguimiento cronológicamente ascendente por ocurridoEnUtc,
 * preservando orden original ante empates o fechas no parseables.
 */
export function sortHistorialAsc(
  historial: readonly SolicitudHistorialEventoDto[],
): SolicitudHistorialEventoDto[] {
  return historial
    .map((item, idx) => ({
      item,
      idx,
      ts: Date.parse(item.ocurridoEnUtc),
    }))
    .sort((a, b) => {
      const aValid = !Number.isNaN(a.ts);
      const bValid = !Number.isNaN(b.ts);
      if (aValid && bValid && a.ts !== b.ts) {
        return a.ts - b.ts;
      }
      return a.idx - b.idx;
    })
    .map((entry) => entry.item);
}

export function sanitizeFromListadoPath(candidate: unknown): string | null {
  if (typeof candidate !== 'string') return null;
  const trimmed = candidate.trim();
  if (!trimmed || trimmed.startsWith('//')) return null;
  if (!/^\/admin\/solicitudes(\?.*)?$/.test(trimmed)) return null;
  return trimmed;
}

export function sanitizeFromDetallePath(candidate: unknown): string | null {
  if (typeof candidate !== 'string') return null;
  const trimmed = candidate.trim();
  if (!trimmed || trimmed.startsWith('//')) return null;
  if (!/^\/admin\/solicitudes\/[^/?#]+$/.test(trimmed)) return null;
  if (trimmed === '/admin/solicitudes/nueva') return null;
  return trimmed;
}

export interface DetalleSolicitudViewData {
  raw: SolicitudDetalleDto;
  folio: string;
  asunto: string;
  areaReceptora: string;
  medioEntregaNombre: string;
  estatusEfectivo: string;
  estatusEfectivoLabel: string;
  estatusEfectivoModifier: 'en-proceso' | 'entregada' | 'vencida';
  estatusEntregaLabel: string;
  estatusEntregaModifier: 'en-proceso' | 'entregada' | 'vencida';
  fechaEntregaFormatted: string;
  horaEntrega: string;
  fechaHoraEntregaFormatted: string;
  fechaVencimientoFormatted: string;
  dias: DetalleDiasPresentation;
  tipoSolicitudNombre: string;
  tipoEvidenciaNombre: string;
  tieneAcuse: boolean;
  tieneAcuseTexto: 'Sí' | 'No';
  tipoAcuseTexto: string;
  enlaceEvidenciaState:
    | { status: 'valid'; url: string }
    | { status: 'invalid'; errorMessage: string }
    | { status: 'empty'; label: string };
  archivoAcuseState:
    | { status: 'not-applicable'; label: string }
    | { status: 'external-link'; label: string; url: string }
    | { status: 'internal-api'; label: string; url: string }
    | { status: 'text-only'; label: string }
    | { status: 'invalid-url'; label: string; errorMessage: string }
    | { status: 'empty'; label: string };
  fechaAcuseTexto: string;
  observacionesState: {
    hasContent: boolean;
    text: string;
  };
}

/**
 * Transforma puramente el DTO devuelto por el servidor al modelo de vista de V07.
 */
export function mapSolicitudDetalleToViewData(dto: SolicitudDetalleDto): DetalleSolicitudViewData {
  const fechaEntregaFormatted = formatIsoToDdMmYyyy(dto.fechaEntrega);
  const fechaVencimientoFormatted = formatIsoToDdMmYyyy(dto.fechaVencimiento);
  const dias = computeDetalleDiasPresentation(dto.estatusEfectivo, dto.diasRestantes);

  let enlaceEvidenciaState: DetalleSolicitudViewData['enlaceEvidenciaState'];
  const rawEnlace = dto.enlaceEvidencia;
  if (rawEnlace === null || rawEnlace === undefined || rawEnlace.trim() === '') {
    enlaceEvidenciaState = {
      status: 'empty',
      label: dto.disponibilidad.enlaceEvidencia
        ? 'Sin enlace'
        : 'Sin enlace (fuente pendiente de integración)',
    };
  } else {
    const safeUrl = parseSafeHttpUrl(rawEnlace);
    if (safeUrl) {
      enlaceEvidenciaState = { status: 'valid', url: safeUrl };
    } else {
      enlaceEvidenciaState = {
        status: 'invalid',
        errorMessage: 'El enlace no es válido o no responde.',
      };
    }
  }

  let archivoAcuseState: DetalleSolicitudViewData['archivoAcuseState'];
  let fechaAcuseTexto: string;

  if (!dto.tieneAcuse) {
    archivoAcuseState = { status: 'not-applicable', label: 'No aplica' };
    fechaAcuseTexto = 'No aplica';
  } else {
    const nombreAcuse = dto.archivoAcuseNombre?.trim() || '';
    const rawAcuseUrl = dto.archivoAcuseUrl;

    if (rawAcuseUrl !== null && rawAcuseUrl !== undefined && rawAcuseUrl.trim() !== '') {
      const displayLabel = nombreAcuse || 'Archivo del acuse';
      const target = resolveRecursoTarget(rawAcuseUrl);
      if (target.kind === 'internal-api') {
        archivoAcuseState = {
          status: 'internal-api',
          label: displayLabel,
          url: target.url,
        };
      } else if (target.kind === 'external-http') {
        archivoAcuseState = {
          status: 'external-link',
          label: displayLabel,
          url: target.url,
        };
      } else {
        archivoAcuseState = {
          status: 'invalid-url',
          label: 'No disponible',
          errorMessage: 'El enlace no es válido o no responde.',
        };
      }
    } else if (nombreAcuse) {
      archivoAcuseState = { status: 'text-only', label: nombreAcuse };
    } else {
      archivoAcuseState = {
        status: 'empty',
        label: dto.disponibilidad.detalleAcuse
          ? 'Sin archivo registrado'
          : 'No disponible en el modelo actual',
      };
    }

    if (dto.fechaAcuse && dto.fechaAcuse.trim()) {
      fechaAcuseTexto = formatIsoToDdMmYyyy(dto.fechaAcuse);
    } else {
      fechaAcuseTexto = dto.disponibilidad.detalleAcuse
        ? 'Sin fecha registrada'
        : 'No disponible en el modelo actual';
    }
  }

  const trimmedObs = dto.observaciones?.trim() ?? '';
  const observacionesState = trimmedObs
    ? { hasContent: true, text: dto.observaciones!.trim() }
    : {
        hasContent: false,
        text: dto.disponibilidad.observaciones
          ? 'Sin observaciones registradas.'
          : 'Campo de observaciones no disponible en la fuente de datos actual.',
      };

  return {
    raw: dto,
    folio: dto.folio,
    asunto: dto.asunto,
    areaReceptora: dto.areaReceptora,
    medioEntregaNombre: dto.medioEntregaNombre,
    estatusEfectivo: dto.estatusEfectivo,
    estatusEfectivoLabel:
      dto.estatusEfectivoNombre || formatEstatusEfectivoLabel(dto.estatusEfectivo),
    estatusEfectivoModifier: getEstatusBadgeModifier(dto.estatusEfectivo),
    estatusEntregaLabel:
      dto.estatusEntregaNombre || formatEstatusEfectivoLabel(dto.estatusEntrega),
    estatusEntregaModifier: getEstatusBadgeModifier(dto.estatusEntrega),
    fechaEntregaFormatted,
    horaEntrega: dto.horaEntrega,
    fechaHoraEntregaFormatted: `${fechaEntregaFormatted} ${dto.horaEntrega}`,
    fechaVencimientoFormatted,
    dias,
    tipoSolicitudNombre: dto.tipoSolicitudNombre,
    tipoEvidenciaNombre: dto.tipoEvidenciaNombre,
    tieneAcuse: dto.tieneAcuse,
    tieneAcuseTexto: dto.tieneAcuse ? 'Sí' : 'No',
    tipoAcuseTexto: !dto.tieneAcuse ? 'No aplica' : dto.tipoAcuseNombre || 'No aplica',
    enlaceEvidenciaState,
    archivoAcuseState,
    fechaAcuseTexto,
    observacionesState,
  };
}
