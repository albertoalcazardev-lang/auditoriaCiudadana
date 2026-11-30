using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VyTSystems.Infrastructure.Persistence;

namespace VyTSystems.Infrastructure.Seed;

/// <summary>
/// Aplica de forma idempotente el esquema completo de EF Core adaptado al dialecto MySQL de TiDB Cloud
/// (usando utf8mb4_bin en lugar de utf8mb4_0900_as_cs, no soportado en TiDB, y definiendo PKs sin ALTER posterior).
/// </summary>
public sealed class TiDbSchemaMigrator(ILogger<TiDbSchemaMigrator> logger) : ITiDbSchemaMigrator
{
    private static readonly string[] Statements =
    [
        """
        CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
            `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
            `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
            CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
        ) CHARACTER SET=utf8mb4;
        """,
        """
        CREATE TABLE IF NOT EXISTS `AspNetRoles` (
            `Id` varchar(36) CHARACTER SET utf8mb4 NOT NULL,
            `Name` varchar(256) CHARACTER SET utf8mb4 NULL,
            `NormalizedName` varchar(256) CHARACTER SET utf8mb4 NULL,
            `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 NULL,
            CONSTRAINT `PK_AspNetRoles` PRIMARY KEY (`Id`),
            UNIQUE INDEX `RoleNameIndex` (`NormalizedName`)
        ) CHARACTER SET=utf8mb4;
        """,
        """
        CREATE TABLE IF NOT EXISTS `AspNetUsers` (
            `Id` varchar(36) CHARACTER SET utf8mb4 NOT NULL,
            `UserName` varchar(256) CHARACTER SET utf8mb4 NOT NULL,
            `NormalizedUserName` varchar(256) CHARACTER SET utf8mb4 NOT NULL,
            `Email` varchar(256) CHARACTER SET utf8mb4 NOT NULL,
            `NormalizedEmail` varchar(256) CHARACTER SET utf8mb4 NOT NULL,
            `EmailConfirmed` tinyint(1) NOT NULL,
            `PasswordHash` longtext CHARACTER SET utf8mb4 NULL,
            `SecurityStamp` longtext CHARACTER SET utf8mb4 NULL,
            `ConcurrencyStamp` longtext CHARACTER SET utf8mb4 NULL,
            `PhoneNumber` longtext CHARACTER SET utf8mb4 NULL,
            `PhoneNumberConfirmed` tinyint(1) NOT NULL,
            `TwoFactorEnabled` tinyint(1) NOT NULL,
            `LockoutEnd` datetime NULL,
            `LockoutEnabled` tinyint(1) NOT NULL,
            `AccessFailedCount` int NOT NULL,
            CONSTRAINT `PK_AspNetUsers` PRIMARY KEY (`Id`),
            UNIQUE INDEX `EmailIndex` (`NormalizedEmail`),
            UNIQUE INDEX `UserNameIndex` (`NormalizedUserName`)
        ) CHARACTER SET=utf8mb4;
        """,
        """
        CREATE TABLE IF NOT EXISTS `AspNetRoleClaims` (
            `Id` int NOT NULL AUTO_INCREMENT,
            `RoleId` varchar(36) CHARACTER SET utf8mb4 NOT NULL,
            `ClaimType` longtext CHARACTER SET utf8mb4 NULL,
            `ClaimValue` longtext CHARACTER SET utf8mb4 NULL,
            CONSTRAINT `PK_AspNetRoleClaims` PRIMARY KEY (`Id`),
            INDEX `IX_AspNetRoleClaims_RoleId` (`RoleId`),
            CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE
        ) CHARACTER SET=utf8mb4;
        """,
        """
        CREATE TABLE IF NOT EXISTS `AspNetUserClaims` (
            `Id` int NOT NULL AUTO_INCREMENT,
            `UserId` varchar(36) CHARACTER SET utf8mb4 NOT NULL,
            `ClaimType` longtext CHARACTER SET utf8mb4 NULL,
            `ClaimValue` longtext CHARACTER SET utf8mb4 NULL,
            CONSTRAINT `PK_AspNetUserClaims` PRIMARY KEY (`Id`),
            INDEX `IX_AspNetUserClaims_UserId` (`UserId`),
            CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
        ) CHARACTER SET=utf8mb4;
        """,
        """
        CREATE TABLE IF NOT EXISTS `AspNetUserLogins` (
            `LoginProvider` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
            `ProviderKey` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
            `ProviderDisplayName` longtext CHARACTER SET utf8mb4 NULL,
            `UserId` varchar(36) CHARACTER SET utf8mb4 NOT NULL,
            CONSTRAINT `PK_AspNetUserLogins` PRIMARY KEY (`LoginProvider`, `ProviderKey`),
            INDEX `IX_AspNetUserLogins_UserId` (`UserId`),
            CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
        ) CHARACTER SET=utf8mb4;
        """,
        """
        CREATE TABLE IF NOT EXISTS `AspNetUserRoles` (
            `UserId` varchar(36) CHARACTER SET utf8mb4 NOT NULL,
            `RoleId` varchar(36) CHARACTER SET utf8mb4 NOT NULL,
            CONSTRAINT `PK_AspNetUserRoles` PRIMARY KEY (`UserId`, `RoleId`),
            INDEX `IX_AspNetUserRoles_RoleId` (`RoleId`),
            CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE,
            CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
        ) CHARACTER SET=utf8mb4;
        """,
        """
        CREATE TABLE IF NOT EXISTS `AspNetUserTokens` (
            `UserId` varchar(36) CHARACTER SET utf8mb4 NOT NULL,
            `LoginProvider` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
            `Name` varchar(128) CHARACTER SET utf8mb4 NOT NULL,
            `Value` longtext CHARACTER SET utf8mb4 NULL,
            CONSTRAINT `PK_AspNetUserTokens` PRIMARY KEY (`UserId`, `LoginProvider`, `Name`),
            CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE
        ) CHARACTER SET=utf8mb4;
        """,
        """
        CREATE TABLE IF NOT EXISTS `areas_receptoras` (
            `id` char(36) CHARACTER SET utf8mb4 NOT NULL,
            `nombre` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
            `activa` tinyint(1) NOT NULL,
            `orden` int NOT NULL,
            CONSTRAINT `PK_areas_receptoras` PRIMARY KEY (`id`),
            UNIQUE INDEX `UX_areas_receptoras_nombre` (`nombre`),
            INDEX `IX_areas_receptoras_activa_orden` (`activa`, `orden`)
        ) CHARACTER SET=utf8mb4;
        """,
        """
        CREATE TABLE IF NOT EXISTS `folio_secuencias` (
            `anio` int NOT NULL,
            `ultimo_numero` int NOT NULL,
            CONSTRAINT `PK_folio_secuencias` PRIMARY KEY (`anio`)
        ) CHARACTER SET=utf8mb4;
        """,
        """
        CREATE TABLE IF NOT EXISTS `solicitudes` (
            `id` char(36) CHARACTER SET utf8mb4 NOT NULL,
            `folio` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_bin NOT NULL,
            `folio_normalizado` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
            `es_folio_automatico` tinyint(1) NOT NULL,
            `fecha_entrega` date NOT NULL,
            `hora_entrega` time(0) NOT NULL,
            `area_receptora_id` char(36) CHARACTER SET utf8mb4 NOT NULL,
            `asunto` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
            `medio_entrega` varchar(30) CHARACTER SET utf8mb4 NOT NULL,
            `estatus_entrega` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
            `tipo_solicitud` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
            `tipo_evidencia` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
            `tiene_acuse` tinyint(1) NOT NULL,
            `tipo_acuse` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
            `fecha_vencimiento` date NOT NULL,
            `creado_por_usuario_id` varchar(36) CHARACTER SET utf8mb4 NOT NULL,
            `creado_en_utc` datetime(6) NOT NULL,
            `idempotency_key` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_bin NOT NULL,
            `idempotency_payload_hash` char(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_bin NOT NULL,
            `concurrency_token` char(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_bin NOT NULL,
            CONSTRAINT `PK_solicitudes` PRIMARY KEY (`id`),
            UNIQUE INDEX `UX_solicitudes_folio_normalizado` (`folio_normalizado`),
            UNIQUE INDEX `UX_solicitudes_usuario_idempotency` (`creado_por_usuario_id`, `idempotency_key`),
            INDEX `IX_solicitudes_area_receptora_id` (`area_receptora_id`),
            INDEX `IX_solicitudes_fecha_entrega` (`fecha_entrega`),
            INDEX `IX_solicitudes_fecha_vencimiento` (`fecha_vencimiento`),
            CONSTRAINT `FK_solicitudes_areas_receptoras_area_receptora_id` FOREIGN KEY (`area_receptora_id`) REFERENCES `areas_receptoras` (`id`) ON DELETE RESTRICT,
            CONSTRAINT `FK_solicitudes_asp_net_users_creado_por_usuario_id` FOREIGN KEY (`creado_por_usuario_id`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT
        ) CHARACTER SET=utf8mb4;
        """,
        """
        CREATE TABLE IF NOT EXISTS `solicitud_idempotencias_eliminadas` (
            `creado_por_usuario_id` varchar(36) CHARACTER SET utf8mb4 NOT NULL,
            `idempotency_key` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_bin NOT NULL,
            `idempotency_payload_hash` char(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_bin NOT NULL,
            `solicitud_id` char(36) CHARACTER SET utf8mb4 NOT NULL,
            `eliminado_en_utc` datetime(6) NOT NULL,
            CONSTRAINT `PK_solicitud_idempotencias_eliminadas` PRIMARY KEY (`creado_por_usuario_id`, `idempotency_key`),
            CONSTRAINT `FK_solicitud_idempotencias_eliminadas_asp_net_users_usuario_id` FOREIGN KEY (`creado_por_usuario_id`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT
        ) CHARACTER SET=utf8mb4;
        """,
        """
        INSERT IGNORE INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`) VALUES
        ('20261126002109_InitialIdentity', '10.0.0'),
        ('20261126060345_AddSolicitudesYAreasReceptoras', '10.0.0'),
        ('20261126103404_AddSolicitudConcurrencyToken', '10.0.0'),
        ('20261126143139_AddSolicitudIdempotenciaTombstone', '10.0.0');
        """
    ];

    public async Task<bool> IsTiDbServerAsync(
        VyTSystemsDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        var connection = dbContext.Database.GetDbConnection();
        var openedHere = connection.State != ConnectionState.Open;
        if (openedHere)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT VERSION();";
            var version = Convert.ToString(await command.ExecuteScalarAsync(cancellationToken)) ?? string.Empty;
            return version.Contains("TiDB", StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            if (openedHere)
            {
                await connection.CloseAsync();
            }
        }
    }

    public async Task ApplySchemaAsync(
        VyTSystemsDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Motor TiDB detectado. Aplicando esquema idempotente compatible con TiDB...");

        foreach (var sql in Statements)
        {
            await dbContext.Database.ExecuteSqlRawAsync(sql, cancellationToken);
        }

        logger.LogInformation("Esquema TiDB verificado y sincronizado correctamente.");
    }
}
