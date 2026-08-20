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
