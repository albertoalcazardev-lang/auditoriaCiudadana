# VyT Systems · SP1

Abre **`VyTSystems.SP1.slnx`** en Visual Studio 2026. En `backend` están los cuatro proyectos y las pruebas; en `frontend` puedes abrir las pantallas, hooks, servicios HTTP y pruebas de React. `backend/VyTSystems.sln` sigue disponible para trabajar solo con .NET. `README-original-SP1.md` conserva como referencia histórica la guía del ZIP de origen.

## Seguir una historia en Visual Studio

Por ejemplo, para cambiar el registro de solicitudes:

1. En `frontend/src/features/solicitudes/`, abre `pages/NuevaSolicitudPage.tsx`, `hooks/useNuevaSolicitudViewModel.ts` y el cliente del módulo en `api/`.
2. Pon un punto de interrupción en `VyTSystems.API/Controllers/SolicitudesController.cs`, acción `Crear`. El contrato HTTP transforma el JSON, la identidad de la sesión y la cabecera `Idempotency-Key` en `CrearSolicitudCommand`.
3. `ISender.Send` pasa por `VyTSystems.Application/Common/Behaviors/ValidationBehavior.cs`. En `Solicitudes/Crear/`, abre `CrearSolicitudValidator.cs` y `CrearSolicitudHandler.cs`. El primero valida la entrada; el segundo normaliza los datos, calcula el hash de idempotencia e indica al repositorio cómo construir la entidad.
4. Desde `ISolicitudRegistroPersistence` abre el contrato en `VyTSystems.Domain/Repositories/SolicitudRegistroPersistence/`. **Ir a implementación** lleva a `VyTSystems.Infrastructure/Repositories/SolicitudRegistroPersistence.cs`, que realiza la transacción en MySQL.
5. Sigue el resultado de vuelta al controller: devuelve `201` al crear o `200` al recuperar la creación anterior por idempotencia. En `backend/tests` hay pruebas del validator, handler, persistencia y endpoint.

| Operación | Acción HTTP | Carpeta en Application | Implementación de destino |
|---|---|---|---|
| Login | `POST /api/auth/login` | `Auth/Login` | `IdentityAuthenticationService` |
| Sesión actual / salir | `GET /api/auth/me`, `POST /api/auth/logout` | `Auth/ObtenerSesion`, `Auth/CerrarSesion` | `AuthenticatedSessionService` (cookie, sin consulta a MySQL) |
| Dashboard | `GET /api/dashboard` | `Dashboard/ObtenerResumen` | `DashboardReadRepository` |
| Listado y filtros | `GET /api/solicitudes` | `Solicitudes/Listar` | `SolicitudListadoReadRepository` |
| Catálogos del formulario | `GET /api/solicitudes/catalogos` | `Solicitudes/Catalogos` | `AreaReceptoraReadRepository` |
| Alta | `POST /api/solicitudes` | `Solicitudes/Crear` | `SolicitudRegistroPersistence` |
| Precarga por folio | `GET /api/solicitudes/edicion` | `Solicitudes/ObtenerParaEdicion` | `SolicitudEdicionReadRepository` |
| Edición / eliminación | `PUT`, `DELETE /api/solicitudes/{id}` | `Solicitudes/Editar`, `Solicitudes/Eliminar` | `SolicitudEdicionPersistence`, `SolicitudEliminacionPersistence` |

`Application/DependencyInjection.cs` registra MediatR 12.4.1, los handlers, el pipeline y los validators por ensamblado. Los casos sin campos de entrada no necesitan un validator vacío. El endpoint `GET /api/auth/csrf` es una operación HTTP de ASP.NET Core. `Infrastructure/DependencyInjection.cs` enlaza los contratos de persistencia con sus implementaciones EF Core.

## Iniciar en Windows

Requisitos: SDK .NET 10, Node.js compatible con Vite 8 (22.12+ o 24 LTS), npm y MySQL 8.4. Desde la carpeta que contiene la `.slnx`:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3306;Database=VyTSystems_Dev;Uid=vyt_dev;Pwd=TU_PASSWORD_LOCAL;" --project backend/VyTSystems.API
dotnet build VyTSystems.SP1.slnx
```

Usa una base SP1 con sus migraciones y una cuenta de **ASP.NET Core Identity** con el rol correspondiente. La cuenta de MySQL en la cadena de conexión no es el usuario del formulario. Para preparar el esquema en una base nueva, con `dotnet-ef` 10 instalado:

```powershell
dotnet ef database update --project backend/VyTSystems.Infrastructure --startup-project backend/VyTSystems.API -- --environment Development
```

El arranque no crea cuentas ni contraseñas de demostración. Para ejecutar la API, selecciona `VyTSystems.API` como proyecto de inicio y el perfil **https** (`https://localhost:7080`). La interfaz se sirve desde Vite. Una vez por certificado:

```powershell
dotnet dev-certs https --trust
$certDir = New-Item -ItemType Directory -Force "$HOME/.config/vyt-systems/https"
dotnet dev-certs https --export-path "$certDir/localhost.pem" --format PEM --no-password
```

En una segunda terminal:

```powershell
cd frontend
npm ci
npm run dev
```

Abre **`https://localhost:5173/admin/login`**. Vite reenvía `/api` al perfil HTTPS. La sesión se mantiene con la cookie de Identity; las escrituras conservan la protección CSRF y la edición/eliminación conservan `If-Match`.

## Verificar

Desde la raíz:

```powershell
dotnet test backend/tests/VyTSystems.UnitTests
dotnet test backend/tests/VyTSystems.IntegrationTests
```

La suite de integración aprovisiona MySQL 8.4 efímero mediante Docker/Testcontainers. Sin Docker se puede ejecutar la prueba HTTP de sesión con `--filter FullyQualifiedName~SessionPipelineTests`.

En `frontend`, `npm run build` comprueba TypeScript y genera `dist/`. Con Vite iniciado, `npx playwright install chromium` y `npm run test:e2e` ejecutan las pruebas de navegador del SP1; usan respuestas HTTP controladas y son complementarias a las pruebas de la API con MySQL.
