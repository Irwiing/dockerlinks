# 🐳 DockerLinks

Projeto didático usado no curso introdutório de Docker (~2h) para alunos do
3º semestre de Análise e Desenvolvimento de Sistemas.

## Você está na branch `step/09-vps-deploy`

Esta é a última etapa do curso. O código não muda em relação ao
`step/08-production-ready` — o que muda é o **destino**: em vez de rodar
na sua máquina, a mesma aplicação vai para uma **VPS Linux** de verdade.

```text
                VPS

Internet
   │
   ▼
Frontend / Nginx
   │
   ▼
ASP.NET API
   │
   ▼
PostgreSQL
   │
   ▼
Docker Volume
```

O roteiro completo de deploy está em [`DEPLOY.md`](./DEPLOY.md):

1. `ssh` na VPS;
2. `git clone` do repositório;
3. `cp .env.example .env` e editar;
4. `docker compose up -d --build`;
5. acessar `http://IP_DA_VPS`.

O momento principal desta etapa é rodar, ao vivo, na VPS:

```bash
docker compose up -d --build
```

e mostrar que é **exatamente o mesmo comando** usado localmente — essa é a
grande promessa do Docker: o mesmo ambiente, do notebook até o servidor.

---

Veja também [`COURSE.md`](./COURSE.md) e [`DOCKER-CHEATSHEET.md`](./DOCKER-CHEATSHEET.md).
