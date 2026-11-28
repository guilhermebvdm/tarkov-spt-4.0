# 025 — Regenerar PROPRIEDADES.md

**Mod:** TRL-StancesAndMobility
**Status:** Backlog
**Criado:** 2026-10-26

## Visão geral

O `PROPRIEDADES.md` é o documento de referência de todas as opções do menu F12 do mod. Ele se declara como sendo da v2.5.0, recebeu só remendos desde então, e a contagem e as tabelas não batem mais com o jogo (origem: pendência P-12.3, aberta em 2026-08-01). Na v2.29.1 a seção Manual Chambering mudou: ficou com **um único interruptor visível** e o restante virou opções **avançadas** (só aparecem com "Show advanced settings"). O documento precisa ser regenerado inteiro a partir do código, e deve ser feito junto da revisão de propriedades exigida pela preparação de publicação no Forge.

## Comportamento atual

- O cabeçalho do `PROPRIEDADES.md` diz "19 seções · 123 opções (v2.15.0)", mas as tabelas por seção ainda são da v2.5.0.
- Faltam nas tabelas as opções acrescentadas depois da 2.5.0 (waypoint de ADS por postura, compressão de velocidade de mira, UI de checagem de câmara, `Debug ADS Speed`, `Debug Speed Limits`) e todas as do Manual Chambering da v2.18+ (ferrolho retido, pumps, revólver, ponto de corte, pontos do cão e da trava).
- O documento não distingue opção normal de avançada.

## Comportamento desejado

- Um `PROPRIEDADES.md` gerado a partir do código atual (`Config.Bind` mais os auxiliares `BindStance` e `BindMult`), com contagem de seções e opções correta e a mesma ordem de descoberta do menu F12.
- Cada tabela de seção traz nome, tipo, padrão, faixa e descrição em português para todas as opções, com uma coluna ou marca indicando se a opção é **avançada**.
- A seção Manual Chambering documenta o interruptor único e, à parte, as opções avançadas e de debug.
- O método de contagem fica descrito de forma repetível no cabeçalho.

## Critérios de aceite

- [ ] A contagem de seções e de opções do cabeçalho bate com a apurada do código da versão corrente.
- [ ] Toda opção existente no F12 aparece em exatamente uma tabela, com padrão e faixa iguais aos do código.
- [ ] As opções avançadas estão identificadas como tais, e o interruptor único do Manual Chambering está destacado.
- [ ] Nenhuma opção listada no documento deixou de existir no código.
- [ ] O cabeçalho cita a versão do mod à qual o documento corresponde.
- [ ] **Fika/multiplayer:** N/A: o item é só documentação, sem mudança de comportamento no jogo.
- [ ] **Estado entre raids:** N/A: o item é só documentação, sem estado de jogo.

## Corner cases

- [ ] Opções geradas por auxiliares (`BindStance`, `BindMult`) com valores nulos por postura devem aparecer corretamente nas tabelas.
- [ ] Opções órfãs que ainda existem no arquivo de configuração salvo do jogador, mas não no código, não devem entrar no documento.
- [ ] O documento envelhece rápido: a versão e a data da apuração precisam estar no cabeçalho para um leitor futuro saber se está desatualizado.

## Fora de escopo

- [ ] A definir

## Referências

- Pendência [P-12.3] em `mods/TRL-StancesAndMobility/memory/sessions.md`.
- `PROPRIEDADES-review-01.md` e `PROPRIEDADES-review-02.md` (reviews anteriores).
- `/review-mod-properties` e `/prepare-mod-for-publish`.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-26 | Item criado via `/add-backlog-item` |
