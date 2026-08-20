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
