---
title: "Prompt inicial — continuação da investigação de quedas de FPS perto de AI"
date: 2026-10-22
status: 🟢 Vivo
authors: Guilherme, Claude (sessão de 2026-10-03)
---

# Prompt inicial — continuação da investigação de quedas de FPS perto de AI

Antes de usar: `git pull` na `main` do repositório `tarkov-spt-4.0`. Depois, abrir o Claude Code na raiz do repositório e colar o bloco abaixo como primeira mensagem. Trocar o texto entre `<< >>` pelo que se quer fazer na sessão.

```text
Vou continuar a investigação das quedas de FPS perto de AI no servidor Tarkov Red Line (SPT 4.0.13, EFT 0.16.9, Fika coop). A primeira rodada foi feita em 03/10/2026 por outra pessoa; eu nunca trabalhei nela.

Leia, nesta ordem, antes de qualquer outra coisa:
1. docs/performance/handoff-quedas-fps-perto-de-ai-2026-10.md  (resumo executivo, glossário, roteiro)
2. docs/performance/relatorio-quedas-fps-perto-de-ai-2026-10-03.md  (relatório completo; protocolo de testes na seção 9)
3. docs/performance/anexos-profiling-2026-10-03/tabelas-de-apoio.md
4. mods/VisceralCombat/backlog/010-tiro-cenario-inicia-sondagem/010-tiro-cenario-inicia-sondagem-00-evidencia.md
5. mods/stancesAndCameraPositionSPT4.0.11/backlog/024-custo-fixo-stancemanager-update/024-custo-fixo-stancemanager-update-00-evidencia.md

Depois de ler, me devolva em até 10 linhas: o que você entendeu da causa provável, o que foi medido, o que é só leitura de código, e o que ainda falta medir. Só então siga.

Fatos que você precisa manter:
- A causa provável das travadas em cadeia é a rotina SleepCorpseWhenAtRest do VisceralCombat 3.13.1, disparada por tiro em cenário. O ritmo foi medido; o tempo da rotina NÃO foi medido.
- A DLL instalada do VisceralCombat (D:\SPT\BepInEx\plugins\VisceralCombat\VisceralCombat.dll) é a 3.13.1. O fonte em mods/VisceralCombat/modded/ é a 3.12.9 e não tem a rotina IsPelvisCloseToGround. As linhas citadas no relatório vêm da DLL decompilada; o comando para decompilar está no handoff, etapa 2.
- As gravações de 03/10 foram feitas como host. Pela leitura do código do Fika, cliente e headless também rodam a rotina; não foi medido.
- Os dados das gravações estão copiados em docs/performance/anexos-profiling-2026-10-03/capturas/ e os scripts rodam contra eles (comandos no handoff, seção 5).
- Para ler uma gravação nova depois do F11: python docs/performance/anexos-profiling-2026-10-03/check_chain.py

Regras:
- Marque toda afirmação como medido, lido no código, inferência ou estimado. Não afirme comportamento que não foi executado e observado.
- Antes de concluir algo sobre um mod, confira a versão instalada em D:\SPT\BepInEx\plugins contra o fonte em mods/.
- Toda conclusão tirada como host precisa dizer se vale para cliente e headless.
- Não altere arquivos em D:\SPT sem me dizer qual arquivo, qual linha, de qual valor para qual, e como desfazer.
- Correção em mod segue o ciclo do repositório (WORKFLOW.md): /create-spec, /create-technical-spec, /code-mod, /code-review antes de qualquer build que vá ao servidor.

O que quero fazer nesta sessão:
<< escolher uma ou mais:
   (a) me guiar na etapa 1 do roteiro (teste de confirmação em jogo) e interpretar cada gravação que eu exportar;
   (b) trazer ao repositório o fonte do VisceralCombat 3.13.1 e abrir o ciclo do item 010 (/create-spec VisceralCombat 010);
   (c) abrir o ciclo do item 024 do TRL-StancesAndMobility (/create-spec stancesAndCameraPositionSPT4.0.11 024);
   (d) me guiar nas sessões 2 e 4 do protocolo (custo fixo e cliente);
   (e) validar uma correção já instalada (sessão 5 do protocolo). >>
```

## O que o prompt garante

| Parte do prompt | Para quê |
|---|---|
| Ordem de leitura | O agente começa pelo resumo e só depois desce ao detalhe. |
| Devolver o entendimento em 10 linhas | Quem conduz confere se o agente entendeu antes de ele agir. |
| Fatos que precisa manter | Evita os dois erros já cometidos na primeira rodada: ler o fonte errado do VisceralCombat e tratar suspeita como fato. |
| Regras | Repetem os combinados do handoff, seção 6. |
| Lista (a) a (e) | Cada opção corresponde a uma etapa do roteiro do handoff. |

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-10-22 | Guilherme | Criado. |
| 2026-10-22 | Guilherme | docs(performance): apply the two final reviews to the FPS report and protocol |
| 2026-11-28 | rockettechnology-dev | chore: ignore scratch_* folders |
