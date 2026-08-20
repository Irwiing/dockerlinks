# 🐳 DockerLinks

Projeto didático usado no curso introdutório de Docker (~2h) para alunos do
3º semestre de Análise e Desenvolvimento de Sistemas.

## Você está na branch `step/03-dockerfile`

Agora a API tem um `Dockerfile` (`api/Dockerfile`). Ela deixa de depender do
SDK instalado na máquina — tudo que ela precisa para rodar vai dentro da
**image**.

```text
Dockerfile
    ↓
docker build
    ↓
IMAGE
    ↓
docker run
    ↓
CONTAINER
```

## Multi-stage build

O `Dockerfile` usa duas etapas:

```text
mcr.microsoft.com/dotnet/sdk:10.0   (etapa "build": compila o projeto)
    ↓ dotnet publish
mcr.microsoft.com/dotnet/aspnet:10.0  (etapa "runtime": só executa)
```

Por quê? A image do **SDK** é grande (tem compilador, ferramentas de build).
A image do **runtime (aspnet)** é bem menor — só o necessário para
**executar** uma aplicação ASP.NET Core já compilada. O multi-stage build
compila numa image e copia apenas o resultado (`/app`) para a image final,
menor. O que "sobra" da etapa de build (SDK, código-fonte) não vai para a
image final.

## Build

```bash
docker build -t dockerlinks-api:1.0 ./api
```

## Run

```bash
docker run -d \
  --name dockerlinks-api \
  -p 5000:8080 \
  dockerlinks-api:1.0
```

```text
5000:8080

5000 = porta da máquina host (a sua)
8080 = porta dentro do container (onde o Kestrel/ASP.NET Core escuta)
```

Teste:

```bash
curl http://localhost:5000/
curl -i http://localhost:5000/health
```

## Outros comandos úteis

```bash
docker logs dockerlinks-api
docker exec -it dockerlinks-api sh
docker stop dockerlinks-api
docker rm dockerlinks-api
```

## O que muda em relação à etapa anterior

Antes (`step/01-api-local`): a máquina precisava ter o SDK do .NET
instalado para rodar `dotnet run`.

Agora: qualquer máquina com Docker instalado consegue rodar a mesma API,
sem instalar .NET nenhum — só precisa da **image**.

---

Veja também [`COURSE.md`](./COURSE.md) e [`DOCKER-CHEATSHEET.md`](./DOCKER-CHEATSHEET.md).
