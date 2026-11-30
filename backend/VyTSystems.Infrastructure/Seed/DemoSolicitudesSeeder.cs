using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VyTSystems.Domain.Entities;
using VyTSystems.Domain.Enums;
using VyTSystems.Infrastructure.Persistence;
using VyTSystems.Infrastructure.Persistence.Entities;

namespace VyTSystems.Infrastructure.Seed;

/// <summary>
/// Registra de forma idempotente 7 solicitudes demostrativas cuando la base de datos aún no tiene solicitudes.
/// </summary>
public sealed class DemoSolicitudesSeeder(
    UserManager<IdentityUser> userManager,
    IOptions<DatabaseInitializationOptions> options,
    TimeProvider timeProvider,
    ILogger<DemoSolicitudesSeeder> logger) : IDataSeeder
{
    public string ModuleName => "DemoSolicitudes";

    public int Order => 3;

    public async Task SeedAsync(VyTSystemsDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.Solicitudes.AnyAsync(cancellationToken))
        {
            return;
        }

        var adminUser = await userManager.FindByNameAsync(options.Value.AdminUserName)
                        ?? await userManager.Users.FirstOrDefaultAsync(cancellationToken);
        if (adminUser is null)
        {
            logger.LogWarning("No se encontró usuario administrador para sembrar solicitudes iniciales.");
            return;
        }

        var areas = await dbContext.AreasReceptoras
            .Where(a => a.Activa)
            .OrderBy(a => a.Orden)
            .ToListAsync(cancellationToken);
        if (areas.Count == 0)
        {
            return;
        }

        Guid AreaByNameOrFirst(string partialName) =>
            areas.FirstOrDefault(a => a.Nombre.Contains(partialName, StringComparison.OrdinalIgnoreCase))?.Id
            ?? areas[0].Id;

        var utcNow = timeProvider.GetUtcNow().UtcDateTime;
        var mxZone = TimeZoneInfo.TryFindSystemTimeZoneById("America/Mexico_City", out var ianaZone)
            ? ianaZone
            : TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)");
        var hoyMx = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utcNow, mxZone));
        var anio = hoyMx.Year;

        var seeds = new (
            string Folio,
            bool Automatico,
            DateOnly Entrega,
            TimeOnly Hora,
            Guid AreaId,
            string Asunto,
            MedioEntrega Medio,
            EstatusEntrega Estatus,
            TipoSolicitud TipoSol,
            TipoEvidencia Evidencia,
            bool TieneAcuse,
            TipoAcuse Acuse,
            DateOnly Vencimiento,
            DateTime CreadoUtc)[]
        {
            (
                Solicitud.FormatearFolioAutomatico(anio, 1),
                true,
                hoyMx.AddDays(-6),
                new TimeOnly(9, 15),
                AreaByNameOrFirst("Obras Públicas"),
                "Expediente técnico de rehabilitación de pavimento en avenida principal",
                MedioEntrega.Digital,
                EstatusEntrega.EnProceso,
                TipoSolicitud.Informacion,
                TipoEvidencia.Carpeta,
                true,
                TipoAcuse.Sello,
                hoyMx.AddDays(2),
                utcNow.AddDays(-6)
            ),
            (
                Solicitud.FormatearFolioAutomatico(anio, 2),
                true,
                hoyMx.AddDays(-5),
                new TimeOnly(11, 30),
                AreaByNameOrFirst("Auditoría"),
                "Revisión de dictámenes de auditoría preventiva del segundo trimestre",
                MedioEntrega.PortalWeb,
                EstatusEntrega.EnProceso,
                TipoSolicitud.Aclaracion,
                TipoEvidencia.Link,
                true,
                TipoAcuse.Folio,
                hoyMx.AddDays(5),
                utcNow.AddDays(-5)
            ),
            (
                Solicitud.FormatearFolioAutomatico(anio, 3),
                true,
                hoyMx.AddDays(-12),
                new TimeOnly(10, 0),
                AreaByNameOrFirst("Finanzas"),
                "Estado analítico del ejercicio del presupuesto de inversión pública",
                MedioEntrega.CorreoElectronico,
                EstatusEntrega.Entregada,
                TipoSolicitud.Informacion,
                TipoEvidencia.Link,
                true,
                TipoAcuse.Electronico,
                hoyMx.AddDays(-2),
                utcNow.AddDays(-12)
            ),
            (
                Solicitud.FormatearFolioAutomatico(anio, 4),
                true,
                hoyMx.AddDays(-3),
                new TimeOnly(13, 45),
                AreaByNameOrFirst("Agua"),
                "Bitácora de mantenimiento de red hidráulica y colectores pluviales",
                MedioEntrega.Impreso,
                EstatusEntrega.EnProceso,
                TipoSolicitud.Informacion,
                TipoEvidencia.Carpeta,
                false,
                TipoAcuse.NoAplica,
                hoyMx.AddDays(14),
                utcNow.AddDays(-3)
            ),
            (
                Solicitud.FormatearFolioAutomatico(anio, 5),
                true,
                hoyMx.AddDays(-9),
                new TimeOnly(16, 20),
                AreaByNameOrFirst("Jurídico"),
                "Convenios modificatorios de contratos de supervisión externa",
                MedioEntrega.Digital,
                EstatusEntrega.Entregada,
                TipoSolicitud.Aclaracion,
                TipoEvidencia.Carpeta,
                true,
                TipoAcuse.Sello,
                hoyMx.AddDays(4),
                utcNow.AddDays(-9)
            ),
            (
                $"AUD-{anio}/006",
                false,
                hoyMx.AddDays(-15),
                new TimeOnly(8, 50),
                AreaByNameOrFirst("Compras"),
                "Padrón de licitaciones públicas y adjudicaciones de equipamiento urbano",
                MedioEntrega.Digital,
                EstatusEntrega.EnProceso,
                TipoSolicitud.Informacion,
                TipoEvidencia.Link,
                true,
                TipoAcuse.Folio,
                hoyMx.AddDays(-3),
                utcNow.AddDays(-15)
            ),
            (
                $"OBR-{anio}-007",
                false,
                hoyMx.AddDays(-1),
                new TimeOnly(12, 10),
                AreaByNameOrFirst("Educativa"),
                "Avance físico-financiero de rehabilitación de planteles escolares",
                MedioEntrega.PortalWeb,
                EstatusEntrega.EnProceso,
                TipoSolicitud.Otro,
                TipoEvidencia.Carpeta,
                true,
                TipoAcuse.Electronico,
                hoyMx.AddDays(1),
                utcNow.AddHours(-18)
            )
        };

        for (var i = 0; i < seeds.Length; i++)
        {
            var item = seeds[i];
            var solicitud = Solicitud.Crear(
                item.Folio,
                item.Entrega,
                item.Hora,
                item.AreaId,
                item.Asunto,
                item.Medio,
                item.Estatus,
                item.TipoSol,
                item.Evidencia,
                item.TieneAcuse,
                item.Acuse,
                item.Vencimiento,
                adminUser.Id,
                DateTime.SpecifyKind(item.CreadoUtc, DateTimeKind.Utc),
                esFolioAutomatico: item.Automatico);

            var entry = dbContext.Solicitudes.Add(solicitud);
            var idempotencyKey = $"seed-initial-{anio}-{i + 1:D2}";
            var payloadHash = Convert.ToHexStringLower(
                SHA256.HashData(Encoding.UTF8.GetBytes($"{item.Folio}|{item.Asunto}|{adminUser.Id}")));

            entry.Property<string>("IdempotencyKey").CurrentValue = idempotencyKey;
            entry.Property<string>("IdempotencyPayloadHash").CurrentValue = payloadHash;
        }

        var secuencia = await dbContext.FolioSecuencias
            .FirstOrDefaultAsync(s => s.Anio == anio, cancellationToken);
        if (secuencia is null)
        {
            dbContext.FolioSecuencias.Add(new FolioSecuencia
            {
                Anio = anio,
                UltimoNumero = 5
            });
        }
        else if (secuencia.UltimoNumero < 5)
        {
            secuencia.UltimoNumero = 5;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Se sembraron 7 solicitudes iniciales de prueba para Auditoría Ciudadana.");
    }
}
