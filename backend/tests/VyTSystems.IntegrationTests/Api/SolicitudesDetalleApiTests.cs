using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VyTSystems.Domain.Entities;
using VyTSystems.Domain.Enums;
using VyTSystems.Domain.Repositories;
using VyTSystems.Infrastructure;
using VyTSystems.IntegrationTests.Fixtures;

namespace VyTSystems.IntegrationTests.Api;

[Collection(MySqlIntegrationCollection.Name)]
public sealed partial class SolicitudesDetalleApiTests(MySqlTestFixture fixture)
{
    private const string AreaActiva1 = "01950000-0000-7000-8000-000000000001";
    private const string AreaInactivaHistoricaId = "01950000-0000-7000-8000-000000000099";

    [GeneratedRegex(@"^""[0-9a-f]{32}""$", RegexOptions.CultureInvariant)]
    private static partial Regex StrongHexETagRegex();

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    private sealed class UnavailableDetalleReadRepository : ISolicitudDetalleReadRepository
    {
        public Task<LecturaSolicitudDetalleOutcome> ObtenerPorFolioNormalizadoAsync(
            string folioNormalizado,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(LecturaSolicitudDetalleOutcome.PersistenciaNoDisponible());
    }

    private sealed class ThrowingDetalleReadRepository : ISolicitudDetalleReadRepository
    {
        public Task<LecturaSolicitudDetalleOutcome> ObtenerPorFolioNormalizadoAsync(
            string folioNormalizado,
            CancellationToken cancellationToken = default) =>
            throw new TimeoutException("Server=127.0.0.1;Password=TopSecretDetalle!;SELECT * FROM solicitudes;");
    }

    private static object PayloadCrear(
        bool automatico = false,
        string? folio = "SOL-2026-001",
        string fechaEntrega = "2026-05-10",
        string horaEntrega = "09:05",
        string areaReceptoraId = AreaActiva1,
        string asunto = "Asunto de detalle administrativo",
        string medioEntrega = "CorreoElectronico",
        string estatusEntrega = "EnProceso",
        string tipoSolicitud = "Aclaracion",
        string tipoEvidencia = "Link",
        bool tieneAcuse = true,
        string tipoAcuse = "Electronico",
        string fechaVencimiento = "2026-05-20") => new
        {
            generarFolioAutomatico = automatico,
            folio = automatico ? null : folio,
            fechaEntrega,
            horaEntrega,
            areaReceptoraId,
            asunto,
            medioEntrega,
            estatusEntrega,
            tipoSolicitud,
            tipoEvidencia,
            tieneAcuse,
            tipoAcuse,
            fechaVencimiento
        };

    private static async Task<(string Id, string Folio)> CrearSemillaHttpAsync(
        HttpClient adminClient,
        string csrfToken,
        object payload)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, "/api/solicitudes")
        {
            Content = JsonContent.Create(payload)
        };
        req.Headers.Add("X-CSRF-TOKEN", csrfToken);
        req.Headers.Add("Idempotency-Key", $"idem-{Guid.NewGuid():N}");

