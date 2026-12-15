# Spec Funcional — Item 042: Conversão Automática de Medkits Vanilla em Corpos de Bots

- **Mod:** `TRL-ImmersiveCombatMedicine` (Client `modded-V6` — Solo, FIKA COOP e FIKA Headless)
- **Versão alvo:** `v1.30.40` (ou próxima release)
- **Status:** Em revisão pré-implementação

---

## 1. Problema
Para manter a IA dos bots funcionando 100% sem bugs de cura, os bots vivos continuam carregando os medkits vanilla (`IFAK`, `AFAK`, `CAR`, `Salewa`, `Grizzly`). Até agora, a conversão automática (`Item 040`) acontecia apenas **depois** que o jogador puxava o medkit do cadáver para o próprio inventário.

Consequência: ao abrir o corpo de um bot morto para lootear, o jogador ainda via o medkit vanilla antigo com pontos de HP (`300/300`, `400/400`), quebrando a imersão e dando a impressão de que o sistema de bolsas não havia sido aplicado. Como o bot já está morto, ele não precisa mais usar o medkit.

## 2. Solução Proposta
Converter automaticamente todos os medkits vanilla (`IFAK`, `AFAK`, `CAR`, `Salewa`, `Grizzly`) presentes no inventário do cadáver **no momento em que o corpo (`Corpse`) é criado**, substituindo cada medkit pela **bolsa médica compartimentada** equivalente no mesmo grid e posição, preservando o status *Found in Raid* (`SpawnedInSession`).

Em **FIKA COOP (Host, Headless e Clientes)**, todos os peers derivam o **mesmo `MongoID` determinístico** a partir do ID original do medkit do bot, garantindo sincronização perfeita sem necessidade de pacotes extras de rede e sem risco de rejeição de operação (`Client operation rejected by server`) ao lootear o corpo.

---

## 3. Requisitos Funcionais

### RF-01 — IA de Bots Vivos 100% Preservada
- Nenhuma alteração é feita no inventário de bots enquanto estiverem vivos.
- A conversão ocorre **exclusivamente** após a morte, na inicialização do `Corpse` (corpos de bots mortos em combate e corpos estáticos pré-spawnados no mapa).

### RF-02 — Visual Imediato da Bolsa no Cadáver
- Ao abrir o loot de qualquer corpo morto (bolsos, rig, mochila), o jogador já vê diretamente a **Bolsa Médica** (`IFAK`, `AFAK`, `CAR`, `Salewa` ou `Grizzly`), nunca o medkit vanilla com pontos de HP.
- O jogador pode abrir a bolsa no próprio corpo ou arrastá-la normalmente para o seu inventário, preservando o selo *Found in Raid* (`SpawnedInSession`).

### RF-03 — Encaixe Seguro no Grid do Cadáver (Incluindo CAR `2x1 ↔ 1x2`)
- **IFAK (`1x1`), AFAK (`1x1`), Salewa (`1x2`), Grizzly (`2x2`):** mantêm exatamente a mesma posição `(x, y)` e rotação `r`.
- **CAR (`2x1` vanilla → `1x2` Estojo CAR):** inverte automaticamente a rotação (`Horizontal ↔ Vertical`) para ocupar exatamente as mesmas 2 células no rig/mochila do cadáver sem colidir com itens vizinhos.
- **Fallback atômico:** se por qualquer motivo raro a inserção no grid falhar, o medkit vanilla original é restaurado intacto no grid (nunca perde loot), e o `MedkitLootConversionPatches` existente continua convertendo quando o jogador coletar o item.

### RF-04 — Compatibilidade Total com FIKA COOP e Headless
- A conversão roda em **todos os peers** (Solo, Host, FIKA Headless e Clientes) usando o mesmo `MongoID` determinístico derivado de `originalItem.Id`.
- Gateada pela mesma config F12 já existente (`ConfigMedkitLootConversionEnabled`, padrão `true`) e pelo auto-check `ServerHasContainerTemplate` (True Bypass se o servidor não tiver os templates do Item 040).
- Ignora itens que não estejam em grids (ex.: item na mão do cadáver ou slot de equipamento não-grid).

---

## 4. Critérios de Aceite
1. Bot vivo ferido em combate continua usando medkit vanilla normalmente sem erros.
2. Após matar o bot e abrir o corpo, qualquer IFAK/AFAK/CAR/Salewa/Grizzly que ele carregava já aparece como **Bolsa Médica** (sem barra de HP).
3. Arrastar a bolsa do corpo para a mochila em **COOP FIKA (com Host ou Headless)** funciona sem nenhum erro `Client operation rejected by server` e mantém o selo `FiR`.
4. CAR vanilla (`2x1`) no rig/mochila do bot vira Estojo CAR (`1x2` rotacionado) ocupando exatamente as mesmas 2 células sem sobrepor itens vizinhos.
5. Corpos de jogadores humanos que já tinham bolsas médicas (com itens dentro!) não são tocados, pois suas bolsas já usam os `_tpl` customizados.
