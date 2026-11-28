# 013 — Otimizações de Ciclo de Vida do PuppetMaster, Scalers, Corrotina de Atropelo e Limpeza de Rede · Spec Técnica

**Mod:** VisceralCombat  
**Spec funcional:** [013-otimizacoes-ciclo-vida-rede-cleanup-01-spec.md](013-otimizacoes-ciclo-vida-rede-cleanup-01-spec.md)  
**Última review técnica:** [013-otimizacoes-ciclo-vida-rede-cleanup-03-spec-tech-review-01.md](013-otimizacoes-ciclo-vida-rede-cleanup-03-spec-tech-review-01.md)  
**Criado:** 2026-10-28  

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`.

## 1. Estratégia

### 1.1 Desativação e destruição do `PuppetMaster` após agonia natural
* **Problema:** Em [`RagdollHelperClass.cs:387-412`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L387-L412), `DecayMuscleWeight` zera `pm.muscleWeight` e `pm.pinWeight` e desliga o `p.BodyAnimatorCommon`, mas deixa o `GameObject` do PuppetMaster ativo. Conforme demonstrado via `il-index source "PuppetMaster::FixedUpdate"`, mesmo com pesos zerados, `PuppetMaster` continua iterando sobre `behaviours`, solvers e músculos a cada tick de física. Apenas `InterruptAgony` e `DisableLiveActiveRagdoll` chamavam `SchedulePuppetMasterDestroy(pm)`.
* **Solução:** No encerramento da corrotina `DecayMuscleWeight` (após o término de `duration`), esperar 2.0s a 3.0s (tempo para o corpo atingir o solo) e desativar o GameObject (`pm.gameObject.SetActive(false)`), agendando a destruição do rig via `SchedulePuppetMasterDestroy(pm)`.

### 1.2 Otimização do `DismemberedLimbScaler`
* **Problema:** Em [`RagdollHelperClass.cs:970-973`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L970-L973), `LateUpdate()` roda a cada frame indefinidamente em cada membro decepado na cena. O scaler só é necessário enquanto o `Animator` do corpo está avaliando poses que tentam redefinir a escala dos ossos para 1.0.
* **Solução:** Adicionar um contador/timer no `DismemberedLimbScaler` ou desativá-lo assim que o `Player.BodyAnimatorCommon.enabled == false` ou após ~5 segundos da amputação. Uma vez desativado o Animator, a Unity não altera mais o `localScale` dos transforms da hierarquia, permitindo desligar com segurança o componente (`this.enabled = false` ou `Destroy(this)`).

### 1.3 Interrupção da Corrotina de Atropelamento e Cleanup de Memória
* **Problema:** Em [`PlayerContactPushPatch.cs:62-93`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/PlayerContactPushPatch.cs#L62-L93), `PeriodicCheckLoop` roda em `StaticManager.Instance` com `while (true)`. Quando o jogador retorna ao menu principal (onde `Singleton<GameWorld>.Instantiated == false`), a corrotina continua acordando no menu a cada 0.2s. Além disso, `_lastPushTime` acumula instâncias de `Rigidbody` da raid inteira.
* **Solução:** Em `PeriodicCheckLoop`, se `!Singleton<GameWorld>.Instantiated`, encerrar a corrotina (`yield break;`) ou verificar se o mundo foi destruído, liberando o loop. Além disso, expor `StopPeriodicCheck()` e chamar limpeza completa de `_lastPushTime` e buffers estáticos.

### 1.4 Guarda de Compatibilidade Coop em `OnRagdollSyncPacketClient`
* **Problema:** Em [`VisceralEntry.cs:514-527`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat/VisceralEntry.cs#L514-L527), clientes que recebem `RagdollSyncPacket` chamam `KillPatch.DeathSetup` mesmo se estiverem com `VisceralCombatEnabled.Value == false`.
* **Solução:** Inserir a checagem `if (!VisceralCombatEnabled.Value) return;` no topo de `OnRagdollSyncPacketClient`. Se o cliente desligou o mod no F12, ele não deve configurar PuppetMaster para corpos de outros jogadores; o ragdoll vanilla nativo do jogo assumirá a física daquele cadáver localmente.

### 1.5 Limpeza de Código Morto (`HitEffectPacket.cs`)
* **Problema:** O arquivo `HitEffectPacket.cs` nunca foi registrado nem utilizado em nenhum ponto do mod (confirmado via `il-index find "Packet"` e busca textual em `modded` e `original`).
* **Solução:** Deletar o arquivo do projeto `VisceralCombat.csproj`.

---

## 2. Pontos de patch e alvos

| Alvo (Assembly / Mod) | Tipo | Motivo |
|---|---|---|
| [`RagdollHelperClass.cs:387-412`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L387-L412) | Mod | Fechar ciclo de vida do `PuppetMaster` ao final de `DecayMuscleWeight`. |
| [`RagdollHelperClass.cs:968-974`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L968-L974) | Mod | Otimizar `DismemberedLimbScaler` para não rodar `LateUpdate` indefinidamente. |
| [`PlayerContactPushPatch.cs:62-93`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/PlayerContactPushPatch.cs#L62-L93) | Mod | Encerrar `PeriodicCheckLoop` quando `GameWorld` não estiver mais instanciado e limpar caches. |
| [`VisceralEntry.cs:514-527`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat/VisceralEntry.cs#L514-L527) | Mod | Guarda `!VisceralCombatEnabled.Value` em `OnRagdollSyncPacketClient`. |
| [`HitEffectPacket.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Dismemberment.Classes.Packets/HitEffectPacket.cs) | Mod | Excluir arquivo de código morto. |

