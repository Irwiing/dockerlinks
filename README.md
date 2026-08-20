# 🐳 DockerLinks

Projeto didático usado no curso introdutório de Docker (~2h) para alunos do
3º semestre de Análise e Desenvolvimento de Sistemas.

## Você está na branch `step/05-compose`

Chega de subir cada container na mão. Agora existe um `compose.yaml` que
descreve **os dois serviços** da aplicação (`api` e `database`) e como eles
se relacionam. Um único comando sobe tudo:

```bash
docker compose up -d
```

## O arquivo `compose.yaml`

```yaml
services:

  api:
    build:
      context: ./api
    ports:
      - "5000:8080"
    restart: on-failure
    environment:
      DATABASE_HOST: database
      DATABASE_PORT: 5432
      DATABASE_NAME: dockerlinks
      DATABASE_USER: docker
      DATABASE_PASSWORD: docker
    depends_on:
      - database

  database:
    image: postgres
    environment:
      POSTGRES_DB: dockerlinks
      POSTGRES_USER: docker
      POSTGRES_PASSWORD: docker
```

## Por que `DATABASE_HOST: database` e não `localhost`?

```text
Docker Network (criada automaticamente pelo Compose)

┌──────────┐              ┌──────────────┐
│   api    │─────────────►│   database   │
└──────────┘              │ PostgreSQL   │
                           └──────────────┘
```

O Docker Compose cria uma **network** própria para o projeto e registra
cada serviço nela com **resolução de DNS pelo nome do serviço**. Dentro
dessa rede, o container `api` enxerga o container `database` pelo hostname
`database` — não por `localhost` (que, de dentro do container `api`,
significaria "o próprio container `api`", e não o Postgres).

## `depends_on` só garante ordem de início, não prontidão

Repare no `restart: on-failure` no serviço `api`. O `depends_on: [database]`
garante que o container do `database` **inicie** antes do `api`, mas não
garante que o PostgreSQL já esteja **pronto para aceitar conexões** nesse
momento. Na prática, a API pode tentar conectar cedo demais e cair — o
`restart: on-failure` faz o Compose reiniciá-la automaticamente até o
banco responder. Vamos resolver isso da forma correta, com **healthcheck**,
no `step/08-production-ready`.

## Comandos

```bash
docker compose up
docker compose up -d
docker compose ps
docker compose logs
docker compose logs -f api
docker compose down
```

Teste:

```bash
curl http://localhost:5000/api/links
curl -i http://localhost:5000/health
```

---

Veja também [`COURSE.md`](./COURSE.md) e [`DOCKER-CHEATSHEET.md`](./DOCKER-CHEATSHEET.md).
