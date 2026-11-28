# 014 — Corrigir Handshake em Servidor Headless e Suprimir DeathSetup sem Rig Visual

**Mod:** VisceralCombat  
**Status:** Backlog  
**Criado:** 2026-11-03  

## Visão geral

Corrige duas falhas de compatibilidade do Visceral Combat com o ambiente de servidor dedicado/headless do Fika (`Fika.Headless`):
1. **Falha do handshake multiplayer em Headless:** O laço de handshake (`HandshakeLoop`) condiciona a avaliação da confirmação dos jogadores à presença de `serverCoopHandler.MyPlayer != null`. Em servidores dedicados/headless, não há jogador local associado ao processo do servidor (`MyPlayer == null`), fazendo com que o laço nunca conclua, mantenha `AllPlayersHaveVisceralCombat = false` e dispare mensagens repetidas a cada 10 segundos no console: `Not all 0 present players confirmed mod yet (2 ACKs total) — retrying in 10s (invasão de raid em andamento?)`.
2. **Spam de PuppetMaster no log do Headless:** Em servidores headless, `EffectContainer` não é inicializado em `GameStartedPatch` (`if (FikaBackendUtils.IsHeadless) return;`). Ao processar mortes de bots em `KillPatch.DeathSetup`, o servidor headless dispara o pacote de sincronização via rede (`SendRagdollSync`), mas em seguida tenta carregar e configurar o rig físico de `PuppetMaster` localmente, gerando warnings contínuos no log (`Ragdoll Base Isn't Loaded in Effects yet!` e `DeathSetup: Still no PuppetMaster found!`).

## Comportamento atual

- **Handshake em Headless:**
  - O laço `HandshakeLoop` roda a cada 10 segundos chamando `BroadcastHandshakePing()`.
  - Na verificação de confirmação (`VisceralEntry.cs:457`), o código avalia:
    `if (serverCoopHandler != null && serverCoopHandler.MyPlayer != null)`
  - No Headless, `MyPlayer` é nulo. A checagem é completamente ignorada.
  - As variáveis locais mantêm `allConfirmed = false` e `presentHumanCount = 0`.
  - O log emite: `Not all 0 present players confirmed mod yet (2 ACKs total) — retrying in 10s (invasão de raid em andamento?)`.
  - A corrotina nunca termina, mantendo o handshake rodando em loop infinito e impedindo a ativação do desmembramento vivo.

- **Processamento de Ragdoll em Headless:**
  - Quando um bot é abatido, `KillPatch.DeathSetup` envia o pacote `SendRagdollSync` para sincronizar os clientes conectados.
  - Em seguida, tenta buscar ou instanciar o rig via `Utils.SetupPuppetMaster(p)`.
  - Como `VisceralEntry.Instance.effectContainer` é nulo no Headless (ignorado por design em `GameStartedPatch.cs:29-32`), o código emite no log:
    - `[Warning:Visceral Combat] Ragdoll Base Isn't Loaded in Effects yet! Skipping Player! <Nickname>`
    - `[Warning:Visceral Combat] DeathSetup: Still no PuppetMaster found for '<Nickname>'!`
  - Retorna `false`, poluindo o log e executando verificações físicas/visuais inexistentes em um servidor sem display.

## Comportamento desejado

- **Handshake em Headless:**
  - O `HandshakeLoop` deve suportar tanto Listen Server (`serverCoopHandler.MyPlayer != null`) quanto Headless (`serverCoopHandler.MyPlayer == null` ou `FikaBackendUtils.IsHeadless`).
  - No Headless, todos os elementos da lista `serverCoopHandler.HumanPlayers` são clientes remotos.
  - Havendo ao menos um jogador humano presente (`presentHumanCount > 0`) e todos os jogadores presentes tendo confirmado via `_handshakeAcks`, `AllPlayersHaveVisceralCombat` é promovido para `true`.
  - O laço finaliza (`break`), emitindo a mensagem de sucesso (`All X present players confirmed mod — LivingDismemberment ENABLED`) e cessando o reenvio periódico de pings e warnings a cada 10 segundos.
  - Caso ainda não haja jogadores humanos na sala do Headless (`presentHumanCount == 0`), o laço permanece aguardando a entrada dos primeiros jogadores sem emitir alertas de falha indevidos.

- **Processamento de Ragdoll em Headless:**
  - Em `KillPatch.DeathSetup`, logo após despachar o pacote `SendRagdollSync` aos clientes e adicionar o jogador a `dismemberedPlayers`, se o ambiente for Headless (`FikaBackendUtils.IsHeadless`), o método deve retornar `true` imediatamente.
  - O servidor headless não deve tentar instanciar `PuppetMaster`, não deve tentar tocar animações de agonia nem iniciar corrotinas de decaimento muscular visual.

## Critérios de aceite

- [ ] Em partidas Fika com servidor dedicado Headless onde todos os clientes possuem o mod, o handshake conclui com sucesso assim que os clientes respondem ao ping.
- [ ] O spam periódico de `[VisceralCombat] FIKA handshake (re)sent.` e `Not all 0 present players confirmed mod yet (...)` cessa imediatamente após a confirmação.
- [ ] A flag `AllPlayersHaveVisceralCombat` é ativada em servidores Headless com clientes confirmados, habilitando o desmembramento vivo.
- [ ] Em Listen Server convencional (host jogando como player), o funcionamento do handshake permanece íntegro e sem regressões.
- [ ] No servidor Headless, mortes de bots disparam o pacote de sincronização via rede sem tentar criar `PuppetMaster` localmente e sem gerar warnings de `Ragdoll Base Isn't Loaded in Effects yet!` ou `DeathSetup: Still no PuppetMaster found!`.
- [ ] Em clientes e Listen Server, a criação do `PuppetMaster` e a reprodução de agonias continuam funcionando normalmente.

## Corner cases

- [ ] **Servidor Headless no início da raid sem nenhum jogador conectado:** `HumanPlayers` estará vazio (`Count == 0`). O sistema não deve considerar "todos confirmados" prematuramente; deve aguardar a conexão dos jogadores.
- [ ] **Desconexão de jogador durante a raid:** A validação continua monotônica (`true` uma vez ativado), mantendo a compatibilidade estável para os jogadores remanescentes.
- [ ] **Presença de jogador sem o mod em Headless:** Enquanto houver pelo menos um jogador em `HumanPlayers` cujo `NetId` não conste em `_handshakeAcks`, a flag permanece `false` e o desmembramento vivo desabilitado por segurança.

## Referências

- [`VisceralEntry.cs:436-488`](../../../../mods/VisceralCombat/modded/VisceralCombat/VisceralCombat/VisceralEntry.cs#L436-L488) — Laço de handshake periódico.
- [`KillPatch.cs:720-780`](../../../../mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs#L720-L780) — `DeathSetup` e chamada a `Utils.SetupPuppetMaster`.
- [`GameStartedPatch.cs:29-32`](../../../../mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Dismemberment.Patches/GameStartedPatch.cs#L29-L32) — Ignora carregamento de `EffectContainer` no Headless.
- [`CoopHandler.cs:38,50`](../../../../references/fika-plugin/Fika.Core/Main/Components/CoopHandler.cs#L38-L50) — Propriedades `MyPlayer` e `HumanPlayers` do Fika.
- [`FikaBackendUtils.cs:59`](../../../../references/fika-plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs#L59) — Flag estática `IsHeadless`.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-03 | Item criado para solucionar o spam contínuo do handshake e warnings de PuppetMaster em Fika Headless. |

