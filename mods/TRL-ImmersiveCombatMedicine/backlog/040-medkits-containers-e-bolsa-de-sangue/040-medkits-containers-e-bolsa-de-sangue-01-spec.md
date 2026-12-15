# Item 040 — Medkits como Containers Portáteis + Bolsa de Sangue + Conversão Instantânea no Loot

- **Status:** Em revisão técnica (`01-spec` → `02-spec-tech` → `03-spec-tech-review-01`)
- **Escopo:** `TRLImmersiveCombatMedicine.Server` (SPT 4.0) + `TRL-ImmersiveCombatMedicine` Client (FIKA COOP)

---

## 1. Visão Geral — "Os Dois Mundos ao Mesmo Tempo"

O objetivo do Item 040 é evoluir o sistema médico do jogador para um modelo tático realista **sem quebrar a IA dos bots nem as missões do jogo**:

1. **Coexistência dos dois templates (Original vs. Container):**
   - Os medkits originais vanilla (**CAR, IFAK, AFAK, Salewa, Grizzly**) permanecem **100% intactos** na classe `MedKitItemClass` no banco de dados e no loot do mundo.
   - Os **bots (IA)** enxergam, spawnam, looteiam e usam os medkits originais normalmente (`BotFirstAidClass` / SAIN / ORBIT sem nenhuma alteração).
   - Os **jogadores humanos** têm acesso exclusivo aos **5 novos Medkits-Container** (clones de `SimpleContainer` com os bundles 3D nativos) + **Bolsa de Sangue (400 HP)** nas lojas/crafts.
2. **Conversão Instantânea no Loot (Jogador Humano vs. Bot):**
   - Imagine uma **Salewa original** no chão ou dentro de uma caixa médica/cadáver de bot:
     - Se um **Bot (IA)** lootear → pega a **Salewa original** (usa normalmente para se curar).
     - Se um **Jogador Humano** lootear (pegar do chão, mover de caixa médica ou de cadáver para o seu inventário) → o sistema detecta a entrada de um medkit original no inventário de jogador humano, **descarta a Salewa original** e **injeta instantaneamente a nossa Bolsa Médica Salewa (Container)** equivalente (preservando o status *Found in Raid* / `SpawnedInSession`!).
3. **Compatibilidade Total de Quests:**
   - Toda missão que exige entregar ou encontrar um medkit original (ex.: *Shortage* da Therapist pedindo 3 Salewas *Found in Raid*) passa a aceitar **TANTO o medkit original QUANTO o nosso Medkit-Container correspondente** (`Target` inclui ambos os IDs).
4. **Bolsa de Sangue (`400/400 HP`):**
   - Item exclusivo para restauração de HP dos membros (`EffectsDamage` vazio — não para sangramentos nem fraturas).
   - Animação travada em **seringa** (variante `1`, inclusive em modo contínuo), com o modelo 3D da bolsa ancorado na palma da mão esquerda em **1ª e 3ª pessoa (FIKA)** e física sólida no drop.

---

## 2. Regras Funcionais

| Regra | Comportamento Esperado |
| :--- | :--- |
| **RF-01 — Bolsa de Sangue** | `400/400 HP`, `HpResourceRate = 85`, exclusivo HP. Vendida na Therapist LL1 + craft na Medstation Lv1 (`Saline + Bloodset`). |
| **RF-02 — 5 Containers Médicos** | Clones de `SimpleContainer` usando os prefabs 3D nativos de `IFAK`, `AFAK`, `CAR`, `Salewa` e `Grizzly`, aceitando apenas itens médicos (`BaseClasses.MEDS`) e bloqueando container dentro de container. |
| **RF-03 — Lojas (Traders)** | Ofertas comerciais dos 5 medkits originais removidas dos traders (configurável em `config.json`); `AI-2` configurável (default mantida). Novos containers + Bolsa de Sangue à venda na Therapist. |
| **RF-04 — Quests (Dual Target)** | Condições `FindItem` e `HandoverItem` que citam medkits originais passam a aceitar também o respectivo Medkit-Container (preservando `Found in Raid`). |
| **RF-05 — Conversão Instantânea no Loot** | Ao um **jogador humano** (`!player.IsAI`) adquirir em seu inventário durante a raid um medkit original (`CAR`, `Salewa`, `IFAK`, `AFAK`, `Grizzly`), o item original é descartado e substituído instantaneamente pelo respectivo Medkit-Container no mesmo slot/endereço, mantendo `SpawnedInSession` (FiR). Bots nunca sofrem essa conversão. |
| **RF-06 — True Bypass** | Flag `Enabled` no `config.json` do servidor e toggle no cliente permitem desligar 100% a feature sem efeito colateral. |

---

## 3. Tabela de Mapeamento (Original ↔ Container)

| Medkit Original (IA / Mundo) | Container do Jogador (Clone) | Externo | Grid Interno | Trader |
| :--- | :--- | :---: | :---: | :--- |
| `590c678286f77426c9660122` (IFAK) | `67b100d00000000000000011` (Bolsa IFAK) | `1x1` | `2x2` | Therapist LL2 |
| `60098ad7c2240c0fe85c570a` (AFAK) | `67b100d00000000000000012` (Bolsa AFAK) | `1x1` | `2x3` | Therapist LL3 |
| `590c661e86f7741e566b646a` (CAR) | `67b100d00000000000000013` (Estojo CAR) | `1x2` | `2x3` | Therapist LL1 |
| `544fb45d4bdc2dee738b4568` (Salewa) | `67b100d00000000000000014` (Bolsa Salewa) | `1x2` | `3x2` | Therapist LL1 |
| `590c657e86f77412b013051d` (Grizzly) | `67b100d00000000000000015` (Bolsa Grizzly) | `2x2` | `3x4` | Therapist LL3 |

*(Observação: como todos os pares têm **exatamente o mesmo tamanho externo `Width x Height`**, a substituição no mesmo slot/endereço do inventário do jogador sempre cabe sem nunca dar erro de espaço!)*
