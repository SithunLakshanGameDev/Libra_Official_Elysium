FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 \
    NUGET_XMLDOC_MODE=skip

COPY Elysium.Identity.Domain/Elysium.Identity.Domain.csproj Elysium.Identity.Domain/
COPY Elysium.Identity.Contracts/Elysium.Identity.Contracts.csproj Elysium.Identity.Contracts/
COPY Elysium.Identity.Application/Elysium.Identity.Application.csproj Elysium.Identity.Application/
COPY Elysium.Identity.Infrastructure/Elysium.Identity.Infrastructure.csproj Elysium.Identity.Infrastructure/
COPY Elysium.Identity.Api/Elysium.Identity.Api.csproj Elysium.Identity.Api/
RUN dotnet restore Elysium.Identity.Api/Elysium.Identity.Api.csproj

COPY . .
RUN dotnet publish Elysium.Identity.Api/Elysium.Identity.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Development

EXPOSE 8080

USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
USER app

COPY --from=build /app/publish .
HEALTHCHECK --interval=10s --timeout=5s --start-period=30s --retries=12 \
    CMD curl -fsS http://127.0.0.1:8080/health || exit 1
ENTRYPOINT ["dotnet", "Elysium.Identity.Api.dll"]
