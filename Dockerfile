# Etapa 1: Compilación del frontend React + Vite
FROM node:22-alpine AS frontend-build
WORKDIR /src/frontend
COPY frontend/package*.json ./
RUN npm ci --no-audit --no-fund
COPY frontend/ ./
RUN npm run build

# Etapa 2: Publicación del backend .NET 10 + empaquetado de wwwroot
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend-build
WORKDIR /src

COPY Directory.Build.props* NuGet.Config* ./
COPY backend/VyTSystems.Domain/VyTSystems.Domain.csproj backend/VyTSystems.Domain/
COPY backend/VyTSystems.Application/VyTSystems.Application.csproj backend/VyTSystems.Application/
COPY backend/VyTSystems.Infrastructure/VyTSystems.Infrastructure.csproj backend/VyTSystems.Infrastructure/
COPY backend/VyTSystems.API/VyTSystems.API.csproj backend/VyTSystems.API/
RUN dotnet restore backend/VyTSystems.API/VyTSystems.API.csproj

COPY backend/VyTSystems.Domain/ backend/VyTSystems.Domain/
COPY backend/VyTSystems.Application/ backend/VyTSystems.Application/
COPY backend/VyTSystems.Infrastructure/ backend/VyTSystems.Infrastructure/
COPY backend/VyTSystems.API/ backend/VyTSystems.API/
COPY --from=frontend-build /src/frontend/dist/ frontend/dist/

RUN dotnet publish backend/VyTSystems.API/VyTSystems.API.csproj \
    -c Release \
    -o /out \
    --no-restore \
    -p:SkipReactBuild=true

# Etapa 3: Imagen ligera de ejecución para Render
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Zona horaria y certificados raíz TLS requeridos para conectar con TiDB Cloud
ENV TZ=America/Mexico_City \
    ASPNETCORE_ENVIRONMENT=Production \
    Database__MigrateOnStartup=true \
    Database__SeedInitialData=true \
    Database__AdminUserName=Admin \
    Database__AdminEmail=admin@auditoriaciudadana.mx

COPY --from=backend-build /out/ ./

EXPOSE 8080
ENTRYPOINT ["sh", "-c", "exec dotnet VyTSystems.API.dll --urls http://0.0.0.0:${PORT:-8080}"]
