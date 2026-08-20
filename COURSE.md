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

---

## Etapa 4 — PostgreSQL (`step/04-postgres`)

**Objetivo pedagógico:** rodar um banco de dados real em container, e
conectar a API a ele via **environment variables** — sem instalar
PostgreSQL na máquina e sem senha fixa no código.

**Conceito:** environment variables (`-e`), a API ainda acessa o banco via
`localhost` porque, nesta etapa, tanto API quanto Postgres não estão na
mesma rede Docker (a API roda fora de container).

**Comandos:**

```bash
docker run -d \
  --name dockerlinks-db \
  -e POSTGRES_DB=dockerlinks \
  -e POSTGRES_USER=docker \
  -e POSTGRES_PASSWORD=docker \
  -p 5432:5432 \
  postgres

cd api
dotnet run
```

```bash
curl http://localhost:5000/api/links
curl -X POST http://localhost:5000/api/links -H "Content-Type: application/json" -d '{"title":"Meu link","url":"https://exemplo.com"}'
curl -X POST http://localhost:5000/api/links/1/click
curl -X DELETE http://localhost:5000/api/links/1
```

**Perguntas para a turma:**

> "Por que não instalamos o PostgreSQL diretamente no host?"

**Resposta:** para não "sujar" a máquina com instalação/configuração
manual, evitar conflito de versões entre projetos diferentes, e poder
descartar/recriar o banco a qualquer momento só removendo o container.

> "De onde a API pega a senha do banco?"

**Resposta:** de uma variável de ambiente (`DATABASE_PASSWORD`), lida em
`AppDbContext.BuildConnectionString()`. Nunca fica hardcoded no código-fonte.

> "O que acontece com os dados se eu apagar o container do PostgreSQL
> (`docker rm -f dockerlinks-db`)?"

**Resposta:** os dados são perdidos — por padrão, o filesystem de um
container é descartado junto com ele. Vamos resolver isso com **volumes**
no `step/06-volumes`.

**Resultado esperado:** `GET /api/links` retorna os 3 links de seed
(GitHub, Docker, Faculdade); criar/clicar/excluir funciona normalmente.

**Erros comuns:**

- `Connection refused` na API → o container do Postgres ainda não terminou
  de subir. Espere alguns segundos após o `docker run` ou confira com
  `docker logs dockerlinks-db`.
- Rodar a API sem o Postgres no ar → mesma coisa, a API falha ao tentar
  conectar no banco.

**Recuperação rápida:**

```bash
docker rm -f dockerlinks-db
docker run -d --name dockerlinks-db -e POSTGRES_DB=dockerlinks -e POSTGRES_USER=docker -e POSTGRES_PASSWORD=docker -p 5432:5432 postgres
```

---

## Etapa 5 — Docker Compose (`step/05-compose`)

**Objetivo pedagógico:** substituir os `docker run` manuais por um único
`compose.yaml`, e entender a network + DNS interna que o Compose cria.

**Conceito:** `compose.yaml`, `services`, `depends_on`, network própria do
projeto com resolução de nome por serviço.

**Comandos:**

```bash
docker compose up
docker compose up -d
docker compose ps
docker compose logs
docker compose logs -f api
docker compose down
```

**Perguntas para a turma:**

> "Por que a API acessa `database` em vez de `localhost`?"

**Resposta:** porque `api` e `database` são containers separados, cada um
com seu próprio `localhost`. O Compose cria uma network onde cada serviço
é alcançável pelos outros usando o **nome do serviço** como hostname —
`database` resolve, via DNS interno, para o IP do container do Postgres.

> "Se eu apagar o `depends_on`, o que muda?"

**Resposta:** o Compose não teria mais garantia nenhuma de ordem de início
entre `api` e `database` — eles subiriam em paralelo, tornando a falha de
conexão inicial da API ainda mais provável.

> "`depends_on` garante que o Postgres já está pronto para aceitar
> conexões quando a API sobe?"

**Resposta:** não — só garante que o **container** do Postgres já foi
iniciado, não que o processo do Postgres já está pronto para aceitar
conexões. É por isso que a `api` tem `restart: on-failure`: se ela cair
tentando conectar cedo demais, o Compose a reinicia automaticamente.
Resolvido "de verdade" com healthcheck no `step/08-production-ready`.

**Resultado esperado:** `docker compose up -d` sobe os dois containers;
`docker compose ps` mostra ambos com status `Up`; `curl
http://localhost:5000/api/links` retorna os links.

**Erros comuns:**

- API reinicia uma ou duas vezes logo no primeiro `up` → esperado (veja a
  pergunta acima sobre `depends_on`); espere alguns segundos e confira
  `docker compose ps` de novo.
- Editar `compose.yaml` e o efeito não aparecer → lembre de rodar
  `docker compose up -d --build` quando alterar o `Dockerfile`/código da
  API.

