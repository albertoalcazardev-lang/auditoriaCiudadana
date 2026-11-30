using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Primitives;
using VyTSystems.API.Contracts.Auth;
using VyTSystems.API.Contracts.Solicitudes;
using VyTSystems.API.Controllers;
using VyTSystems.API.Extensions;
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
using VyTSystems.Application;
using VyTSystems.Application.Abstractions.Authentication;
using VyTSystems.Application.Common.Results;
using VyTSystems.Application.Dashboard.ObtenerResumen;

namespace VyTSystems.IntegrationTests.Api;

public sealed class ApiValidatorsTests
{
    private const string ValidAreaId = "01950000-0000-7000-8000-000000000001";
    private const string ValidSolicitudId = "01950000-0000-7000-8000-000000000050";
    private const string ValidStrongETag = "\"0123456789abcdef0123456789abcdef\"";

    private sealed class StubSessionService(AuthenticatedSession? session) : IAuthenticatedSessionService
    {
        public AuthenticatedSession? GetCurrentSession() => session;
        public Task SignOutAsync() => Task.CompletedTask;
    }

    private sealed class RecordingSender : ISender
    {
        public int SendCallCount { get; private set; }

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            SendCallCount++;
            throw new InvalidOperationException("ISender.Send no debe invocarse cuando el validator rechaza la petición.");
        }

        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default)
            where TRequest : IRequest
        {
            SendCallCount++;
            throw new InvalidOperationException("ISender.Send no debe invocarse cuando el validator rechaza la petición.");
        }

        public Task<object?> Send(object request, CancellationToken cancellationToken = default)
        {
            SendCallCount++;
            throw new InvalidOperationException("ISender.Send no debe invocarse cuando el validator rechaza la petición.");
        }

        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(
            IStreamRequest<TResponse> request,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public IAsyncEnumerable<object?> CreateStream(
            object request,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }

    private static (ServiceProvider Provider, RecordingSender Sender, DefaultHttpContext HttpContext) CreateApiProvider(
        AuthenticatedSession? session = null,
        bool isAuthenticatedPrincipal = false,
        string path = "/api/test",
        Dictionary<string, StringValues>? query = null,
        Dictionary<string, StringValues>? headers = null)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddControllersWithViews();
        services.AddAntiforgery();
        services.AddProblemDetails();
        services.AddApplication();

        var sender = new RecordingSender();
        services.Replace(ServiceDescriptor.Scoped<ISender>(_ => sender));

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = path;

        if (query is not null)
        {
            httpContext.Request.Query = new QueryCollection(query);
        }

        if (headers is not null)
        {
            foreach (var (key, value) in headers)
            {
                httpContext.Request.Headers[key] = value;
            }
        }

        if (isAuthenticatedPrincipal)
        {
            httpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "user-1")], "TestAuth"));
        }

        services.AddSingleton<IHttpContextAccessor>(new HttpContextAccessor { HttpContext = httpContext });
        services.AddScoped<IAuthenticatedSessionService>(_ => new StubSessionService(session));
        services.AddApiLayer();

        var provider = services.BuildServiceProvider();
        httpContext.RequestServices = provider;
        return (provider, sender, httpContext);
    }

    [Fact]
    public void AddApiLayer_RegistraServiciosMappersValidatorsYOrchestratorsIndependientes()
    {
        var (provider, _, _) = CreateApiProvider();
        using var _ = provider;
        using var scope = provider.CreateScope();
        var sp = scope.ServiceProvider;

        Assert.NotNull(sp.GetRequiredService<ICsrfTokenService>());

        Assert.NotNull(sp.GetRequiredService<IAuthContractMapper>());
        Assert.NotNull(sp.GetRequiredService<IDashboardContractMapper>());
        Assert.NotNull(sp.GetRequiredService<ISolicitudesContractMapper>());

        Assert.NotNull(sp.GetRequiredService<IQueryParameterValidator>());
        Assert.NotNull(sp.GetRequiredService<IIfMatchHeaderValidator>());
        Assert.NotNull(sp.GetRequiredService<IIdempotencyHeaderValidator>());
        Assert.NotNull(sp.GetRequiredService<IAuthValidator>());
        Assert.NotNull(sp.GetRequiredService<IDashboardValidator>());
        Assert.NotNull(sp.GetRequiredService<ISolicitudesValidator>());

        Assert.NotNull(sp.GetRequiredService<IAuthOrchestrator>());
        Assert.NotNull(sp.GetRequiredService<IDashboardOrchestrator>());
        Assert.NotNull(sp.GetRequiredService<ISolicitudesOrchestrator>());
    }

    [Fact]
    public async Task AuthCapasSolid_ValidaLoginYSesionEnValidatorYCortaEnOrchestratorAntesDeMediatR()
    {
        var (unauthProvider, sender, httpContext) = CreateApiProvider(
            session: null,
            isAuthenticatedPrincipal: false,
            path: "/api/auth/login");
        using var _ = unauthProvider;
        using var unauthScope = unauthProvider.CreateScope();
        httpContext.RequestServices = unauthScope.ServiceProvider;

        var authValidator = unauthScope.ServiceProvider.GetRequiredService<IAuthValidator>();
        var authOrchestrator = unauthScope.ServiceProvider.GetRequiredService<IAuthOrchestrator>();

        // 1. Validator: Login inválido no filtra la contraseña ingresada
        const string secretAttempt = "ClaveSecretaInvalida_999!";
        var badLogin = authValidator.ValidarLogin(new LoginRequest
        {
            Identifier = "",
            Password = secretAttempt,
            RequestedAccess = (RequestedAccess)99
        });
        Assert.True(badLogin.IsFailure);
        Assert.Equal(ErrorType.Validation, badLogin.Error.Type);
        Assert.Contains(badLogin.ValidationErrors, e => e.PropertyName == "Identifier");
        Assert.Contains(badLogin.ValidationErrors, e => e.PropertyName == "RequestedAccess");
        Assert.DoesNotContain(badLogin.ValidationErrors, e => e.ErrorMessage.Contains(secretAttempt, StringComparison.Ordinal));

        // 2. Validator: Sesión ausente en Me y Logout -> 401 Auth.Unauthenticated
        var badMe = authValidator.ValidarObtenerSesion();
        Assert.True(badMe.IsFailure);
        Assert.Equal(ErrorType.Unauthorized, badMe.Error.Type);
        Assert.Equal("Auth.Unauthenticated", badMe.Error.Code);

        var badLogout = authValidator.ValidarCerrarSesion();
        Assert.True(badLogout.IsFailure);
        Assert.Equal(ErrorType.Unauthorized, badLogout.Error.Type);

        // 3. Controller -> Orchestrator -> Validator corta con 400 sin invocar ISender.Send
        var controller = new AuthController(authOrchestrator)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };

        var actionResult = await controller.Login(new LoginRequest { Identifier = "", Password = "" }, CancellationToken.None);
        var badRequest = Assert.IsType<BadRequestObjectResult>(actionResult);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequest.StatusCode);
        Assert.Equal(0, sender.SendCallCount);
    }

    [Fact]
    public async Task DashboardCapasSolid_ResuelveDefaultYRechazaDuplicadosAntesDeMediatR()
    {
        var (provider, sender, httpContext) = CreateApiProvider(
            path: "/api/dashboard",
            query: new Dictionary<string, StringValues>
            {
                ["periodo"] = new StringValues(["este-mes", "todo"])
            });
        using var _ = provider;
        using var scope = provider.CreateScope();
        httpContext.RequestServices = scope.ServiceProvider;

        var validator = scope.ServiceProvider.GetRequiredService<IDashboardValidator>();
        var orchestrator = scope.ServiceProvider.GetRequiredService<IDashboardOrchestrator>();

        // Default sin parámetro -> este-mes
        var okDefault = validator.ValidarObtener(null, QueryCollection.Empty);
        Assert.True(okDefault.IsSuccess);
        Assert.Equal(DashboardPeriodos.EsteMes, okDefault.Value.Periodo);

        // Duplicado -> Controller -> Orchestrator -> Validator retorna 400 sin invocar ISender.Send
        var controller = new DashboardController(orchestrator)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };

        var result = await controller.Obtener("este-mes", CancellationToken.None);
        var objectResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
        var problem = Assert.IsType<ValidationProblemDetails>(objectResult.Value);
        Assert.True(problem.Errors.ContainsKey("periodo"));
        Assert.Equal(0, sender.SendCallCount);
    }

    [Fact]
    public async Task SolicitudesCapasSolid_SeparaHeadersQueryValidatorYOrchestratorAntesDeMediatR()
    {
        // 1. Sin sesión activa -> Controller -> Orchestrator -> Validator retorna 401 sin llamar a ISender.Send
        var (noSessionProvider, noSessionSender, noSessionContext) = CreateApiProvider(
            session: null,
            path: "/api/solicitudes");
        using (noSessionProvider)
        using (var noSessionScope = noSessionProvider.CreateScope())
        {
            noSessionContext.RequestServices = noSessionScope.ServiceProvider;
            var orchestratorNoSession = noSessionScope.ServiceProvider.GetRequiredService<ISolicitudesOrchestrator>();
            var controller = new SolicitudesController(orchestratorNoSession)
            {
                ControllerContext = new ControllerContext { HttpContext = noSessionContext }
            };

            var resCrear = await controller.Crear("idem-1", new CrearSolicitudRequest(), CancellationToken.None);
            var unauthorized = Assert.IsType<ObjectResult>(resCrear);
            Assert.Equal(StatusCodes.Status401Unauthorized, unauthorized.StatusCode);
            Assert.Equal(0, noSessionSender.SendCallCount);
        }

        // 2. Validadores individuales (IfMatchHeaderValidator, IdempotencyHeaderValidator, SolicitudesValidator)
        var activeSession = new AuthenticatedSession("admin-id", "admin", ["Administrador"]);
        var (provider, _, _) = CreateApiProvider(session: activeSession, isAuthenticatedPrincipal: true);
        using var __ = provider;
        using var scope = provider.CreateScope();
        var sp = scope.ServiceProvider;

        var ifMatchValidator = sp.GetRequiredService<IIfMatchHeaderValidator>();
        Assert.Equal(IfMatchHeaderStatus.Missing, ifMatchValidator.Inspect(StringValues.Empty).Status);
        Assert.Equal(IfMatchHeaderStatus.Malformed, ifMatchValidator.Inspect("W/\"123\"").Status);
        Assert.Equal(IfMatchHeaderStatus.Malformed, ifMatchValidator.Inspect("\"*\"").Status);
        Assert.Equal("0123456789abcdef0123456789abcdef", ifMatchValidator.Inspect(ValidStrongETag).Version);

        var validator = sp.GetRequiredService<ISolicitudesValidator>();

        // Duplicado de dias_min en modo custom no agrega error espurio en "dias"
        var dupCustomQuery = new QueryCollection(new Dictionary<string, StringValues>
        {
            ["dias"] = "custom",
            ["dias_min"] = new StringValues(["1", "2"])
        });
        var listarDup = validator.ValidarListar(new ListarSolicitudesRequest { Dias = "custom", DiasMin = "1" }, dupCustomQuery);
        Assert.True(listarDup.IsFailure);
        Assert.Contains(listarDup.ValidationErrors, e => e.PropertyName == "dias_min");
        Assert.DoesNotContain(listarDup.ValidationErrors, e => e.PropertyName == "dias");

        // Idempotency-Key duplicado en POST -> 400 en IdempotencyKey
        var dupHeaders = new HeaderDictionary
        {
            ["Idempotency-Key"] = new StringValues(["idem-1", "idem-2"])
        };
        var crearDup = validator.ValidarCrear(
            new CrearSolicitudRequest
            {
                GenerarFolioAutomatico = true,
                FechaEntrega = "2026-05-10",
                HoraEntrega = "09:30",
                AreaReceptoraId = ValidAreaId,
                Asunto = "Prueba validador API",
                MedioEntrega = "Digital",
                EstatusEntrega = "EnProceso",
                TipoSolicitud = "Informacion",
                TipoEvidencia = "Carpeta",
                TieneAcuse = false,
                TipoAcuse = "NoAplica",
                FechaVencimiento = "2026-05-20"
            },
            "idem-1",
            dupHeaders);
        Assert.True(crearDup.IsFailure);
        Assert.Single(crearDup.ValidationErrors, e => e.PropertyName == "IdempotencyKey");

        // DELETE sin If-Match pero con GUID válido -> 428 Solicitud.VersionRequerida
        var delMissingIfMatch = validator.ValidarEliminar(ValidSolicitudId, StringValues.Empty);
        Assert.True(delMissingIfMatch.IsFailure);
        Assert.Equal(ErrorType.PreconditionRequired, delMissingIfMatch.Error.Type);
        Assert.Equal("Solicitud.VersionRequerida", delMissingIfMatch.Error.Code);

        // DELETE con If-Match válido -> éxito extrayendo versión sin comillas
        var delValid = validator.ValidarEliminar(ValidSolicitudId, new StringValues(ValidStrongETag));
        Assert.True(delValid.IsSuccess);
        Assert.Equal("0123456789abcdef0123456789abcdef", delValid.Value.VersionConcurrencia);

        // GET detalle con folio válido y con parámetro folio duplicado -> 400 en errors.folio sin llamar a MediatR
        var detalleOk = validator.ValidarObtenerDetalle("00077-AbC/2026_1.0", QueryCollection.Empty);
        Assert.True(detalleOk.IsSuccess);
        Assert.Equal("00077-AbC/2026_1.0", detalleOk.Value.Folio);

        var dupFolioQuery = new QueryCollection(new Dictionary<string, StringValues>
        {
            ["folio"] = new StringValues(["SOL-1", "SOL-2"])
        });
        var detalleDup = validator.ValidarObtenerDetalle("SOL-1", dupFolioQuery);
        Assert.True(detalleDup.IsFailure);
        Assert.Single(detalleDup.ValidationErrors, e => e.PropertyName == "Folio");

        var (dupProvider, dupSender, dupHttpContext) = CreateApiProvider(
            session: activeSession,
            isAuthenticatedPrincipal: true,
            path: "/api/solicitudes/detalle",
            query: new Dictionary<string, StringValues>
            {
                ["folio"] = new StringValues(["SOL-1", "SOL-2"])
            });
        using (dupProvider)
        using (var dupScope = dupProvider.CreateScope())
        {
            dupHttpContext.RequestServices = dupScope.ServiceProvider;
            var dupOrchestrator = dupScope.ServiceProvider.GetRequiredService<ISolicitudesOrchestrator>();
            var dupController = new SolicitudesController(dupOrchestrator)
            {
                ControllerContext = new ControllerContext { HttpContext = dupHttpContext }
            };

            var dupRes = await dupController.ObtenerDetalle("SOL-1", CancellationToken.None);
            var badReq = Assert.IsType<BadRequestObjectResult>(dupRes);
            var valProblem = Assert.IsType<ValidationProblemDetails>(badReq.Value);
            Assert.True(valProblem.Errors.ContainsKey("folio"));
            Assert.Equal(0, dupSender.SendCallCount);
        }
    }
}
