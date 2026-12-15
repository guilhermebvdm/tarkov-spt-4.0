# Documento de Ideias — Novo Sistema de Resolução de Sangramento (ICM)

> **Status:** Planejamento fechado (pronto para formalização como Item `036` no backlog do ICM).
> **Objetivo:** Substituir/evoluir a forma como **sangramento leve** (`LightBleeding`) e **sangramento pesado** (`HeavyBleeding`) são resolvidos no jogo, eliminando contradições do sistema vanilla e dando papel claro a **torniquete**, **hemostático**, **bandagem** e **medkits**.

---

## 1. Problema atual (o que incomoda no vanilla)

- **Torniquetes "infinitos" e descartáveis sem estado:** no jogo base, aplicar um torniquete (ex.: CAT, Esmarch) remove o sangramento pesado instantaneamente e some do sistema.
- **Contradição no mesmo membro:** se um jogador toma sangramento pesado na perna esquerda, coloca um torniquete e minutos depois sofre outro sangramento pesado na mesma perna, o jogo exige aplicar **outro torniquete** — como se o primeiro nunca tivesse existido.
- **Sobreposição de papéis:** bandagens, hemostáticos, torniquetes e medkits resolvem sangramento de forma muito parecida (apenas trocando custo de recurso/tempo), sem um ciclo tático real de "estancar rápido sob fogo → tratar definitivo em segurança".

---

## 2. Proposta inicial de papéis por item (ponto de partida para discussão)

| Item | Papel tático sugerido | Onde faz sentido atuar |
| --- | --- | --- |
| **Torniquete** (CAT, Esmarch) | **Estancamento de emergência sob fogo** (rápido). Fica **ativo/preso no membro** interrompendo o fluxo sanguíneo. | Apenas **membros periféricos** (braços e pernas) — não faz sentido em cabeça, tórax ou estômago. |
| **Hemostático** (CALOK-B, etc.) | **Tratamento definitivo de sangramento pesado** (coagulação/enchimento da ferida), dispensando ou permitindo **remover o torniquete** com segurança. | Qualquer parte do corpo (incluindo tronco/cabeça, onde torniquete não entra) e para resolver definitivamente um membro já garroteado. |
| **Bandagem** (Army, Aseptic) | **Estancamento/fechamento de sangramento leve** (ou etapa final de curativo/compressão). | Qualquer parte do corpo com sangramento leve. |
| **Medkits** (IFAK, AFAK, Salewa, Grizzly, etc.) | *A definir:* continuam estancando sangramento normalmente, passam a curar só HP (exigindo item dedicado para sangramento), ou têm papel intermediário? | *A definir* |

---

## 3. Ciclo de vida do Torniquete e Ícones Piscando no HUD (fluxo completo)

1. **Aplicação e feedback visual (ícone piscando):**
   - Só pode existir **1 torniquete ativo por membro** (braço esquerdo, braço direito, perna esquerda, perna direita).
   - **Passo 1 — Sangramento pesado ativo:** o jogador leva o tiro → aparece o **ícone de sangramento pesado fixo** (drenando sangue normalmente).
   - **Passo 2 — Aplica torniquete (apertar e soltar o bind `4`–`0`):** o torniquete estanca o fluxo → o **ícone de sangramento pesado passa a PISCAR** no HUD de saúde.
     - *Significado:* o sangramento está **contido** (não drena sangue nem zera HP), mas a ferida **não** foi resolvida.
     - Se o torniquete for removido sem tratar a ferida, o ícone para de piscar e o **sangramento pesado volta** a agir normalmente.
   - **Passo 3A — Tratamento com Cirurgia (CMS / Surv12) enquanto pisca pesado:**
     - O ícone de **sangramento pesado piscando desaparece**;
     - Surge um **ícone de sangramento leve piscando** (ainda contido pelo torniquete);
     - Ao **remover o torniquete** (segurar o bind por ~3s), o sangramento leve **para de piscar e começa a agir**, exigindo uma **bandagem** para fechar de vez.
   - **Passo 3B — Tratamento com Hemostático enquanto pisca pesado:**
     - O ícone de **sangramento pesado desaparece** e **não** aparece sangramento leve (ferida selada definitivamente; basta remover o torniquete).
     - *Animação composta do hemostático:* roda a animação da **seringa (agente coagulante)** e, logo em seguida, encadeia automaticamente a **animação de bandagem** (simulando preenchimento com gaze/curativo), deixando o uso mais longo que o torniquete para que o hemostático não substitua o torniquete sob fogo.
