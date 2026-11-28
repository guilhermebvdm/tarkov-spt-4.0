# 011 — Corrigir Bots Congelados em Pé na Morte (Colapso de Ragdoll Ativo) · As-Built

**Mod:** VisceralCombat  
**Spec funcional:** [011-corrigir-bots-congelados-morte-01-spec.md](011-corrigir-bots-congelados-morte-01-spec.md)  
**Spec técnica:** [011-corrigir-bots-congelados-morte-02-spec-tech.md](011-corrigir-bots-congelados-morte-02-spec-tech.md)  
**Última review técnica:** [011-corrigir-bots-congelados-morte-03-spec-tech-review-01.md](011-corrigir-bots-congelados-morte-03-spec-tech-review-01.md)  
**Data da entrega:** 2026-09-27  

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | [KillPatch.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs#L715-L830) | Ajustados parâmetros de rigidez inicial do `PuppetMaster` (`pinWeight = 0.01f`, `muscleSpring = 120f`, `muscleDamper = 2.0f`); disparada a corrotina `DecayMuscleWeight` após `PlayDeathAnimation`; implementado fallback seguro de emergência no `catch` de `DeathSetup` desativando Animator e zerando PuppetMaster; escopo de `componentInChildren` elevado para o método. |
| MODIFICADO | [RagdollHelperClass.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes/RagdollHelperClass.cs#L196-L765) | Implementado fallback em `tryPlayAnim` desativando `BodyAnimatorCommon` e zerando musculatura caso o clipe de agonia seja nulo (PA-01-03); corrigido `case 0` (headshot) zerando pesos e desligando animator no sorteio sem clipe em vez de deixar rigidez ativa; implementada corrotina `DecayMuscleWeight` com saída antecipada se a agonia for interrompida (PA-01-01); implementada salvaguarda de altura da pélvis `IsPelvisCloseToGround` com raycast para baixo e busca hierárquica robusta (PA-01-02); `SleepCorpseWhenAtRest` só permite sono cinemático (`isKinematic = true`) se a pélvis estiver de fato próxima ao chão. |
| MODIFICADO | [VisceralEntry.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat/VisceralEntry.cs#L31) | Bump de versão SemVer patch `3.13.0` → `3.13.1`. |
| MODIFICADO | [VisceralCombat.csproj](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.csproj#L6) | Sincronizada tag `<Version>` para `3.13.1`. |

## Pontos da Review Técnica (PA-01-MM) Resolvidos

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| `PA-01-01` | B — Edge Case · 🟡 | `DecayMuscleWeight` verifica se `pm.pinWeight <= 0f && pm.muscleWeight <= 0f && elapsed > 0.05f` ou se o objeto foi desativado, abortando imediatamente para não sobrescrever o colapso instantâneo causado por tiros subsequentes em `InterruptAgony`. |
| `PA-01-02` | B — Edge Case · 🟡 | `IsPelvisCloseToGround` resolve o Transform da pélvis via `player.PlayerBones.Pelvis.Original.transform` canônico e, caso nulo, utiliza busca em profundidade com `Utils.EnumerateHierarchyCore(root)`, disparando raycast de 3.0m contra camadas de terreno (`Terrain`, `LowPolyCollider`, `Default`) limitando repouso cinemático a corpos colapsados (< 0.55m do solo). |
| `PA-01-03` | C — Erro de Lógica · 🟢 | Em `tryPlayAnim` e no `case 0` de headshots sem clipe, `BodyAnimatorCommon.enabled = false` e `muscleWeight = 0f`, impedindo que a pose ereta de animação continue sustentando o boneco. |

## Binários Produzidos (Release)

- **Binário:** `VisceralCombat.dll` (v3.13.1)
- **Path do Build:** `mods/VisceralCombat/modded/VisceralCombat/bin/Release/netstandard2.1/VisceralCombat.dll`
- **Deploy Local de Arquivo:**
  - `mods/VisceralCombat/builds/011-corrigir-bots-congelados-morte/VisceralCombat.dll`
  - `mods/VisceralCombat/builds/011-corrigir-bots-congelados-morte/VisceralCombat.pdb`
  - `mods/VisceralCombat/builds/VisceralCombat-260927-2330.dll`
- **Compilação:** `dotnet build -c Release` (0 erros).
- **Isolamento de Build:** Nenhuma DLL ou binário foi copiado para pastas externas de instalação do jogo (`D:/SPT` ou `.spt-path`), cumprindo as regras de isolamento e governança do workspace.

## Mudanças posteriores

### Aplicação de Code Review 01 (2026-09-27)
- **CR-01-01:** Adicionada guarda `if (componentInChildren != null && componentInChildren.muscleWeight > 0.05f)` no delegate `GClass855.WaitSeconds(0.1f)` em `KillPatch.cs:810-820`, impedindo que o `BodyAnimatorCommon` seja religado quando o clipe falhar ou a rigidez já estiver zerada.
- **CR-01-02:** Corrotina `DecayMuscleWeight` em `KillPatch.cs:787-792` agora roda via `StaticManager.Instance` (com fallback em `p`), blindando a execução contra o cancelamento prematuro se o MonoBehaviour do `Player` for desativado.
- **CR-01-03:** `RagdollHelperClass.DecayMuscleWeight` desativa explicitamente `p.BodyAnimatorCommon.enabled = false` ao término dos 1.2 segundos para liberar processamento de CPU do esqueleto.

### Fix 01 (2026-10-20) — decaimento muscular fixo de 1.2s suprimia a agonia visível + ausência de fallback em 2 call sites

Ver [011-corrigir-bots-congelados-morte-06-fix-01.md](011-corrigir-bots-congelados-morte-06-fix-01.md) pra investigação completa. Usuário reportou, antes de validar este item em raid, que não via mais agonia e que o bug original (bot duro em pé) ainda ocorria raramente. Causa raiz dupla: (1) `DecayMuscleWeight` decaía em 1.2s fixos, desacoplado do `killDuration` real da animação sorteada (2.5s-10s) — a musculatura perdia a tensão quase no início de qualquer agonia que carregasse certinho; (2) `DeathSetup` era `void` e os 3 call sites (morte inicial, desmembramento de membro vivo, replay de rede) não sabiam se o setup realmente funcionou, deixando o fallback de segurança do próprio item 011 nunca rodar quando `DeathSetup` falhava internamente (PuppetMaster não encontrado) — ou nem existir, no caso do desmembramento de membro vivo. Correção: `DeathSetup` retorna `bool`; `DecayMuscleWeight` usa `killDuration` em vez de `1.2f`; fallback extraído em `ApplyDeathSetupFallback` e aplicado nos 3 call sites. Rebuild 3.13.2 → 3.13.3. **Pendente:** validação in-raid (agonia visível + ausência do bug de bot em pé).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-27 | Build concluído via `/code-mod` — `VisceralCombat` v3.13.1 corrigindo bots congelados na morte por sustentação ativa de PuppetMaster e cimentação cinemática no ar |
| 2026-09-27 | Aplicação de 3 achados de code-review 01 via `/apply-code-review` — IDs: CR-01-01, CR-01-02, CR-01-03 |
| 2026-10-20 | Fix 01 — decaimento muscular acompanha `killDuration` real; `DeathSetup` retorna `bool`; fallback de segurança aplicado nos 3 call sites (antes só 1). Rebuild 3.13.2 → 3.13.3. |
