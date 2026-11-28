# 014 — Corrigir Handshake em Servidor Headless e Suprimir DeathSetup sem Rig Visual · Spec Técnica

**Mod:** VisceralCombat  
**Spec funcional:** [014-corrigir-handshake-fika-headless-deathsetup-01-spec.md](014-corrigir-handshake-fika-headless-deathsetup-01-spec.md)  
**Criado:** 2026-11-03  

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/fika-plugin/Fika.Core/](../../../../references/fika-plugin/Fika.Core/) e [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência deve citar `arquivo.cs:linha`.

## 1. Estratégia

### 1.1 Correção do Handshake em Headless (`VisceralEntry.cs:436-488`)

No arquivo `VisceralEntry.cs:457`, o laço `HandshakeLoop` verifica:
```csharp
if (serverCoopHandler != null && serverCoopHandler.MyPlayer != null)
```
Em sessões de servidor dedicado do Fika (`Fika.Headless`), o servidor roda sem renderizador e sem um jogador local em raid. Conforme provado em `CoopHandler.cs:38`:
- `MyPlayer` é uma referência exclusiva ao jogador humano local (`public FikaPlayer MyPlayer { get; internal set; }`). No Headless, `MyPlayer` é `null`.
- `HumanPlayers` (`List<FikaPlayer>`, `CoopHandler.cs:50`) contém todos os jogadores humanos conectados na sala.

**Solução técnica:**
1. Desacoplar a avaliação da existência obrigatória de `MyPlayer`.
2. Obter `int? hostNetId = serverCoopHandler?.MyPlayer?.NetId;`.
3. Determinar se o host é headless (`bool isHeadless = FikaBackendUtils.IsHeadless || !hostNetId.HasValue;`).
4. Iterar sobre `serverCoopHandler.HumanPlayers`:
   - No Listen Server (`!isHeadless`): ignorar o `human.NetId == hostNetId.Value` (o host é o próprio player local). Se não houver outros jogadores humanos (`presentHumanCount == 0`), `allConfirmed = true` (solo em sala de coop).
   - No Headless Server (`isHeadless`): todos os jogadores em `HumanPlayers` devem ser validados contra `_handshakeAcks`. Para evitar ativação prematura caso a raid inicie antes de qualquer cliente se conectar, a condição de ativação exige `presentHumanCount > 0 && allConfirmed`.
5. Ao confirmar todos os jogadores presentes, seta `AllPlayersHaveVisceralCombat = true`, loga o sucesso e sai do loop (`break`), finalizando a corrotina e eliminando repetições desnecessárias.

### 1.2 Supressão do Rig de PuppetMaster em Headless (`KillPatch.cs:720-745`)

Em `GameStartedPatch.cs:29-32`, o mod intencionalmente ignora o carregamento de assets visuais no headless:
```csharp
if (FikaBackendUtils.IsHeadless)
{
    return;
}
```
Consequentemente, `VisceralEntry.Instance.effectContainer` permanece `null`.
Ao ocorrer a morte de um bot, `KillPatch.DeathSetup` executa:
1. `VisceralNetworkUtils.SendRagdollSync(p, eBodyPart, Chance);` (linha 739) — envia o pacote de rede para os clientes sincronizarem a morte/ragdoll/desmembramento.
2. Adiciona o player a `VisceralEntry.Instance.dismemberedPlayers` (linha 744) — controle de unicidade.
3. Tenta encontrar ou criar o PuppetMaster via `Utils.SetupPuppetMaster(p)` (linha 764).
4. `Utils.cs:66` valida se `effectContainer.activeRagdollBase` é nulo, emitindo: `Ragdoll Base Isn't Loaded in Effects yet! Skipping Player!`.
5. Linha 777 emite: `DeathSetup: Still no PuppetMaster found for '...'!` e retorna `false`.

**Solução técnica:**
Em `KillPatch.DeathSetup`, logo após a sincronização de rede (`SendRagdollSync`) e o registro em `dismemberedPlayers`, inserir:
```csharp
if (FikaBackendUtils.IsHeadless)
{
    return true;
}
```
Isso assegura que o servidor dedicado faça o que lhe cabe (sincronizar o evento via rede para todos os clientes) e encerre a função retornando `true`, evitando qualquer tentativa inútil de manipular rigs visuais ou corrotinas de decaimento muscular em um ambiente sem renderização.

## 2. Pontos de alteração

| Arquivo | Localização | Propósito |
|---|---|---|
| `VisceralEntry.cs` | Linhas ~455-475 | Ajustar `HandshakeLoop` para validar clientes remotos em servidor Headless (`serverCoopHandler.MyPlayer == null`). |
| `KillPatch.cs` | Linhas ~740-746 | Inserir `if (FikaBackendUtils.IsHeadless) return true;` após sincronização de rede. |
| `VisceralEntry.cs` | Linha 31 | Bump de versão SemVer patch: `3.13.7` → `3.13.8`. |
| `VisceralCombat.csproj` | Linha 6 | Bump de versão SemVer patch: `3.13.7` → `3.13.8`. |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma. Trata-se de correção estrutural de compatibilidade de rede e headless.

## 4. Stubs de código

### Trecho em `VisceralEntry.cs` (`HandshakeLoop`):

```csharp
var serverCoopHandler = Singleton<FikaServer>.Instantiated ? Singleton<FikaServer>.Instance?.CoopHandler : null;

bool allConfirmed = false;
int presentHumanCount = 0;

if (serverCoopHandler != null && serverCoopHandler.HumanPlayers != null)
{
    int? hostNetId = serverCoopHandler.MyPlayer?.NetId;
    bool isHeadless = FikaBackendUtils.IsHeadless || !hostNetId.HasValue;

    allConfirmed = true;
    foreach (var human in serverCoopHandler.HumanPlayers)
    {
        if (human == null) continue;
        if (hostNetId.HasValue && human.NetId == hostNetId.Value) continue; // host conta como já confirmado

        presentHumanCount++;
        if (!_handshakeAcks.Contains(human.NetId))
        {
            allConfirmed = false;
        }
    }

    // No headless, não podemos considerar confirmado se não houver nenhum jogador conectado ainda
    if (isHeadless && presentHumanCount == 0)
    {
        allConfirmed = false;
    }
}

if (allConfirmed)
{
    AllPlayersHaveVisceralCombat = true;
    QuickLogger.Log(ELogType.Log, $"[VisceralCombat] All {presentHumanCount} present players confirmed mod — LivingDismemberment ENABLED.");
    break;
}

QuickLogger.Log(ELogType.Log, $"[VisceralCombat] Not all {presentHumanCount} present players confirmed mod yet ({_handshakeAcks.Count} ACKs total) — retrying in {HandshakeRetryInterval}s (invasão de raid em andamento?).");
yield return new WaitForSeconds(HandshakeRetryInterval);
```

### Trecho em `KillPatch.cs` (`DeathSetup`):

```csharp
if (!isFromNetwork)
{
    VisceralCombat.Combined.Classes.VisceralNetworkUtils.SendRagdollSync(p, eBodyPart, Chance);
}

if (VisceralEntry.Instance != null && !VisceralEntry.Instance.dismemberedPlayers.Contains(p))
{
    VisceralEntry.Instance.dismemberedPlayers.Add(p);
}

if (FikaBackendUtils.IsHeadless)
{
    return true;
}
```

## 5. Riscos e Mitigações

- **Risco:** Jogador no headless desconectar no exato instante do loop.  
  **Mitigação:** `HumanPlayers` é uma lista sincronizada pelo Fika; verificamos `if (human == null) continue;`. Como `_handshakeAcks` armazena os IDs dos que responderam, se um jogador sair, ele deixa de ser iterado em `HumanPlayers`, mantendo a consistência.
- **Risco:** Regressão no Listen Server.  
  **Mitigação:** Se `hostNetId.HasValue`, o host continua sendo excluído da exigência de ACK do mesmo modo que na versão anterior. Se o host estiver sozinho no lobby, `presentHumanCount == 0` com `!isHeadless` resulta em `allConfirmed = true`, mantendo a ativação imediata para solo.