        var res = await adminClient.SendAsync(req);
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        var json = await res.Content.ReadFromJsonAsync<JsonElement>();
        return (json.GetProperty("id").GetString()!, json.GetProperty("folio").GetString()!);
    }

    [Fact]
    public async Task Detalle_Autorizacion_Retorna401AnonimoY403ConsultaSin302()
    {
        await fixture.ResetSolicitudesAsync();
        await using var factory = fixture.CreateWebApplicationFactory();

        // 1. Anónimo -> 401 con Cache-Control: no-store
        using (var anon = factory.CreateHttpsClientWithCookies())
        {
            var get401 = await anon.GetAsync("/api/solicitudes/detalle?folio=SOL-2026-001");
            Assert.Equal(HttpStatusCode.Unauthorized, get401.StatusCode);
            Assert.Contains("no-store", get401.Headers.CacheControl?.ToString());
            var json401 = await get401.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("Auth.Unauthenticated", json401.GetProperty("code").GetString());
        }

        // 2. Rol Consulta -> 403 con Cache-Control: no-store
        using (var consulta = factory.CreateHttpsClientWithCookies())
        {
            await AuthTestClientHelper.IniciarSesionAsync(
                consulta,
                fixture.ConsultaUserName,
                fixture.ConsultaPassword,
                "Consulta");

            var get403 = await consulta.GetAsync("/api/solicitudes/detalle?folio=SOL-2026-001");
            Assert.Equal(HttpStatusCode.Forbidden, get403.StatusCode);
            Assert.Contains("no-store", get403.Headers.CacheControl?.ToString());
            var json403 = await get403.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("Auth.Forbidden", json403.GetProperty("code").GetString());
        }
    }

    [Fact]
    public async Task Detalle_FolioEspecialCaseInsensitiveCerosInicialesETagFuerteYContratoCompletoSinFugas()
    {
        await fixture.ResetSolicitudesAsync();
        // 2026-05-15 18:00 UTC == 2026-05-15 12:00 America/Mexico_City -> faltan 5 días al 2026-05-20
        var fixedClock = new FixedTimeProvider(new DateTimeOffset(2026, 5, 15, 18, 0, 0, TimeSpan.Zero));
        await using var factory = fixture.CreateWebApplicationFactory(timeProvider: fixedClock);
        using var admin = factory.CreateHttpsClientWithCookies();

        await AuthTestClientHelper.IniciarSesionAsync(
            admin,
            fixture.AdminUserName,
            fixture.AdminPassword,
            "Administrador");
        var csrf = await AuthTestClientHelper.ObtenerCsrfTokenAsync(admin);

        // Dos folios que solo difieren en ceros iniciales y tienen '/', '.', '_', '-'
        const string folioTresCeros = "00077-AbC/2026_1.0";
        const string folioDosCeros = "0077-AbC/2026_1.0";

        var (idTresCeros, _) = await CrearSemillaHttpAsync(
            admin,
            csrf,
            PayloadCrear(folio: folioTresCeros, asunto: "Solicitud con tres ceros iniciales"));

        var (idDosCeros, _) = await CrearSemillaHttpAsync(
            admin,
            csrf,
            PayloadCrear(
                folio: folioDosCeros,
                asunto: "Solicitud con dos ceros iniciales",
                tieneAcuse: false,
                tipoAcuse: "NoAplica"));

        var (idAuto, folioAuto) = await CrearSemillaHttpAsync(
            admin,
            csrf,
            PayloadCrear(
                automatico: true,
                asunto: "Solicitud con folio automático",
                estatusEntrega: "Entregada",
                fechaVencimiento: "2026-05-12"));

        // 1. Consulta case-insensitive del folio con 3 ceros iniciales
        var queryEncoded = Uri.EscapeDataString("00077-abc/2026_1.0");
        var res = await admin.GetAsync($"/api/solicitudes/detalle?folio={queryEncoded}");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Contains("no-store", res.Headers.CacheControl?.ToString());

        var etagHeader = res.Headers.ETag?.ToString();
        Assert.NotNull(etagHeader);
        Assert.Matches(StrongHexETagRegex(), etagHeader!);

        var rawJson = await res.Content.ReadAsStringAsync();
        Assert.DoesNotContain(fixture.AdminUserId, rawJson, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("creadoPorUsuarioId", rawJson, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("idempotency", rawJson, StringComparison.OrdinalIgnoreCase);

        var body = JsonDocument.Parse(rawJson).RootElement;
        Assert.Equal(idTresCeros, body.GetProperty("id").GetString());
        Assert.Equal(folioTresCeros, body.GetProperty("folio").GetString());
        Assert.False(body.GetProperty("esFolioAutomatico").GetBoolean());
        Assert.Equal("Solicitud con tres ceros iniciales", body.GetProperty("asunto").GetString());
        Assert.Equal(AreaActiva1, body.GetProperty("areaReceptoraId").GetString());
        Assert.Equal("Dirección de Obras Públicas", body.GetProperty("areaReceptora").GetString());
        Assert.Equal("CorreoElectronico", body.GetProperty("medioEntrega").GetString());
        Assert.Equal("Correo electrónico", body.GetProperty("medioEntregaNombre").GetString());
        Assert.Equal("EnProceso", body.GetProperty("estatusEntrega").GetString());
        Assert.Equal("En proceso", body.GetProperty("estatusEntregaNombre").GetString());
        Assert.Equal("EnProceso", body.GetProperty("estatusEfectivo").GetString());
        Assert.Equal("En proceso", body.GetProperty("estatusEfectivoNombre").GetString());
        Assert.Equal("Aclaracion", body.GetProperty("tipoSolicitud").GetString());
        Assert.Equal("Aclaración", body.GetProperty("tipoSolicitudNombre").GetString());
        Assert.Equal("Link", body.GetProperty("tipoEvidencia").GetString());
        Assert.Equal("Link", body.GetProperty("tipoEvidenciaNombre").GetString());
        Assert.True(body.GetProperty("tieneAcuse").GetBoolean());
        Assert.Equal("Electronico", body.GetProperty("tipoAcuse").GetString());
        Assert.Equal("Electrónico", body.GetProperty("tipoAcuseNombre").GetString());
        Assert.Equal("2026-05-10", body.GetProperty("fechaEntrega").GetString());
        Assert.Equal("09:05", body.GetProperty("horaEntrega").GetString());
        Assert.Equal("2026-05-20", body.GetProperty("fechaVencimiento").GetString());
        Assert.Equal(5, body.GetProperty("diasRestantes").GetInt32());
        Assert.Equal(etagHeader, body.GetProperty("version").GetString());

        var creadoEnUtc = body.GetProperty("creadoEnUtc").GetDateTimeOffset();
        Assert.Equal(TimeSpan.Zero, creadoEnUtc.Offset);
        Assert.Equal(fixedClock.GetUtcNow(), creadoEnUtc);

        var disponibilidad = body.GetProperty("disponibilidad");
        Assert.False(disponibilidad.GetProperty("observaciones").GetBoolean());
        Assert.False(disponibilidad.GetProperty("enlaceEvidencia").GetBoolean());
        Assert.False(disponibilidad.GetProperty("detalleAcuse").GetBoolean());
        Assert.False(disponibilidad.GetProperty("respuesta").GetBoolean());
        Assert.False(disponibilidad.GetProperty("amparo").GetBoolean());
        Assert.False(disponibilidad.GetProperty("archivosAdjuntos").GetBoolean());

        Assert.Equal(JsonValueKind.Null, body.GetProperty("observaciones").ValueKind);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("enlaceEvidencia").ValueKind);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("archivoAcuseNombre").ValueKind);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("archivoAcuseUrl").ValueKind);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("fechaAcuse").ValueKind);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("respuesta").ValueKind);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("amparo").ValueKind);
        Assert.Equal(0, body.GetProperty("archivosAdjuntos").GetArrayLength());

        var historial = body.GetProperty("historial");
        Assert.Equal(1, historial.GetArrayLength());
        var evento = historial[0];
        Assert.Equal("registro-solicitud", evento.GetProperty("id").GetString());
        Assert.Equal("Registrado", evento.GetProperty("tipo").GetString());
        Assert.Equal("Solicitud registrada", evento.GetProperty("titulo").GetString());
        Assert.Equal("Entrega documental declarada: 10/05/2026 09:05", evento.GetProperty("detalle").GetString());
        Assert.Equal(creadoEnUtc, evento.GetProperty("ocurridoEnUtc").GetDateTimeOffset());
        Assert.Equal(JsonValueKind.Null, evento.GetProperty("actor").ValueKind);

        // 2. Consulta del folio con 2 ceros iniciales devuelve el registro distinto
        var resDosCeros = await admin.GetAsync($"/api/solicitudes/detalle?folio={Uri.EscapeDataString(folioDosCeros)}");
        Assert.Equal(HttpStatusCode.OK, resDosCeros.StatusCode);
        var bodyDosCeros = await resDosCeros.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(idDosCeros, bodyDosCeros.GetProperty("id").GetString());
        Assert.Equal(folioDosCeros, bodyDosCeros.GetProperty("folio").GetString());
        Assert.False(bodyDosCeros.GetProperty("tieneAcuse").GetBoolean());
        Assert.Equal("NoAplica", bodyDosCeros.GetProperty("tipoAcuse").GetString());
        Assert.Equal("No aplica", bodyDosCeros.GetProperty("tipoAcuseNombre").GetString());

        // 3. Folio automático y estatus Entregada (aunque fechaVencimiento sea anterior a hoyMexico)
        var resAuto = await admin.GetAsync($"/api/solicitudes/detalle?folio={Uri.EscapeDataString(folioAuto)}");
        Assert.Equal(HttpStatusCode.OK, resAuto.StatusCode);
        var bodyAuto = await resAuto.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(idAuto, bodyAuto.GetProperty("id").GetString());
        Assert.True(bodyAuto.GetProperty("esFolioAutomatico").GetBoolean());
        Assert.Equal("Entregada", bodyAuto.GetProperty("estatusEntrega").GetString());
        Assert.Equal("Entregada", bodyAuto.GetProperty("estatusEfectivo").GetString());
        Assert.Equal("Entregada", bodyAuto.GetProperty("estatusEfectivoNombre").GetString());
        Assert.Equal(0, bodyAuto.GetProperty("diasRestantes").GetInt32());
    }

    [Fact]
    public async Task Detalle_AreaReceptoraHistoricaInactivaYVencida_ResuelveNombreViaJoinEnMySql()
    {
        await fixture.ResetSolicitudesAsync();
        var areaInactivaGuid = Guid.Parse(AreaInactivaHistoricaId);

        // Sembrar un área receptora originalmente activa, registrar una solicitud y luego desactivar el área en MySQL
        await using (var db = fixture.CreateDbContext())
        {
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"DELETE FROM areas_receptoras WHERE id = {areaInactivaGuid};");

            db.AreasReceptoras.Add(AreaReceptora.Crear(
                "Unidad Histórica Desactivada",
                99,
                activa: true,
                id: areaInactivaGuid));
            await db.SaveChangesAsync();
        }

        try
        {
            var fixedClock = new FixedTimeProvider(new DateTimeOffset(2026, 5, 25, 18, 0, 0, TimeSpan.Zero));
            await using var factory = fixture.CreateWebApplicationFactory(timeProvider: fixedClock);
            using var admin = factory.CreateHttpsClientWithCookies();

            await AuthTestClientHelper.IniciarSesionAsync(
                admin,
                fixture.AdminUserName,
                fixture.AdminPassword,
                "Administrador");
            var csrf = await AuthTestClientHelper.ObtenerCsrfTokenAsync(admin);

            const string folioHistorico = "HIST-INACTIVA/2026_01";
            var (idCreado, _) = await CrearSemillaHttpAsync(
                admin,
                csrf,
                PayloadCrear(
                    folio: folioHistorico,
                    areaReceptoraId: AreaInactivaHistoricaId,
                    estatusEntrega: "EnProceso",
                    fechaEntrega: "2026-05-10",
                    fechaVencimiento: "2026-05-20"));

            // Desactivar el área receptora directamente en la tabla areas_receptoras
            await using (var db = fixture.CreateDbContext())
            {
                await db.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE areas_receptoras SET activa = 0 WHERE id = {areaInactivaGuid};");
            }

            // Verificar que el catálogo de captura ya NO incluye el área inactiva, pero GET /detalle SÍ resuelve su nombre vía JOIN
            var catalogosRes = await admin.GetAsync("/api/solicitudes/catalogos");
            var catalogosJson = await catalogosRes.Content.ReadFromJsonAsync<JsonElement>();
            var idsActivas = catalogosJson.GetProperty("areasReceptoras")
                .EnumerateArray()
                .Select(x => x.GetProperty("id").GetString())
                .ToArray();
            Assert.DoesNotContain(AreaInactivaHistoricaId, idsActivas);

            var detalleRes = await admin.GetAsync($"/api/solicitudes/detalle?folio={Uri.EscapeDataString(folioHistorico)}");
            Assert.Equal(HttpStatusCode.OK, detalleRes.StatusCode);

            var detalleJson = await detalleRes.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal(idCreado, detalleJson.GetProperty("id").GetString());
            Assert.Equal(AreaInactivaHistoricaId, detalleJson.GetProperty("areaReceptoraId").GetString());
            Assert.Equal("Unidad Histórica Desactivada", detalleJson.GetProperty("areaReceptora").GetString());
            Assert.Equal("EnProceso", detalleJson.GetProperty("estatusEntrega").GetString());
            Assert.Equal("Vencida", detalleJson.GetProperty("estatusEfectivo").GetString());
            Assert.Equal("Vencida", detalleJson.GetProperty("estatusEfectivoNombre").GetString());
            Assert.Equal(0, detalleJson.GetProperty("diasRestantes").GetInt32());
        }
        finally
        {
            await fixture.ResetSolicitudesAsync();
            await using var cleanupDb = fixture.CreateDbContext();
            await cleanupDb.Database.ExecuteSqlInterpolatedAsync(
                $"DELETE FROM areas_receptoras WHERE id = {areaInactivaGuid};");
        }
    }

    [Fact]
    public async Task Detalle_Validaciones400_NoEncontrada404_Falla503SinFuga_SpaFallbackConPunto_YOpenApi()
    {
        await fixture.ResetSolicitudesAsync();
        await using var factory = fixture.CreateWebApplicationFactory();
        using var admin = factory.CreateHttpsClientWithCookies();

        await AuthTestClientHelper.IniciarSesionAsync(
            admin,
            fixture.AdminUserName,
            fixture.AdminPassword,
            "Administrador");

        // 1. 400 ValidationProblemDetails en errors.folio para folio ausente, vacío, inválido, control, >100 y duplicado
        var folio101 = new string('F', 101);
        foreach (var badUrl in new[]
                 {
                     "/api/solicitudes/detalle",
                     "/api/solicitudes/detalle?folio=",
                     "/api/solicitudes/detalle?folio=%20%20%20",
                     "/api/solicitudes/detalle?folio=---",
                     "/api/solicitudes/detalle?folio=SOL%20001",
                     "/api/solicitudes/detalle?folio=SOL%0A001",
                     $"/api/solicitudes/detalle?folio={folio101}",
                     "/api/solicitudes/detalle?folio=SOL-1&folio=SOL-2"
                 })
        {
            var res400 = await admin.GetAsync(badUrl);
            Assert.Equal(HttpStatusCode.BadRequest, res400.StatusCode);
            Assert.Contains("no-store", res400.Headers.CacheControl?.ToString());
            var json400 = await res400.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(json400.GetProperty("errors").TryGetProperty("folio", out _), $"Se esperaba errors.folio en {badUrl}");
        }

        // 2. 404 Solicitud.NoEncontrada
        var res404 = await admin.GetAsync("/api/solicitudes/detalle?folio=FOLIO-INEXISTENTE-404");
        Assert.Equal(HttpStatusCode.NotFound, res404.StatusCode);
        Assert.Contains("no-store", res404.Headers.CacheControl?.ToString());
        var json404 = await res404.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Solicitud.NoEncontrada", json404.GetProperty("code").GetString());

        // 3. 503 Persistence.Unavailable (por Outcome y por excepción de red/timeout) sin fuga de secretos
        await using (var unavailableFactory = fixture.CreateWebApplicationFactory(
            configureTestServices: services =>
            {
                services.Replace(ServiceDescriptor.Scoped<ISolicitudDetalleReadRepository, UnavailableDetalleReadRepository>());
            }))
        {
            using var client503 = unavailableFactory.CreateHttpsClientWithCookies();
            await AuthTestClientHelper.IniciarSesionAsync(
                client503,
                fixture.AdminUserName,
                fixture.AdminPassword,
                "Administrador");

            var res503 = await client503.GetAsync("/api/solicitudes/detalle?folio=SOL-503");
            Assert.Equal(HttpStatusCode.ServiceUnavailable, res503.StatusCode);
            var json503 = await res503.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("Persistence.Unavailable", json503.GetProperty("code").GetString());
        }

        await using (var throwingFactory = fixture.CreateWebApplicationFactory(
            configureTestServices: services =>
            {
                services.Replace(ServiceDescriptor.Scoped<ISolicitudDetalleReadRepository, ThrowingDetalleReadRepository>());
            }))
        {
            using var clientThrow = throwingFactory.CreateHttpsClientWithCookies();
            await AuthTestClientHelper.IniciarSesionAsync(
                clientThrow,
                fixture.AdminUserName,
                fixture.AdminPassword,
                "Administrador");

            var resThrow503 = await clientThrow.GetAsync("/api/solicitudes/detalle?folio=SOL-503");
            Assert.Equal(HttpStatusCode.ServiceUnavailable, resThrow503.StatusCode);
            var rawThrow503 = await resThrow503.Content.ReadAsStringAsync();
            Assert.DoesNotContain("TopSecretDetalle", rawThrow503, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("SELECT", rawThrow503, StringComparison.OrdinalIgnoreCase);
            Assert.Equal("Persistence.Unavailable", JsonDocument.Parse(rawThrow503).RootElement.GetProperty("code").GetString());
        }

        // Verificar también el clasificador real de MySQL en SolicitudDetalleReadRepository cuando el servidor no responde
        var badConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Server=127.0.0.1;Port=1;Database=nope;Uid=nope;Pwd=nope;ConnectionTimeout=1;"
            })
            .Build();
        var repoServices = new ServiceCollection();
        repoServices.AddLogging();
        repoServices.AddInfrastructure(badConfig);
        await using (var badProvider = repoServices.BuildServiceProvider())
        using (var badScope = badProvider.CreateScope())
        {
            var realRepo = badScope.ServiceProvider.GetRequiredService<ISolicitudDetalleReadRepository>();
            var outcome = await realRepo.ObtenerPorFolioNormalizadoAsync("SOL-2026-001");
            Assert.Equal(LecturaSolicitudDetalleEstado.PersistenciaNoDisponible, outcome.Estado);
        }

        // 4. SPA fallback para URLs de detalle con punto (.0) y barra (/) sin romper archivos estáticos reales
        var tempWebRoot = Path.Combine(Path.GetTempPath(), $"vyt-spa-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path.Combine(tempWebRoot, "assets"));
        await File.WriteAllTextAsync(Path.Combine(tempWebRoot, "index.html"), "<!doctype html><html><body>SPA-OK</body></html>");
        await File.WriteAllTextAsync(Path.Combine(tempWebRoot, "assets", "app.js"), "console.log('static-ok');");

        try
        {
            await using var spaFactory = fixture.CreateWebApplicationFactory();
            using var spaWebApp = spaFactory.WithWebHostBuilder(b => b.UseWebRoot(tempWebRoot));
            using var spaClient = spaWebApp.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost")
            });

            foreach (var spaPath in new[]
                     {
                         "/admin/solicitudes/SOL-2026-001",
                         "/admin/solicitudes/00077-AbC_1.0",
                         "/admin/solicitudes/00077-AbC/2026_1.0",
                         $"/admin/solicitudes/{Uri.EscapeDataString("00077-AbC/2026_1.0")}"
                     })
            {
                var spaRes = await spaClient.GetAsync(spaPath);
                Assert.Equal(HttpStatusCode.OK, spaRes.StatusCode);
                var html = await spaRes.Content.ReadAsStringAsync();
                Assert.Contains("SPA-OK", html, StringComparison.Ordinal);
            }

            var staticRes = await spaClient.GetAsync("/assets/app.js");
            Assert.Equal(HttpStatusCode.OK, staticRes.StatusCode);
            Assert.Contains("static-ok", await staticRes.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        }
        finally
        {
            if (Directory.Exists(tempWebRoot))
            {
                Directory.Delete(tempWebRoot, recursive: true);
            }
        }

        // 5. OpenAPI en Development documenta GET /api/solicitudes/detalle
        await using (var devFactory = fixture.CreateWebApplicationFactory(environment: "Development"))
        {
            using var devClient = devFactory.CreateHttpsClientWithCookies();
            var openApiRes = await devClient.GetAsync("/openapi/v1.json");
            Assert.Equal(HttpStatusCode.OK, openApiRes.StatusCode);

            var openApiJson = await openApiRes.Content.ReadFromJsonAsync<JsonElement>();
            var paths = openApiJson.GetProperty("paths");
            Assert.True(paths.TryGetProperty("/api/solicitudes/detalle", out var detallePath));
            Assert.True(detallePath.TryGetProperty("get", out _));
        }
    }
}
