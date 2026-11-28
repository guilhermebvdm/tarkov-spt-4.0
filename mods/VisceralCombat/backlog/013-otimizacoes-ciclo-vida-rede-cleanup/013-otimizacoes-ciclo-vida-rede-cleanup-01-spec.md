# 013 — Otimizações de Ciclo de Vida do PuppetMaster, Scalers, Corrotina de Atropelo e Limpeza de Rede

**Mod:** VisceralCombat  
**Status:** Backlog  
**Criado:** 2026-10-28  

## Visão geral

Otimiza o ciclo de vida de componentes físicos e corrotinas do mod, eliminando o consumo parasita de CPU e retenção de memória em raids longas e entre partidas, sem alterar nenhuma mecânica visual ou física. Corrige o fato de o rig do `PuppetMaster` permanecer ativo indefinidamente em bots que morrem sem receber tiros de misericórdia, elimina a execução contínua de `LateUpdate` em membros decepados após o repouso do corpo, encerra o loop de checagem de atropelamento no retorno ao menu principal, assegura que clientes com o mod desligado no F12 não processem ativações remotas de ragdoll e remove código morto não utilizado (`HitEffectPacket`).

## Comportamento atual

1. **Ciclo de vida do `PuppetMaster` pós-agonia natural:** Quando um bot morre e sua agonia transcorre até o fim sem ser interrompida por novos tiros (`DecayMuscleWeight`), a corrotina zera `muscleWeight` e desliga o `Animator`, mas não desativa o `GameObject` do PuppetMaster nem agenda sua destruição. Como resultado, dezenas de instâncias de `PuppetMaster` continuam rodando `FixedUpdate()`, `Update()` e `LateUpdate()` sobre 15–20 músculos cada a cada frame físico até o fim da partida.
2. **Execução per-frame contínua de `DismemberedLimbScaler`:** Todo membro decepado recebe o script `DismemberedLimbScaler`, cujo `LateUpdate()` força a escala do osso a cada frame da raid inteira, mesmo após o Animator já ter sido desligado e o cadáver estar imóvel no chão.
3. **Loop de Atropelamento ativo no Menu:** A corrotina periódica `PlayerContactPushPatch.PeriodicCheckLoop` roda no singleton `StaticManager.Instance` (`DontDestroyOnLoad`) num laço `while (true)`. Quando o jogador sai da raid e volta aos menus, a corrotina continua acordando 5 vezes por segundo (`WaitForSeconds(0.2f)`), além de reter referências de corpos e itens no dicionário estático `_lastPushTime`.
4. **Clientes com mod OFF no F12 processam `DeathSetup` remoto:** Em `OnRagdollSyncPacketClient`, ao receber um pacote de morte do host, o cliente não checa `VisceralCombatEnabled.Value`. Um jogador com o mod desativado no F12 que joga coop com alguém que está com o mod ligado acaba montando o PuppetMaster localmente ao receber o pacote.
5. **Código morto:** O struct `HitEffectPacket` existe no código mas nunca é instanciado, serializado ou registrado.

## Comportamento desejado

1. **Desativação e destruição do `PuppetMaster`:** Ao término natural da transição de decaimento muscular em `DecayMuscleWeight` (após os 2.5s a 10s de animação), o `GameObject` do PuppetMaster deve ser desativado e sua destruição agendada via `SchedulePuppetMasterDestroy(pm)`, liberando 100% da simulação física daquele cadáver.
2. **Desativação/Remoção do `DismemberedLimbScaler`:** Uma vez que o corpo atinge o repouso ou o decaimento muscular termina (quando o Animator do player é desligado e não há mais risco de animações re-escalarem os ossos), o componente `DismemberedLimbScaler` deve ser desativado ou destruído, cessando o `LateUpdate` desnecessário.
3. **Encerramento da corrotina de atropelo:** Ao sair da raid (ou na ausência de `GameWorld`), a corrotina de atropelo deve encerrar seu ciclo e limpar os dicionários de cooldown (`_lastPushTime`), evitando processamento inútil no menu principal.
4. **Respeito ao toggle mestre no coop:** Clientes com `VisceralCombatEnabled.Value == false` devem descartar imediatamente o processamento de `OnRagdollSyncPacketClient`, deixando o cadáver cair pelo ragdoll vanilla nativo do EFT.
5. **Limpeza de código morto:** Remover o arquivo `HitEffectPacket.cs`.

## Critérios de aceite

- [ ] Bots que passam pela agonia natural têm seu `PuppetMaster` desativado e destruído após o decaimento muscular, exatamente como já ocorre nos casos de interrupção por novo tiro (`InterruptAgony`).
- [ ] O visual de agonia, o decaimento progressivo dos músculos e o tombamento final do cadáver permanecem 100% idênticos aos atuais (não-regressão).
- [ ] `DismemberedLimbScaler` cessa a execução do `LateUpdate` após a estabilização do cadáver e o desligamento do Animator.
- [ ] Ao extrair ou sair de uma raid para o menu principal, nenhuma corrotina de atropelamento permanece rodando em segundo plano.
- [ ] Jogador com `Visceral Combat Enabled` desmarcado no menu F12 não instancia o PuppetMaster ao receber pacotes de morte em coop.
- [ ] Quedas de arma, capacete e acessórios continuam funcionando com paridade total de rede no coop (não-regressão).
- [ ] Projeto compila limpo sem erros e sem referências quebradas.

## Corner cases

- [ ] **Tiro de misericórdia durante a agonia:** Se o bot levar um tiro enquanto `DecayMuscleWeight` ainda estiver em andamento, `InterruptAgony` continua tendo precedência e colapsando o corpo imediatamente sem conflito de destruição dupla.
- [ ] **Múltiplos membros decepados no mesmo bot:** Desligar os scalers não pode reverter a escala dos membros decepados (devem permanecer em `limbSize` zerado).
- [ ] **Entrada em nova raid:** As rotinas devem reiniciar limpas em `GameWorld.OnGameStarted`, como já previsto no ciclo normal.

## Fora de escopo

- [ ] Alteração de chances ou calibres de desmembramento (escopo do item 004).
- [ ] Adição de novos efeitos visuais ou pacotes de rede.

## Referências

- [`RagdollHelperClass.cs:387-412`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L387-L412) — `DecayMuscleWeight`
- [`RagdollHelperClass.cs:968-974`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L968-L974) — `DismemberedLimbScaler`
- [`PlayerContactPushPatch.cs:62-93`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/PlayerContactPushPatch.cs#L62-L93) — `PeriodicCheckLoop`
- [`VisceralEntry.cs:514-527`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat/VisceralEntry.cs#L514-L527) — `OnRagdollSyncPacketClient`
- [`HitEffectPacket.cs:1-40`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Dismemberment.Classes.Packets/HitEffectPacket.cs#L1-L40) — Arquivo a ser removido

## Histórico

| Data | Evento |
|---|---|
| 2026-10-28 | Item criado e spec funcional elaborada |

