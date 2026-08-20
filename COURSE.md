# COURSE.md — cola do professor

Este arquivo é o roteiro do professor durante a aula. Para cada etapa
(branch) do curso, você encontra: objetivo pedagógico, conceito ensinado,
comandos exatos para digitar/mostrar, perguntas para fazer à turma (com
resposta), resultado esperado, erros comuns e como recuperar rapidamente se
algo der errado.

Duração alvo: **~2 horas**. Sugestão de ritmo: etapas 00–04 mais rápidas
(contexto + fundamentos), 05–07 são o coração da aula (Compose, network,
volume, frontend), 08–09 fecham com boas práticas e o "momento wow" do
deploy.

Comando útil para navegar entre etapas ao vivo:

```bash
git checkout step/NN-nome-da-etapa
```

Se algo quebrar durante a demonstração e você quiser simplesmente recomeçar a
etapa do zero:

```bash
git checkout -- .
git clean -fd
```

---

## Etapa 0 — Início (`step/00-start`)

**Objetivo pedagógico:** contextualizar a turma. Mostrar a arquitetura final
para onde vamos caminhar e por que Docker é útil.

**Conceito:** nenhum comando Docker ainda — é a etapa de "problema antes da
solução".

**Roteiro sugerido:**

1. Mostrar o diagrama de arquitetura final do `README.md`.
2. Perguntar para a turma:

   > "Hoje, sem Docker, o que vocês precisariam instalar na máquina de vocês
   > para rodar uma aplicação com API + banco de dados + frontend?"

   **Resposta esperada:** SDK do .NET, PostgreSQL, um servidor web/Nginx —
   tudo instalado e configurado manualmente, com risco de "na minha máquina
   funciona".

3. Explicar que o curso vai construir essa aplicação em camadas, uma branch
   por conceito, até chegar num `docker compose up` que sobe tudo.

**Resultado esperado:** turma entende o que será construído e por que.

**Erros comuns:** nenhum (não há execução nesta etapa).

---

## Etapa 1 — API local (`step/01-api-local`)

**Objetivo pedagógico:** mostrar o jeito "tradicional" de rodar uma
aplicação, para depois contrastar com Docker.

**Conceito:** dependência de ambiente (a máquina precisa ter o SDK do .NET
instalado corretamente, na versão certa).

**Comandos:**

```bash
cd api
dotnet run
```

```bash
curl http://localhost:5000/
curl -i http://localhost:5000/health
```

**Perguntas para a turma:**

> "O que precisa estar instalado na minha máquina para este comando
> funcionar?"

**Resposta:** o SDK do .NET na versão compatível (`net10.0`). Sem isso,
`dotnet run` falha.

> "Se eu mandar esse projeto para o colega do lado, ele vai conseguir
> rodar sem instalar nada?"

**Resposta:** não — ele também precisa ter o SDK do .NET instalado. É esse
tipo de fricção ("na minha máquina funciona") que o Docker resolve.

**Resultado esperado:** `GET /` retorna
`{"message": "DockerLinks API"}` e `GET /health` retorna `200 OK`.

**Erros comuns:**

- `dotnet: command not found` → SDK do .NET não está instalado ou não está
  no `PATH`.
- Porta `5000` ocupada → pare o processo anterior ou troque a porta em
  `Properties/launchSettings.json`.

**Recuperação rápida:** `Ctrl+C` no terminal para parar a API e rodar
`dotnet run` novamente.

---

## Etapa 2 — Primeiro container (`step/02-first-container`)

**Objetivo pedagógico:** primeiro contato prático com `docker run`, `ps`,
`logs`, `exec` e o ciclo de vida de um container.

**Conceito:** image vs. container, port mapping, detached mode, registry.

**Roteiro ao vivo (comandos exatos no README desta branch):**

```bash
docker run hello-world
docker run -d --name meu-nginx -p 8080:80 nginx
docker ps
docker ps -a
docker logs meu-nginx
docker exec -it meu-nginx sh
docker stop meu-nginx
docker start meu-nginx
docker rm -f meu-nginx
docker images
```

