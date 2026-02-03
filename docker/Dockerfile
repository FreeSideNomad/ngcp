# ── Build Stage ──────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG VERSION=1.0.0
WORKDIR /src

# Copy solution and project files for layer caching
COPY *.slnx .
COPY Directory.Build.props .
COPY Directory.Packages.props .
COPY global.json .

# Copy project files
COPY src/Shared/NGCP.SharedKernel/*.csproj src/Shared/NGCP.SharedKernel/
COPY src/Shared/NGCP.SharedInfrastructure/*.csproj src/Shared/NGCP.SharedInfrastructure/
COPY src/Shared/NGCP.ServiceDefaults/*.csproj src/Shared/NGCP.ServiceDefaults/
COPY src/BoundedContexts/AccountServicing/AccountServicing.Domain/*.csproj src/BoundedContexts/AccountServicing/AccountServicing.Domain/
COPY src/BoundedContexts/AccountServicing/AccountServicing.Application/*.csproj src/BoundedContexts/AccountServicing/AccountServicing.Application/
COPY src/BoundedContexts/AccountServicing/AccountServicing.Infrastructure/*.csproj src/BoundedContexts/AccountServicing/AccountServicing.Infrastructure/
COPY src/BoundedContexts/AccountServicing/AccountServicing.Contracts/*.csproj src/BoundedContexts/AccountServicing/AccountServicing.Contracts/
COPY src/BoundedContexts/AccountServicing/AccountServicing.Registration/*.csproj src/BoundedContexts/AccountServicing/AccountServicing.Registration/
COPY src/Host/NGCP.Api/*.csproj src/Host/NGCP.Api/
COPY src/Host/NGCP.Worker/*.csproj src/Host/NGCP.Worker/
COPY src/Host/NGCP.Web/*.csproj src/Host/NGCP.Web/
COPY src/Host/NGCP.Host/*.csproj src/Host/NGCP.Host/

# Restore dependencies
RUN dotnet restore src/Host/NGCP.Host/NGCP.Host.csproj

# Copy source code
COPY src/ src/
COPY config/ config/

# Build and publish
RUN dotnet publish src/Host/NGCP.Host/NGCP.Host.csproj \
    -c Release \
    -o /app \
    --no-restore \
    /p:Version=${VERSION}

# ── Runtime Stage ────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*

# Create non-root user for security
RUN groupadd -r ngcp && useradd -r -g ngcp ngcp
USER ngcp

# Copy published app
COPY --from=build --chown=ngcp:ngcp /app .
COPY --from=build --chown=ngcp:ngcp /src/config ./config

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

# Environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV NGCP_ROLE=all
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

ENTRYPOINT ["dotnet", "NGCP.Host.dll"]
