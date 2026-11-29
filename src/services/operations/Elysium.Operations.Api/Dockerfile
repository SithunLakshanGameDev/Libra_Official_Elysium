FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 \
    NUGET_XMLDOC_MODE=skip

COPY Elysium.Operations.Domain/Elysium.Operations.Domain.csproj Elysium.Operations.Domain/
COPY Elysium.Operations.Application/Elysium.Operations.Application.csproj Elysium.Operations.Application/
COPY Elysium.Operations.Infrastructure/Elysium.Operations.Infrastructure.csproj Elysium.Operations.Infrastructure/
COPY Elysium.Operations.Api/Elysium.Operations.Api.csproj Elysium.Operations.Api/
RUN dotnet restore Elysium.Operations.Api/Elysium.Operations.Api.csproj

COPY . .
RUN dotnet publish Elysium.Operations.Api/Elysium.Operations.Api.csproj -c Release -f net10.0 -o /app/publish --no-restore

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
ENTRYPOINT ["dotnet", "Elysium.Operations.Api.dll"]
