using VyTSystems.Application.Common.Results;
using VyTSystems.Application.Solicitudes.Common;
using VyTSystems.Application.Solicitudes.ObtenerDetalle;
using VyTSystems.Domain.Enums;
using VyTSystems.Domain.Repositories;

namespace VyTSystems.UnitTests.Application;

public sealed class ObtenerDetalleSolicitudTests
{
    private static readonly Guid AreaId = Guid.Parse("01950000-0000-7000-8000-000000000004");
    private const string VersionHex = "0123456789abcdef0123456789abcdef";

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    private sealed class StubDetalleReadRepository(
        Func<string, LecturaSolicitudDetalleOutcome> responder) : ISolicitudDetalleReadRepository
    {
        public string? UltimoFolioNormalizado { get; private set; }

        public Task<LecturaSolicitudDetalleOutcome> ObtenerPorFolioNormalizadoAsync(
            string folioNormalizado,
            CancellationToken cancellationToken = default)
        {
            UltimoFolioNormalizado = folioNormalizado;
            return Task.FromResult(responder(folioNormalizado));
        }
    }

    private static SolicitudDetalleProyeccion CrearProyeccion(
        string folio = "00077-AbC/2026_1.0",
        bool esFolioAutomatico = false,
        DateOnly? fechaEntrega = null,
        TimeOnly? horaEntrega = null,
        string areaNombre = "Auditoría interna",
        MedioEntrega medioEntrega = MedioEntrega.CorreoElectronico,
        EstatusEntrega estatusEntrega = EstatusEntrega.EnProceso,
        TipoSolicitud tipoSolicitud = TipoSolicitud.Aclaracion,
        TipoEvidencia tipoEvidencia = TipoEvidencia.Link,
        bool tieneAcuse = true,
        TipoAcuse tipoAcuse = TipoAcuse.Electronico,
        DateOnly? fechaVencimiento = null,
        DateTime? creadoEnUtc = null) =>
        new(
            Id: Guid.Parse("01950000-0000-7000-8000-000000000099"),
            Folio: folio,
            EsFolioAutomatico: esFolioAutomatico,
            FechaEntrega: fechaEntrega ?? new DateOnly(2026, 5, 10),
            HoraEntrega: horaEntrega ?? new TimeOnly(9, 5),
            AreaReceptoraId: AreaId,
            AreaReceptoraNombre: areaNombre,
            Asunto: "Revisión documental integral",
            MedioEntrega: medioEntrega,
            EstatusEntrega: estatusEntrega,
            TipoSolicitud: tipoSolicitud,
            TipoEvidencia: tipoEvidencia,
            TieneAcuse: tieneAcuse,
            TipoAcuse: tipoAcuse,
            FechaVencimiento: fechaVencimiento ?? new DateOnly(2026, 5, 20),
            CreadoEnUtc: creadoEnUtc ?? new DateTime(2026, 5, 10, 15, 30, 45, DateTimeKind.Utc),
            VersionConcurrencia: VersionHex);

