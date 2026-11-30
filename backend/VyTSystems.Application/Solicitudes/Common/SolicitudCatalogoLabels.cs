using VyTSystems.Domain.Enums;

namespace VyTSystems.Application.Solicitudes.Common;

/// <summary>
/// Fuente única de etiquetas legibles de catálogos y estados de solicitudes compartida entre consulta de catálogos y detalle.
/// </summary>
public static class SolicitudCatalogoLabels
{
    public static string ObtenerNombre(MedioEntrega medioEntrega) =>
        medioEntrega switch
        {
            MedioEntrega.Digital => "Digital",
            MedioEntrega.Impreso => "Impreso",
            MedioEntrega.PortalWeb => "Portal web",
            MedioEntrega.CorreoElectronico => "Correo electrónico",
            _ => throw new ArgumentOutOfRangeException(nameof(medioEntrega), medioEntrega, "Medio de entrega no soportado.")
        };

    public static string ObtenerNombre(EstatusEntrega estatusEntrega) =>
        estatusEntrega switch
        {
            EstatusEntrega.EnProceso => "En proceso",
            EstatusEntrega.Entregada => "Entregada",
            _ => throw new ArgumentOutOfRangeException(nameof(estatusEntrega), estatusEntrega, "Estatus de entrega no soportado.")
        };

    public static string ObtenerNombre(EstatusEfectivo estatusEfectivo) =>
        estatusEfectivo switch
        {
            EstatusEfectivo.EnProceso => "En proceso",
            EstatusEfectivo.Entregada => "Entregada",
            EstatusEfectivo.Vencida => "Vencida",
            _ => throw new ArgumentOutOfRangeException(nameof(estatusEfectivo), estatusEfectivo, "Estatus efectivo no soportado.")
        };

    public static string ObtenerNombre(TipoSolicitud tipoSolicitud) =>
        tipoSolicitud switch
        {
            TipoSolicitud.Informacion => "Información",
            TipoSolicitud.Aclaracion => "Aclaración",
            TipoSolicitud.Otro => "Otro",
            _ => throw new ArgumentOutOfRangeException(nameof(tipoSolicitud), tipoSolicitud, "Tipo de solicitud no soportado.")
        };

    public static string ObtenerNombre(TipoEvidencia tipoEvidencia) =>
        tipoEvidencia switch
        {
            TipoEvidencia.Carpeta => "Carpeta",
            TipoEvidencia.Link => "Link",
            _ => throw new ArgumentOutOfRangeException(nameof(tipoEvidencia), tipoEvidencia, "Tipo de evidencia no soportado.")
        };

    public static string ObtenerNombre(TipoAcuse tipoAcuse) =>
        tipoAcuse switch
        {
            TipoAcuse.Sello => "Sello",
            TipoAcuse.Folio => "Folio",
            TipoAcuse.Electronico => "Electrónico",
            TipoAcuse.NoAplica => "No aplica",
            _ => throw new ArgumentOutOfRangeException(nameof(tipoAcuse), tipoAcuse, "Tipo de acuse no soportado.")
        };
}
