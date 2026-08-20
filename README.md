# 🐳 DockerLinks

Projeto didático usado no curso introdutório de Docker (~2h) para alunos do
3º semestre de Análise e Desenvolvimento de Sistemas.

## Você está na branch `step/06-volumes`

Esta etapa é sobre **persistência de verdade**. O serviço `database` agora
monta um **Docker Volume**:

```yaml
  database:
    image: postgres:16
    environment:
      POSTGRES_DB: dockerlinks
      POSTGRES_USER: docker
      POSTGRES_PASSWORD: docker
    volumes:
      - postgres_data:/var/lib/postgresql/data

volumes:
  postgres_data:
```

> Note que a image do Postgres passou a ser fixada em `postgres:16`. A
> partir da versão 18 da image oficial, o layout de diretórios de dados
> mudou — com um volume persistente em jogo, fixar a versão evita
> surpresas entre reinicializações.

```text
Container (database)
    │
    │ monta
    ▼
Docker Volume (postgres_data)
```

## Roteiro de demonstração (siga na ordem)

**1. Suba a aplicação:**

```bash
docker compose up -d
```

**2. Cadastre um link** (pela API ou pela página, quando ela existir —
por enquanto, via curl):

```bash
curl -X POST http://localhost:5000/api/links \
  -H "Content-Type: application/json" \
  -d '{"title":"Link de teste","url":"https://exemplo.com"}'
```

**3. Confirme que o link existe:**

```bash
curl http://localhost:5000/api/links
```

**4. Derrube os containers (sem remover o volume):**

```bash
docker compose down
```

**5. Suba de novo:**

```bash
docker compose up -d
```

**6. Confirme: o link cadastrado no passo 2 continua lá.**

```bash
curl http://localhost:5000/api/links
```

**7. Agora derrube removendo também o volume:**

```bash
docker compose down -v
```

**8. Suba novamente:**

```bash
docker compose up -d
```

**9. Confirme: o banco foi recriado do zero** — só aparecem os 3 links de
seed (GitHub, Docker, Faculdade), o link de teste sumiu.

```bash
curl http://localhost:5000/api/links
```

## A lição desta etapa

> Containers devem ser considerados **descartáveis**. Dados importantes não
> podem depender do filesystem interno de um container — eles precisam
> viver num **volume**, que existe independentemente do ciclo de vida do
> container.

---

Veja também [`COURSE.md`](./COURSE.md) e [`DOCKER-CHEATSHEET.md`](./DOCKER-CHEATSHEET.md).
