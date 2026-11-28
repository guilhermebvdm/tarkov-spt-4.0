# 028 — Reconectar numa raid onde já morreu bugra bots e deixa jogador invisível · Review Técnica 01

**Mod:** FIKA
**Spec técnica revisada:** [028-reconexao-raid-apos-morte-02-spec-tech.md](028-reconexao-raid-apos-morte-02-spec-tech.md)
**Data:** 2026-10-19

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

**Memória consultada:** sem memória prévia deste item específico (item novo); topo de `mods/FIKA/memory/sessions.md` lido (Sessão 17) — nenhuma pendência 🔴 bloqueia esta tarefa. Pendência `P-17.1`/`P-16.1` (🟡, validação in-game de outros itens) não afeta este item.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🔴 Bloqueador | Sinal escolhido (`IsAlive`) dispara também no estado "Downed" reversível | ✅ Resolvido |
| PA-01-02 | A — Gap | 🟡 Importante | Mecanismo de rejeição (`peer.Disconnect()`) não tem caminho de exibição de mensagem no cliente | ✅ Resolvido |
| PA-01-03 | A — Gap | 🟢 Menor | Stub de `QueueProfile` descrito mas não mostrado | ✅ Resolvido |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## Pontos

### PA-01-01 · C — Erro de Lógica · 🔴 Bloqueador · ✅ Resolvido em 2026-10-19

**`ActiveHealthController.IsAlive` não distingue "morto de vez" de "caído, revivível" — a correção bloquearia reconexões legítimas**

