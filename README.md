# 🐳 DockerLinks

Projeto didático usado no curso introdutório de Docker (~2h) para alunos do
3º semestre de Análise e Desenvolvimento de Sistemas.

**DockerLinks** é um mini "Linktree": uma página pública lista links
(título + URL) e conta quantos cliques cada um recebeu. Existe também uma
página administrativa simples (sem autenticação, só para fins didáticos)
para cadastrar e excluir links.

Esta é a **branch `main`**: contém o projeto final, completo, resultado de
todas as etapas do curso.

> O código é propositalmente simples — sem Clean Architecture, sem
> autenticação, sem microservices. O foco é **Docker**, não arquitetura de
> software.

## Arquitetura

```text
                     INTERNET
                         │
                         │ :80
                         ▼
                 ┌────────────────┐
                 │    FRONTEND    │
                 │     NGINX      │
                 └────────┬───────┘
                          │
                          │ HTTP (proxy /api)
                          ▼
                 ┌────────────────┐
                 │      API       │
                 │    ASP.NET     │
                 └────────┬───────┘
                          │
                          │ PostgreSQL
                          ▼
                 ┌────────────────┐
                 │   POSTGRESQL   │
                 └────────┬───────┘
                          │
                          ▼
                    Docker Volume
```

Serviços (`compose.yaml`): `frontend`, `api`, `database` + volume
`postgres_data`.

## Stack

- **Backend**: ASP.NET Core Minimal API (.NET 10) + Entity Framework Core
  + Npgsql, tudo em `api/Program.cs`.
- **Frontend**: HTML + CSS + JavaScript puro, servido por Nginx.
- **Banco**: PostgreSQL.

## Endpoints da API

```http
GET    /                        → {"message": "DockerLinks API"}
GET    /health                  → 200 OK
GET    /api/links                → lista todos os links
GET    /api/links/{id}           → um link específico
POST   /api/links                → cria um link { "title": "...", "url": "..." }
DELETE /api/links/{id}           → remove um link
POST   /api/links/{id}/click     → incrementa clickCount, retorna { "url": "..." }
```

## Quick start (Docker Compose)

```bash
cp .env.example .env
docker compose up -d --build
```

Acesse:

```text
http://localhost/            → página pública
http://localhost/admin.html  → administração
```

Comandos úteis:

```bash
docker compose ps
docker compose logs -f
docker compose down        # para tudo, mantém os dados
docker compose down -v     # para tudo e apaga os dados (volume)
```

## Rodando a API sem Docker (fora do escopo do curso, mas funciona)

```bash
cd api
DATABASE_HOST=localhost dotnet run
```

Requer um PostgreSQL acessível em `localhost:5432` (veja as variáveis de
ambiente em `api/Data/AppDbContext.cs`).

## A trilha de branches do curso

Este projeto foi construído em etapas, uma branch por conceito de Docker.
Cada branch tem seu próprio `README.md` explicando aquele ponto específico
da aula — útil tanto para reapresentar o curso quanto para revisar um
conceito isoladamente.

```text
step/00-start              → contexto: por que Docker?
step/01-api-local          → API rodando com `dotnet run`
step/02-first-container    → primeiros comandos Docker (run, ps, logs, exec)
step/03-dockerfile         → Dockerfile, build, multi-stage
step/04-postgres           → PostgreSQL em container + environment variables
step/05-compose            → Docker Compose, network, DNS por nome de serviço
step/06-volumes            → Docker Volume e persistência
step/07-frontend           → Nginx como frontend + reverse proxy
step/08-production-ready   → healthcheck, .env, restart, migrations
step/09-vps-deploy         → deploy numa VPS Linux
main                        ← você está aqui (projeto final)
```

```bash
git checkout step/00-start   # começar do zero, acompanhando a aula
```

## Deploy numa VPS

Veja [`DEPLOY.md`](./DEPLOY.md) para o passo a passo completo.

## Material de apoio

- [`COURSE.md`](./COURSE.md) — roteiro completo do professor: objetivo,
  comandos, perguntas para a turma (com respostas), erros comuns e como
  recuperar rapidamente, etapa por etapa.
- [`DOCKER-CHEATSHEET.md`](./DOCKER-CHEATSHEET.md) — todos os comandos
  Docker usados no curso, agrupados por assunto (material para os alunos).
- [`INSTRUCTOR-CHEATSHEET.md`](./INSTRUCTOR-CHEATSHEET.md) — cola pessoal
  do professor: navegação entre branches, Docker, EF Core Migrations,
  atalhos exatos deste projeto e troubleshooting rápido dos problemas
  reais encontrados construindo o curso.

## Estrutura do projeto

```text
dockerlinks/
├── api/
│   ├── Dockerfile
│   ├── .dockerignore
│   ├── DockerLinks.Api.csproj
│   ├── Program.cs
│   ├── Models/Link.cs
│   ├── Data/AppDbContext.cs
│   └── Migrations/
├── frontend/
│   ├── Dockerfile
│   ├── nginx.conf
│   ├── index.html
│   ├── admin.html
│   ├── app.js
│   ├── admin.js
│   └── style.css
├── compose.yaml
├── .env.example
├── .gitignore
├── README.md
├── COURSE.md
├── DOCKER-CHEATSHEET.md
├── INSTRUCTOR-CHEATSHEET.md
└── DEPLOY.md
```
