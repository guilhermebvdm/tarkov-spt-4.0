---
title: TRL-Cortex — Análise de Engenharia Reversa do Mod SPT-LootingBots
date: 2026-10-26
status: 🟢 Vivo
authors: [Saraiva, Antigravity]
---

# TRL-Cortex — Análise de Engenharia Reversa do Mod SPT-LootingBots

Este documento apresenta a análise técnica de engenharia reversa do mod **SPT-LootingBots** (v1.7.0-spt-4.0, por Skwizzy), dissecando sua arquitetura, sistemas de escaneamento de mundo, avaliação econômica de itens, rotinas assíncronas e a estratégia de orquestração militar para o **TRL-Cortex**.

---

## 1. Visão Geral e Propósito do Mod

O **SPT-LootingBots** é o padrão definitivo da comunidade para simulação orgânica de saque e interação com itens do cenário no Escape From Tarkov (SPT).

Antes do LootingBots, os bots apenas patrulhavam rotas estáticas ou combatiam; seus inventários vinham pré-gerados aleatoriamente pelo servidor. O LootingBots transforma os bots em catadores ativos:
* Detectam **corpos de jogadores e scavs abatidos** (`Corpse`), **contêineres de suprimentos** (`LootableContainer`) e **itens soltos no chão/prateleiras** (`LootItem`).
* Avaliam o valor de mercado de cada item (via Ragfair/Flea Market ou Handbook da BSG).
* Descartam coletes e capacetes fracos para vestir blindagens superiores (Classe 5/6).
* Trocam de armas por opções mais caras, jogam fora carregadores incompatíveis e desmontam miras e silenciadores caso a arma inteira não caiba na mochila.

---

## 2. Estrutura Modular em 4 Blocos

O LootingBots é construído com alta preocupação com performance e estruturado em quatro blocos claros:

```
┌─────────────────────────────────────────────────────────────┐
│ BLOCO 1: INTEGRAÇÃO E INJEÇÃO NO BIGBRAIN                   │
│   - LootingBots.cs: Registro em prioridades baixas (4, 5)   │
│   - LootingLayer.cs: Transição entre Scan, Looting e Paz    │
│   - RemoveLayer: Expulsa as camadas de loot nativas da BSG  │
└──────────────────────────────┬──────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ BLOCO 2: VARREDURA E GESTÃO DE PERFORMANCE                  │
│   - ScanScheduler.cs: Sistema de tickets (MaxConcurrent)   │
│   - LootFinder.cs: Physics.OverlapSphereNonAlloc + Pool     │
│   - Time-slicing assíncrono via Task.Yield()                │
└──────────────────────────────┬──────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ BLOCO 3: ECONOMIA, INTELIGÊNCIA E INVENTÁRIO                │
│   - ItemAppraiser.cs: Precificação dinâmica (Ragfair/Handbook)│
│   - LootingInventoryController.cs: Comparações de ArmorClass│
│   - StripWeapon / ThrowMags: Desmonte tático de armas      │
└──────────────────────────────┬──────────────────────────────┘
                               │
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ BLOCO 4: CONTROLE FÍSICO E INTEROPERABILIDADE               │
│   - LootingLogic.cs: Aproximação, corte de sprint e agachamento│
│   - LootingBotsInterop.cs / External.cs: API pública externa│
│   - PostDBLoad.cs (Servidor): Esvaziamento de bolsas no spawn│
└─────────────────────────────────────────────────────────────┘
```

---

## 3. Dissecção Técnica dos Módulos

