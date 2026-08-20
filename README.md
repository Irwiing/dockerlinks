# 🐳 DockerLinks

Projeto didático usado no curso introdutório de Docker (~2h) para alunos do
3º semestre de Análise e Desenvolvimento de Sistemas.

**DockerLinks** é um mini "Linktree": uma página pública lista links (título +
URL) e conta quantos cliques cada um recebeu. Existe também uma página
administrativa simples para cadastrar/excluir links.

> O objetivo deste projeto **não é ensinar ASP.NET, frontend ou banco de
> dados**. A aplicação é propositalmente simples para que o foco da aula seja
> **Docker**: containers, images, Dockerfile, networks, volumes, Docker
> Compose e deploy.

## Você está na branch `step/00-start`

Esta é a etapa inicial do curso. Aqui ainda não existe nenhuma aplicação —
apenas a estrutura do repositório. O objetivo desta etapa é começar a aula
explicando o que vamos construir e por que Docker vai ser útil.

Nesta branch:

- ❌ sem código de aplicação ainda
- ❌ sem Dockerfile
- ❌ sem Docker Compose

Isso vai ser construído, uma peça por vez, ao longo das próximas branches.

## Arquitetura alvo (onde vamos chegar)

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

Serviços finais no `compose.yaml`: `frontend`, `api`, `database` + volume
`postgres_data`.

## Pré-requisitos para acompanhar o curso

- [.NET SDK 10 (LTS)](https://dotnet.microsoft.com/download) — para rodar a
  API localmente nas primeiras etapas
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (inclui
  Docker Engine + Docker Compose)
- Git
- Um editor de código (ex.: VS Code)
- Terminal (bash, PowerShell, etc.)

Verifique se está tudo certo:

```bash
dotnet --version
docker --version
docker compose version
git --version
```

## A trilha de branches do curso

Cada branch abaixo representa exatamente uma etapa da aula. Elas partem uma
da outra em sequência, e cada uma tem seu próprio `README.md` explicando o
que está sendo ensinado naquele ponto.

```text
step/00-start              ← você está aqui
step/01-api-local
step/02-first-container
step/03-dockerfile
step/04-postgres
step/05-compose
step/06-volumes
step/07-frontend
step/08-production-ready
step/09-vps-deploy
main                        ← projeto final completo
```

Para ir para a próxima etapa durante a aula:

```bash
git checkout step/01-api-local
```

Veja também:

- [`COURSE.md`](./COURSE.md) — roteiro completo do professor, etapa por
  etapa, com perguntas para a turma e comandos exatos.
- [`DOCKER-CHEATSHEET.md`](./DOCKER-CHEATSHEET.md) — cola com todos os
  comandos Docker usados no curso, agrupados por assunto.
