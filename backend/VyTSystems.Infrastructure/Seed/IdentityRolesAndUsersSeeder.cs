using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VyTSystems.Infrastructure.Persistence;

namespace VyTSystems.Infrastructure.Seed;

/// <summary>
/// Garantiza de forma idempotente la existencia de los roles del sistema y las cuentas iniciales de acceso.
/// </summary>
public sealed class IdentityRolesAndUsersSeeder(
    RoleManager<IdentityRole> roleManager,
    UserManager<IdentityUser> userManager,
    IOptions<DatabaseInitializationOptions> options,
    ILogger<IdentityRolesAndUsersSeeder> logger) : IDataSeeder
{
    public string ModuleName => "IdentityRolesAndUsers";

    public int Order => 1;

    public async Task SeedAsync(VyTSystemsDbContext dbContext, CancellationToken cancellationToken = default)
    {
        foreach (var roleName in new[] { "Administrador", "Consulta" })
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (!roleResult.Succeeded)
                {
                    var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"No fue posible crear el rol '{roleName}': {errors}");
                }
            }
        }

        var cfg = options.Value;
        await EnsureUserWithRoleAsync(
            cfg.AdminUserName,
            cfg.AdminEmail,
            cfg.AdminPassword,
            "Administrador",
            cancellationToken);

        await EnsureUserWithRoleAsync(
            cfg.ConsultaUserName,
            cfg.ConsultaEmail,
            cfg.ConsultaPassword,
            "Consulta",
            cancellationToken);
    }

    private async Task EnsureUserWithRoleAsync(
        string userName,
        string email,
        string password,
        string roleName,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByNameAsync(userName)
                   ?? await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new IdentityUser
            {
                Id = Guid.CreateVersion7().ToString(),
                UserName = userName.Trim(),
                Email = email.Trim(),
                EmailConfirmed = true,
                LockoutEnabled = true
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"No fue posible crear el usuario semilla '{userName}': {errors}");
            }

            logger.LogInformation("Usuario inicial '{UserName}' creado correctamente.", userName);
        }

        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            var addRoleResult = await userManager.AddToRoleAsync(user, roleName);
            if (!addRoleResult.Succeeded)
            {
                var errors = string.Join("; ", addRoleResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"No fue posible asignar el rol '{roleName}' a '{userName}': {errors}");
            }
        }
    }
}
