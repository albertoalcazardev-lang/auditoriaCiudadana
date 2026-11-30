using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VyTSystems.Domain.Entities;
using VyTSystems.Infrastructure.Persistence;

namespace VyTSystems.Infrastructure.Seed;

/// <summary>
/// Garantiza de forma idempotente el catálogo institucional de áreas receptoras.
/// </summary>
public sealed class CatalogoAreasReceptorasSeeder(
    ILogger<CatalogoAreasReceptorasSeeder> logger) : IDataSeeder
{
    internal static readonly (Guid Id, string Nombre, int Orden)[] DefaultAreas =
    [
        (Guid.Parse("01950000-0000-7000-8000-000000000001"), "Dirección de Obras Públicas", 1),
        (Guid.Parse("01950000-0000-7000-8000-000000000002"), "Finanzas", 2),
        (Guid.Parse("01950000-0000-7000-8000-000000000003"), "Compras", 3),
        (Guid.Parse("01950000-0000-7000-8000-000000000004"), "Auditoría interna", 4),
        (Guid.Parse("01950000-0000-7000-8000-000000000005"), "Tecnologías de la Información", 5),
        (Guid.Parse("01950000-0000-7000-8000-000000000006"), "Recursos Humanos", 6),
        (Guid.Parse("01950000-0000-7000-8000-000000000007"), "Jurídico", 7),
        (Guid.Parse("01950000-0000-7000-8000-000000000008"), "Comisión Estatal del Agua", 8),
        (Guid.Parse("01950000-0000-7000-8000-000000000009"), "Instituto de Infraestructura Educativa", 9),
        (Guid.Parse("01950000-0000-7000-8000-000000000010"), "Dirección de Servicios Públicos", 10)
    ];

    public string ModuleName => "CatalogoAreasReceptoras";

    public int Order => 2;

    public async Task SeedAsync(VyTSystemsDbContext dbContext, CancellationToken cancellationToken = default)
    {
        var existingIds = await dbContext.AreasReceptoras
            .Select(a => a.Id)
            .ToHashSetAsync(cancellationToken);

        var existingNames = await dbContext.AreasReceptoras
            .Select(a => a.Nombre)
            .ToHashSetAsync(StringComparer.OrdinalIgnoreCase, cancellationToken);

        var added = 0;
        foreach (var (id, nombre, orden) in DefaultAreas)
        {
            if (existingIds.Contains(id) || existingNames.Contains(nombre))
            {
                continue;
            }

            dbContext.AreasReceptoras.Add(AreaReceptora.Crear(nombre, orden, activa: true, id: id));
            added++;
        }

        if (added > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Se registraron {Count} áreas receptoras en el catálogo inicial.", added);
        }
    }
}
