# Review Técnico 01 — Item 043: Trava Definitiva de Animação de Seringa + Correção 3ª Pessoa FIKA

- **Escopo revisado:** `043-bolsa-de-sangue-animacao-seringa-e-3p-fika-01-spec.md` e `043-bolsa-de-sangue-animacao-seringa-e-3p-fika-02-spec-tech.md`
- **Veredito:** **APROVADO COM 4 AJUSTES PREVENTIVOS + 1 DECISÃO PARA O USUÁRIO**

---

## Achados e Ajustes Preventivos

### REV-043-01 — Compatibilidade universal (Base Salewa `VariantsNumber = 2` OU Base AI-2 `VariantsNumber = 1`) [ALTO]
- **Contexto:** Na `v1.30.40`, o servidor foi migrado para clonar a Bolsa de Sangue a partir do **AI-2** (`VariantsNumber = 1`), enquanto em `v1.30.38/39` a base era a **Salewa** (`VariantsNumber = 2`).
- **Solução obrigatória:** Os 5 patches de trava de variante (`GetRandomAnimationVariant`, `smethod_10`, `method_6`, `ObservedStart`, `HealthController_EffectRemovedEvent`) só devem forçar `variant = 1` quando `item.TryGetItemComponent<AnimationVariantsComponent>(out var comp) && comp.VariantsNumber > 1`. Assim o cliente funciona 100% em **ambas** as bases (Salewa ou AI-2) sem nunca enviar índice `1` fora de faixa para o AI-2!
- **Decisão pendente para o usuário:** Confirmar se no servidor prefere **manter a base AI-2 (`v1.30.40`)** ou **voltar para a base Salewa** (agora com os 5 pontos de sorteio travados + todos os LODs 3ª pessoa corrigidos).

### REV-043-02 — `CoopObservedMedsController.ObservedMedsOperation` é `private class` aninhada em `internal class` [MÉDIO]
- **Problema:** Em `Fika.Core`, `CoopObservedMedsController` é `internal` e `ObservedMedsOperation` é `private` aninhada (`+ObservedMedsOperation`). `AccessTools.TypeByName` pode precisar de busca explícita na assembly carregada do `Fika.Core` + `GetNestedType("ObservedMedsOperation", BindingFlags.NonPublic | BindingFlags.Public)`.
- **Solução obrigatória:** Resolver ambos os tipos varrendo `AppDomain.CurrentDomain.GetAssemblies()` pela assembly `Fika.Core`, usando `GetNestedType` com `BindingFlags.NonPublic` e logando no boot se os patches 3P do FIKA foram anexados com sucesso.

### REV-043-03 — `LODGroup` + múltiplos renderers em 3ª pessoa (`salewa_mesh_LOD0/1/2` + `bint`) [ALTO]
- **Problema:** Em 3ª pessoa, a Unity `LODGroup` e `PlayerBody.UpdatePlayerRenders` reabilitam renderers de LOD conforme a distância do Jogador B até o Jogador A.
- **Solução obrigatória:** Guardar **todos** os `Renderer` do estojo/bandagem (`List<Renderer>`) e **todos** os `LODGroup` do `rootGo` (`List<LODGroup>`), desabilitá-los no `OnSpawnPostfix` e reforçar `enabled = false` no `LateUpdate()`, restaurando **ambas** as listas no pooling quando `!isBloodBag`.

### REV-043-04 — Continuous Mode na Salewa (`USE TO OUT S` → `OUT TO USE S`) [MÉDIO]
- **Problema:** Se o usuário optar por usar a base **Salewa**, além dos 5 pontos de sorteio em C#, o próprio Animator Controller da Salewa tem uma transição no estado `"USE TO OUT S"` quando `NextLimb == true` que pode saltar para o ramo de bandagem.
- **Solução obrigatória:** Manter o guard de transição `"USE TO OUT S" → CrossFadeInFixedTime("OUT TO USE S")` ativo **condicionalmente** apenas quando `OwnerUnityAnim.HasState(1, _hashOutToUseSyringe)` (ou seja, só dispara se o prefab for Salewa; em AI-2 não faz nada).

---

## Checklist Pré-Implementação
- [x] Investigação completa em `Assembly-CSharp\EFT\Player.cs` e `Fika.Core` (`CoopPlayer.cs`, `ObservedCoopPlayer.cs`, `CoopObservedMedsController.cs`, `HandsControllerFactory.cs`).
- [x] `043-bolsa-de-sangue-animacao-seringa-e-3p-fika-01-spec.md` criada.
- [x] `043-bolsa-de-sangue-animacao-seringa-e-3p-fika-02-spec-tech.md` criada.
- [x] `043-bolsa-de-sangue-animacao-seringa-e-3p-fika-03-spec-tech-review-01.md` criada com os 4 ajustes preventivos.
- [ ] **Aguardando aprovação do usuário (e confirmação de base Salewa vs AI-2 no servidor) antes de codar.**
