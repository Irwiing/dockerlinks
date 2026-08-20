# 🐳 DockerLinks

Projeto didático usado no curso introdutório de Docker (~2h) para alunos do
3º semestre de Análise e Desenvolvimento de Sistemas.

## Você está na branch `step/04-postgres`

A API ganhou persistência de verdade com **PostgreSQL** (via Entity
Framework Core + Npgsql). Ainda **não** usamos Docker Compose — o objetivo
desta etapa é aprender a rodar o PostgreSQL manualmente com Docker e
conectar a API (rodando local) a ele.

```text
API local (dotnet run)
    │
    │ localhost:5432
    ▼
PostgreSQL (container Docker)
```

## Endpoints

```http
GET  /                         → {"message": "DockerLinks API"}
GET  /health                   → 200 OK
GET  /api/links                → lista todos os links
GET  /api/links/{id}           → um link específico
POST /api/links                → cria um link { "title": "...", "url": "..." }
DELETE /api/links/{id}         → remove um link
POST /api/links/{id}/click     → incrementa clickCount, retorna { "url": "..." }
```

Ao subir, a API cria o schema do banco automaticamente (a partir do modelo
`Link`) e insere 3 links de exemplo (GitHub, Docker, Faculdade) se a tabela
estiver vazia — isso facilita testar em aula sem precisar cadastrar nada na
mão.

## 1. Suba o PostgreSQL num container

```bash
docker run -d \
  --name dockerlinks-db \
  -e POSTGRES_DB=dockerlinks \
  -e POSTGRES_USER=docker \
  -e POSTGRES_PASSWORD=docker \
  -p 5432:5432 \
  postgres
```

Repare nas **environment variables** (`-e`): é assim que configuramos a
image oficial do Postgres sem precisar editar nenhum arquivo de
configuração — ela lê essas variáveis e já cria o banco/usuário na
inicialização.

## 2. Configure a API (também via environment variables)

A API lê a connection string a partir de variáveis de ambiente — **nunca**
de senha fixa no código (veja `api/Data/AppDbContext.cs`):

```text
DATABASE_HOST      (padrão: localhost)
DATABASE_PORT      (padrão: 5432)
DATABASE_NAME      (padrão: dockerlinks)
DATABASE_USER      (padrão: docker)
DATABASE_PASSWORD  (padrão: docker)
```

Como o Postgres está publicado em `localhost:5432` (passo 1), os valores
padrão já funcionam. Rode a API normalmente:

```bash
cd api
dotnet run
```

## 3. Teste

```bash
curl http://localhost:5000/api/links

curl -X POST http://localhost:5000/api/links \
  -H "Content-Type: application/json" \
  -d '{"title":"Meu link","url":"https://exemplo.com"}'

curl -X POST http://localhost:5000/api/links/1/click

curl -X DELETE http://localhost:5000/api/links/1
```

## Por que não usamos Docker Compose ainda?

De propósito: primeiro aprendemos a subir cada peça (API, banco) na mão,
entendendo o papel de cada `docker run` e de cada variável de ambiente.
Na próxima etapa (`step/05-compose`) vamos ver como o Docker Compose
substitui esses comandos manuais por um único `docker compose up`.

---

Veja também [`COURSE.md`](./COURSE.md) e [`DOCKER-CHEATSHEET.md`](./DOCKER-CHEATSHEET.md).
