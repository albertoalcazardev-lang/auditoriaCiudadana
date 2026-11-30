using Microsoft.Extensions.Primitives;
using VyTSystems.API.Contracts.Solicitudes;
using VyTSystems.Application.Common.Results;
using VyTSystems.Application.Solicitudes.Crear;
using VyTSystems.Application.Solicitudes.Editar;
using VyTSystems.Application.Solicitudes.Eliminar;
using VyTSystems.Application.Solicitudes.Listar;
using VyTSystems.Application.Solicitudes.ObtenerDetalle;
using VyTSystems.Application.Solicitudes.ObtenerParaEdicion;

namespace VyTSystems.API.Validators.Solicitudes;

public interface ISolicitudesValidator
{
    Result<ListarSolicitudesQuery> ValidarListar(ListarSolicitudesRequest? request);

    Result<ListarSolicitudesQuery> ValidarListar(
        ListarSolicitudesRequest? request,
        IQueryCollection query);

    Result<ObtenerDetalleSolicitudQuery> ValidarObtenerDetalle(string? folio);

    Result<ObtenerDetalleSolicitudQuery> ValidarObtenerDetalle(
        string? folio,
        IQueryCollection query);

    Result<ObtenerSolicitudParaEdicionQuery> ValidarObtenerParaEdicion(string? folio);

    Result<ObtenerSolicitudParaEdicionQuery> ValidarObtenerParaEdicion(
        string? folio,
        IQueryCollection query);

    Result<CrearSolicitudCommand> ValidarCrear(
        CrearSolicitudRequest? request,
        string? idempotencyKey);

    Result<CrearSolicitudCommand> ValidarCrear(
        CrearSolicitudRequest? request,
        string? idempotencyKey,
        IHeaderDictionary headers);

    Result<EditarSolicitudCommand> ValidarActualizar(
        string? id,
        ActualizarSolicitudRequest? request);

    Result<EditarSolicitudCommand> ValidarActualizar(
        string? id,
        ActualizarSolicitudRequest? request,
        StringValues ifMatchHeaders);

    Result<EliminarSolicitudCommand> ValidarEliminar(string? id);

    Result<EliminarSolicitudCommand> ValidarEliminar(
        string? id,
        StringValues ifMatchHeaders);
}
