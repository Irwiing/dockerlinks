# 🐳 DockerLinks

Projeto didático usado no curso introdutório de Docker (~2h) para alunos do
3º semestre de Análise e Desenvolvimento de Sistemas.

## Você está na branch `step/07-frontend`

A aplicação ganhou o frontend: uma página pública (`index.html`) estilo
Linktree e uma página administrativa (`admin.html`), ambas em HTML + CSS +
JavaScript puro, servidas por um container **Nginx**.

```text
Browser
   │
   ▼
Nginx (frontend)
   │
   ├──── arquivos estáticos (HTML/CSS/JS)
   │
   └──── /api ─────► API (ASP.NET)
                        │
                        ▼
                    PostgreSQL
```

Agora `compose.yaml` tem os **3 serviços finais** do projeto: `frontend`,
`api`, `database`.

## Nginx como reverse proxy

O `frontend/nginx.conf` serve os arquivos estáticos e encaminha tudo que
começa com `/api/` para o container da API:

```nginx
location /api/ {
    proxy_pass http://api:8080/api/;
}
```

Isso significa que o **navegador só conversa com uma origem** (`localhost`
ou o domínio da VPS, na porta 80) — o proxy do Nginx é quem decide, por
trás, se a requisição é um arquivo estático ou deve ir para a API. Por
isso o frontend nunca precisou lidar com CORS: do ponto de vista do
navegador, é tudo a mesma origem.

## Páginas

- **`/` (`index.html`)** — página pública: busca `GET /api/links`, mostra
  um botão por link e o total de cliques. Ao clicar, chama `POST
  /api/links/{id}/click` e redireciona para a URL retornada.
- **`/admin.html`** — lista todos os links (id, título, url, cliques,
  criado em), formulário para cadastrar (`POST /api/links`) e botão para
  excluir (`DELETE /api/links/{id}`). Sem autenticação — só para fins
  didáticos.

## Rodando tudo

```bash
docker compose up -d --build
```

Acesse:

```text
http://localhost/            → página pública
http://localhost/admin.html  → administração
```

## Comandos úteis

```bash
docker compose ps
docker compose logs -f frontend
docker compose logs -f api
```

---

Veja também [`COURSE.md`](./COURSE.md) e [`DOCKER-CHEATSHEET.md`](./DOCKER-CHEATSHEET.md).
