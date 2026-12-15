# 036 — Novo Sistema de Resolução de Sangramento e Ciclo de Vida do Torniquete (Spec Funcional)

> **Mod:** `TRL-ImmersiveCombatMedicine` (ICM)
> **Fork de referência:** `modded-V6` (`v1.30.0` em `builds/V6-1.30.0`)
> **Status:** 🟡 Implementado (Fases A, B, C e D compiladas em `v1.30.0`; validação in-game pendente)
> **Escopo:** Exclusivamente **jogadores** (incluindo coop e médico tratando aliado). **Bots excluídos** (evita conflitos com mods de IA como SAIN/ORBIT).

---

## 1. Problema e Objetivo

No EFT vanilla, o torniquete resolve o sangramento pesado instantaneamente e desaparece, gerando contradições:
- Um novo sangramento pesado no **mesmo membro** exige aplicar outro torniquete, como se o primeiro nunca tivesse existido;
- O hemostático (CALOK-B) tem animação tão rápida que torna o torniquete quase descartável;
- Não há distinção anatômica (torniquete funciona em cabeça/tórax/estômago) nem consequência real por manter o membro garroteado indefinidamente.

**Objetivo:** Substituir a forma como **sangramento pesado (`HeavyBleeding`)** é resolvido em jogadores por um ciclo tático coerente (**Torniquete → Hemostático ou Cirurgia + Bandagem → Remover Torniquete**), com feedback visual por **ícone piscando**, reutilização via **atalho nativo (`4`–`0`)**, e progressão realista de **dor, isquemia, necrose e toxina de reperfusão (`Intoxication`)**.

---

## 2. Regras Funcionais por Item e Região

### 2.1 Matriz de Tratamento

| Item | Braços e Pernas | Cabeça, Tórax e Estômago | Observações |
| --- | --- | --- | --- |
| **Torniquete** (CAT, Esmarch) | Estanca **sangramento pesado** rapidamente sob fogo; fica **ativo no membro** (máx. 1 por membro). | **Bloqueado** (não aplicável em tronco/cabeça). | Reutilizável. Emite som de dor ao aplicar. |
| **Hemostático** (CALOK-B, etc.) | Sela **sangramento pesado** definitivamente (limpo, sem sangramento leve residual). | Sela **sangramento pesado** definitivamente (limpo). | **Animação composta:** seringa coagulante + animação de bandagem em sequência (simulando enfiar gaze/estopa na ferida; emite **grito de dor** durante a etapa de bandagem/preenchimento). |
| **Cirurgia** (CMS, Surv12) | Liberada para **sangramento pesado** mesmo sem membro zerado. Fecha o pesado e deixa **sangramento leve** residual. | Liberada para **sangramento pesado** mesmo sem membro zerado. Fecha o pesado e deixa **sangramento leve** residual. | Em braço/perna **sem torniquete**, acelera o sangramento (~2×) durante a operação. Ideias: mais cargas no CMS (5–6), animação desacelerada na fase 2 (pinça) + gritos de agonia. |
| **Bandagem** (Army, Aseptic) | Fecha **sangramento leve** (natural e pós-cirurgia). | Fecha **sangramento leve** (natural e pós-cirurgia). | Mantém 100% do comportamento nativo (`Wound.BuildUp` → reabertura de ferida fresca). |
| **Medkits** (AI-2, Car, Salewa, IFAK, AFAK, Grizzly) | Mantêm capacidades e custos originais. Em sangramento pesado, agem sempre como **hemostático** (sela definitivamente, com animação composta seringa → bandagem + grito de dor; **não** aplicam torniquete). | Mantêm capacidades e custos originais. Em sangramento pesado, agem como **hemostático** (animação composta seringa → bandagem + grito de dor). | Preserva a função nativa dos Medkits sem confundir o jogador, mantém torniquete exclusivo de itens dedicados (`CAT`/`Esmarch`) e elimina torniquetes sem item físico. |

---

## 3. Fluxo Completo e Sistema de Ícone Piscando no HUD

1. **Tiro → Sangramento pesado ativo:**
   - Aparece o **ícone de sangramento pesado fixo** no HUD de saúde, drenando sangue normalmente.
2. **Aplica Torniquete (aperto rápido no bind `4`–`0`):**
   - Personagem emite **som de dor** (`EPhraseTrigger.HurtHeavy` / `OnAgony`).
   - O **ícone de sangramento pesado passa a PISCAR** no HUD de saúde:
     - O sangue está **contido** (não drena HP nem zera o membro por hemorragia);
     - A ferida **não** foi curada: se o torniquete for removido neste estado, o ícone para de piscar e o **sangramento pesado volta** a agir normalmente.
3. **Resolução via Cirurgia (CMS / Surv12) enquanto pisca pesado:**
   - O ícone de **sangramento pesado piscando desaparece**;
   - Surge um **ícone de sangramento leve piscando** (ainda contido pelo torniquete);
   - Ao **remover o torniquete** (segurar o bind ~3s), o ícone de sangramento leve para de piscar e **começa a sangrar leve**, exigindo **bandagem** para finalizar.
4. **Resolução via Hemostático enquanto pisca pesado:**
   - Roda animação composta (**seringa coagulante → animação de bandagem**);
   - O ícone de **sangramento pesado desaparece** e **não** aparece sangramento leve (ferida selada; basta remover o torniquete).

---

## 4. Atalho Nativo (`4`–`0`) e Reutilização do Torniquete