**Recuperação rápida:**

```bash
docker compose down
docker compose up -d
```

---

## Etapa 6 — Volumes (`step/06-volumes`)

**Objetivo pedagógico:** demonstrar, na prática, a diferença entre dado
que sobrevive a um `down` e dado que só some com `down -v`.

**Conceito:** Docker Volume, persistência independente do ciclo de vida do
container, "containers são descartáveis".

**Roteiro ao vivo (comandos exatos no README desta branch):**

```bash
docker compose up -d
curl -X POST http://localhost:5000/api/links -H "Content-Type: application/json" -d '{"title":"Link de teste","url":"https://exemplo.com"}'
curl http://localhost:5000/api/links      # confirma que existe

docker compose down
docker compose up -d
curl http://localhost:5000/api/links      # o link continua lá

docker compose down -v
docker compose up -d
curl http://localhost:5000/api/links      # só sobrou o seed — banco foi recriado
```

**Perguntas para a turma:**

> "O que acontece com os dados se eu apagar o container do PostgreSQL?"

**Resposta:** depende. Sem volume, os dados são perdidos junto com o
container. Com volume (`postgres_data:/var/lib/postgresql/data`), o dado
vive no volume, que sobrevive mesmo que o container seja removido — só
`docker compose down -v` (ou `docker volume rm`) apaga o volume também.

> "`docker compose down` e `docker compose down -v` fazem a mesma coisa?"

**Resposta:** não. `down` remove containers e a network, mas **preserva**
volumes nomeados. `down -v` remove **também** os volumes — é
intencionalmente mais destrutivo.

> "Por que fixamos a versão da image do Postgres (`postgres:16`) nesta
> etapa?"

**Resposta:** porque com volume, os dados no disco são gravados no formato
daquela versão específica do Postgres. Trocar a versão major da image
"por baixo" (ex.: `postgres` genérico apontando para uma versão mais nova)
pode quebrar a inicialização por incompatibilidade de formato. Fixar a
versão dá previsibilidade.

**Resultado esperado:** dado sobrevive a `down`/`up -d`; dado desaparece
(volta ao seed) depois de `down -v`/`up -d`.

**Erros comuns:**

- Esquecer o `-v` e achar que o volume não persistiu → sem `-v`, o volume
  nunca é removido; se o dado sumiu mesmo assim, confira se
  `docker volume ls` ainda mostra `docker-tree_postgres_data`.
- Rodar `docker volume rm` com o container ainda usando o volume → erro
  "volume is in use"; pare/remova o container primeiro (`docker compose
  down`).

**Recuperação rápida:**

```bash
docker compose down -v
docker compose up -d
```

---

## Etapa 7 — Frontend (`step/07-frontend`)

**Objetivo pedagógico:** mostrar um terceiro container (Nginx) atuando
como **reverse proxy**, unificando frontend e API numa única origem para o
navegador.

**Conceito:** múltiplos serviços num `compose.yaml`, `proxy_pass` do
Nginx, por que isso evita CORS.

**Comandos:**

```bash
docker compose up -d --build
docker compose ps
```

Abrir no navegador (ou projetor):

```text
http://localhost/
http://localhost/admin.html
```

**Roteiro sugerido:** cadastrar um link pela página admin, voltar para a
página pública, clicar no link e mostrar que o contador de cliques
aumentou (recarregando a página ou voltando para o admin).

**Perguntas para a turma:**

> "Por que o JavaScript do frontend chama `/api/links` e não
> `http://localhost:5000/api/links` diretamente?"

**Resposta:** porque o frontend é servido pelo mesmo Nginx que faz proxy
para a API. Usando um caminho relativo (`/api/links`), a chamada sempre vai
para "a mesma origem que serviu a página" — funciona tanto em
`localhost` quanto, mais tarde, no domínio/IP da VPS, sem precisar mudar
uma linha de código.

> "Esse Nginx tem alguma coisa a ver com o Nginx que rodamos no
> `step/02-first-container`?"

**Resposta:** é a mesma image base (`nginx:alpine`), só que agora com uma
configuração própria (`nginx.conf`) copiada para dentro da image via
Dockerfile, em vez de usar a configuração padrão.

**Resultado esperado:** `http://localhost/` mostra a página pública com os
links; `http://localhost/admin.html` permite cadastrar e excluir; o clique
num link incrementa o contador e redireciona.

**Erros comuns:**

- Alterar `nginx.conf` e não ver efeito → é preciso rebuildar a image do
  frontend: `docker compose up -d --build frontend`.
- `502 Bad Gateway` em `/api/...` → a API ainda não subiu ou caiu; confira
  `docker compose logs api`.

**Recuperação rápida:**

```bash
docker compose up -d --build
```

---

## Etapa 8 — Production-ready (`step/08-production-ready`)

