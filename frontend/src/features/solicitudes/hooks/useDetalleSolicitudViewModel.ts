import { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { useLocation, useNavigate } from 'react-router-dom';
import { HttpClientError } from '../../../core/api/httpClient';
import { clearCsrfToken } from '../../auth/api/authApi';
import { sessionKey } from '../../auth/hooks/useSessionViewModel';
import {
  descargarRecursoAdjunto,
  obtenerDetalleSolicitud,
} from '../api/solicitudesApi';
import type {
  AdjuntoActionMode,
  AdjuntoInlineErrorState,
  SolicitudArchivoAdjuntoDto,
} from '../types/solicitudes.types';
import {
  type DetalleSolicitudViewData,
  mapSolicitudDetalleToViewData,
  resolveRecursoTarget,
  sanitizeFromListadoPath,
  toSafeDisplayBlob,
} from './solicitudesDetalleUtils';

export type { DetalleSolicitudViewData } from './solicitudesDetalleUtils';
export type DetalleLoadErrorType = 'none' | 'b04' | 'unauthorized' | 'forbidden';

const OBJECT_URL_TTL_MS = 60_000;

function readInitialMobileViewport(): boolean {
  if (typeof window === 'undefined' || typeof window.matchMedia !== 'function') {
    return false;
  }
  return window.matchMedia('(max-width: 768px)').matches;
}

function triggerBrowserDownload(href: string, fileName: string, external = false): void {
  if (typeof document === 'undefined') return;
  const anchor = document.createElement('a');
  anchor.href = href;
  anchor.download = fileName || 'archivo';
  anchor.rel = 'noopener noreferrer';
  if (external) {
    anchor.target = '_blank';
  }
  anchor.style.display = 'none';
  document.body.appendChild(anchor);
  anchor.click();
  document.body.removeChild(anchor);
}

function triggerSafeBlankOpen(href: string): void {
  if (typeof window === 'undefined') return;
  window.open(href, '_blank', 'noopener,noreferrer');
}

export function useDetalleSolicitudViewModel(routeFolio: string) {
  const navigate = useNavigate();
  const location = useLocation();
  const queryClient = useQueryClient();

  const fromListado = useMemo(() => {
    const stateObj = (location.state ?? null) as { fromListado?: unknown } | null;
    return sanitizeFromListadoPath(stateObj?.fromListado);
  }, [location.state]);

  const [activeFolio, setActiveFolio] = useState(routeFolio);
  const [adjuntoErrors, setAdjuntoErrors] = useState<Record<string, AdjuntoInlineErrorState>>({});
  const [adjuntoBusyId, setAdjuntoBusyId] = useState<string | null>(null);
  const [acuseActionError, setAcuseActionError] = useState<string | null>(null);
  const [isAcuseBusy, setIsAcuseBusy] = useState(false);
  const [isMobileViewport, setIsMobileViewport] = useState<boolean>(readInitialMobileViewport);

  if (activeFolio !== routeFolio) {
    setActiveFolio(routeFolio);
    setAdjuntoErrors({});
    setAdjuntoBusyId(null);
    setAcuseActionError(null);
    setIsAcuseBusy(false);
  }

  const inFlightAdjuntosRef = useRef<Set<string>>(new Set());
  const inFlightAcuseRef = useRef(false);
  const adjuntoControlRefs = useRef<Record<string, HTMLButtonElement | null>>({});
  const acuseControlRef = useRef<HTMLButtonElement | null>(null);
  const objectUrlTimersRef = useRef<Map<string, number>>(new Map());

  useEffect(() => {
    if (typeof window === 'undefined' || typeof window.matchMedia !== 'function') {
      return;
    }
    const mql = window.matchMedia('(max-width: 768px)');
    setIsMobileViewport(mql.matches);
    const onChange = (event: MediaQueryListEvent) => {
      setIsMobileViewport(event.matches);
    };
    mql.addEventListener('change', onChange);
    return () => mql.removeEventListener('change', onChange);
  }, []);

  const scheduleObjectUrlRevoke = useCallback((objectUrl: string) => {
    if (typeof window === 'undefined') return;
    const timerId = window.setTimeout(() => {
      URL.revokeObjectURL(objectUrl);
      objectUrlTimersRef.current.delete(objectUrl);
    }, OBJECT_URL_TTL_MS);
    objectUrlTimersRef.current.set(objectUrl, timerId);
  }, []);

  useEffect(() => {
    const timersMap = objectUrlTimersRef.current;
    return () => {
      for (const [objectUrl, timerId] of timersMap.entries()) {
        window.clearTimeout(timerId);
        URL.revokeObjectURL(objectUrl);
      }
      timersMap.clear();
    };
  }, []);

  const detalleQuery = useQuery({
    queryKey: ['solicitudes', 'detalle', routeFolio],
    queryFn: async () => {
      try {
        return await obtenerDetalleSolicitud(routeFolio);
      } catch (error) {
        if (error instanceof HttpClientError && error.statusCode === 401) {
          clearCsrfToken();
          void queryClient.invalidateQueries({ queryKey: sessionKey });
        }
        throw error;
      }
    },
    staleTime: 0,
    gcTime: 0,
    refetchOnMount: 'always',
    retry: false,
    refetchOnWindowFocus: false,
    refetchOnReconnect: false,
  });

  const isLoading = detalleQuery.isFetching || !detalleQuery.isFetchedAfterMount;

  const isNotFound = useMemo(() => {
    if (isLoading || !detalleQuery.isError) return false;
    return (
      detalleQuery.error instanceof HttpClientError &&
      (detalleQuery.error.statusCode === 404 || detalleQuery.error.statusCode === 410)
    );
  }, [detalleQuery.error, detalleQuery.isError, isLoading]);

  useEffect(() => {
    if (!isNotFound) return;
    const normalizedTarget = routeFolio.trim().toUpperCase();
    queryClient.removeQueries({
      predicate: (query) => {
        const key = query.queryKey;
        if (key[0] !== 'solicitudes') return false;
        if (key[1] !== 'edicion' && key[1] !== 'detalle') return false;
        return typeof key[2] === 'string' && key[2].trim().toUpperCase() === normalizedTarget;
      },
    });
    void queryClient.invalidateQueries({
      queryKey: ['solicitudes', 'listado'],
      refetchType: 'none',
    });
  }, [isNotFound, queryClient, routeFolio]);

  const loadErrorType: DetalleLoadErrorType = useMemo(() => {
    if (isLoading || isNotFound || !detalleQuery.isError) return 'none';
    if (detalleQuery.error instanceof HttpClientError) {
      if (detalleQuery.error.statusCode === 401) return 'unauthorized';
      if (detalleQuery.error.statusCode === 403) return 'forbidden';
    }
    return 'b04';
  }, [detalleQuery.error, detalleQuery.isError, isLoading, isNotFound]);

  const viewData: DetalleSolicitudViewData | null = useMemo(() => {
    if (isLoading || isNotFound || loadErrorType !== 'none' || !detalleQuery.data) {
      return null;
    }
    return mapSolicitudDetalleToViewData(detalleQuery.data.detalle);
  }, [detalleQuery.data, isLoading, isNotFound, loadErrorType]);

  const registerAdjuntoControlRef = useCallback(
    (adjuntoId: string, mode: AdjuntoActionMode) => (el: HTMLButtonElement | null) => {
      const key = `${adjuntoId}:${mode}`;
      if (el) {
        adjuntoControlRefs.current[key] = el;
      } else {
        delete adjuntoControlRefs.current[key];
      }
    },
    [],
  );

  const registerAcuseControlRef = useCallback((el: HTMLButtonElement | null) => {
    acuseControlRef.current = el;
  }, []);

  const executeAdjuntoAction = useCallback(
    async (
      archivo: SolicitudArchivoAdjuntoDto,
      mode: AdjuntoActionMode,
      restoreRowControlFocus = false,
    ) => {
      const rawUrl = mode === 'ver' ? archivo.verUrl : archivo.descargarUrl;
      const target = resolveRecursoTarget(rawUrl);
      const controlKey = `${archivo.id}:${mode}`;

      if (target.kind === 'invalid') {
        setAdjuntoErrors((prev) => ({
          ...prev,
          [archivo.id]: {
            message: 'El enlace no es válido o no responde.',
            lastAction: mode,
            canRetry: false,
          },
        }));
        if (!restoreRowControlFocus) {
          adjuntoControlRefs.current[controlKey]?.focus();
        }
        return;
      }

      if (target.kind === 'external-http') {
        setAdjuntoErrors((prev) => {
          if (!prev[archivo.id]) return prev;
          const next = { ...prev };
          delete next[archivo.id];
          return next;
        });

        if (mode === 'descargar') {
          triggerBrowserDownload(target.url, archivo.nombre, true);
        } else {
          triggerSafeBlankOpen(target.url);
        }

        requestAnimationFrame(() => {
          adjuntoControlRefs.current[controlKey]?.focus();
        });
        return;
      }

      if (inFlightAdjuntosRef.current.has(archivo.id)) {
        return;
      }

      inFlightAdjuntosRef.current.add(archivo.id);
      setAdjuntoBusyId(archivo.id);

      try {
        const { blob, contentType } = await descargarRecursoAdjunto(target.url);
        setAdjuntoErrors((prev) => {
          if (!prev[archivo.id]) return prev;
          const next = { ...prev };
          delete next[archivo.id];
          return next;
        });

        const safeBlob = mode === 'ver' ? toSafeDisplayBlob(blob, contentType) : blob;
        const objectUrl = URL.createObjectURL(safeBlob);
        scheduleObjectUrlRevoke(objectUrl);

        if (mode === 'descargar') {
          triggerBrowserDownload(objectUrl, archivo.nombre, false);
        } else {
          triggerSafeBlankOpen(objectUrl);
        }

        requestAnimationFrame(() => {
          adjuntoControlRefs.current[controlKey]?.focus();
        });
      } catch (error) {
        if (error instanceof HttpClientError && error.statusCode === 401) {
          clearCsrfToken();
          void queryClient.invalidateQueries({ queryKey: sessionKey });
          return;
        }

        setAdjuntoErrors((prev) => ({
          ...prev,
          [archivo.id]: {
            message: `No se pudo abrir “${archivo.nombre}”. El archivo no está disponible.`,
            lastAction: mode,
            canRetry: true,
          },
        }));

        if (!restoreRowControlFocus) {
          requestAnimationFrame(() => {
            adjuntoControlRefs.current[controlKey]?.focus();
          });
        }
      } finally {
        inFlightAdjuntosRef.current.delete(archivo.id);
        setAdjuntoBusyId((curr) => (curr === archivo.id ? null : curr));
      }
    },
    [queryClient, scheduleObjectUrlRevoke],
  );

  const handleAdjuntoAction = useCallback(
    (archivo: SolicitudArchivoAdjuntoDto, mode: AdjuntoActionMode) => {
      void executeAdjuntoAction(archivo, mode, false);
    },
    [executeAdjuntoAction],
  );

  const retryAdjuntoAction = useCallback(
    (archivo: SolicitudArchivoAdjuntoDto) => {
      const lastMode: AdjuntoActionMode =
        adjuntoErrors[archivo.id]?.lastAction ?? (archivo.verUrl ? 'ver' : 'descargar');
      void executeAdjuntoAction(archivo, lastMode, true);
    },
    [adjuntoErrors, executeAdjuntoAction],
  );

  const handleOpenAcuse = useCallback(
    async (fromRetry = false) => {
      if (!viewData || viewData.archivoAcuseState.status !== 'internal-api') return;
      if (inFlightAcuseRef.current) return;

      const { url, label } = viewData.archivoAcuseState;
      inFlightAcuseRef.current = true;
      setIsAcuseBusy(true);

      try {
        const { blob, contentType } = await descargarRecursoAdjunto(url);
        setAcuseActionError(null);
        const safeBlob = toSafeDisplayBlob(blob, contentType);
        const objectUrl = URL.createObjectURL(safeBlob);
        scheduleObjectUrlRevoke(objectUrl);
        triggerSafeBlankOpen(objectUrl);
        requestAnimationFrame(() => {
          acuseControlRef.current?.focus();
        });
      } catch (error) {
        if (error instanceof HttpClientError && error.statusCode === 401) {
          clearCsrfToken();
          void queryClient.invalidateQueries({ queryKey: sessionKey });
          return;
        }
        setAcuseActionError(`No se pudo abrir “${label}”. El archivo no está disponible.`);
        if (!fromRetry) {
          requestAnimationFrame(() => {
            acuseControlRef.current?.focus();
          });
        }
      } finally {
        inFlightAcuseRef.current = false;
        setIsAcuseBusy(false);
      }
    },
    [queryClient, scheduleObjectUrlRevoke, viewData],
  );

  const retryLoad = useCallback(() => {
    void detalleQuery.refetch();
  }, [detalleQuery]);

  const volver = useCallback(() => {
    queryClient.removeQueries({ queryKey: ['solicitudes', 'detalle', routeFolio] });
    navigate(fromListado ?? '/admin/solicitudes');
  }, [fromListado, navigate, queryClient, routeFolio]);

  const irASolicitudesMenu = useCallback(() => {
    queryClient.removeQueries({ queryKey: ['solicitudes', 'detalle', routeFolio] });
    navigate('/admin/solicitudes');
  }, [navigate, queryClient, routeFolio]);

  const irADashboard = useCallback(() => {
    queryClient.removeQueries({ queryKey: ['solicitudes', 'detalle', routeFolio] });
    navigate('/admin/dashboard');
  }, [navigate, queryClient, routeFolio]);

  const irAEditar = useCallback(() => {
    if (!viewData) return;
    const encodedFolio = encodeURIComponent(viewData.folio);
    queryClient.removeQueries({ queryKey: ['solicitudes', 'detalle'] });
    navigate(`/admin/solicitudes/${encodedFolio}/editar`, {
      state: {
        fromDetalle: `/admin/solicitudes/${encodedFolio}`,
        ...(fromListado ? { fromListado } : {}),
      },
    });
  }, [fromListado, navigate, queryClient, viewData]);

  return {
    folioTitle: viewData?.folio ?? routeFolio,
    isLoading,
    isNotFound,
    loadErrorType,
    detalle: viewData,
    isMobileViewport,
    adjuntoErrors,
    adjuntoBusyId,
    acuseActionError,
    isAcuseBusy,
    registerAdjuntoControlRef,
    registerAcuseControlRef,
    handleAdjuntoAction,
    retryAdjuntoAction,
    handleOpenAcuse,
    retryLoad,
    volver,
    irASolicitudesMenu,
    irADashboard,
    irAEditar,
  };
}
