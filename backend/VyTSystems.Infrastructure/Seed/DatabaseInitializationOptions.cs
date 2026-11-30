namespace VyTSystems.Infrastructure.Seed;

/// <summary>
/// Opciones de inicialización automática de esquema y datos semilla al arranque.
/// </summary>
public sealed class DatabaseInitializationOptions
{
    public const string SectionName = "Database";

    public bool MigrateOnStartup { get; init; }

    public bool SeedInitialData { get; init; }

    public string AdminUserName { get; init; } = "Admin";

    public string AdminEmail { get; init; } = "admin@auditoriaciudadana.mx";

    public string AdminPassword { get; init; } = "Admin123!";

    public string ConsultaUserName { get; init; } = "Consulta";

    public string ConsultaEmail { get; init; } = "consulta@auditoriaciudadana.mx";

    public string ConsultaPassword { get; init; } = "Consulta123!";
}
