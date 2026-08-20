# Docker Cheatsheet — DockerLinks

Comandos usados ao longo do curso, agrupados por assunto. Este arquivo cresce
a cada etapa (branch) do curso — quando um comando novo é introduzido, ele é
adicionado aqui.

## Containers

_(introduzido no `step/02-first-container`)_

```bash
docker run
docker ps
docker ps -a
docker stop
docker start
docker rm
docker logs
docker exec
```

## Images

_(introduzido no `step/02-first-container` / `step/03-dockerfile`)_

```bash
docker images
docker build
docker pull
docker rmi
```

## Compose

_(introduzido no `step/05-compose`)_

```bash
docker compose up
docker compose up -d
docker compose down
docker compose down -v
docker compose ps
docker compose logs
docker compose logs -f
docker compose build
```

## Volumes

_(introduzido no `step/06-volumes`)_

```bash
docker volume ls
docker volume inspect
```

## Debug

_(introduzido no `step/02-first-container`)_

```bash
docker inspect
docker logs
docker exec -it <container> sh
```