**Perguntas para a turma:**

> "O que vocês acham que vai acontecer quando rodarmos `docker run
> hello-world`?"

**Resposta:** o Docker procura a image `hello-world` localmente; como não
existe, baixa do Registry (Docker Hub); cria um container a partir dela;
executa o processo; o processo imprime uma mensagem e termina.

> "Qual é a diferença entre image e container?"

**Resposta:** image é um molde read-only (arquivos + metadados); container
é uma instância em execução dessa image, com seu próprio processo e
filesystem gravável em cima da image.

> "Se eu criar três containers da mesma image, quantas images eu tenho?"

**Resposta:** apenas **uma** image — os três containers compartilham a
mesma image como base, cada um com seu próprio estado/processo isolado.

> "Em `8080:80`, qual porta pertence ao host?"

**Resposta:** a primeira (`8080`). O formato é sempre `host:container`.

**Resultado esperado:** `http://localhost:8080` mostra a página padrão do
Nginx; `docker ps -a` mostra o `hello-world` como `Exited` e o `meu-nginx`
conforme seu estado atual.

**Erros comuns:**

- `port is already allocated` → algo já está usando a porta `8080` no host;
  troque para outra porta (`-p 8081:80`) ou pare o processo que a está
  usando.
- Rodar `docker exec` num container parado → erro "container is not
  running". Precisa dar `docker start` antes.

**Recuperação rápida:**

```bash
docker rm -f meu-nginx
docker run -d --name meu-nginx -p 8080:80 nginx
```

---

## Etapa 3 — Dockerfile (`step/03-dockerfile`)

**Objetivo pedagógico:** entender a cadeia
`Dockerfile → build → image → run → container`, e por que multi-stage
build é usado.

**Conceito:** `Dockerfile`, `docker build`, port mapping numa aplicação
própria (não mais `nginx` genérico).

**Comandos:**

```bash
docker build -t dockerlinks-api:1.0 ./api

docker run -d \
  --name dockerlinks-api \
  -p 5000:8080 \
  dockerlinks-api:1.0

curl http://localhost:5000/
curl -i http://localhost:5000/health

docker logs dockerlinks-api
docker exec -it dockerlinks-api sh
docker stop dockerlinks-api
docker rm dockerlinks-api
```

**Perguntas para a turma:**

> "Dockerfile e `docker compose.yaml` possuem a mesma função?"

**Resposta:** não. `Dockerfile` descreve como **construir uma image** (uma
aplicação). `compose.yaml` descreve como **rodar vários containers juntos**
(orquestração local), cada um a partir de uma image — veremos isso a partir
do `step/05-compose`.

> "Por que usamos duas images no Dockerfile (SDK e aspnet) em vez de só
> uma?"

**Resposta:** a image do SDK é pesada (tem compilador e ferramentas de
build) e não é necessária para *rodar* a aplicação depois de compilada. O
multi-stage build compila numa image e copia só o resultado publicado para
uma image de runtime bem mais leve — a image final não carrega o SDK.

> "Em `-p 5000:8080`, qual porta o navegador usa para acessar a API?"

**Resposta:** `5000` — é a porta do host. A `8080` só existe dentro do
container.

**Resultado esperado:** `docker build` gera a image `dockerlinks-api:1.0`;
o container responde em `http://localhost:5000`.

**Erros comuns:**

- Esquecer de dar build antes do run → `Unable to find image
  'dockerlinks-api:1.0' locally` e o Docker tenta baixar do Docker Hub (e
  falha, pois essa image só existe localmente).
- Container já existe com esse nome → `docker rm -f dockerlinks-api` antes
  de rodar de novo.

**Recuperação rápida:**

```bash
docker rm -f dockerlinks-api
docker build -t dockerlinks-api:1.0 ./api
docker run -d --name dockerlinks-api -p 5000:8080 dockerlinks-api:1.0
```
