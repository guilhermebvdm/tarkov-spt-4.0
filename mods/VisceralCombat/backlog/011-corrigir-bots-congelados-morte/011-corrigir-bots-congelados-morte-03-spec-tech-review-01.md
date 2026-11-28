# 011 — Corrigir Bots Congelados em Pé na Morte (Colapso de Ragdoll Ativo) · Review Técnica 01

**Mod:** VisceralCombat  
**Spec técnica revisada:** [011-corrigir-bots-congelados-morte-02-spec-tech.md](011-corrigir-bots-congelados-morte-02-spec-tech.md)  
**Data:** 2026-09-27  

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| `PA-01-01` | B — Edge Case | 🟡 Importante | Interrupção imediata de agonia por tiros subsequentes sem conflito com o decaimento | ✅ Resolvido |
| `PA-01-02` | B — Edge Case | 🟡 Importante | Resolução robusta do Transform da pélvis no teste de altura do solo | ✅ Resolvido |
| `PA-01-03` | C — Erro de Lógica | 🟢 Menor | Desligamento do Animator em caso de falha de carregamento de clipe | ✅ Resolvido |

---

## Pontos

### PA-01-01 · B — Edge Case · 🟡 Importante · ✅ Resolvido na spec técnica

**Interrupção imediata de agonia por tiros subsequentes sem conflito com o decaimento**

**Problema:** Em `RagdollHelperClass.InterruptAgony(Player p, PuppetMaster pm, bool forceInstant = false)`, existe uma janela de 1.2 segundos para ignorar tiros da mesma rajada inicial. Se o corpo já estiver no processo de `DecayMuscleWeight` e receber tiros letais no torso ou cabeça de outro inimigo/jogador, a corrotina de decaimento não deve continuar sobrescrevendo o `muscleWeight` caso `InterruptAgony` force o colapso instantâneo.

**Por que importa:** Sem cancelar o decaimento em andamento ou sem sincronizar com `InterruptAgony`, um tiro subsequente poderia zerar a força muscular, mas o próximo frame da corrotina de decaimento reatribuiria temporariamente um peso residual maior que zero.

**Sugestão:** Armazenar a referência da corrotina de decaimento ativa por jogador (ex: `Dictionary<Player, Coroutine>`) ou verificar se o estado do PuppetMaster mudou para `Dead` / sem agonia dentro do laço de decaimento (`if (!pm.gameObject.activeInHierarchy || pm.state == PuppetMaster.State.Dead && pm.pinWeight == 0f) yield break;`).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Incorporado na spec técnica (§5.1 e §8) com checagem de saída antecipada em `DecayMuscleWeight` caso o PuppetMaster seja desativado ou sofra interrupção forçada (`pinWeight <= 0f && muscleWeight <= 0f`).

---

### PA-01-02 · B — Edge Case · 🟡 Importante · ✅ Resolvido na spec técnica

**Resolução robusta do Transform da pélvis no teste de altura do solo**

**Problema:** O stub propõe `root.Find("Pelvis") ?? root.Find("Base HumanPelvis")`. No Unity, `Transform.Find` sem barras (`/`) busca apenas filhos diretos no primeiro nível da hierarquia. Como a pélvis do esqueleto de um personagem de Tarkov vive aninhada dentro de `PlayerBody/PlayerBones/Root_Joint/...`, um `root.Find("Pelvis")` direto retornará `null`.

**Por que importa:** Se o método falhar em encontrar a pélvis, ele usará o fallback de `root.position`, que pode variar dependendo do ponto de pivô do modelo e gerar falsos negativos na checagem de proximidade com o solo, atrasando o adormecimento do corpo.

**Sugestão:** Resolver a pélvis usando a referência canônica do jogo: `PlayerBones.Pelvis?.Original?.transform` (se acessível via `instance.PlayerBody_0.PlayerBones`) ou usar uma busca em profundidade recursiva segura no esqueleto (ex.: `Utils.EnumerateHierarchyCore(root)` que já existe em `Utils.cs`).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Incorporado na spec técnica (§5.2 e §8): `IsPelvisCloseToGround` agora tenta resolver via `player.PlayerBones.Pelvis.Original.transform` e, caso nulo, executa busca em profundidade com `Utils.EnumerateHierarchyCore(root)`.

---

### PA-01-03 · C — Erro de Lógica · 🟢 Menor · ✅ Resolvido na spec técnica

**Desligamento do Animator em caso de falha de carregamento de clipe**

**Problema:** Em `PlayDeathAnimation`, se o `AssetBundle` for nulo ou se o clipe de agonia não for encontrado, o `p.BodyAnimatorCommon.enabled` foi ligado momentos antes em `DeathSetup:783`. Se a animação não tocar, o Animator continuará avaliando a pose em pé.

**Por que importa:** Embora o decaimento de `muscleWeight` garanta que a gravidade derrube os rigidbodies, manter o Animator ativo com uma pose em pé enquanto os ossos caem consome CPU desnecessariamente e pode gerar artefatos visuais se o `mappingWeight` ainda estiver acima de zero.

**Sugestão:** Se o asset de animação retornar `null`, desativar imediatamente `p.BodyAnimatorCommon.enabled = false` logo no `PlayDeathAnimation`, assim como já é feito no branch `else` do prone.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Incorporado na spec técnica (§1 e §8): desligamento imediato de `p.BodyAnimatorCommon.enabled = false` caso o clipe retorne nulo.
