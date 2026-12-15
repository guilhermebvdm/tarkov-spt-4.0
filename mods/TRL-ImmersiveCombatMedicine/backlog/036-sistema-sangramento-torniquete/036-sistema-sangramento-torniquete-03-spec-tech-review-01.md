# 036 — Spec Técnica Review 01 (Auditoria de Código Existente Inerte e Pontas Soltas)

> **Alvo:** [036-sistema-sangramento-torniquete-02-spec-tech.md](./036-sistema-sangramento-torniquete-02-spec-tech.md)
> **Codebase auditado:** `mods/TRL-ImmersiveCombatMedicine/modded-V6` (v1.26.0)
> **Objetivo da review:** Mapear toda implementação legada/inerte de torniquete já presente no mod, definir exatamente o que será **reaproveitado**, o que será **reescrito** e o que será **descartado/removido** para não deixar código morto nem regressões, além de validar o modelo de isquemia/necrose e o True Bypass.

---

## 1. Inventário Completo de Código Legado de Torniquete no `modded-V6`

| Arquivo | Linhas | Estado atual | Decisão |
| --- | --- | --- | --- |
| `Patches/Medical/TourniquetManager.cs` | L23–218 | **100% inerte** (`MonoBehaviour` nunca instanciado; `Instance == null`). Usa `Dictionary<EBodyPart, TourniquetData>` sem `profileId`, aplica dano já aos 30s (`5 HP / 30s`), constante `MAX_DURATION = 300f` declarada mas nunca lida, não pausa sangramento, não devolve item, sem `Intoxication`, sem True Bypass. | **Reescrever in-place** como motor v2 do Item 036 (descartando a lógica antiga de dano imediato a 30s e a constante morta `MAX_DURATION`). |
| `Patches/Medical/MedicalLogic.cs` | L123–125 (comentado), L325–360 (`ApplyTourniquet`) | Bloco comentado chamando `ApplyTourniquet` + método privado `ApplyTourniquet(...)` **morto** que dependia de `TourniquetManager.Instance` antigo. | **Remover** o bloco comentado e o método privado morto `ApplyTourniquet`; integrar o fluxo de cura de aliado ao `TourniquetManager` v2 (gateado por True Bypass). |
| `Patches/Medical/MedicalLogic.cs` | L62, L758 (`stats.IsTourniquet`), L552 (`ConsumeSafe`) | Ativo na cura de aliado; trata torniquete como item simples descartável (`HealAmount == 0`). | **Reaproveitar** `stats.IsTourniquet`, mas **ajustar** `ConsumeSafe`/descarte: quando `ConfigRealisticBleedingEnabled == true`, torniquete físico não pode ser destruído/consumido na aplicação (fica marcado como "Em uso / Aplicado"). |
| `Patches/Medical/BandAidController.cs` | L595, L992 (`isSurgeryOrUseItem`) | Trata `stats.IsTourniquet` junto com itens de uso único no cancelamento/conclusão de cura de aliado. | **Ajustar** para respeitar reutilização do torniquete físico quando `ConfigRealisticBleedingEnabled == true` (com True Bypass desligado, preserva comportamento original). |
| `Patches/Medical/BandAidNetworkHandler.cs` | L513–522 (comentado) | Bloco comentado `// if (stats.IsTourniquet) ... TourniquetManager.Instance.ApplyTourniquet(patient, p, null);`. | **Remover** bloco comentado legado e substituir pela chamada limpa ao `TourniquetManager` v2 (com True Bypass) na aplicação em paciente remoto. |
| `Patches/Medical/BandAidUI.cs` | L31, L277 (`_sprTourniquet`), L1212–1213 (comentado) | Sprite `ico_tourniquet` **já existe e já é carregado**; exibição comentada (`// if (TourniquetManager.HasTourniquet(part))`). | **Reaproveitar** `_sprTourniquet` e **reativar** L1212–1213 usando `TourniquetManager.HasTourniquet(patient.ProfileId, part)` (gateado por True Bypass). |
| `Patches/Medical/MedicLocale.cs` | L39–44, L77–82, L112–117 | 6 chaves EN/PT já prontas (`TourniquetAlreadyApplied`, `TourniquetApplied`, `TourniquetNotFound`, `TourniquetRemoved`, `TourniquetNecrosisWarning`, `TourniquetDestroyed`). | **Reaproveitar** todas; ajustar texto de `TourniquetRemoved` para cobrir também torniquete vindo de Medkit, e adicionar chaves novas (bloqueio em tronco/cabeça e aviso de intoxicação por reperfusão). |
| `Helpers/ItemDatabase.cs` | L26, L56–57 | `ItemStats.IsTourniquet = true` já cadastrado para `Esmarch` (`5e831507ea0a7c419c2f9bd9`) e `CAT` (`60098af40accd37ef2175f27`). | **Reaproveitar intacto.** |

