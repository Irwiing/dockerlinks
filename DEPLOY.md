# Deploy numa VPS Linux

Este é o roteiro para colocar o DockerLinks no ar numa VPS de verdade
(Ubuntu/Debian, por exemplo). É o "momento wow" do curso: a mesma
aplicação que rodava local agora fica acessível pela internet.

## Pré-requisitos na VPS

- Acesso SSH a uma VPS Linux (Ubuntu 22.04+/Debian 12+ recomendado).
- [Docker Engine + Docker Compose plugin](https://docs.docker.com/engine/install/)
  instalados na VPS.
- Git instalado na VPS.

## 1. Conectar na VPS

```bash
ssh usuario@IP_DA_VPS
```

## 2. Clonar o repositório

```bash
git clone <url-do-repositorio> dockerlinks
cd dockerlinks
```

Para acompanhar exatamente o estado final do curso:

```bash
git checkout main
```

## 3. Configurar variáveis de ambiente

```bash
cp .env.example .env
nano .env   # ou vim, ou o editor de sua preferência
```

Troque pelo menos `POSTGRES_PASSWORD` por uma senha de verdade. Ajuste
`FRONTEND_PORT` só se `80` já estiver em uso na VPS.

## 4. Subir a aplicação

```bash
docker compose up -d --build
```

## 5. Verificar

```bash
docker compose ps
docker compose logs
```

Todos os serviços devem aparecer como `Up`/`healthy`.

## 6. Acessar

```text
http://IP_DA_VPS
```

(ou `http://IP_DA_VPS:PORTA`, se você mudou `FRONTEND_PORT`.)

## 7. Firewall

Se a porta não estiver acessível de fora, é provável que o firewall da
VPS (ou do provedor de nuvem) esteja bloqueando. Exemplos:

```bash
# ufw (Ubuntu/Debian)
sudo ufw allow 80/tcp
sudo ufw status
```

```bash
# firewalld (CentOS/RHEL)
sudo firewall-cmd --add-port=80/tcp --permanent
sudo firewall-cmd --reload
```

Em provedores de nuvem (AWS, DigitalOcean, Azure, GCP, Oracle Cloud etc.),
confira também as regras de **security group / firewall de rede** no
painel do provedor — muitas vezes o bloqueio está lá, não no SO.

## O que fica de fora deste curso (próximos passos)

De propósito, não configuramos:

```text
Domínio próprio
Reverse proxy com TLS (Let's Encrypt / Certbot / Caddy / Traefik)
HTTPS
CI/CD (deploy automático a cada push)
Container Registry privado (Docker Hub, GHCR, ECR...)
```

São passos naturais depois deste curso, mas fogem do escopo de uma
introdução a Docker — cada um desses temas dá aula própria.

---

Veja também [`README.md`](./README.md), [`COURSE.md`](./COURSE.md) e
[`DOCKER-CHEATSHEET.md`](./DOCKER-CHEATSHEET.md).
