# 014 — Corrigir Handshake em Servidor Headless e Suprimir DeathSetup sem Rig Visual · Code Review 01

**Mod:** VisceralCombat  
**Spec técnica:** [014-corrigir-handshake-fika-headless-deathsetup-02-spec-tech.md](014-corrigir-handshake-fika-headless-deathsetup-02-spec-tech.md)  
**Data:** 2026-11-03  
**Status:** 🟢 Aprovado  

---

## 1. Resumo das Alterações Implementadas

| Arquivo | Linhas | Mudança |
|---|---|---|
| `VisceralEntry.cs` | 31 | Versão SemVer atualizada de `3.13.7` para `3.13.8`. |
| `VisceralEntry.cs` | 455-483 | `HandshakeLoop` refatorado para suportar `serverCoopHandler.MyPlayer == null` (Headless), usar snapshot `ToArray()` seguro contra concorrência e exigir `presentHumanCount > 0` em headless. |
| `KillPatch.cs` | 747-753 | Inserido `if (FikaBackendUtils.IsHeadless) return true;` após `SendRagdollSync` e registro em `dismemberedPlayers`. |
| `VisceralCombat.csproj` | 6 | `<Version>3.13.8</Version>`. |

---

## 2. Inspeção Detalhada do Diff

### 2.1 `VisceralEntry.cs` — Suporte a Headless no Handshake

```csharp
// ANTES (quebrava no headless):
bool allConfirmed = false;
int presentHumanCount = 0;
if (serverCoopHandler != null && serverCoopHandler.MyPlayer != null)
{
    int hostNetId = serverCoopHandler.MyPlayer.NetId;
    allConfirmed = true;
    foreach (var human in serverCoopHandler.HumanPlayers)
    {
        if (human == null || human.NetId == hostNetId) continue;
        presentHumanCount++;
        if (!_handshakeAcks.Contains(human.NetId))
        {
            allConfirmed = false;
            break;
        }
    }
}

// DEPOIS (corrigido com suporte universal):
bool allConfirmed = false;
int presentHumanCount = 0;
if (serverCoopHandler != null && serverCoopHandler.HumanPlayers != null)
{
    int? hostNetId = serverCoopHandler.MyPlayer?.NetId;
    bool isHeadless = FikaBackendUtils.IsHeadless || !hostNetId.HasValue;
    var humansSnapshot = serverCoopHandler.HumanPlayers.ToArray();

    allConfirmed = true;
    foreach (var human in humansSnapshot)
    {
        if (human == null) continue;
        if (hostNetId.HasValue && human.NetId == hostNetId.Value) continue;

        presentHumanCount++;
        if (!_handshakeAcks.Contains(human.NetId))
        {
            allConfirmed = false;
        }
    }

    if (isHeadless && presentHumanCount == 0)
    {
        allConfirmed = false;
    }
}
```

**Análise:**
- No Headless, `MyPlayer` é nulo, portanto `isHeadless` é avaliado como `true`.
- Todos os clientes conectados em `HumanPlayers` são avaliados.
- Ao obter confirmação de todos os clientes (`presentHumanCount > 0 && allConfirmed`), `AllPlayersHaveVisceralCombat = true` é atribuído e o laço finaliza (`break`), encerrando a corrotina e o log repetitivo.
- A iteração sobre `ToArray()` previne `InvalidOperationException` em momentos de conexões simultâneas.

### 2.2 `KillPatch.cs` — Supressão de PuppetMaster no Headless

```csharp
if (!isFromNetwork)
{
    VisceralCombat.Combined.Classes.VisceralNetworkUtils.SendRagdollSync(p, eBodyPart, Chance);
}

if (VisceralEntry.Instance != null && !VisceralEntry.Instance.dismemberedPlayers.Contains(p))
{
    VisceralEntry.Instance.dismemberedPlayers.Add(p);
}

// ref: item 014 — Servidor Headless dedicado do FIKA não carrega EffectContainer nem
// possui cena de renderização/PuppetMaster. O pacote de rede SendRagdollSync já foi despachado
// acima para os clientes. Retorna true imediatamente para evitar tentativas de setup visual e warnings.
if (FikaBackendUtils.IsHeadless)
{
    return true;
}

RagdollHelperClass.limbsToCheck.Clear();
```

**Análise:**
- A replicação em rede para todos os clientes remotos (`SendRagdollSync`) é estritamente preservada.
- O retorno antecipado com `true` impede que o servidor sem vídeo tente buscar assets de ragdoll inexistentes (`Ragdoll Base Isn't Loaded in Effects yet!`), mantendo o log limpo e a execução leve.

---

## 3. Verificação de Compilação

- `dotnet build -c Release`: **Sucesso (0 Erros)**.
- Binário compilado gerado e copiado exclusivamente para `mods/VisceralCombat/builds/VisceralCombat.dll`.
- Regras de isolamento de build e SemVer estritamente cumpridas.

