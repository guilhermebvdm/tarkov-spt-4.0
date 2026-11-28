# 011 — Corrigir Bots Congelados em Pé na Morte (Colapso de Ragdoll Ativo) · Spec Técnica

**Mod:** VisceralCombat  
**Spec funcional:** [011-corrigir-bots-congelados-morte-01-spec.md](011-corrigir-bots-congelados-morte-01-spec.md)  
**Última review técnica:** [011-corrigir-bots-congelados-morte-03-spec-tech-review-01.md](011-corrigir-bots-congelados-morte-03-spec-tech-review-01.md)  
**Criado:** 2026-09-27  

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`.

## 1. Estratégia

O problema de bots mortos congelando em pé decorre de três deficiências sincronizadas no pipeline de morte do mod:
1. **Sustentação muscular estática por falha de animação:** Em [`KillPatch.DeathSetup`](../../modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs#L715-L818) e [`RagdollHelperClass.PlayDeathAnimation`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L161-L383), o `PuppetMaster` é ligado com `muscleWeight = 0.55f` e `muscleSpring = 175f`. O mod tenta acionar `"cultist_pray"` na Layer 18 (incompatível no EFT 0.16.9 / SPT 4.0) ou dá `break` intencional em 20% dos headshots (case 0). Como nenhuma animação de queda roda, o `BodyAnimatorCommon` mantém a pose em pé e a musculatura virtual do PuppetMaster segura o corpo ereto contra a gravidade.
2. **Cimentação física prematura:** Em [`RagdollHelperClass.SleepCorpseWhenAtRest`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L673-L745), se o corpo está estático em pé sustentado pelo PuppetMaster, `IsCorpseAtRest` avalia velocidade zero como "repouso válido" e seta `isKinematic = true` nos rigidbodies do EFT, removendo a gravidade do corpo antes de ele cair.

A estratégia consiste em uma correção em camadas:
- **Decaimento Muscular Garantido (Gravity Prevails):** Reduzir `muscleWeight` e aplicar uma corrotina de decaimento progressivo suave até 0 (duração máxima de 1.0s a 1.2s), com `pinWeight = 0f`. Assim, a gravidade e o impulso do tiro **sempre** vencem a musculatura física, forçando o colapso e queda do corpo mesmo se a animação não tocar. A corrotina verifica se a agonia foi interrompida para não sobrepor forças zeradas (PA-01-01).
- **Correção do Headshot Case 0 e Falha de Clipes:** No sorteio de tiro na cabeça sem animação ou se o clipe de agonia for nulo, desativar imediatamente o `BodyAnimatorCommon` e zerar a musculatura (`muscleWeight = 0`, `pinWeight = 0`), deixando o ragdoll físico vanilla assumir imediatamente (PA-01-03).
- **Guarda de Altura em `SleepCorpseWhenAtRest`:** Verificar a altura da pélvis do cadáver em relação ao solo via Raycast (`Vector3.down`). A pélvis é resolvida via `PlayerBones.Pelvis` ou busca robusta na hierarquia (PA-01-02). O corpo **nunca** pode entrar em repouso cinemático (`isKinematic = true`) se estiver a mais de ~0.45m do chão. Se expirar o timeout com o corpo alto, forçar `isKinematic = false`, desativar PuppetMaster residual e deixar a gravidade agir.
- **Tratamento de Exceções de Setup:** Em `DeathSetup`, se qualquer falha ocorrer no carregamento de bundles ou animator, o bloco `catch` desativa imediatamente o PuppetMaster e o Animator, liberando o ragdoll passivo nativo do EFT.

## 2. Pontos de patch e alvos

| Alvo (Assembly / Mod) | Tipo | Motivo |
|---|---|---|
| [`Corpse.cs:229`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/Corpse.cs#L229) | Referência EFT | Criação de `RagdollClass` nativo do EFT via `method_16`. |
| [`Player.cs:30582`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L30582) | Referência EFT | Desativação vanilla do `BodyAnimatorCommon` no fluxo de morte `OnDead`. |
| [`KillPatch.cs:715-818`](../../modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs#L715-L818) | Mod (`DeathSetup`) | Inicialização de rigidez física e estado do `PuppetMaster`. |
| [`RagdollHelperClass.cs:161-383`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L161-L383) | Mod (`PlayDeathAnimation`) | Sorteio de animações, case 0 de headshot e agendamento de decaimento de rigidez. |
| [`RagdollHelperClass.cs:673-745`](../../modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L673-L745) | Mod (`SleepCorpseWhenAtRest`) | Verificação de repouso e freeze cinemático de rigidbodies. |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma nova propriedade é necessária. A correção aprimora o funcionamento das opções existentes `Use Active Ragdolls` e `Ragdoll Sleep Time` em `Ragdolls | Character Properties` e `Ragdolls | Performance`.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs` | MODIFICAR | Adicionar fallback seguro no `catch` de `DeathSetup` e inicializar pinWeight em 0. |
| `modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs` | MODIFICAR | Corrigir headshot case 0, implementar corrotina de decaimento muscular progressivo e guarda de altura no `SleepCorpseWhenAtRest`. |
| `modded/VisceralCombat/VisceralCombat/VisceralEntry.cs` | MODIFICAR | Bump de versão SemVer patch (`3.9.22` → `3.9.23`). |
| `modded/VisceralCombat/VisceralCombat.csproj` | MODIFICAR | Sincronizar tag `<Version>`. |