- **Sem criar tecla nova:** utiliza exclusivamente o sistema nativo de QuickSlots (`4` a `0`) onde o jogador vinculou o torniquete.
- **Estado "Em uso / Aplicado":** ao ser aplicado, o torniquete permanece vinculado ao seu slot `4`–`0` marcado como aplicado (travado contra mover/dropar enquanto estiver no membro, preservando o bind).
- **Apertar e soltar rápido (`Release`):** ação de **aplicar torniquete**. Verifica se existe braço/perna com sangramento pesado sem torniquete; se já houver 1 torniquete aplicado e surgir outro sangramento pesado em outro membro, puxa um torniquete reserva livre do inventário (rig/mochila).
- **Segurar por ~3 segundos (`Hold`):** ação de **soltar/remover torniquete**. Prioriza primeiro o membro já tratado (hemostático/cirurgia); em empate, o mais antigo (maior risco de isquemia).
- **Fallback e UX no inventário:**
  - **Feedback visual no inventário:** enquanto o torniquete físico estiver aplicado em um membro, o `ItemView` exibe **background vermelho sólido** (sem piscar e sem alteração de opacidade, evitando qualquer confusão com desync de inventário do EFT).
  - **Item livre (não aplicado):** duplo clique ou botão direito → **`Usar`** aplica normalmente.
  - **Item em uso (travado, background vermelho):** duplo clique remove o torniquete diretamente, e o botão direito substitui **`Usar`** por **`Remover`**.
  - **Coop:** remoção de torniquete de aliado continua disponível via examinador médico do ICM em coop.

---

## 5. Dor, Isquemia, Necrose e Reperfusão (`Intoxication`)

Todos os tempos são **configuráveis no F12**:
1. **Aplicação (`t = 0`):** som de dor (`HurtHeavy` / `OnAgony`).
2. **Janela segura (`0` → `~3 min`):** sem dano de isquemia; remoção limpa (sem toxina).
3. **Isquemia progressiva → Necrose (`> 3 min`):** aviso de risco de isquemia/necrose + dor, seguido de **dano gradual contínuo no membro garroteado** até zerar o membro (**necrose**) se não for removido.
4. **Síndrome de reperfusão tóxica:** remover o torniquete após entrar na fase crítica de isquemia/necrose libera toxinas na circulação e dispara o efeito nativo **`ActiveHealthController.Intoxication`** (`ActiveHealthController.cs:1524-1592`):
   - **Efeitos nativos:** Dor (`Pain` → visão distorcida + tremor), filtro visual de veneno e dano periódico em todos os membros (mitigado por *Immunity*), sem drenar energia/hidratação.
   - **Cura:** **`Augmentin`** ou **`xTG-12`** (`LethalIntoxication` descartada).

---

## 6. Critérios de Aceite (Resumo)

- [ ] **True Bypass no F12:** toggle mestre nas configurações do BepInEx (F12) para ativar/desativar o módulo inteiro do Item 036 — quando desligado, comportamento 100% vanilla (zero efeitos parciais, zero interceptação de atalhos/animações/ícones/isquemia).
- [ ] Torniquete bloqueado em cabeça, tórax e estômago; máximo de 1 ativo por membro em braços/pernas.
- [ ] Ícone de sangramento pesado pisca enquanto contido por torniquete; reabre se o torniquete sair sem tratamento.
- [ ] Cirurgia (CMS/Surv12) liberada para sangramento pesado (mesmo sem membro zerado), troca pesado piscando por leve piscando (ou leve ativo sem torniquete), e acelera sangramento (~2×) se feita em braço/perna sem torniquete.
- [ ] Hemostático limpa sangramento pesado sem deixar leve e executa animação composta (seringa + bandagem).
- [ ] Medkits que tratam sangramento pesado (IFAK, Salewa, AFAK, Grizzly) mantêm capacidades/custos originais e agem sempre como **hemostático** (em qualquer parte do corpo, usando a animação composta do hemostático e sem aplicar torniquete).
- [ ] Atalho nativo `4`–`0`: toque rápido aplica (inclusive reserva em 2º sangramento), segurar ~3s remove; torniquete físico é reutilizável e no inventário exibe **background vermelho sólido** enquanto em uso (duplo clique remove direto; botão direito troca **Usar** por **Remover**).
- [ ] Isquemia configurável: som de dor na aplicação, janela segura (~3 min), dano progressivo até necrose, e `Intoxication` nativa (curável com Augmentin/xTG-12) ao remover em fase crítica.
- [ ] Escopo restrito a **jogadores** (incluindo coop com chave composta `(profileId, bodyPart)` no `TourniquetManager`), sem afetar bots.

---

## 7. Referências Técnicas (para a Spec Técnica `02-spec-tech.md`)

- `Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs`:
  - `LightBleeding` (L831), `HeavyBleeding` (L838), `Bleeding` (L850)
  - `Intoxication` (L1524–1592), `Wound` (L3131–3154), `MedEffect` (L1653), `MedEffect.Residue()` (L1863), `DoMedEffect()` (L4231)
- ICM (`modded-V6`):
  - `Patches/Medical/TourniquetManager.cs` (evoluir de chave `EBodyPart` para chave composta por jogador em coop — resolve também `[P-9.2]`)
  - `Patches/Medical/MedicHealPatch.cs`, `Patches/Medical/MedicalLogic.cs`, `Helpers/ItemDatabase.cs`
- Documento de origem: [docs/ideias-sistema-sangramento.md](../../docs/ideias-sistema-sangramento.md)
