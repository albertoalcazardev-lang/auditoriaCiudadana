using VyTSystems.Infrastructure.Persistence;

namespace VyTSystems.Infrastructure.Seed;

/// <summary>
/// Contrato responsable de aplicar el esquema compatible con motores TiDB / TiDB Cloud.
/// </summary>
public interface ITiDbSchemaMigrator
{
    Task<bool> IsTiDbServerAsync(VyTSystemsDbContext dbContext, CancellationToken cancellationToken = default);

    Task ApplySchemaAsync(VyTSystemsDbContext dbContext, CancellationToken cancellationToken = default);
}
