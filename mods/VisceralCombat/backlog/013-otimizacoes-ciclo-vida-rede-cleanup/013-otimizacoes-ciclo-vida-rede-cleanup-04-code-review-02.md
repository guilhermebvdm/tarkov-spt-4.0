# 013 — Otimizações de ciclo de vida, rede e limpeza — Code Review 02

**Mod:** VisceralCombat  
**Target:** `modded/` (v3.13.7; não instalado em nenhuma das duas pastas do jogo)  
**Revisor:** Claude  
**Status:** 🟡 Aprovado com dois testes obrigatórios em raid  
**Data:** 2026-10-29  

## Aprovado
- `PlayerContactPushPatch.PeriodicCheckLoop` (`:83`): `while (Singleton<GameWorld>.Instantiated)`. A rotina é iniciada por raid em `GameStartedPatch.Postfix` (`StartPeriodicCheck`), então o `GameWorld` já existe; ao voltar ao menu, ela termina e limpa os cooldowns.
- `VisceralEntry.OnRagdollSyncPacketClient` (`:518`): cliente com o mod desligado ignora o pacote.
- Remoção de `HitEffectPacket.cs` (sem referências).

## RV-02-01 🟡 — `DismemberedLimbScaler` desligado após 5 s
`RagdollHelperClass.cs:1006`: depois de 5 s o componente se desliga e para de forçar a escala do membro decepado. Os pontos de transição conhecidos reaplicam a escala (`RagdollHelperClass.cs:351-355`, `:476-479`), mas qualquer outra coisa que restaure a escala depois (corpo atropelado, arrastado, ressincronizado pelo Fika) faz o **membro reaparecer**.
**Teste:** decepar, esperar mais de 10 s, então atirar no corpo, atropelar (item 008) e ver de outro cliente no Fika.

## RV-02-02 🟡 — PuppetMaster destruído 3 s após a morte natural
`RagdollHelperClass.cs:417-423`: após o decaimento, desativa o GameObject do PuppetMaster e agenda a destruição.
**Teste:** depois de 10 s da morte, atirar no corpo (item 007) e atropelá-lo (item 008): o corpo ainda precisa reagir.

## Observação de processo
O item foi feito direto no `modded/` (sem fork V2) e o `builds/VisceralCombat.dll` foi substituído pela 3.13.7.
