# 020 — radio-item-comum-risco — Spec Funcional (Estudo)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/` + `mods/TRL-SpeakFromTarkov/Server/TRL-SpeakFromTarkov.Server/`
- **Status:** ⚪ Em estudo (nenhum código alterado)
- **Data:** 2026-12-08

---

## 1. Motivação & Visão de Gameplay

Atualmente (Item 006), o Walkie-Talkie R-12 é configurado como **item de Special Slot** (protegido contra perda na morte, similar à bússola/Signal Jammer).

A proposta deste item é estudar a transição do R-12 para um **item comum de risco**:
- **Economia e risco real:** se o jogador morre em raid, ele **perde** o rádio (podendo ser saqueado por outros jogadores/inimigos) e precisa **comprar ou encontrar outro** para voltar a se comunicar à distância com o esquadrão nas próximas raids.
- **Porte tático realista:** em vez de ficar travado no Special Slot, o jogador equipa o rádio em locais acessíveis do equipamento corporal:
  - **Tactical Rig** (colete tático);
  - **Bolsos (Pockets)** — se houver espaço compatível;
  - **Cinto Tático** — compatibilidade com o mod **Packing Strap / BeltSlot**.

---

## 2. Escopo do Estudo

### 2.1 Servidor (`TRL-SpeakFromTarkov.Server`)
- Remover a injeção do TPL `69a1f0000000000000000012` nos `SpecialSlots` em `WalkieTalkieItemService.cs`.
- Revisar propriedades de inventário do item na DB:
  - **Dimensões (`Width` × `Height`):** hoje clonado do Signal Jammer (`1×2`). Avaliar se permanece `1×2` (cabe em Rigs e bolsos 1×2 / Packing Strap) ou muda para `1×1` (cabe em qualquer bolso padrão).
  - **Saqueável / Perdível (`Unlootable`, `DiscardLimit`, `CanSellOnRagfair`, `InsuranceDisabled`):** garantir que o item seja dropável, lootável por outros jogadores e perdido na morte (avaliar se pode ser segurado via Prapor/Therapist).
  - **Categoria / Parent TPL:** garantir compatibilidade com filtros de container de **Tactical Rig**, **Pockets** e **BeltSlot / Packing Strap** (evitando bloqueio por filtro de categoria `SpecialItem` ou `Radio`).
  - **Preço e estoque no Trader (Mechanic LL1):** reavaliar preço (`15.000 RUB` atualmente) e limite de compra por reset para equilibrar o custo de reposição após morte.

### 2.2 Cliente (`modded-V4/Radio/RadioEquipmentManager.cs`)
- Atualizar `HasRadioInInventory` para buscar o R-12 exclusivamente nos containers de **acesso rápido no corpo**:
  - `EquipmentSlot.TacticalVest` (Rig);
  - `EquipmentSlot.Pockets` (Bolsos);
  - Slot customizado de **Cinto Tático** (`Packing Strap` / `BeltSlot`, via inspeção do nome/tipo do slot no `Inventory.Equipment` sem acoplamento rígido).
- **Exclusões explícitas a validar:**
  - **NÃO** permitir usar o rádio se ele estiver guardado dentro da **Mochila (`Backpack`)** ou do **Secure Container (`SecuredContainer`)** — evitando burlar a mecânica de risco deixando o rádio seguro no Gamma/Kappa.
- Avaliar se a opção `Allow in Pockets / Rig` no F12 deixa de ser necessária ou se vira um toggle de compatibilidade ("Modo Legacy Special Slot").

---

## 3. Questões em Aberto para Decisão

1. **Tamanho do item:** manter `1×2` (mais realista, exige bolso 1×2, Rig ou Cinto Tático) ou reduzir para `1×1` (cabe em qualquer bolso padrão de PMC)?
2. **Seguro (Insurance):** o R-12 poderá ser segurado normalmente ou deve ser não-segurável?
3. **Secure Container:** bloquear totalmente colocar o R-12 no Secure Container (via `CantPutIntoDuringRaid` / filtro) ou apenas ignorá-lo na detecção (se estiver no Gamma, não funciona para falar/ouvir)?
4. **Mod Packing Strap / BeltSlot:** identificar exatamente qual `EquipmentSlot` / container o mod usa no workspace (`mods/BeltSlot/` ou equivalente) antes de escrever a spec técnica.
5. **Loot de inimigos / scavs:** manter venda apenas no Mechanic ou também adicionar baixa chance de spawn em loot/bolsos de bots?

---

## 4. Critérios de Aceite (Rascunho)

- [ ] R-12 não pode mais ser equipado nos Special Slots (ou apenas se modo legacy estiver ligado).
- [ ] R-12 pode ser colocado no Tactical Rig, em Bolsos compatíveis e no Cinto Tático (Packing Strap / BeltSlot).
- [ ] R-12 dentro do Secure Container ou Mochila **não** ativa a comunicação no Canal 3.
- [ ] Ao morrer em raid, o R-12 é perdido junto com o equipamento do Rig/Bolso/Cinto e pode ser lootado do corpo.
- [ ] Ao voltar ao Hideout/Menu sem rádio no inventário, o jogador precisa comprar/equipar outro R-12 para voltar a usar o rádio na próxima raid.