2. **Dor na aplicação, isquemia, necrose e toxina de reperfusão:**
   - **Ao aplicar o torniquete:** o personagem emite **som de dor** (`EPhraseTrigger.HurtHeavy` / `OnAgony`), refletindo a dor intensa do garroteamento.
   - **Fase 1 — Janela segura (ex.: 0 a ~3 min, configurável no F12):** sangramento pesado contido (ícone piscando), sem dano de isquemia e sem risco de toxina ao remover.
   - **Fase 2 — Isquemia progressiva (após a janela segura):** aviso de risco de isquemia/necrose + dor, seguido de **dano gradual contínuo no membro garroteado** até zerar o membro (**necrose**) caso o torniquete não seja removido.
   - **Fase 3 — Síndrome de reperfusão (`Intoxication` nativa do EFT):** se o jogador **remover o torniquete depois de já ter entrado na fase crítica de isquemia/necrose**, os metabólitos tóxicos acumulados no membro voltam para a circulação e disparam o efeito nativo **`Intoxication`** do EFT (`ActiveHealthController.Intoxication`, L1524–1592):
     - Aplica **Dor (`Pain`)** (visão distorcida + tremor), filtro visual de envenenamento e **dano periódico em todos os membros** (mitigado por *Immunity*), com duração infinita até ser curado com **`Augmentin`** ou **`xTG-12`** (ou fim da raid).
     - *(Nota técnica: diferente de suposições comuns, `Intoxication` no EFT **não** drena energia nem hidratação; já `LethalIntoxication` mata instantaneamente ao fim do timer e foi descartada por ser punitiva demais.)*

---

## 4. Pontos em aberto para decidirmos juntos

- [x] **Tronco e Cabeça:** **DECIDIDO** — torniquete restrito **somente a braços e pernas** (membros periféricos); cabeça, tórax e estômago exigem hemostático (ou outro item definitivo conforme item 4).
- [x] **Ciclo Torniquete → Hemostático / Cirurgia → Bandagem:** **DECIDIDO**
  - **Torniquete:** estanca sangramento pesado sob fogo em braços/pernas e permanece no membro.
  - **Hemostático:** via rápida e limpa para selar sangramento pesado em qualquer parte do corpo (e liberar remoção segura do torniquete).
  - **CMS / Surv12:** liberado também para sangramento pesado mesmo sem membro zerado (via lenta/cara de emergência); ao finalizar a cirurgia, aplica o efeito nativo de **sangramento leve (`LightBleeding`)**, exigindo **bandagem** para fechar o curativo final.
    - *Cirurgia sem torniquete em braços/pernas:* permitida, mas **acelera o sangramento** durante a operação (ex.: ~2× a taxa normal de perda de sangue), punindo naturalmente quem pula o torniquete.
    - *Balanceamento e imersão da cirurgia (ideias):*
      - Aumentar as cargas do CMS (3 usos pode ficar curto com o novo papel, ex.: 5–6 usos).
      - **Desacelerar a animação / tempo de cirurgia** (via `SetUseTimeMultiplier`, reduzindo velocidade principalmente na fase de pinçar/remover projétil ou na cirurgia inteira, sem quebrar a animação nativa).
      - **Gritos de agonia/dor durante a cirurgia** (`EPhraseTrigger.OnAgony` / `HurtHeavy`, ex.: na fase de pinçar o projétil; *ideia bônus:* suprimido ou mais leve se o jogador estiver sob analgésico).
  - **Bandagem:** fecha sangramento leve (ferimentos leves e pós-cirurgia).