---

## 2. Achados da Review Técnica

### 🔴 REV-01-01 — Consumo/descarte acidental do torniquete físico na cura de aliado (`BandAidController.cs:595,992` e `MedicalLogic.cs:552`)
- **Problema:** A spec original cobria a não-destruição do torniquete físico na auto-cura (`MedEffect.Residue`), mas `BandAidController` e `MedicalLogic` também tratam `stats.IsTourniquet` como item descartável de uso único ao curar aliado — o que destruiria o torniquete do médico após aplicar no aliado.
- **Resolução:** Definir explicitamente na spec técnica:
  - Auto-cura com torniquete físico: permanece no slot `4`–`0` travado ("Em uso / Aplicado") até remoção.
  - Cura de aliado com torniquete físico do médico: decidir/tratar na Fase A — ou o torniquete fica vinculado ao médico (e liberado quando o aliado ou o médico remover), ou é transferido/consumido somente se o médico perder o vínculo. *(Recomendação inicial na spec: em cura de aliado, se o médico aplicar seu torniquete, o item fica travado no inventário do médico até o torniquete ser removido ou o aliado morrer/extrair, garantindo 0 duplicação.)*

### 🟠 REV-01-02 — `TourniquetManager` legado era `MonoBehaviour` nunca anexado e possuía lógica incompatível com o novo modelo de necrose
- **Problema:** O arquivo existente `TourniquetManager.cs` dava dano imediato a partir de 30s (sem janela segura), usava chave `EBodyPart` (quebrava em coop com múltiplos jogadores), tinha a constante morta `MAX_DURATION = 300f` e não possuía `True Bypass`.
- **Resolução:** Reescrever `TourniquetManager` in-place (sem criar arquivo duplicado), garantindo instanciação explícita (ou classe estática + tick no `Update()` do plugin/controller principal, eliminando dependência de `MonoBehaviour.Instance == null`) e substituindo integralmente o modelo antigo de necrose pelo modelo em 3 fases:
  1. **Janela segura** (~3 min configurável): 0 dano de isquemia, remoção limpa;
  2. **Isquemia progressiva → Necrose** (> janela segura): aviso + dor + dano gradual periódico no membro garroteado até zerar o HP do membro (necrose);
  3. **Reperfusão tóxica:** remover o torniquete após entrar em fase crítica de isquemia/necrose dispara `ActiveHealthController.DoIntoxication()` (dor + filtro visual + dano periódico em todos os membros, curável com `Augmentin` / `xTG-12`).

### 🟡 REV-01-03 — Desligar o True Bypass (`ConfigRealisticBleedingEnabled`) no meio da raid com torniquetes ativos
- **Problema:** Se o jogador desligar o switch do F12 enquanto estiver com um torniquete aplicado, o item ficaria preso em `TraderControllerClass.CheckItemAction` e o ícone ficaria piscando se não houver cleanup no `SettingChanged`.
- **Resolução:** Subscrever `ConfigRealisticBleedingEnabled.SettingChanged`: ao transitar para `false`, chamar `TourniquetManager.ClearAllAndRestoreIcons()` imediatamente (libera todos os itens travados no inventário e restaura ícones para não-piscando).

### 🟢 REV-01-04 — Pontas soltas comentadas (`MedicalLogic.cs`, `BandAidNetworkHandler.cs`, `BandAidUI.cs`)
- **Problema:** Blocos comentados antigos de torniquete confundem manutenção futura e sinalizam código morto.
- **Resolução:** Obrigatório na Fase A: remover o método morto `MedicalLogic.ApplyTourniquet` e todos os blocos comentados legados em `MedicalLogic.cs:123-125` e `BandAidNetworkHandler.cs:513-522`, e reativar `BandAidUI.cs:1212-1213` com a nova API `(profileId, bodyPart)` + gate de True Bypass.

---

## 3. Veredito da Review 01
- **Status:** Achados **REV-01-01 a REV-01-04** incorporados em [036-sistema-sangramento-torniquete-02-spec-tech.md](./036-sistema-sangramento-torniquete-02-spec-tech.md). Zero código morto deixado para trás; Fase A pronta para implementação quando autorizado.
