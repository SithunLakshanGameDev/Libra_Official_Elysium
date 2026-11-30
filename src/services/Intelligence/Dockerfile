FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 \
    NUGET_XMLDOC_MODE=skip

COPY Elysium.Intelligence.Domain/Elysium.Intelligence.Domain.csproj Elysium.Intelligence.Domain/
COPY Elysium.Intelligence.Contracts/Elysium.Intelligence.Contracts.csproj Elysium.Intelligence.Contracts/
COPY Elysium.Intelligence.Application/Elysium.Intelligence.Application.csproj Elysium.Intelligence.Application/
COPY Elysium.Intelligence.Infrastructure/Elysium.Intelligence.Infrastructure.csproj Elysium.Intelligence.Infrastructure/
COPY Elysium.Intelligence.Api/Elysium.Intelligence.Api.csproj Elysium.Intelligence.Api/
RUN dotnet restore Elysium.Intelligence.Api/Elysium.Intelligence.Api.csproj

COPY . .
RUN dotnet publish Elysium.Intelligence.Api/Elysium.Intelligence.Api.csproj -c Release -o /app/publish --no-restore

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
HEALTHCHECK --interval=10s --timeout=5s --start-period=15s --retries=12 \
    CMD curl -fsS http://127.0.0.1:8080/health || exit 1
ENTRYPOINT ["dotnet", "Elysium.Intelligence.Api.dll"]
