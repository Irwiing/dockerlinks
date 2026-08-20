# Cola do professor — referência rápida

Cola pessoal para usar durante a aula: navegação entre etapas do curso,
comandos de Docker, EF Core Migrations e os atalhos exatos deste projeto.
Diferente do [`DOCKER-CHEATSHEET.md`](./DOCKER-CHEATSHEET.md) (material
entregue aos alunos, só Docker), este arquivo é mais amplo e é só para
você — inclui troubleshooting dos problemas reais encontrados construindo
o projeto.

> Versão navegável (com busca visual, cards e menu lateral):
> peça para gerar novamente como artifact a partir deste arquivo, ou use-o
> direto aqui mesmo em modo texto — o conteúdo é o mesmo.

## Git — navegar pelas etapas do curso

Cada branch `step/NN-*` é um checkpoint independente. As tags
`course-NN-*` apontam para os mesmos commits.

```bash
git checkout step/05-compose   # pula direto pra etapa 5 (ou qualquer step/NN-nome)
git checkout main              # volta pro projeto final completo
git branch -a                  # lista todas as branches (locais + remotas)
git tag                        # lista as 10 tags course-00-start … course-09-vps-deploy
git log --oneline --graph --all   # linha do tempo inteira do curso num gráfico só
```

Se mexeu em algo ao vivo e quer descartar tudo, voltando ao estado limpo
da branch atual:

```bash
git checkout -- .
git clean -fd
```

## Docker — containers

Ciclo de vida: criar, observar, entrar, parar, remover.

```bash
docker run hello-world                    # baixa (se preciso), cria e executa
docker run -d --name x -p 8080:80 nginx   # -d segundo plano · -p host:container · --name apelido

docker ps               # containers em execução agora
docker ps -a             # todos, incluindo parados

docker logs -f nome      # saída do processo; -f segue em tempo real
docker exec -it nome sh  # abre um shell dentro do container já rodando

docker stop nome         # para o processo — container continua existindo
docker start nome        # religa um container parado
docker restart nome      # atalho pra stop + start
docker rm -f nome        # remove de vez, mesmo se estiver rodando
```

## Docker — images

O molde a partir do qual containers nascem.

```bash
docker images                    # images baixadas/construídas localmente
docker build -t nome:tag ./pasta # constrói a partir de um Dockerfile
docker pull postgres:16          # baixa do registry sem rodar nada
docker rmi nome:tag              # remove uma image local
docker image prune               # limpa images "soltas"
```

## Docker — compose

Sobe/derruba todos os serviços do `compose.yaml` de uma vez.

```bash
docker compose up               # sobe tudo, logs no terminal
docker compose up -d            # sobe tudo em segundo plano
docker compose up -d --build    # reconstrói as images antes de subir

docker compose ps               # status dos serviços (inclui healthcheck)
docker compose logs -f api      # segue os logs de um serviço específico

docker compose down             # remove containers + network — mantém volumes
docker compose down -v          # remove containers + network + volumes (destrutivo)

docker compose restart api      # reinicia só um serviço
docker compose exec api sh      # shell dentro de um serviço em execução
```

## Docker — volumes

Persistência que sobrevive ao ciclo de vida do container.

```bash
docker volume ls              # lista todos os volumes
docker volume inspect nome    # caminho real no host, quem está usando
docker volume rm nome         # remove um volume (precisa não estar em uso)
```

## Docker — debug & inspeção

Quando algo não sobe e você precisa entender por quê.

```bash
docker inspect nome
docker inspect --format='{{json .State.Health}}' nome   # só o healthcheck
docker stats                  # CPU/memória em tempo real
docker network ls             # o Compose cria uma network por projeto
docker network inspect nome   # quem está conectado, com qual IP
```

## .NET & EF Core Migrations

Fora do container primeiro (SDK precisa estar instalado), depois dentro
da image via `Database.Migrate()` no `Program.cs`.

```bash
dotnet run                            # roda a API localmente (dentro de api/)
dotnet build                          # só compila, sem rodar
dotnet publish -c Release -o ./out    # gera os artefatos de produção (o que o Dockerfile faz)
dotnet add package Nome.Do.Pacote     # adiciona uma dependência NuGet

dotnet ef migrations add NomeDaMudanca -o Migrations  # gera migration comparando modelo x snapshot
dotnet ef migrations remove           # desfaz a última migration ainda não aplicada
dotnet ef migrations list             # lista todas as migrations do projeto
dotnet ef database update             # aplica migrations pendentes manualmente
dotnet ef database drop               # apaga o banco inteiro (recomeçar do zero local)
dotnet ef migrations script           # gera o SQL puro de todas as migrations
```

> A API já roda `db.Database.Migrate()` sozinha no startup — o
> `dotnet ef database update` manual é só para quando você quer aplicar
> sem subir a aplicação inteira.

## DockerLinks — comandos do projeto

Os atalhos exatos deste repositório, prontos pra colar.

```bash
cp .env.example .env              # primeira vez: cria o .env real (nunca vai pro Git)
docker compose up -d --build      # sobe frontend + api + database
docker compose ps                 # confirma os três serviços como healthy

curl http://localhost/api/links   # lista os links (via proxy do Nginx)

curl -X POST http://localhost/api/links \
  -H "Content-Type: application/json" \
  -d '{"title":"GitHub","url":"https://github.com"}'

curl -X POST http://localhost/api/links/1/click   # simula um clique
curl -X DELETE http://localhost/api/links/1        # remove o link de id 1
curl -i http://localhost/health                     # healthcheck via proxy

docker build -t dockerlinks-api:1.0 ./api   # build isolado da API (sem Compose) — etapa 3
```

## Troubleshooting rápido

Problemas reais que já apareceram testando este projeto — e a saída rápida
pra cada um.

**API reinicia sozinha logo no primeiro `docker compose up`**
Causa: `depends_on` simples só espera o container do banco *iniciar*, não
ficar pronto pra aceitar conexões. Normal nos primeiros segundos — a API
se recupera sozinha. Confira de novo com `docker compose ps`.

**Container do `database` sobe e morre (`Exited (1)`) depois de trocar a
senha no `.env`**
Causa: o Postgres só aplica `POSTGRES_PASSWORD` na primeira inicialização
do volume. Se o volume já existe com a senha antiga, a nova é ignorada e a
autenticação falha.

```bash
docker compose down -v
docker compose up -d --build
```

**Mudei o `nginx.conf` ou o `Dockerfile` e nada mudou**
Causa: a image já foi construída antes — `up` sozinho não reconstrói.

```bash
docker compose up -d --build
```

**`Error: port is already allocated`**
Causa: outro processo (ou outro container seu) já está usando aquela
porta no host.

```bash
docker ps -a                 # ache quem está usando
docker rm -f nome-do-container
```

**Postgres quebra ao montar volume em `.../data` usando a tag `postgres`
genérica**
Causa: a tag `postgres:latest` pode apontar para uma versão major nova
(18+) que mudou a convenção de diretório de dados — incompatível com um
volume já existente de outra versão.

```yaml
# fixe a versão no compose.yaml
image: postgres:16
```

**`docker exec` falha com "container is not running"**
Causa: o container está parado — `exec` só funciona em containers já em
execução.

```bash
docker start nome
docker exec -it nome sh
```

---

Veja também [`README.md`](./README.md), [`COURSE.md`](./COURSE.md),
[`DOCKER-CHEATSHEET.md`](./DOCKER-CHEATSHEET.md) e [`DEPLOY.md`](./DEPLOY.md).