**Objetivo pedagógico:** mostrar boas práticas básicas antes do deploy:
healthcheck, `depends_on` com condição de saúde, segredos fora do Git,
`restart` automático e migrations previsíveis. Deixar claro que isso é
**introdutório**, não uma arquitetura de produção completa.

**Conceito:** `HEALTHCHECK`, `depends_on: condition: service_healthy`,
`.env` / `${VAR}`, `restart: unless-stopped`.

**Comandos:**

```bash
cp .env.example .env
docker compose up -d --build
docker compose ps
```

**Roteiro sugerido:** rodar `docker compose ps` e mostrar a coluna de
status com `(healthy)` para `api` e `database`. Depois, parar manualmente
o container do banco (`docker stop <container-do-database>`) e mostrar,
com `docker compose logs api`, que a API não conseguia ter subido daquele
jeito antes — agora ela só sobe depois que o banco está saudável.

**Perguntas para a turma:**

> "Por que a API e o banco não têm mais porta publicada no host?"

**Resposta:** porque agora tudo passa pelo Nginx (`frontend`), que é o
único ponto de entrada. Não publicar porta para `api`/`database` reduz a
superfície de ataque — eles só são alcançáveis de dentro da network do
Compose.

> "Qual a diferença entre `depends_on` simples (`step/05-compose`) e
> `depends_on` com `condition: service_healthy`?"

**Resposta:** o simples só espera o **container iniciar**. Com condição de
saúde, o Compose espera o **healthcheck** do serviço dependido reportar
`healthy` antes de iniciar o próximo — muito mais confiável.

> "O `.env.example` tem senha de verdade?"

**Resposta:** não, tem só um valor de exemplo/placeholder. A senha real
fica no `.env`, que nunca é commitado (está no `.gitignore`).

**Resultado esperado:** `docker compose ps` mostra os três serviços como
`healthy`/`Up`; a API e o banco não respondem mais em portas do host,
só o frontend em `:80`.

**Erros comuns:**

- Esquecer o `cp .env.example .env` → variáveis vazias, erro de conexão
  com o banco.
- Trocar a senha no `.env` depois que o volume já existe → o Postgres só
  aplica `POSTGRES_PASSWORD` na **primeira** inicialização do volume;
  se já existe dado, é preciso `docker compose down -v` para recriar com
  a nova senha.

**Recuperação rápida:**

```bash
docker compose down -v
cp .env.example .env
docker compose up -d --build
```

---

## Etapa 9 — Deploy na VPS (`step/09-vps-deploy`)

**Objetivo pedagógico:** o "momento wow" da aula — mostrar a mesma
aplicação, que rodava local, agora acessível pela internet, com o mesmo
comando (`docker compose up -d --build`).

**Conceito:** paridade entre ambientes ("funciona igual do notebook até o
servidor"), firewall/porta exposta, o que fica fora do escopo do curso
(domínio, HTTPS, CI/CD, registry).

**Roteiro completo:** [`DEPLOY.md`](./DEPLOY.md).

**Comandos (na VPS):**

```bash
ssh usuario@IP_DA_VPS

git clone <url-do-repositorio> dockerlinks
cd dockerlinks
git checkout main

cp .env.example .env
nano .env

docker compose up -d --build
docker compose ps
docker compose logs
```

**Perguntas para a turma:**

> "O que precisou mudar no código da aplicação para rodar na VPS em vez de
> local?"

**Resposta:** nada. O `compose.yaml`, os Dockerfiles e o código da
aplicação são exatamente os mesmos — só o `.env` (senha) muda. Essa é a
principal promessa do Docker: paridade de ambiente.

> "Por que a aplicação pode não estar acessível mesmo com
> `docker compose ps` mostrando tudo `Up`/`healthy`?"

**Resposta:** provavelmente firewall — do próprio SO (`ufw`/`firewalld`)
ou do provedor de nuvem (security group). Os containers podem estar
perfeitamente saudáveis e mesmo assim inacessíveis de fora se a porta não
estiver liberada.

> "O que ficou de fora deste curso e seria o próximo passo natural?"

**Resposta:** domínio próprio, HTTPS/reverse proxy com TLS (Let's
Encrypt), CI/CD (deploy automático), e um container registry privado.

**Resultado esperado:** `http://IP_DA_VPS` mostra a página pública do
DockerLinks, acessível de qualquer lugar com internet.

**Erros comuns:**

- Porta bloqueada por firewall → ver seção de firewall no `DEPLOY.md`.
- Esquecer `cp .env.example .env` na VPS → mesmos erros de conexão vistos
  no `step/08-production-ready`.
- `git clone` falha por falta de permissão → confirme se o repositório é
  acessível com as credenciais configuradas na VPS (chave SSH, token,
  etc.).

**Recuperação rápida:**

```bash
docker compose down -v
docker compose up -d --build
```
