# Etapa 1 (build): usa a image do SDK, que tem tudo pra compilar o projeto.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY DockerLinks.Api.csproj .
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app

# Etapa 2 (runtime): usa uma image bem menor, só com o necessário pra RODAR
# (sem compilador, sem SDK). O resultado da etapa "build" é copiado pra cá.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# curl é usado só pelo HEALTHCHECK abaixo, para checar o próprio endpoint /health.
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app .

# A image base do ASP.NET Core já escuta na porta 8080 por padrão.
EXPOSE 8080

HEALTHCHECK --interval=10s --timeout=3s --start-period=10s --retries=5 \
    CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "DockerLinks.Api.dll"]