- [x] **Reutilização e atalho nativo do torniquete (`4`–`0`):** **DECIDIDO** — torniquete é **reutilizável** e usa exclusivamente o **atalho nativo de QuickSlot (`4`–`0`)** do jogo (sem criar tecla nova):
  - Ao aplicar o torniquete, o item permanece vinculado ao seu slot `4`–`0` em estado **"Em uso / Aplicado"** (travado contra mover/dropar enquanto estiver no membro, preservando o bind).
  - **Diferenciação no mesmo atalho `4`–`0`:**
    1. **Apertar e soltar rápido (`Release`):** ação de **aplicar torniquete** — verifica se há braço/perna com sangramento pesado precisando de torniquete; se já houver 1 aplicado e surgir outro sangramento pesado, puxa um torniquete reserva livre do inventário.
    2. **Segurar por ~3 segundos (`Hold`):** ação de **soltar/remover torniquete** — prioriza primeiro o membro já tratado (hemostático/cirurgia); em empate, o mais antigo (maior risco de isquemia).
  - **Fallback pelo Menu de Saúde / Aliado:** também é possível remover via clique direito no membro na aba Saúde (cobrindo também torniquete vindo de Medkit) ou pelo examinador médico de um aliado.
  - *Anti-exploit:* torniquete aplicado a partir de um **Medkit** apenas libera o membro ao ser removido (não gera item físico grátis).
- [x] **Medkits (Salewa/IFAK/AFAK/Grizzly/Car/AI-2):** **DECIDIDO** — manter as capacidades e custos originais do vanilla (tratam sangramento pesado em **qualquer parte do corpo**).
  - *Visual e animação em sangramento pesado via Medkit:*
    - **Braços e pernas:** substituir a bandagem que sai da bolsa pelo **bundle de torniquete** e rodar a **animação de aplicação de torniquete**.
    - **Cabeça, tórax e estômago:** substituir a bandagem pelo **bundle de hemostático** e rodar a **animação de hemostático**.
    - *(Viabilidade técnica da troca de bundle/animação no prefab/animator a validar na fase de spec técnica.)*
- [x] **Sangramento leve:** **DECIDIDO** — manter 100% o comportamento nativo do jogo (incluindo a reabertura automática de ferida fresca `Wound.BuildUp` → `LightBleeding` já existente em `ActiveHealthController.cs:3131-3154`), somado ao sangramento leve pós-cirurgia.
- [x] **Tempo, dor, isquemia, necrose e reperfusão (`Intoxication`):** **DECIDIDO (tempos configuráveis no F12)**
  - **Ao aplicar o torniquete:** personagem emite **som de dor** (`HurtHeavy` / `OnAgony`).
  - **Janela segura:** ~3 minutos sem dano de isquemia e remoção limpa.
  - **Isquemia → Necrose:** após a janela segura, aviso + dor e **dano gradual progressivo no membro** até zerar (necrose) se o torniquete permanecer aplicado.
  - **Reperfusão tóxica:** remover o torniquete após entrar em fase crítica de isquemia dispara **`Intoxication`** nativo do EFT (dor + filtro de veneno + dano periódico em todos os membros até curar com **`Augmentin`** ou **`xTG-12`**).
- [x] **Escopo Coop / Bots:** **DECIDIDO** — vale **exclusivamente para jogadores** (incluindo coop e médico tratando aliado), excluindo bots para não conflitar com mods de IA.

---

## 5. Referências técnicas no código base (para a fase de backlog)

- `Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs`:
  - `LightBleeding` (L831), `HeavyBleeding` (L838), `Bleeding` (L850)
  - `Intoxication` (L1524–1592 — dor + dano periódico em todos os membros, curável com `Augmentin`/`xTG-12`; não drena energia/hidratação) e `LethalIntoxication` (L1594–1626 — descartada)
  - `Wound` / ferida fresca (L3131)
  - `MedEffect` (L1653), `MedEffect.Residue()` (L1863), `DoMedEffect()` (L4231)
- ICM atual (`modded-V6`):
  - `Patches/Medical/TourniquetManager.cs` (estrutura legado por `EBodyPart`, ainda sem chave composta por jogador em coop)
  - `Patches/Medical/MedicalLogic.cs` e `Helpers/ItemDatabase.cs`
