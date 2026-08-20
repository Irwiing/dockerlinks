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

COPY --from=build /app .

# A image base do ASP.NET Core já escuta na porta 8080 por padrão.
EXPOSE 8080

ENTRYPOINT ["dotnet", "DockerLinks.Api.dll"]
