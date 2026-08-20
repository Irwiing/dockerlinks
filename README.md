# 🐳 DockerLinks

Projeto didático usado no curso introdutório de Docker (~2h) para alunos do
3º semestre de Análise e Desenvolvimento de Sistemas.

**DockerLinks** é um mini "Linktree": uma página pública lista links (título +
URL) e conta quantos cliques cada um recebeu.

## Você está na branch `step/01-api-local`

Nesta etapa criamos a API (ASP.NET Core Minimal API, .NET 10) e a rodamos da
forma **tradicional**, sem Docker:

```text
Código
  ↓
dotnet run
  ↓
localhost
```

Para isso funcionar, a máquina precisa ter o **SDK do .NET instalado**. É
exatamente esse tipo de dependência de ambiente que o Docker resolve — e é
o que vamos mostrar já na próxima branch (`step/02-first-container`).

## Endpoints disponíveis

```http
GET /            → {"message": "DockerLinks API"}
GET /health      → 200 OK
```

## Como rodar localmente

Pré-requisito: [.NET SDK 10](https://dotnet.microsoft.com/download) instalado.

```bash
cd api
dotnet run
```

A API sobe em `http://localhost:5000`. Teste:

```bash
curl http://localhost:5000/
curl -i http://localhost:5000/health
```

## Estrutura desta etapa

```text
api/
├── DockerLinks.Api.csproj
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
└── Properties/
    └── launchSettings.json
```

`Program.cs` contém tudo: é uma Minimal API, sem controllers, sem camadas —
propositalmente simples para o foco da aula continuar sendo Docker.

---

Veja também [`COURSE.md`](./COURSE.md) e [`DOCKER-CHEATSHEET.md`](./DOCKER-CHEATSHEET.md).