**Problema:** A spec técnica (§0, §1, §5 stub 1) usa `existingPlayer?.ActiveHealthController?.IsAlive == false` como sinal de "este profile já morreu nesta raid, bloquear reconexão". Mas `IsAlive` **também** vai para `false` quando o jogador está apenas **caído (Downed)**, um estado nativo do FIKA que é revertido por revivificação de um aliado — confirmado por evidência direta no próprio código deste repositório:
- [`mods/FIKA/original/Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1289`](../../original/Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs#L1289): `NetworkHealthController.IsAlive = !Downed;` — o próprio FIKA seta `IsAlive = false` ao cair, não só ao morrer de vez.
- [`mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs:41`](../../../VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L41) (comentário): "When downed, FIKA temporarily sets IsAlive = false, but the player can be revived."
- [`mods/PlayerLives/modded/Features/Revival.Revive.cs:60`](../../../PlayerLives/modded/Features/Revival.Revive.cs#L60): `player.ActiveHealthController.IsAlive = true;` ao reviver — confirma que `IsAlive` oscila durante uma vida só.
- `mods/TRL-ImmersiveCombatMedicine/modded-V4/Patches/Trauma/TraumaLegsConsumer.cs:202` (comentário já existente neste repo): "`!IsAlive` NÃO pode pular [...] — o DOWNED do Fika é `IsAlive=false`" — este exato mal-entendido já foi identificado e corrigido em OUTRO mod deste repositório.

**Por que importa:** Com o código como especificado, um jogador que caiu (downed) e, nesse meio tempo, caiu da conexão (crash, alt-F4, fechar o jogo) seria classificado como "já morto nesta raid" ao tentar reconectar — e teria a reconexão **bloqueada incorretamente**, mesmo que um aliado pudesse ainda revivê-lo se ele tivesse ficado conectado. Isso regride diretamente o cenário do item 009 (reconectar vivo) pra um subconjunto comum e frequente (cair caído, não morto) — pior que o bug original, porque afeta um cenário muito mais comum que "morrer e tentar reinvadir".

**Sugestão:** Trocar o sinal por algo que dispare só na morte DE VEZ, não no estado caído. A cadeia correta já existe no próprio FIKA: `FikaPlayer.OnDead(damageType)` ([`FikaPlayer.cs:~1708-1716`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs)) sobrescreve o `OnDead` nativo do EFT (chamado só na morte real, nunca no downed) e, se `IsYourPlayer`, dispara `LocalPlayerDied()` → `FikaRequestHandler.PlayerDied(request)` → HTTP `/fika/update/playerdied` → `MatchService.SetPlayerDead` no backend (a MESMA fonte que já alimenta `LobbyEntry.Players`/`localPlayerDead` usado com sucesso por `MatchMakerUIScript.cs`). Duas opções pra usar esse sinal corretamente do lado host (`Fika.Core`, editável neste repo):
1. **(Preferível)** No host, assinar o evento nativo `OnDead` de cada `FikaPlayer`/`ObservedPlayer` gerenciado por `_coopHandler.Players` (о mesmo ponto onde `DebugUI.cs:219` já faz `player.OnPlayerDead += PlayerDied;` pra fins de debug — reaproveitar o padrão) e manter um `HashSet<string>` (ProfileId, não NetId — NetId é reciclável) de "profiles mortos nesta sessão de raid" no próprio `FikaServer`. `OnNetworkSettingsPacketReceived` consulta esse `HashSet`, não `ActiveHealthController.IsAlive`.
2. **(Alternativa)** Fazer o host consultar o MESMO dado que já alimenta `LobbyEntry.Players` (requer uma chamada ao backend — mais round-trip, mas reusa 100% a fonte de verdade já validada pela UI do MatchMaker).
Reescrever §0, §1 e o stub §5 (stub 1) da spec técnica com a opção escolhida antes de prosseguir pro `/code-mod`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão (opção 1 — tracking via `OnPlayerDead`)
- `[ ]` Caminho alternativo: _________________

**Resolução:** Sugestão aplicada (opção 1). `CoopHandler` ganhou `DeadProfilesThisRaid` (`HashSet<string>`), populado assinando `otherPlayer.OnPlayerDead` em `SpawnObservedPlayer`. `OnNetworkSettingsPacketReceived` agora consulta esse conjunto em vez de `ActiveHealthController.IsAlive`. Ver 02-spec-tech.md §0 (bloco "Correção pós-review"), §1 item 1, §5 stub 1.

---

### PA-01-02 · A — Gap · 🟡 Importante · ✅ Resolvido em 2026-10-19

**Mecanismo de rejeição (`peer.Disconnect()`) não aciona nenhum caminho existente de mensagem ao usuário — e o arquivo errado foi listado pra tratar isso**

**Problema:** A spec (§1 item 2, §4) propõe tratar a mensagem de rejeição em `MainMenuUIScript.cs`. Mas o único lugar no código que já exibe mensagens customizadas de desconexão é `FikaClient.OnPeerDisconnected` ([`FikaClient.cs:648-672`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L648-L672)) — e ele só trata dois casos: `DisconnectReason.Timeout` (notificação fixa) e `DisconnectReason.ConnectionRejected` (lê `disconnectInfo.AdditionalData.GetString()` e mostra como aviso). `DisconnectReason.ConnectionRejected` é especificamente o resultado de `ConnectionRequest.Reject(writer)` — usado durante a fase de `OnConnectionRequest` (ver o precedente do item 010 em `FikaServer.cs:981-983`, "Raid already started"), **não** de um `peer.Disconnect()` chamado depois que o peer já foi aceito (que o stub desta spec propõe em `OnNetworkSettingsPacketReceived`, um momento necessariamente POSTERIOR ao `OnConnectionRequest`, já que o `ProfileId` só é conhecido nesse ponto — ver §0.6 da própria spec). Um `peer.Disconnect()` tardio tipicamente chega ao cliente como `DisconnectReason.RemoteConnectionClose`, que cai no branch genérico (`FikaEventDispatcher.DispatchEvent(new PeerDisconnectedEvent(...))`, linha 671) sem exibir nada ao usuário.

**Por que importa:** O critério de aceite da spec funcional ("Mensagem de bloqueio é clara sobre o motivo") não seria cumprido como especificado — o jogador bloqueado só veria uma falha de conexão genérica, sem saber que o motivo foi "você já morreu nesta raid". `MainMenuUIScript.cs` também não é o lugar certo pra interceptar isso, já que o disconnect chega de forma assíncrona bem depois do callback síncrono daquele arquivo ter retornado.

**Sugestão:** (1) Corrigir §4 pra listar `FikaClient.cs` em vez de `MainMenuUIScript.cs` como arquivo a modificar. (2) Estender `OnPeerDisconnected` ([`FikaClient.cs:648`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L648)) com um novo branch pra `DisconnectReason.RemoteConnectionClose` que verifica `disconnectInfo.AdditionalData` por uma string não-vazia e mostra como `NotificationManagerClass.DisplayWarningNotification` (mesmo padrão do branch `ConnectionRejected` já existente) — cuidado pra não quebrar o comportamento atual de `RemoteConnectionClose` sem dados (extração normal, fim de raid, etc. — confirmar que `AdditionalData` vazio nesses casos não aciona nada novo). (3) Do lado host, usar `peer.Disconnect(customDataBytes)` passando a mensagem (ex.: via `NetDataWriter`, mesma API já usada em `_dataWriter`/`Reject` no item 010).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Sugestão aplicada. §4 agora lista `FikaClient.cs` (não `MainMenuUIScript.cs`). `OnPeerDisconnected` ganhou branch pra `RemoteConnectionClose` com `AdditionalData` não vazio, mesmo padrão do branch `ConnectionRejected` já existente. Host usa `peer.Disconnect(rejectionWriter.Data)` em vez de `peer.Disconnect()` sem payload. Ver 02-spec-tech.md §1 item 3, §5 stub 3.

---

### PA-01-03 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-10-19

**Stub de `QueueProfile` mencionado no checklist mas não mostrado em §5**

**Problema:** §4 e §8 mencionam que `QueueProfile` ([`CoopHandler.cs:383-389`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L383-L389)) ganha o mesmo log de `Warning` que `SpawnPlayer` (stub mostrado em §5), mas nenhum stub de código é dado pra `QueueProfile` especificamente.

**Por que importa:** Não bloqueia a implementação (o padrão é idêntico ao de `SpawnPlayer`, só com nomes de variável diferentes), mas força quem for codar a inferir o trecho exato em vez de ter um stub compilável pra copiar, indo contra a regra "stubs devem compilar".

**Sugestão:** Adicionar o stub faltante em §5, no mesmo formato do de `SpawnPlayer`:
```csharp
// modded-V4/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs — QueueProfile (linha ~383-389)
foreach (IPlayer player in gameWorld.AllPlayersEverExisted)
{
    if (player.ProfileId == profile.ProfileId)
    {
        _logger.LogWarning($"QueueProfile: profile {profile.ProfileId} já existe em AllPlayersEverExisted (NetId {netId}) — abortando fila duplicada.");
        return;
    }
}
```

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Stub adicionado em 02-spec-tech.md §5 (último bloco).
