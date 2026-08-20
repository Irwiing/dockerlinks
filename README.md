# 🐳 DockerLinks

Projeto didático usado no curso introdutório de Docker (~2h) para alunos do
3º semestre de Análise e Desenvolvimento de Sistemas.

## Você está na branch `step/02-first-container`

O código da API não muda nesta etapa — ela continua igual à
`step/01-api-local`. Esta branch existe para o **primeiro contato com os
comandos do Docker**, ao vivo, na aula.

Rode os comandos abaixo, na ordem, e observe o resultado.

### 1. `hello-world`: seu primeiro container

```bash
docker run hello-world
```

O que acontece por trás dos panos:

1. o Docker procura a **image** `hello-world` na sua máquina (localmente);
2. como não existe, ele baixa (`pull`) do **Docker Registry** (Docker Hub);
3. cria um **container** a partir dessa image;
4. executa o processo do container, que imprime a mensagem e termina.

### 2. Um servidor web de verdade: Nginx

```bash
docker run -d --name meu-nginx -p 8080:80 nginx
```

- `-d` → **detached mode**: roda em segundo plano, devolve o terminal.
- `--name meu-nginx` → dá um nome ao container (senão o Docker gera um
  aleatório).
- `-p 8080:80` → **port mapping**: porta `8080` da sua máquina (host) →
  porta `80` dentro do container.

Abra `http://localhost:8080` no navegador. É o Nginx rodando dentro do
container.

### 3. Observando containers

```bash
docker ps
docker ps -a
```

- `docker ps` → containers **em execução**.
- `docker ps -a` → **todos** os containers (inclusive parados), como o
  `hello-world` que já terminou.

### 4. Logs e exec

```bash
docker logs meu-nginx
docker exec -it meu-nginx sh
```

- `docker logs` → mostra a saída (stdout/stderr) do processo do container.
- `docker exec -it ... sh` → abre um shell **dentro** do container já em
  execução, útil para inspecionar o que tem lá dentro.

Dentro do shell, experimente:

```sh
ls /usr/share/nginx/html
cat /etc/nginx/nginx.conf
exit
```

### 5. Ciclo de vida do container

```bash
docker stop meu-nginx
docker ps -a
docker start meu-nginx
docker ps
docker rm -f meu-nginx
docker ps -a
```

- `stop` → para o processo (container continua existindo, só não roda).
- `start` → religa um container parado.
- `rm -f` → remove o container definitivamente (força a remoção mesmo se
  estiver rodando).

### 6. Images baixadas localmente

```bash
docker images
```

Mostra as images já baixadas na sua máquina (`hello-world`, `nginx`, ...).

## Conceitos-chave desta etapa

| Termo | Explicação curta |
|---|---|
| **Image** | um "molde" read-only: o que compõe o ambiente (SO, dependências, seu código) |
| **Container** | uma instância em execução de uma image (processo isolado) |
| **Port mapping** | ponte entre uma porta do host e uma porta do container (`host:container`) |
| **Detached mode** | container roda em segundo plano (`-d`) |
| **Logs** | saída padrão do processo principal do container |
| **exec** | executar um comando (ex.: abrir um shell) dentro de um container já rodando |

---

Veja também [`COURSE.md`](./COURSE.md) e [`DOCKER-CHEATSHEET.md`](./DOCKER-CHEATSHEET.md).
