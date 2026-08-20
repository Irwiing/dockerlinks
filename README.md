# 🐳 DockerLinks

Projeto didático usado no curso introdutório de Docker (~2h) para alunos do
3º semestre de Análise e Desenvolvimento de Sistemas.

## Você está na branch `step/08-production-ready`

Esta etapa adiciona um punhado de boas práticas introdutórias antes do
deploy numa VPS. **"Production-ready" aqui significa só isso** — algumas
práticas básicas para a aula, não uma arquitetura completa de produção
empresarial (não tem observability stack, Kubernetes, Vault, etc. — isso
está fora do escopo do curso).

## O que mudou

### 1. Segredos fora do Git (`.env`)

```bash
cp .env.example .env
```

`compose.yaml` agora lê `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD`
e `FRONTEND_PORT` do `.env` (via `${VARIAVEL}`). O `.env` está no
`.gitignore` — só o `.env.example` (com valores de exemplo) é versionado.

### 2. Healthcheck

- **API**: o Dockerfile define `HEALTHCHECK` batendo em `GET /health`.
- **PostgreSQL**: `compose.yaml` define um healthcheck usando `pg_isready`
  (a image oficial do Postgres não vem com um `HEALTHCHECK` embutido).
- **Frontend**: o Dockerfile define `HEALTHCHECK` fazendo um `wget` na
  própria página.

### 3. `depends_on` com condição de saúde

```yaml
depends_on:
  database:
    condition: service_healthy
```

Agora a `api` só inicia depois que o `database` está **de fato pronto**
para aceitar conexões (não só "container iniciado"). O `frontend` só inicia
depois que a `api` está saudável. Isso substitui o `restart: on-failure`
"paliativo" que usamos no `step/05-compose`.

### 4. `restart: unless-stopped`

Todos os serviços reiniciam automaticamente se caírem (ex.: o host reiniciar),
a menos que tenham sido parados manualmente.

### 5. Migrations reais do EF Core

Até aqui usávamos `Database.EnsureCreated()`. Agora a API usa **migrations**
de verdade (`api/Migrations/`), aplicadas de forma previsível a cada start
com `Database.Migrate()` — idempotente: se o schema já está atualizado, não
faz nada.

### 6. API e banco não são mais publicados no host

Como o Nginx já faz proxy de tudo, `api` e `database` **não expõem mais
porta para o host** — só `frontend` continua publicado (`80`, configurável
via `FRONTEND_PORT`). Isso reduz a superfície exposta: só o que realmente
precisa ser público está acessível de fora.

## Rodando

```bash
cp .env.example .env
# edite o .env se quiser trocar a senha/porta padrão
docker compose up -d --build
docker compose ps
```

```text
http://localhost/
```

---

Veja também [`COURSE.md`](./COURSE.md) e [`DOCKER-CHEATSHEET.md`](./DOCKER-CHEATSHEET.md).
