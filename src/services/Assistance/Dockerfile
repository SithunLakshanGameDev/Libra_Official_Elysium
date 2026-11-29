FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 \
    NUGET_XMLDOC_MODE=skip

COPY Elysium.Assistance.Domain/Elysium.Assistance.Domain.csproj Elysium.Assistance.Domain/
COPY Elysium.Assistance.Contracts/Elysium.Assistance.Contracts.csproj Elysium.Assistance.Contracts/
COPY Elysium.Assistance.Application/Elysium.Assistance.Application.csproj Elysium.Assistance.Application/
COPY Elysium.Assistance.Infrastructure/Elysium.Assistance.Infrastructure.csproj Elysium.Assistance.Infrastructure/
COPY Elysium.Assistance.Api/Elysium.Assistance.Api.csproj Elysium.Assistance.Api/
RUN dotnet restore Elysium.Assistance.Api/Elysium.Assistance.Api.csproj

COPY . .
RUN dotnet publish Elysium.Assistance.Api/Elysium.Assistance.Api.csproj -c Release -o /app/publish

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
ENTRYPOINT ["dotnet", "Elysium.Assistance.Api.dll"]
