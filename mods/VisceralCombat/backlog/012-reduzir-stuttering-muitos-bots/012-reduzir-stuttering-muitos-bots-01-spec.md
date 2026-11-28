# 012 — Reduzir Stuttering em Troca de Tiro com Muitos Bots (Auditoria de Performance)

**Mod:** VisceralCombat
**Criado:** 2026-10-23

## Contexto

Usuário reportou stutter forte como host numa raid FIKA em 2026-10-21 (Customs, ~15-20 bots vivos),
suspeitando de correlação com trocas de tiro entre bots. Trouxe um prompt gerado em outra sessão de
IA com suspeitos concretos (ragdoll ativo por IA, processamento de tiro, rede, sangue/decalque,
áudio) e log de instrumentação do TRL-DynamicSpawn (127 travadas ≥50ms em 81s, 12,3s congelado fora
do carregamento da raid — correlação com tiro não provada no log, sem timestamp de tiro).

Pedido do usuário: auditoria read-only de **todas** as mecânicas do mod sob um cenário de 20 bots
em troca de tiro, estimando processamento e suspeitos, sem alterar nada até aprovação.

## Comportamento desejado

Numa troca de tiro com ~20 bots, nenhuma mecânica do VisceralCombat deve escalar custo
proporcionalmente ao número de bots engajados **sem relação com a relevância pro jogador** (nem
distância, nem autoria do tiro). Mecânicas de efeito puramente visual/físico (ragdoll ativo,
impulso de tiro, interrupção de agonia) devem ser filtradas por relevância; mecânicas de
consequência de jogo (desmembramento, drop de item) continuam sem filtro.

## Critérios de aceite

- Morte de bot causada por **outro bot** não aciona a pipeline cara de `DeathSetup` (ragdoll
  ativo/agonia) a menos que "Allow AI to Activate Ragdolls" esteja explicitamente ligado.
- Tiro que acerta um bot **fora** do raio configurável de processamento não dispara busca de
  `PuppetMaster` nem o loop de músculos, nem aplica impulso físico.
- Desmembramento (vivo ou pós-morte) continua acontecendo independente de distância — não é
  mecânica puramente visual, é consequência de jogo.
- O mecanismo de "colocar cadáver pra dormir" (`SleepCorpseWhenAtRest`) não faz várias corrotinas
  de ~20 cadáveres convergirem no mesmo frame.
- **Fika/multiplayer:** os 3 ajustes rodam só no host/singleplayer (mesmo gate de autoridade já
  existente nos patches tocados) — sem mudança de comportamento pra clientes.
- **Estado entre raids:** nenhum estado novo retido entre raids (nenhuma coleção estática nova).

## Fora de escopo

- Medição/instrumentação formal (profiler, contador temporário) — este item aplica correções
  diretas a partir de leitura de código; validação é in-raid pelo usuário, não medida numericamente.
- Rede (pacotes de dismembro/ragdoll sync), áudio, blood/decalque — auditados e descartados como
  suspeitos primários nesta rodada (ver asbuild).
