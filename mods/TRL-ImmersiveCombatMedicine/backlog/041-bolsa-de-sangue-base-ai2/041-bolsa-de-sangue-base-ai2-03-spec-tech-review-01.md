# Review Técnico 01 — Item 041: Migração da Base da Bolsa de Sangue para AI-2

- **Escopo revisado:** `041-bolsa-de-sangue-base-ai2-01-spec.md` e `041-bolsa-de-sangue-base-ai2-02-spec-tech.md`
- **Veredito:** **APROVADO COM 4 AJUSTES PREVENTIVOS** (incorporar na implementação)

---

## Achados e Ajustes Preventivos

### REV-041-01 — Escala do modelo 3D (`autoScale`) encolheria com o estojo do AI-2 [ALTO]
- **Problema:** O código atual de `BloodBagVisualPatches.cs` calcula `autoScale = Mathf.Clamp(salewaMaxDim / bagMaxDim, 0.25f, 2.5f)` usando o tamanho do estojo original como referência. O estojo da **Salewa** tem ~`0.20 m`, enquanto o estojo do **AI-2** tem apenas ~`0.09 m` — reutilizar `caseMaxDim` deixaria a Bolsa de Sangue com menos da metade do tamanho real na mão.
- **Solução obrigatória:** Usar referência fixa `const float TargetBagMaxDim = 0.20f` (20 cm, dimensão realista da bolsa de 400 ml / Salewa) no cálculo de `autoScale = Mathf.Clamp(TargetBagMaxDim / bagMaxDim, 0.25f, 2.5f)`, tanto em 1ª quanto em 3ª pessoa.

### REV-041-02 — Proteção contra ocultar a seringa do AI-2 caso o nome do renderer seja inesperado [MÉDIO]
- **Problema:** A heurística oculta todos os renderers do prefab do AI-2 que **não** tenham substring de seringa (`syringe`, `shpric`, `shpriz`, `needle`, `plunger`, `ampul`, `injector`, `syr`). Se o prefab do AI-2 no EFT 0.16 usar outro nome interno para a seringa (ou combinar estojo+seringa num único `SkinnedMeshRenderer`), a seringa poderia sumir junto.
- **Solução obrigatória:**
  1. Logar **1 única vez por sessão** (`[Item041] AI-2 UsePrefab renderers: ...`) todos os nomes de `Renderer` e `Material` encontrados no prefab do AI-2, marcando quais foram ocultados e quais ficaram visíveis.
  2. Garantir que **nunca** sejam incluídos na lista de ocultação os renderers filhos do nosso próprio `TRL_ICM_BloodBag_Visual`.

### REV-041-03 — `MedUseTime` e propriedades que diferem entre AI-2 e Salewa no servidor [MÉDIO]
- **Problema:** O AI-2 vanilla (`5755356824597772cb798962`) tem `Width = 1, Height = 1`, `Weight = 0.12f`, `medUseTime = 2f`, `MaxHpResource = 100`, `HpResourceRate = 50`. Se qualquer uma dessas propriedades não for sobrescrita no clone (e também no bloco pós-clone / bloco idempotente), a Bolsa de Sangue ficaria `1x1` ou com tempo/peso errados.
- **Solução obrigatória:** Sobrescrever explicitamente no `OverrideProperties` **e** no pós-clone:
  - `Width = 1`, `Height = 2`
  - `Weight = 0.8f`
  - `MedUseTime = 3f`
  - `MaxHpResource = cfg.BloodBagMaxHp` (`400`)
  - `HpResourceRate = cfg.BloodBagHealRate` (`85`)
  - `BackgroundColor = "red"`
  - `EffectsDamage = new Dictionary<DamageEffectType, EffectsDamageProperties>()`
  - `Prefab = new Prefab { Path = BloodBagBundlePath, Rcid = "" }`

### REV-041-04 — Pooling de AI-2 vanilla após uso da Bolsa de Sangue [BAIXO]
- **Problema:** Como agora a Bolsa de Sangue e o AI-2 vanilla compartilham o mesmo `UsePrefab` no pool do EFT, se o jogador usar a Bolsa de Sangue e depois usar um AI-2 comum (ou vice-versa), as malhas ocultadas do estojo do AI-2 devem voltar 100% visíveis e o objeto `TRL_ICM_BloodBag_Visual` deve ser desativado.
- **Solução obrigatória:** Guardar `List<Renderer> HiddenCaseRenderers` no `BloodBagLiveAnchorUpdater` e, quando `!isBloodBag`, desativar `existingSwap.gameObject` e reabilitar todos os renderers de `HiddenCaseRenderers` (além de qualquer renderer do `rootGo` fora de `TRL_ICM_BloodBag_Visual`).

---

## Checklist Pré-Implementação
- [x] `041-bolsa-de-sangue-base-ai2-01-spec.md` criada.
- [x] `041-bolsa-de-sangue-base-ai2-02-spec-tech.md` criada.
- [x] `041-bolsa-de-sangue-base-ai2-03-spec-tech-review-01.md` criada com os 4 ajustes preventivos.
- [ ] **Aguardando aprovação do usuário para codar e gerar `V6-1.30.40`.**