### 3.1 Bloco 1: A Injeção no BigBrain (`LootingBots.cs` e `LootingLayer.cs`)
* **Remoção de Camadas Conflitantes da BSG ([`LootingBots.cs:461-467`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original/LootingBots/LootingBots.cs#L461-L467)):**
  O mod remove `"Utility peace"` e `"LootPatrol"` da BSG. Isso impede que o comportamento nativo (e falho) do jogo interfira no novo sistema.
* **Mapa de Prioridades Numéricas no BigBrain ([`LootingBots.cs:469-506`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original/LootingBots/LootingBots.cs#L469-L506)):**
  * **Prioridade 4:** Scavs comuns, Bosses e seus seguidores.
  * **Prioridade 5:** PMCs (`PmcUsec`, `PmcBear`, `ExUsec`, `ArenaFighter`).
  * **Prioridade 11:** Obdolbs / Bloodhounds.
  * **Prioridade 13:** Cultistas (`SectantWarrior`, `SectantPriest`).
* **Condições de Ativação (`IsActive`, [`LootingLayer.cs:33-38`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original/LootingBots/LootingLayer.cs#L33-L38)):**
  ```csharp
  var isBotActive = BotOwner.BotState == EBotState.Active;
  var isNotHealing = !BotOwner.Medecine.FirstAid.Have2Do && !BotOwner.Medecine.SurgicalKit.HaveWork;
  return isBotActive && isNotHealing && _lootingBrain.IsBrainEnabled && (_lootFinder.IsScheduledScan || _lootingBrain.IsBotLooting);
  ```
  A camada só assume se o bot estiver vivo, não estiver no meio de um procedimento médico (kit cirúrgico ou curativo) e houver um escaneamento agendado ou saque ativo em andamento.

### 3.2 Bloco 2: Varredura de Mundo e Prevenção de Lag (`LootFinder.cs` e `ScanScheduler.cs`)
Ao contrário de outros mods que sofrem com alocações no Garbage Collector, o autor do LootingBots adotou excelentes práticas de otimização:
1. **Governança por Tickets (`ScanScheduler.cs:5-43`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original/LootingBots/Utilities/ScanScheduler.cs#L5-L43)):**
   Utiliza um pool estático de tickets (`Stack<int> _tickets`). O número máximo de bots autorizados a rodar varredura física simultaneamente no mapa é limitado por `MaxConcurrentScans.Value`. Se acabarem os ingressos, os demais aguardam o próximo intervalo.
2. **Uso de Pools de Memória e Zero-Alloc (`LootFinder.cs:15-194`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original/LootingBots/Components/LootFinder.cs#L15-L194)):**
   * Reutiliza colliders compartilhados através de `ArrayPool<Collider>.Shared.Rent(3000)`.
   * Invoca `Physics.OverlapSphereNonAlloc` no `LootUtils.LootMask`, evitando a criação de novos arrays de colisão no Heap.
3. **Distribuição Temporal com Corrotinas/Tasks (`Task.Yield()`):**
   * Em [`LootFinder.cs:196`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original/LootingBots/Components/LootFinder.cs#L196) e [`:215`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original/LootingBots/Components/LootFinder.cs#L215), o método insere `await Task.Yield()`. Isso fatia o trabalho de ordenação e filtro em múltiplos frames da Unity, impedindo picos de frame-drop (hitch/spike).

### 3.3 Bloco 3: Avaliação de Itens e Decisões de Inventário
* **Precificação Realista (`ItemAppraiser.cs:20-85`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original/LootingBots/Components/ItemAppraiser.cs#L20-L85)):**
  Permite ao bot precificar itens pelo mercado de pulgas (`RagfairGetPrices`) ou pelos manuais internos da BSG. No caso de armas de fogo, percorre recursivamente todos os slots (`GetWeaponMarketPrice`), somando o valor de miras holográficas, silenciadores, lasers e carregadores estendidos.
* **Upgrades de Armadura (`LootingInventoryController.cs:121-133`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original/LootingBots/Components/LootingInventoryController.cs#L121-L133)):**
  Verifica `CurrentTorsoArmorClass` e `CurrentHeadArmorClass`. Se o item no chão possuir uma classe balística superior à que o bot está vestindo, ele descarta a peça inferior e equipa a nova blindagem imediatamente.
* **Desmonte de Modificações de Armas (`StripWeaponAsync`, [`LootingInventoryController.cs:469-477`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original/LootingBots/Components/LootingInventoryController.cs#L469-L477)):**
  Caso o fuzil inimigo não caiba na mochila, o bot arranca anexos valiosos (miras ópticas, lanternas, supressores) e os coloca nos bolsos/colete.
* **Descarte de Carregadores Incompatíveis (`ThrowUselessMagsAsync`, [`:414`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original/LootingBots/Components/LootingInventoryController.cs#L414)):**
  Ao trocar de calibre de fuzil, o bot joga no chão carregadores do calibre antigo que ocupam espaço inútil no seu colete tático.

### 3.4 Bloco 4: Execução Física e API Pública
* **Aproximação e Postura ([`LootingLogic.cs:54-82`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original/LootingBots/Logic/LootingLogic.cs#L54-L82)):**
  * A 6 metros do alvo, desativa o sprint do bot (`BotOwner.Mover.Sprint(false)`) para evitar derrapagens na física.
  * Ao alcançar a distância de interação, força o agachamento total (`BotOwner.SetPose(0f)`) e mira na direção do contêiner/corpo (`LookToPoint`).
  * Simula o atraso de busca de um jogador humano via `SimulateExamineTimeAsync` baseado na perícia `AttentionExamineValue`.
* **API de Interoperabilidade ([`LootingBotsInterop.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SPT-LootingBots/original/LootingBots/LootingBotsInterop.cs)):**
  Expõe métodos cruciais para outros mods:
  * `TryForceBotToScanLoot(botOwner)`: Força uma varredura instantânea.
  * `TryPreventBotFromLooting(botOwner, duration)`: Bloqueia qualquer ação de saque pelo período em segundos especificado.
  * `CheckIfInventoryFull(botOwner)`: Confere se o bot ainda possui espaço livre em grades.
  * `GetNetLootValue(botOwner)`: Retorna o valor financeiro total coletado pelo bot na raid.

---

## 4. O Problema Tático do LootingBots Vanilla

Apesar de tecnicamente muito bem implementado, o LootingBots atua de forma puramente **individualista e ingênua do ponto de vista militar**:
1. **Falta de Segurança de Perímetro:**
   Quando um esquadrão de 3 PMCs mata um inimigo, os 3 correm simultaneamente para o mesmo corpo e agacham juntos de cabeça baixa, virando alvos fáceis para um jogador humano.
2. **Vulnerabilidade Fatal em Saque:**
   Se um bot está dentro de uma animação de inventário e ouve passos se aproximando, ele não tem coordenação de equipe: ou o SAIN quebra bruscamente a rotina ou o bot é fuzilado de costas.
3. **Ausência de Sentinela / "Buddy Overwatch":**
   Em doutrina de combate real, nunca todos saqueiam ao mesmo tempo; um ou dois operadores saqueiam rapidamente enquanto os parceiros mantêm miras apontadas para as portas e corredores.

---

## 5. Como o TRL-Cortex Vai Orquestrar o LootingBots

O **TRL-Cortex** não precisa reimplementar as centenas de operações de inventário e tabelas de slots da BSG. Ele utilizará o LootingBots como uma **ferramenta executora subordinada ao Squad Coordinator do Cortex**:

```
                       ┌───────────────────────────────┐
                       │     SQUAD COORDINATOR         │
                       │        (TRL-Cortex)           │
                       └──────────────┬────────────────┘
                                      │
            ┌─────────────────────────┴─────────────────────────┐
            ▼                                                   ▼
┌───────────────────────────────┐               ┌───────────────────────────────┐
│     BOT 1: SENTINELA (60%)    │               │      BOT 2: SAQUEADOR (40%)   │
│ - Assume posição de cobertura │               │ - Recebe TOKEN DE SAQUE       │
│ - Mira na entrada/corredor    │               │ - Invocado via Interop:       │
│ - Postura 'Compressed Ready'  │               │   TryForceBotToScanLoot()     │
│ - Não looteia sob hipótese    │               │ - Agacha e recolhe itens      │
│   alguma enquanto for vigia   │               │ - Comunica fim de capacidade  │
└───────────────────────────────┘               └───────────────┬───────────────┘
                                                                │
                                   Sob perigo / som suspeito:   ▼
                                                ┌───────────────────────────────┐
                                                │ Cortex cancela imediatamente: │
                                                │ TryPreventBotFromLooting()    │
                                                │ Bot levanta a arma a 0ms      │
                                                └───────────────────────────────┘
```

### Regras de Governança Militar do Cortex sobre o Saque:
1. **Regra do Token de Saque (Máximo 1 por vez em duplas/trios; 2 em esquadrões de 4+):**
   Apenas os bots que receberem explicitamente a credencial tática `CanLootToken = true` do Cortex poderão acionar a camada de loot. Os outros recebem `TryPreventBotFromLooting` e entram no estado de **Buddy Overwatch**.
2. **Revezamento Tático:**
   Quando o Bot 2 terminar de saquear o corpo/caixa, ele se levanta, assume a guarda do setor e passa o token para o parceiro que ainda tiver mochila vazia.
3. **Interrupção Imediata (Zero-Delay):**
   Ao menor sinal de contato sonoro ou alerta no Blackboard (`ThreatState >= Suspicious`), o Cortex dispara `TryPreventBotFromLooting(bot, 15f)` para todo o esquadrão, forçando os operadores a cancelarem o saque instantaneamente e apontarem suas armas para a ameaça.
4. **Gatilho de Extração por Valor:**
   O Cortex consulta periodicamente `GetNetLootValue(bot)` e `CheckIfInventoryFull(bot)`. Quando o squad atinge o limiar de riqueza ou espaço esgotado, o Raid Director do Cortex traça a rota militar com *Bounding Overwatch* direto para a zona de extração (`Exfil`).