## 5. Stubs de código

### 5.1 Decaimento muscular progressivo e correção de headshot em `RagdollHelperClass.cs`

```csharp
// ref: mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs:231-244
// Correção no case 0 (Headshot):
case 0:
{
    int num5 = Random.Range(0, 10);
    if (num5 > 8)
    {
        // Tiro na cabeça fatal sem animação de pescoço: colapso puramente físico imediato
        pm.pinWeight = 0f;
        pm.muscleWeight = 0f;
        pm.stateSettings.killDuration = 0f;
        if (p.BodyAnimatorCommon != null)
        {
            p.BodyAnimatorCommon.enabled = false; // ref: Assembly-CSharp/EFT/Player.cs:30582
        }
        break;
    }
    // ...
}

// Corrotina para decaimento suave dos músculos garantindo que a gravidade sempre vença (PA-01-01)
internal static IEnumerator DecayMuscleWeight(PuppetMaster pm, Player p, float startWeight, float duration)
{
    if (pm == null) yield break;
    float elapsed = 0f;
    while (elapsed < duration)
    {
        // Se o PuppetMaster foi destruído, desativado ou sofreu InterruptAgony antecipado, aborta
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
}
```

### 5.2 Guarda de altura contra corpos congelados no ar em `SleepCorpseWhenAtRest`

```csharp
// ref: mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs:702-745
internal static bool IsPelvisCloseToGround(Transform root, Player player = null, float maxAllowedHeight = 0.55f)
{
    if (root == null) return true;

    Transform pelvis = player?.PlayerBones?.Pelvis?.Original?.transform;
    if (pelvis == null)
    {
        foreach (Transform t in Utils.EnumerateHierarchyCore(root))
        {
            if (t != null && (t.name.IndexOf("pelvis", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                pelvis = t;
                break;
            }
        }
    }

    Vector3 origin = pelvis != null ? pelvis.position : root.position + Vector3.up * 0.5f;

    // ref: Assembly-CSharp/EFT/EFTPhysicsClass.cs — raycast contra terreno e colisores estáticos
    int groundMask = LayerMask.GetMask("Terrain", "LowPolyCollider", "Default");
    if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 3.0f, groundMask))
    {
        return hit.distance <= maxAllowedHeight;
    }
    return true; // Se não detectou solo próximo, não bloqueia o fluxo
}

// Dentro do while de polling de repouso em SleepCorpseWhenAtRest:
if (IsCorpseAtRest(rbs))
{
    // Só considera parado se a pélvis estiver de fato próxima do chão (PA-01-02)
    if (IsPelvisCloseToGround(root, player))
    {
        stillChecks++;
        if (stillChecks >= 3) break;
    }
    else
    {
        stillChecks = 0; // Força continuar até tombar completamente
    }
}
```