    [Theory]
    [InlineData("SOL-2026-001")]
    [InlineData("  00077-AbC/2026_1.0  ")]
    public void Validator_ConFolioValido_Pasa(string folio)
    {
        var validator = new ObtenerDetalleSolicitudValidator();
        var result = validator.Validate(new ObtenerDetalleSolicitudQuery(folio));
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("---")]
    [InlineData("./_-")]
    [InlineData("SOL 001")]
    [InlineData("SOL-001\n")]
    [InlineData("SOL\r001")]
    [InlineData("SOL\t001")]
    [InlineData("\0")]
    public void Validator_ConFolioInvalido_FallaEnPropiedadFolio(string? folio)
    {
        var validator = new ObtenerDetalleSolicitudValidator();
        var result = validator.Validate(new ObtenerDetalleSolicitudQuery(folio));
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(ObtenerDetalleSolicitudQuery.Folio));
    }

    [Fact]
    public void Validator_ConFolioMayorA100Caracteres_FallaEnPropiedadFolio()
    {
        var validator = new ObtenerDetalleSolicitudValidator();
        var folio101 = new string('A', 101);
        var result = validator.Validate(new ObtenerDetalleSolicitudQuery(folio101));
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(ObtenerDetalleSolicitudQuery.Folio));
    }

    [Fact]
    public async Task Handle_DiaExactoVencimientoEnCdmx_RetornaEnProcesoConCeroDiasHistorialUtcYDisponibilidadHonesta()
    {
        // 2026-05-21 03:30 UTC == 2026-05-20 21:30 America/Mexico_City (hoy == FechaVencimiento -> EnProceso con 0 días)
        var timeProvider = new FixedTimeProvider(new DateTimeOffset(2026, 5, 21, 3, 30, 0, TimeSpan.Zero));
        var proyeccion = CrearProyeccion(
            esFolioAutomatico: true,
            fechaEntrega: new DateOnly(2026, 5, 10),
            horaEntrega: new TimeOnly(9, 5),
            fechaVencimiento: new DateOnly(2026, 5, 20),
            creadoEnUtc: new DateTime(2026, 5, 10, 15, 30, 45, DateTimeKind.Unspecified));

        var repo = new StubDetalleReadRepository(_ => LecturaSolicitudDetalleOutcome.Encontrada(proyeccion));
        var handler = new ObtenerDetalleSolicitudHandler(repo, timeProvider);

        var result = await handler.Handle(new ObtenerDetalleSolicitudQuery("  00077-abc/2026_1.0  "), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("00077-ABC/2026_1.0", repo.UltimoFolioNormalizado);
        Assert.Equal(VersionHex, result.Value.VersionConcurrencia);

        var dto = result.Value.Solicitud;
        Assert.Equal(proyeccion.Id, dto.Id);
        Assert.Equal("00077-AbC/2026_1.0", dto.Folio);
        Assert.True(dto.EsFolioAutomatico);
        Assert.Equal("Revisión documental integral", dto.Asunto);
        Assert.Equal(AreaId, dto.AreaReceptoraId);
        Assert.Equal("Auditoría interna", dto.AreaReceptora);

        Assert.Equal("CorreoElectronico", dto.MedioEntrega);
        Assert.Equal("Correo electrónico", dto.MedioEntregaNombre);
        Assert.Equal("EnProceso", dto.EstatusEntrega);
        Assert.Equal("En proceso", dto.EstatusEntregaNombre);
        Assert.Equal("EnProceso", dto.EstatusEfectivo);
        Assert.Equal("En proceso", dto.EstatusEfectivoNombre);
        Assert.Equal("Aclaracion", dto.TipoSolicitud);
        Assert.Equal("Aclaración", dto.TipoSolicitudNombre);
        Assert.Equal("Link", dto.TipoEvidencia);
        Assert.Equal("Link", dto.TipoEvidenciaNombre);
        Assert.True(dto.TieneAcuse);
        Assert.Equal("Electronico", dto.TipoAcuse);
        Assert.Equal("Electrónico", dto.TipoAcuseNombre);

        Assert.Equal(new DateOnly(2026, 5, 10), dto.FechaEntrega);
        Assert.Equal(new TimeOnly(9, 5), dto.HoraEntrega);
        Assert.Equal(new DateOnly(2026, 5, 20), dto.FechaVencimiento);
        Assert.Equal(0, dto.DiasRestantes);
        Assert.Equal(TimeSpan.Zero, dto.CreadoEnUtc.Offset);
        Assert.Equal(new DateTimeOffset(2026, 5, 10, 15, 30, 45, TimeSpan.Zero), dto.CreadoEnUtc);

        Assert.False(dto.Disponibilidad.Observaciones);
        Assert.False(dto.Disponibilidad.EnlaceEvidencia);
        Assert.False(dto.Disponibilidad.DetalleAcuse);
        Assert.False(dto.Disponibilidad.Respuesta);
        Assert.False(dto.Disponibilidad.Amparo);
        Assert.False(dto.Disponibilidad.ArchivosAdjuntos);

        Assert.Null(dto.Observaciones);
        Assert.Null(dto.EnlaceEvidencia);
        Assert.Null(dto.ArchivoAcuseNombre);
        Assert.Null(dto.ArchivoAcuseUrl);
        Assert.Null(dto.FechaAcuse);
        Assert.Null(dto.Respuesta);
        Assert.Null(dto.Amparo);
        Assert.Empty(dto.ArchivosAdjuntos);

        var evento = Assert.Single(dto.Historial);
        Assert.Equal("registro-solicitud", evento.Id);
        Assert.Equal("Registrado", evento.Tipo);
        Assert.Equal("Solicitud registrada", evento.Titulo);
        Assert.Equal("Entrega documental declarada: 10/05/2026 09:05", evento.Detalle);
        Assert.Equal(dto.CreadoEnUtc, evento.OcurridoEnUtc);
        Assert.Null(evento.Actor);
    }

    [Fact]
    public async Task Handle_PrecedenciaEstatusEfectivo_EntregadaSuperaVencidaYVencidaSuperaEnProceso()
    {
        var vencimiento = new DateOnly(2026, 5, 20);

        // 1. hoy > FechaVencimiento con EstatusEntrega = EnProceso -> Vencida con 0 días
        var clockDespues = new FixedTimeProvider(new DateTimeOffset(2026, 5, 22, 15, 0, 0, TimeSpan.Zero));
        var resVencida = await new ObtenerDetalleSolicitudHandler(
            new StubDetalleReadRepository(_ => LecturaSolicitudDetalleOutcome.Encontrada(
                CrearProyeccion(estatusEntrega: EstatusEntrega.EnProceso, fechaVencimiento: vencimiento))),
            clockDespues).Handle(new ObtenerDetalleSolicitudQuery("SOL-2026-001"), CancellationToken.None);

        Assert.True(resVencida.IsSuccess);
        Assert.Equal("EnProceso", resVencida.Value.Solicitud.EstatusEntrega);
        Assert.Equal("En proceso", resVencida.Value.Solicitud.EstatusEntregaNombre);
        Assert.Equal("Vencida", resVencida.Value.Solicitud.EstatusEfectivo);
        Assert.Equal("Vencida", resVencida.Value.Solicitud.EstatusEfectivoNombre);
        Assert.Equal(0, resVencida.Value.Solicitud.DiasRestantes);

        // 2. hoy > FechaVencimiento pero EstatusEntrega = Entregada -> Entregada (precedencia sobre Vencida) con 0 días
        var resEntregadaPasada = await new ObtenerDetalleSolicitudHandler(
            new StubDetalleReadRepository(_ => LecturaSolicitudDetalleOutcome.Encontrada(
                CrearProyeccion(estatusEntrega: EstatusEntrega.Entregada, fechaVencimiento: vencimiento))),
            clockDespues).Handle(new ObtenerDetalleSolicitudQuery("SOL-2026-002"), CancellationToken.None);

        Assert.True(resEntregadaPasada.IsSuccess);
        Assert.Equal("Entregada", resEntregadaPasada.Value.Solicitud.EstatusEntrega);
        Assert.Equal("Entregada", resEntregadaPasada.Value.Solicitud.EstatusEntregaNombre);
        Assert.Equal("Entregada", resEntregadaPasada.Value.Solicitud.EstatusEfectivo);
        Assert.Equal("Entregada", resEntregadaPasada.Value.Solicitud.EstatusEfectivoNombre);
        Assert.Equal(0, resEntregadaPasada.Value.Solicitud.DiasRestantes);

        // 3. hoy < FechaVencimiento con EstatusEntrega = EnProceso -> EnProceso con días restantes positivos
        var clockAntes = new FixedTimeProvider(new DateTimeOffset(2026, 5, 15, 15, 0, 0, TimeSpan.Zero));
        var resEnProceso = await new ObtenerDetalleSolicitudHandler(
            new StubDetalleReadRepository(_ => LecturaSolicitudDetalleOutcome.Encontrada(
                CrearProyeccion(
                    medioEntrega: MedioEntrega.PortalWeb,
                    estatusEntrega: EstatusEntrega.EnProceso,
                    tipoSolicitud: TipoSolicitud.Informacion,
                    tipoEvidencia: TipoEvidencia.Carpeta,
                    tieneAcuse: false,
                    tipoAcuse: TipoAcuse.NoAplica,
                    fechaVencimiento: vencimiento))),
            clockAntes).Handle(new ObtenerDetalleSolicitudQuery("SOL-2026-003"), CancellationToken.None);

        Assert.True(resEnProceso.IsSuccess);
        Assert.Equal("Portal web", resEnProceso.Value.Solicitud.MedioEntregaNombre);
        Assert.Equal("Información", resEnProceso.Value.Solicitud.TipoSolicitudNombre);
        Assert.Equal("Carpeta", resEnProceso.Value.Solicitud.TipoEvidenciaNombre);
        Assert.Equal("No aplica", resEnProceso.Value.Solicitud.TipoAcuseNombre);
        Assert.Equal("EnProceso", resEnProceso.Value.Solicitud.EstatusEfectivo);
        Assert.Equal("En proceso", resEnProceso.Value.Solicitud.EstatusEfectivoNombre);
        Assert.Equal(5, resEnProceso.Value.Solicitud.DiasRestantes);
    }

    [Fact]
    public void SolicitudCatalogoLabels_CubreTodasLasEnumeracionesDeDominio()
    {
        Assert.Equal("Digital", SolicitudCatalogoLabels.ObtenerNombre(MedioEntrega.Digital));
        Assert.Equal("Impreso", SolicitudCatalogoLabels.ObtenerNombre(MedioEntrega.Impreso));
        Assert.Equal("Portal web", SolicitudCatalogoLabels.ObtenerNombre(MedioEntrega.PortalWeb));
        Assert.Equal("Correo electrónico", SolicitudCatalogoLabels.ObtenerNombre(MedioEntrega.CorreoElectronico));

        Assert.Equal("En proceso", SolicitudCatalogoLabels.ObtenerNombre(EstatusEntrega.EnProceso));
        Assert.Equal("Entregada", SolicitudCatalogoLabels.ObtenerNombre(EstatusEntrega.Entregada));

        Assert.Equal("En proceso", SolicitudCatalogoLabels.ObtenerNombre(EstatusEfectivo.EnProceso));
        Assert.Equal("Entregada", SolicitudCatalogoLabels.ObtenerNombre(EstatusEfectivo.Entregada));
        Assert.Equal("Vencida", SolicitudCatalogoLabels.ObtenerNombre(EstatusEfectivo.Vencida));

        Assert.Equal("Información", SolicitudCatalogoLabels.ObtenerNombre(TipoSolicitud.Informacion));
        Assert.Equal("Aclaración", SolicitudCatalogoLabels.ObtenerNombre(TipoSolicitud.Aclaracion));
        Assert.Equal("Otro", SolicitudCatalogoLabels.ObtenerNombre(TipoSolicitud.Otro));

        Assert.Equal("Carpeta", SolicitudCatalogoLabels.ObtenerNombre(TipoEvidencia.Carpeta));
        Assert.Equal("Link", SolicitudCatalogoLabels.ObtenerNombre(TipoEvidencia.Link));

        Assert.Equal("Sello", SolicitudCatalogoLabels.ObtenerNombre(TipoAcuse.Sello));
        Assert.Equal("Folio", SolicitudCatalogoLabels.ObtenerNombre(TipoAcuse.Folio));
        Assert.Equal("Electrónico", SolicitudCatalogoLabels.ObtenerNombre(TipoAcuse.Electronico));
        Assert.Equal("No aplica", SolicitudCatalogoLabels.ObtenerNombre(TipoAcuse.NoAplica));
    }

    [Fact]
    public async Task Handle_NoEncontradaYPersistenciaNoDisponible_Mapean404Y503()
    {
        var timeProvider = new FixedTimeProvider(new DateTimeOffset(2026, 5, 10, 12, 0, 0, TimeSpan.Zero));

        var notFound = await new ObtenerDetalleSolicitudHandler(
            new StubDetalleReadRepository(_ => LecturaSolicitudDetalleOutcome.NoEncontrada()),
            timeProvider).Handle(new ObtenerDetalleSolicitudQuery("SOL-404"), CancellationToken.None);

        Assert.True(notFound.IsFailure);
        Assert.Equal(ErrorType.NotFound, notFound.Error.Type);
        Assert.Equal("Solicitud.NoEncontrada", notFound.Error.Code);

        var unavailable = await new ObtenerDetalleSolicitudHandler(
            new StubDetalleReadRepository(_ => LecturaSolicitudDetalleOutcome.PersistenciaNoDisponible()),
            timeProvider).Handle(new ObtenerDetalleSolicitudQuery("SOL-503"), CancellationToken.None);

        Assert.True(unavailable.IsFailure);
        Assert.Equal(ErrorType.Failure, unavailable.Error.Type);
        Assert.Equal("Persistence.Unavailable", unavailable.Error.Code);
    }
}