---

## 3. Novas propriedades F12 (BepInEx)

Nenhuma nova propriedade no menu F12. Trata-se de saneamento de ciclo de vida, performance e conformidade de rede.

---

## 4. Arquivos do mod e Versionamento

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs` | MODIFICAR | Desativar e agendar destruição do `PuppetMaster` em `DecayMuscleWeight`; auto-desativação em `DismemberedLimbScaler`. |
| `modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/PlayerContactPushPatch.cs` | MODIFICAR | Parar corrotina quando `GameWorld` for destruído / saída da raid. |
| `modded/VisceralCombat/VisceralCombat/VisceralEntry.cs` | MODIFICAR | Guarda em `OnRagdollSyncPacketClient`; bump SemVer patch `3.13.6` → `3.13.7`. |
| `modded/VisceralCombat/VisceralCombat.csproj` | MODIFICAR | Bump de `<Version>` `3.13.6` → `3.13.7`. |
| `modded/VisceralCombat/VisceralCombat.Dismemberment.Classes.Packets/HitEffectPacket.cs` | EXCLUIR | Remoção de código morto. |

---

## 5. Stubs de código

### 5.1 Desativação e destruição do PuppetMaster em `DecayMuscleWeight`
```csharp
// Em RagdollHelperClass.cs:387-412
internal static IEnumerator DecayMuscleWeight(PuppetMaster pm, Player p, float startWeight, float duration)
{
    if (pm == null) yield break;
    float elapsed = 0f;
    while (elapsed < duration)
    {
        if (pm == null || ((Component)pm).gameObject == null || !((Component)pm).gameObject.activeInHierarchy) yield break;
        if (pm.pinWeight <= 0f && pm.muscleWeight <= 0f && elapsed > 0.05f) yield break;

        float current = Mathf.Lerp(startWeight, 0f, elapsed / duration);
        pm.muscleWeight = current;
        elapsed += Time.deltaTime;
        yield return null;
    }
    if (pm != null)
    {
        pm.muscleWeight = 0f;
        pm.pinWeight = 0f;
    }
    if (p != null && p.BodyAnimatorCommon != null)
    {
        p.BodyAnimatorCommon.enabled = false;
    }

    // ref: item 013 - Desativa e agenda destruição do PuppetMaster após a queda natural,
    // liberando o FixedUpdate/Update de física de músculos que antes ficava rodando até o fim da raid.
    if (pm != null && ((Component)pm).gameObject != null)
    {
        GClass855.WaitSeconds((MonoBehaviour)(object)StaticManager.Instance, 3.0f, (Action)delegate
        {
            if (pm != null && ((Component)pm).gameObject != null && Singleton<GameWorld>.Instantiated)
            {
                ((Component)pm).gameObject.SetActive(false);
                SchedulePuppetMasterDestroy(pm);
            }
        });
    }
}
```

### 5.2 Auto-desativação em `DismemberedLimbScaler`
```csharp
// Em RagdollHelperClass.cs:968-974
public class DismemberedLimbScaler : MonoBehaviour
{
    private float _timeAlive = 0f;

    private void LateUpdate()
    {
        transform.localScale = RagdollHelperClass.limbSize;
        _timeAlive += Time.deltaTime;
        // ref: item 013 - após 5 segundos, o animator do player já foi desligado e o membro está estável.
        // Não é mais necessário avaliar LateUpdate a cada frame.
        if (_timeAlive > 5.0f)
        {
            this.enabled = false;
        }
    }
}
```

### 5.3 Encerramento de `PeriodicCheckLoop` fora de raid em `PlayerContactPushPatch`
```csharp
// Em PlayerContactPushPatch.cs:78-93
private static IEnumerator PeriodicCheckLoop()
{
    WaitForSeconds wait = new WaitForSeconds(CheckIntervalSeconds);
    while (Singleton<GameWorld>.Instantiated)
    {
        yield return wait;
        try
        {
            CheckOnce();
        }
        catch (Exception ex)
        {
            QuickLogger.Log(ELogType.Error, $"[PlayerContactPushPatch] {ex}");
        }
    }
    // Quando GameWorld não estiver mais instanciado (saída para menu), encerra e limpa o cache
    _checkCoroutine = null;
    ClearContactPushCooldowns();
}
```

### 5.4 Guarda em `OnRagdollSyncPacketClient`
```csharp
// Em VisceralEntry.cs:514
private void OnRagdollSyncPacketClient(RagdollSyncPacket packet)
{
    // ref: item 013 - se o mod estiver desligado no F12, não processa PuppetMaster remoto;
    // o ragdoll vanilla local assume a morte naturalmente.
    if (VisceralCombatEnabled != null && !VisceralCombatEnabled.Value) return;

    Player targetPlayer = RagdollHelperClass.FindPlayerByNetId(packet.PlayerID);
    if (targetPlayer != null && !RagdollHelperClass.IsPlayerDowned(targetPlayer))
    {
        if (!KillPatch.DeathSetup(targetPlayer, packet.BodyPart, packet.RandomChance, isFromNetwork: true))
        {
            KillPatch.ApplyDeathSetupFallback(targetPlayer);
        }
    }
}
```

