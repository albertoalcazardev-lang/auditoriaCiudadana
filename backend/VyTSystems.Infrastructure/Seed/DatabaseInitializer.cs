using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VyTSystems.Infrastructure.Persistence;

namespace VyTSystems.Infrastructure.Seed;

/// <summary>
/// Inicializador controlado por configuración para aplicar el esquema (MySQL o TiDB Cloud)
/// y ejecutar los sembradores idempotentes al arranque.
/// </summary>
public sealed class DatabaseInitializer(
    VyTSystemsDbContext dbContext,
    ITiDbSchemaMigrator tiDbSchemaMigrator,
    IEnumerable<IDataSeeder> seeders,
    IOptions<DatabaseInitializationOptions> options,
    ILogger<DatabaseInitializer> logger)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var cfg = options.Value;
        if (!cfg.MigrateOnStartup && !cfg.SeedInitialData)
        {
            return;
        }

        if (!await dbContext.Database.CanConnectAsync(cancellationToken))
        {
            throw new InvalidOperationException(
                "No fue posible conectar con el servidor de base de datos MySQL / TiDB configurado en 'ConnectionStrings:DefaultConnection'.");
        }

        if (cfg.MigrateOnStartup)
        {
            if (await tiDbSchemaMigrator.IsTiDbServerAsync(dbContext, cancellationToken))
            {
                await tiDbSchemaMigrator.ApplySchemaAsync(dbContext, cancellationToken);
            }
            else
            {
                var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync(cancellationToken)).ToArray();
                if (pendingMigrations.Length > 0)
                {
                    logger.LogInformation("Aplicando {Count} migración(es) pendiente(s) en MySQL...", pendingMigrations.Length);
                    await dbContext.Database.MigrateAsync(cancellationToken);
                }
            }
        }

        if (cfg.SeedInitialData)
        {
            foreach (var seeder in seeders.OrderBy(s => s.Order))
            {
                logger.LogInformation("Ejecutando seeder del módulo '{ModuleName}'...", seeder.ModuleName);
                await seeder.SeedAsync(dbContext, cancellationToken);
            }
        }
    }
}

public static class DatabaseInitializerExtensions
{
    public static async Task InitializeDatabaseAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
        await initializer.InitializeAsync(cancellationToken);
    }
}