## 6. Fluxo de dados

```
[A] Tiro fatal recebido
    ↓
[B] KillPatch.Postfix detecta morte (IsAlive == false)
    ↓
[C] KillPatch.DeathSetup
    ├── Ativa PuppetMaster com pinWeight baixo (0.01f)
    ├── Dispara corrotina DecayMuscleWeight (0.55f -> 0f em 1.2s)
    └── RagdollHelperClass.PlayDeathAnimation
        ├── Tenta tocar animação de dor/agonia (se clipe nulo, desativa BodyAnimatorCommon)
        └── Caso 0 (headshot): se pulado, colapso físico imediato (muscleWeight = 0)
    ↓
[D] Gravidade vence os músculos (corpo desaba e colapsa no terreno)
    ↓
[E] RagdollClassPatch.RagdollSleepHandler -> SleepCorpseWhenAtRest
    ├── Aguarda término de agonia / mappingWeight
    ├── Verifica IsCorpseAtRest(rbs) && IsPelvisCloseToGround(root, player)
    └── Assenta rigidbodies em repouso cinemático (isKinematic = true) SOMENTE no chão
```

## 7. Riscos e dependências

- **Compatibilidade com Fika Coop:** O decaimento muscular é local e computado por física PhysX em cada peer, mantendo congruência com a sincronização de `RagdollSyncPacket`.
- **Interação com Desmembramento:** O método `DisableDismemberedMuscles` continua isolando membros amputados para evitar distorções de escala.
- **Performances em Raids com muitos bots:** Decaimento em 1.2s reduz o tempo em que o PuppetMaster consome CPU calculando forças musculares, liberando recursos mais rápido para o repouso cinemático.

## 8. Checklist de implementação

- [ ] Corrigir `case 0` em `RagdollHelperClass.PlayDeathAnimation` para desativar musculatura e animator quando não houver clipe associado.
- [ ] Desativar `p.BodyAnimatorCommon.enabled = false` caso o clipe de animação retorne nulo em `RagdollHelperClass.PlayDeathAnimation` (PA-01-03).
- [ ] Implementar corrotina `DecayMuscleWeight` em `RagdollHelperClass.cs` acionada em `DeathSetup`, com saída antecipada se a agonia for interrompida por novos tiros (PA-01-01).
- [ ] Implementar salvaguarda de altura da pélvis `IsPelvisCloseToGround` em `RagdollHelperClass.SleepCorpseWhenAtRest` com resolução via `PlayerBones.Pelvis` e busca em profundidade com `Utils.EnumerateHierarchyCore` (PA-01-02).
- [ ] Adicionar fallback de emergência no `catch` de `KillPatch.DeathSetup` desligando PuppetMaster e Animator se houver exceção.
- [ ] Incrementar SemVer patch em `VisceralEntry.cs` e `VisceralCombat.csproj` (`3.9.22` → `3.9.23`).
- [ ] Compilar mod com `dotnet build -c Release` e verificar 0 erros e 0 warnings novos.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | Limpeza mantida em `GameStartedPatch.cs:35` (`ClearAgonyTimers`). |
| 2 | Filtro MainPlayer/Fika em todo patch — AP-02 | ✅ | `DeathSetup` gated por `IsServer \|\| IsSinglePlayer` em `KillPatch.cs:319`. |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura — AP-03 | N/A | Não há novos métodos virtuais ofuscados patcheados. |
| 4 | Mudança de estado via API canônica do EFT — AP-04 | ✅ | Manipulação direta de `isKinematic` e `SupportRigidbody` padrão do EFT. |
| 5 | Estado entre raids coberto | ✅ | Timers e dicionários limpos no início de raid. |
| 6 | ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhuma nova propriedade adicionada. |
| 7 | Re-invocação de método com reentry-guard — AP-07 | N/A | Não há reentrância ou recursão. |
| 8 | Flags/caches validados contra contexto | ✅ | Decaimento opera por instância de `Player`/`PuppetMaster`. |
| 9 | Patch-points conferidos no código do mod e Assembly — AP-09 | ✅ | Todos os métodos e arquivos lidos e verificados diretamente no workspace. |
