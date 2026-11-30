using MediatR;
using VyTSystems.API.Contracts.Common;
using VyTSystems.API.Contracts.Solicitudes;
using VyTSystems.API.Contracts.Solicitudes.Detalle;
using VyTSystems.API.Extensions;
using VyTSystems.API.Mappers.Solicitudes;
using VyTSystems.API.Validators.Solicitudes;
using VyTSystems.Application.Common.Results;
using VyTSystems.Application.Solicitudes.Catalogos;

namespace VyTSystems.API.Orchestrators.Solicitudes;

public sealed class SolicitudesOrchestrator(
    ISender sender,
    ISolicitudesValidator validator,
    ISolicitudesContractMapper mapper) : ISolicitudesOrchestrator
{
    public async Task<Result<ListadoSolicitudesResponse>> ListarAsync(
        ListarSolicitudesRequest? request,
        CancellationToken cancellationToken = default)
    {
        var validation = validator.ValidarListar(request);
        if (validation.IsFailure)
        {
            return validation.PropagateFailure<ListadoSolicitudesResponse>();
        }

        var result = await sender.Send(validation.Value, cancellationToken);
        return result.MapTo(mapper.ToListadoResponse);
    }

    public async Task<Result<SolicitudesCatalogosResponse>> ObtenerCatalogosAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(new ObtenerCatalogosSolicitudQuery(), cancellationToken);
        return result.MapTo(mapper.ToCatalogosResponse);
    }

    public async Task<Result<VersionedResponse<SolicitudDetalleResponse>>> ObtenerDetalleAsync(
        string? folio,
        CancellationToken cancellationToken = default)
    {
        var validation = validator.ValidarObtenerDetalle(folio);
        if (validation.IsFailure)
        {
            return validation.PropagateFailure<VersionedResponse<SolicitudDetalleResponse>>();
        }

        var result = await sender.Send(validation.Value, cancellationToken);
        return result.MapTo(mapper.ToDetalleVersionedResponse);
    }

    public async Task<Result<VersionedResponse<SolicitudEdicionResponse>>> ObtenerParaEdicionAsync(
        string? folio,
        CancellationToken cancellationToken = default)
    {
        var validation = validator.ValidarObtenerParaEdicion(folio);
        if (validation.IsFailure)
        {
            return validation.PropagateFailure<VersionedResponse<SolicitudEdicionResponse>>();
        }

        var result = await sender.Send(validation.Value, cancellationToken);
        return result.MapTo(mapper.ToEdicionVersionedResponse);
    }

    public async Task<Result<IdempotentCreationResponse<CrearSolicitudResponse>>> CrearAsync(
        CrearSolicitudRequest? request,
        string? idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        var validation = validator.ValidarCrear(request, idempotencyKey);
        if (validation.IsFailure)
        {
            return validation.PropagateFailure<IdempotentCreationResponse<CrearSolicitudResponse>>();
        }

        var result = await sender.Send(validation.Value, cancellationToken);
        return result.MapTo(mapper.ToCreacionResponse);
    }

    public async Task<Result<VersionedResponse<SolicitudEdicionResponse>>> ActualizarAsync(
        string? id,
        ActualizarSolicitudRequest? request,
        CancellationToken cancellationToken = default)
    {
        var validation = validator.ValidarActualizar(id, request);
        if (validation.IsFailure)
        {
            return validation.PropagateFailure<VersionedResponse<SolicitudEdicionResponse>>();
        }

        var result = await sender.Send(validation.Value, cancellationToken);
        return result.MapTo(mapper.ToEdicionVersionedResponse);
    }

    public async Task<Result> EliminarAsync(
        string? id,
        CancellationToken cancellationToken = default)
    {
        var validation = validator.ValidarEliminar(id);
        if (validation.IsFailure)
        {
            return validation.PropagateFailure();
        }

        return await sender.Send(validation.Value, cancellationToken);
    }
}
