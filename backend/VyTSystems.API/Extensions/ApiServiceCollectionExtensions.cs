using VyTSystems.API.Mappers.Auth;
using VyTSystems.API.Mappers.Dashboard;
using VyTSystems.API.Mappers.Solicitudes;
using VyTSystems.API.Orchestrators.Auth;
using VyTSystems.API.Orchestrators.Dashboard;
using VyTSystems.API.Orchestrators.Solicitudes;
using VyTSystems.API.Services.Authentication;
using VyTSystems.API.Validators.Auth;
using VyTSystems.API.Validators.Common;
using VyTSystems.API.Validators.Dashboard;
using VyTSystems.API.Validators.Solicitudes;

namespace VyTSystems.API.Extensions;

public static class ApiServiceCollectionExtensions
{
    public static IServiceCollection AddApiLayer(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        // Servicios HTTP transversales
        services.AddScoped<ICsrfTokenService, CsrfTokenService>();

        // Mappers de contratos HTTP (Request <-> Command/Query y DTO <-> Response)
        services.AddSingleton<IAuthContractMapper, AuthContractMapper>();
        services.AddSingleton<IDashboardContractMapper, DashboardContractMapper>();
        services.AddSingleton<ISolicitudesContractMapper, SolicitudesContractMapper>();

        // Validadores HTTP comunes y por módulo
        services.AddSingleton<IQueryParameterValidator, QueryParameterValidator>();
        services.AddSingleton<IIfMatchHeaderValidator, IfMatchHeaderValidator>();
        services.AddSingleton<IIdempotencyHeaderValidator, IdempotencyHeaderValidator>();
        services.AddScoped<IAuthValidator, AuthValidator>();
        services.AddScoped<IDashboardValidator, DashboardValidator>();
        services.AddScoped<ISolicitudesValidator, SolicitudesValidator>();

        // Orquestadores de endpoints para los Controllers
        services.AddScoped<IAuthOrchestrator, AuthOrchestrator>();
        services.AddScoped<IDashboardOrchestrator, DashboardOrchestrator>();
        services.AddScoped<ISolicitudesOrchestrator, SolicitudesOrchestrator>();

        return services;
    }
}
