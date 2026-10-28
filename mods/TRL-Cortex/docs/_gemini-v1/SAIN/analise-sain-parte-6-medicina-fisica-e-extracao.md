---
title: "Engenharia Reversa SAIN - Parte 6: Sistema Médico, Comportamentos Físicos de Ambiente e Extração de Raid"
date: "2026-10-27"
status: "🟢 Vivo"
authors: ["TRL Team", "Antigravity"]
---

# Engenharia Reversa SAIN — Parte 6: Sistema Médico, Comportamentos Físicos de Ambiente e Extração de Raid

Este documento conclui a série de engenharia reversa exaustiva do **SAIN** (`Solarint's AI Modifications`), dissecando detalhadamente a sexta camada do mod: o **Sistema Médico e Cirurgia Tática**, as **Interações Físicas com Portas e Supressão de Colisão**, o **Gerenciamento de Inércia Corporal e Força Muscular**, o **Sistema Anti-Travamento (Unstuck) com Cerca de Proteção de Imersão**, a **Busca Topológica Tridimensional de Pontos de Exfiltração** e a **Camada de Extração de Raid (Extract System)** integrada ao SPT e a mods satélites.

---

## 1. Mapeamento Estrutural e Inventário de Componentes (29 Elementos)

O ecossistema periférico e de ciclo de vida do SAIN é composto por 29 arquivos, classes e patches especializados:

| Módulo / Subsistema | Arquivo Fonte / Símbolo | Responsabilidade Principal |
| :--- | :--- | :--- |
| **Sistema Médico e Dano** | [`SAINBotMedicalClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs) | Inventário com cache de 30s, triagem clínica rigorosa e despacho direto de cura via método nativo do EFT (`method_3`). |
| | [`BotSurgery.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Medical/BotSurgery.cs) | 4 condições estritas de segurança para cirurgia (sem sangramento, 0 inimigos vistos, 60s limpos, rota NavMesh $\ge 80\text{m}$). |
| | [`DoSurgeryAction.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs) | Cirurgia em postura deitada (`Prone`), interrupção imediata a 0ms com fuga para Dogfight e fail-safe de 30s (`RestoreFullHealth`). |
| | [`AimHitEffectClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Medical/AimHitEffectClass.cs) | Perturbação vetorial angular da mira do bot ao ser alvejado com base no ponto de impacto e decaimento temporal. |
| | [`HitEffectSettings.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs) | Parâmetros de coice de dano (`DAMAGE_RECEIVED_BASELINE = 50`, `DAMAGE_MIN_MOD = 0.2`, `DAMAGE_MAX_MOD = 3.0`). |
| | [`SAINBotHitReaction.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs) | Rastreamento anatômico de membros (`BodyParts`), impacto em braços e controle de tempo de stun por concussão. |
| | [`BodyPartStatus.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Medical/BodyPartStatus.cs) | Normalização de HP por membro e classificação de severidade (`EInjurySeverity`: None, Injury, Heavy, Destroyed). |
| | [`BodyPartHitEffectClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs) | Mapeamento de membros atingidos para reações corporais (`EHitReaction`: Head, Center, Arms, Legs). |
| | [`BotHitByEnemyClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs) | Identificação do agressor balístico recente para reorientação imediata de prioridade de ameaça. |
| | [`EInjurySeverity.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Medical/EInjurySeverity.cs) | Enum de estados de integridade anatômica dos membros. |
| | `BotOwnerActivatePatch` em [`GenericPatches.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/GenericPatches.cs#L246-L277) | **Supressão de Cheats Nativos da BSG**: remove analgésico permanente (`DoPainKiller`) e regeneração mágica (`DoScavRegeneration`). |
| | `SetInHands_Meds_Patch1/2` em [`GenericPatches.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/GenericPatches.cs#L144-L210) | Interceptação de itens médicos em mãos; disparo de som acústico de cirurgia (`Surgery`) vs cura simples (`Heal`). |
| **Portas e Navegação Física** | [`DoorOpener.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Doors/DoorOpener.cs) | Detecção por Voxel a 0.5s, raycasts esféricos, supressão de colisão sólida (`IgnoreInteractionCollision`) e chute (`Breach`). |
| | [`DoorData.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Doors/DoorData.cs) | Estrutura de dados com distâncias ao quadrado (3m) e intervalos de interação com folhas de portas. |
| | [`DoorSettings.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Preset/GlobalSettings/Categories/General/DoorSettings.cs) | Opções de portas: `NoDoorAnimations` (ignorado em Fika), `InvertDoors` (abertura para frente) e `DisableAllDoors`. |
| | `CanBeSnappedPatch` em [`MovementPatches.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/MovementPatches.cs#L105-L118) | **Supressão de Snap de Maçaneta**: força `Player.CanBeSnapped = false` para impedir teletransporte para o puxador da porta. |
| **Inércia e Dinâmica Física** | [`BotWeightManagement.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/BotWeightManagement.cs) | Ativação de inércia real (`EncumberDisabled = false`) e injeção do delegate `TotalWeight` somando peso real de equipamentos. |
| | `EncumberedPatch` em [`MovementPatches.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/MovementPatches.cs#L250-L301) | Injeção de inércia por nível de Força (`Skills.Strength.SummaryLevel`) e elevação de limites de sobrepeso para 9.000 kg. |
| | `MovementContextIsAIPatch` em [`MovementPatches.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/MovementPatches.cs#L87-L100) | Força `MovementContext.IsAI = false` para que os bots utilizem o mesmo motor de física e inércia dos players humanos. |
| | [`BotBackpackDropClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/BotBackpackDropClass.cs) | Mecânica abandonada de descarte de mochila em combate (`return false`), devido à incapacidade da IA de recuperar o item. |
| **Desatolamento Furtivo** | [`SAINBotUnstuckClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/SAINBotUnstuckClass.cs) | Detecção de estagnação ($<0.1\text{m}$), salto automático (`TryVault`) e teletransporte com trava de imersão humana ($100\text{m}$). |
| | [`MoveSettings.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs) | Frequência de checagem ($0.5\text{s}$), thresholds de tempo (0.5s vault, 1.0s jump, 3.0s recalc) e ângulo de quina ($25^\circ$). |
| **Pesquisa e Extração de Raid** | [`ExtractFinderComponent.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Components/ExtractFinderComponent.cs) | Monitoramento de exfils a cada 10s, aguardando `NavMeshObstacles` de portas trancadas do mod Waypoints. |
| | [`ExtractPositionFinder.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/ExtractPositionFinder.cs) | Geração de malha 3D adaptativa (até 25 pontos) dentro de `BoxCollider` de exfil, teste de rota remota (75m) e penalidade de cota. |
| | [`BotExtractManager.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/BotManager/BotExtractManager.cs) | Central de exfiltração: filtro de pontos indisponíveis, gestão de carro V-Ex (+0.2s) e espalhamento de esquadrão (2m). |
| | [`ExtractLayer.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Extract/ExtractLayer.cs) | Camada BigBrain de extração com 4 pilares: Tempo de Raid, Ferimento Crítico, Carga de Loot e Invocação Externa. |
| | [`ExtractAction.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Extract/ExtractAction.cs) | Marcha com sprint urgente (`High`), agachamento na zona de exfil (`SetTargetPose(0)`), timer de saída e despawn seguro. |
| | [`SAINExtract.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Memory/SAINExtract.cs) | Estrutura de memória individual do bot com ponto alocado, razão e status (`EExtractStatus`). |
| | [`LootingBotsInterop.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Extract/LootingBotsInterop.cs)<br>[`SAINLootingBotsIntegration.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Extract/SAINLootingBotsIntegration.cs) | Integração reflexiva com LootingBots: consulta de inventário cheio e patrimônio líquido com gatilho de fortuna (1.5M rublos). |

---

## 2. Sistema Médico, Triagem e Remoção de Cheats Nativos

O sistema de suporte à vida do SAIN atua simultaneamente em duas frentes: **remover os facilitadores irrealistas que a BSG injeta nos bots** e **dotar a IA de um processo clínico racional de triagem sob combate**.

```
                         [ Spawn / Ativação do Bot ]
                                      │
                                      ▼
                        BotOwnerActivatePatch (SAIN)
               ┌──────────────────────┴──────────────────────┐
               ▼                                             ▼
       DoPainKiller() = BLOQUEADO             DoScavRegeneration() = BLOQUEADO
    (Bot sente dor real e treme)            (Sem cura passiva mágica por minuto)
                                      │
                                      ▼
                         [ Dano Balístico Recebido ]
                                      │
                                      ▼
                         SAINBotMedicalClass.GetHit()
               ┌──────────────────────┴──────────────────────┐
               ▼                                             ▼
     AimHitEffectClass                             SelectItemToUse()
  (Deflexão Vetorial de Mira)                       (Ordem de Sobrevivência)
  - Baseline: 50 dano                                1º: HeavyBleeding (Torniquete)
  - Clamping: 0.2x a 3.0x                           2º: LightBleeding (Curativo)
  - Vector Offset 3D                                 3º: Pain (Analgésico/Morfina)
```

### 2.1 Supressão de Cheats Nativos da BSG (`BotOwnerActivatePatch`)

No EFT vanilla, bots avançados e chefes (Reshala, Kaban, Glukhar, etc.) recebem privilégios artificiais no método `BotOwner.method_11`:
1. `ActiveHealthController.DoPainKiller()`: Aplica analgésico infinito — o bot nunca sofre perda de velocidade por perna quebrada nem tremor de mira por braço estourado.
2. `ActiveHealthController.DoScavRegeneration(...)`: Regenera continuamente dezenas de pontos de vida por minuto de forma mágica.

O patch [`BotOwnerActivatePatch`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/GenericPatches.cs#L246-L277) do SAIN **suprime ambos os métodos**, executando exclusivamente `DisableMetabolism()`:
```csharp
[PatchPrefix]
public static bool PatchPrefix(BotOwner __instance)
{
    if (SAINEnableClass.IsSAINDisabledForBot(__instance))
        return true;

    // Remove DoPainKiller() e DoScavRegeneration() nativos da BSG
    __instance.GetPlayer.HealthController.DisableMetabolism();
    return false; // Ignora o método original da BSG
}
```
Com isso, **os bots do SAIN são forçados a sentir dor física real** e dependem estritamente dos medicamentos presentes em seu inventário físico.

### 2.2 Inventário Amortizado e Triagem de Emergência

Para não gerar sobrecarga de CPU varrendo contêineres a cada frame, [`SAINBotMedicalClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs#L36-L46) utiliza um cache amortizado de **30 segundos** (`_fullRefreshFreq = 30f`), acionado também pelo término de uma aplicação prévia (`OnEndApply`):
- Slots pesquisados: `EquipmentSlot.Pockets`, `EquipmentSlot.TacticalVest`, `EquipmentSlot.Backpack` e `EquipmentSlot.SecuredContainer`.
- O método nativo `GetAcceptableItemsNonAlloc` armazena os remédios na lista `_availableHealingItems`.

A seleção de medicamentos em [`SelectItemToUse()`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs#L77-L109) segue a ordem estrita de risco de vida:
1. **Hemorragia Grave (`HeavyBleedEffect`)**: Prioridade número 1. Consome HP em ritmo terminal. Despacha itens que tratam `EDamageEffectType.HeavyBleeding` (ex: Calok-B, torniquete Esmarch/CAT).
2. **Hemorragia Leve (`LightBleedEffect`)**: Prioridade número 2. Despacha curativos (Aseptic bandage, Army bandage).
3. **Dor e Fraturas (`PainEffect`)**: Prioridade número 3. Despacha analgésicos orais ou injetores (Ibuprofen, Vaseline, Morfina).

Ao autorizar o uso, o SAIN bypassa a árvore de comportamento padrão do EFT e executa diretamente o método obfuscado do cliente:
```csharp
BotOwner.Medecine.FirstAid.CurUsingMeds = item;
BotOwner.Medecine.FirstAid.Nullable_0 = EBodyPart.Chest;
BotOwner.Medecine.FirstAid.method_3();
```

### 2.3 Perturbação Balística de Mira (`AimHitEffectClass`)

Para que os bots reajam fisicamente ao serem alvejados, [`AimHitEffectClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Medical/AimHitEffectClass.cs) calcula o deslocamento vetorial da arma com base em [`HitEffectSettings.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Preset/GlobalSettings/Categories/HitEffectSettings.cs):

1. **Cálculo do Modificador de Dano**:
   $$\text{Mod}_{\text{raw}} = \frac{\text{Damage}}{\text{DAMAGE\_RECEIVED\_BASELINE} \, (50.0)}$$
   $$\text{Mod}_{\text{clamped}} = \text{Clamp}(\text{Mod}_{\text{raw}}, \, 0.2, \, 3.0) \cdot \text{DAMAGE\_MANUAL\_MODIFIER}$$
   *(Se um efeito de dano já estiver ativo, o novo impacto sofre atenuação de 50%: $\text{Mod} \leftarrow \text{Mod} \times 0.5$).*

2. **Direção do Coice de Impacto**:
   - Se `USE_HIT_POINT_DIRECTION == true`: calcula o vetor entre o ponto de impacto real da bala no colisor e o centro do tronco do bot:
     $$\vec{V}_{\text{offset}} = \vec{P}_{\text{impact}} - \vec{P}_{\text{center}}$$
     $$\vec{D}_{\text{reaction}} = \text{Normalize}(\vec{V}_{\text{offset}}) \cdot 0.5\text{m} \cdot \begin{pmatrix} 1.0 \\ 0.5 \\ 1.0 \end{pmatrix}$$
     O vetor resultante é somado à perturbação ativa: $\vec{A}_{\text{vector}} \leftarrow \vec{A}_{\text{vector}} + (\vec{D}_{\text{reaction}} \cdot \text{Mod})$.
   - Se `USE_HIT_POINT_DIRECTION == false`: sorteia um ângulo estocástico entre $7^\circ$ (`DAMAGE_BASE_MIN_ANGLE`) e $10^\circ$ (`DAMAGE_BASE_MAX_ANGLE`), multiplicado por $\text{Mod}$.

3. **Decaimento Temporal**:
   $$\text{Duration} = \text{BASE\_HIT\_AFFECTION\_DELAY\_SEC} \cdot \text{Clamp}(\text{Mod}, 0.0, 1.5) \cdot \text{Random}(0.8, 1.2)$$
   A cada frame, `decayAffect()` atenua a força do desvio até zerar, restaurando a linha de visada da arma.

### 2.4 Interceptação de Sons de Medicamentos em Mãos

Os patches `SetInHands_Meds_Patch1` e `SetInHands_Meds_Patch2` em [`GenericPatches.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/GenericPatches.cs#L144-L210) interceptam o método nativo `Player.SetInHands`. Se o item for um medicamento:
- Se afetar `EDamageEffectType.DestroyedPart` (CMS ou Surv12), emite evento acústico global de **`SAINSoundType.Surgery`** com raio de audição `BaseSoundRange_Surgery`.
- Se for cura comum, emite evento de **`SAINSoundType.Heal`** com raio `BaseSoundRange_Healing`.
- Invoca `Helpers.SetItemEquiped(__instance, meds)` para que os bots próximos saibam se o adversário está com uma arma ou vulnerável com um kit na mão.

---

## 3. Cirurgia Tática em Cobertura e Fail-Safes de Combate

Reparar um membro destruído (HP zero) com CMS/Surv12 impõe uma animação imobilizante de até 16 segundos. O SAIN impede que bots entrem em cirurgia de forma suicida.

```
       [ Bot com Membro Destruído (HP = 0) e Possui Kit CMS/Surv12 ]
                                     │
                                     ▼
                      CheckAreaClearForSurgery()
     ┌───────────────────────────────┴───────────────────────────────┐
     ▼                                                               ▼
Condições NÃO Atendidas                                   Todas as 4 Condições Satisfeitas
- Sangrando; OU                                          1. Sem Sangramento Ativo
- Inimigo Visível; OU                                    2. 0 Inimigos no Campo de Visão
- Inimigo Visto/Ouvido < 60s; OU                         3. 60s sem Inimigos Vistos/Ouvidos
- Inimigo no NavMesh < 80m                               4. Distância NavMesh de TODOS > 80m
     │                                                               │
     ▼                                                               ▼
Permanece em Combate /                                   Inicia DoSurgeryAction
Busca Abrigo Seguro                                     - Deita em Cobertura (Prone)
                                                        - Aplica Kit Cirúrgico
                                                                     │
                                         ┌───────────────────────────┴───────────────────────────┐
                                         ▼                                                       ▼
                             Inimigo Quebra Condições                                   Passaram-se > 30s
                             - Aborta a 0ms                                             - Aciona Fail-Safe
                             - Levanta Imediatamente (Pose: 1)                          - RestoreFullHealth()
                             - Cancela Cura (TryCancelHeal)                             - Reseta Decisões
                             - DogFightMove Imediato!
```

### 3.1 As 4 Garantias de Segurança (`BotSurgery.cs`)

Em [`BotSurgery.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Medical/BotSurgery.cs#L36-L82), o bot só recebe autorização para operar se **todas as 4 condições forem estritamente verdadeiras**:
1. `FirstAid.IsBleeding == false`: O bot não pode estar sangrando (estancar sangue tem precedência).
2. `enemy.IsVisible == false`: Nenhum inimigo no campo de visão.
3. `enemy.TimeSinceSeen \ge 60\text{s}` e `enemy.TimeSinceLastKnownUpdated \ge 60\text{s}`: Nenhum inimigo visto ou ouvido no último minuto.
4. `enemy.Path.PathLength \ge 80.0\text{m}`: O comprimento do caminho no NavMesh de qualquer inimigo conhecido até a cobertura do bot deve ser **superior a 80 metros**.

### 3.2 Execução, Prone e Aborto Emergencial a 0ms (`DoSurgeryAction.cs`)

Durante a execução da cirurgia em [`DoSurgeryAction.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Combat/Solo/Cover/DoSurgeryAction.cs):
- **Ocultação em Prone**: O bot deita-se na cobertura (`bot.Cover.TrySetProneConditional(bot.GoalEnemy)`) e anula sua velocidade (`SetTargetMoveSpeed(0f)`).
- **Aborto a 0ms**: Se a área deixar de ser segura (um inimigo se aproximar a $<80\text{m}$ ou fizer contato visual):
  1. Força a postura de pé: `bot.Mover.SetTargetPose(1)`.
  2. Cancela a animação cirúrgica: `bot.Medical.TryCancelHeal()`.
  3. Despacha o bot para o combate corporal de desespero: `bot.Mover.DogFight.DogFightMove(false, bot.GoalEnemy)`.
- **Fail-Safe contra Bugs da BSG**: Se o bot permanecer na ação de cirurgia por mais de 30 segundos (`_actionStartedTime + 30f < Time.time`), o SAIN assume que a máquina de estados do EFT congelou, chama `RestoreFullHealth()` e reseta as decisões do bot para impedir que ele fique paralisado para sempre.
- **Restauração ao Parar**: No método `Stop()`, o SAIN itera sobre `SurgeryParts` (`LeftArm`, `RightArm`, `LeftLeg`, `RightLeg`, `Stomach`) e chama `RestoreBodyPart(part, 1f)` para assegurar que membros tratados não permaneçam com 0 HP caso a animação tenha sido interrompida no último milissegundo.

---

## 4. Física de Portas, Supressão de Colisão e Snap

Portas em Escape From Tarkov são fontes frequentes de desastres para bots: os colisores sólidos da folha em rotação colidem contra a cápsula do bot, empurrando-o para fora da malha do NavMesh ou travando seu ciclo de movimentação.

### 4.1 Indexação Espacial por Voxel e Raycast Esférico Duplo

Em vez de varrer a lista global de portas, [`DoorOpener.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Doors/DoorOpener.cs#L127-L166) atrela a busca ao **Voxel de NavMesh** (`BotOwner.VoxelesPersonalData.CurVoxel`) a cada 0.5s:
- As conexões de porta do voxel (`CurrentVoxel.DoorLinks`) são armazenadas em `_allDoors`.
- Para validar a quina da rota, projeta um raio a partir da posição do bot $+1\text{m}$ na direção da próxima curva, disparando dois `SphereCast` com **raio de 0.15m e alcance de 1.5 metros**:
  1. `Physics.SphereCast(..., 0.15f, out hit, 1.5f, LayerMaskClass.PlayerStaticDoorMask)`
  2. `Physics.SphereCast(..., 0.15f, out hit, 1.5f, LayerMaskClass.DoorLayer)`
  3. Se nenhum colisor for atingido, executa fallback iterando nas portas a menos de 3m via `doorCollider.Raycast(ray, out hit, 1.5f)`.

### 4.2 Desativação da Colisão Física (`IgnoreInteractionCollision`)

Para que o bot passe livremente pela abertura sem que a madeira da porta o empurre, o SAIN aplica um hack direto no motor de física em [`DoorOpener.TryInteractWithDoor()`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/Doors/DoorOpener.cs#L43-L49):
```csharp
var collider = data.Door?.Collider;
if (collider != null && Bot.Player?.MovementContext != null)
{
    Bot.Player.MovementContext.IgnoreInteractionCollision(collider, true);
}
```
Isso desativa o contato físico entre a cápsula do bot e a porta. Ao término do movimento ou no `Dispose()`, o SAIN executa `Clear()`, restaurando a colisão sólida: `IgnoreInteractionCollision(collider, false)`.

### 4.3 Supressão do Snap de Maçaneta (`CanBeSnappedPatch`)

No EFT padrão, ao interagir com uma porta, o motor do jogo executa um "snap" (teletransporte instantâneo do jogador ou bot para alinhar a mão com a maçaneta). O patch [`CanBeSnappedPatch`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/MovementPatches.cs#L105-L118) intercepta a propriedade `Player.CanBeSnapped`:
```csharp
[PatchPrefix]
public static bool Patch(ref bool __result)
{
    __result = false;
    return false;
}
```
Isso remove completamente os teletransportes de snap na maçaneta, mantendo a locomoção orgânica e contínua.

### 4.4 Portas de Puxar vs Empurrar e Arrombamento (`Breach`)

- **Portas de Puxar (`IsDoorPullOpen`)**: Se o produto escalar entre o vetor de abertura da folha e a posição relativa do bot for positivo ($\vec{D}_{\text{open}} \cdot \vec{D}_{\text{bot}} > 0$), a porta abre em direção ao bot. O SAIN eleva o temporizador de interação para **1.25 segundos** (contra 1.0s nas de empurrar), concedendo tempo para o bot recuar e não ficar preso atrás do batente.
- **Chute Dinâmico (`ShallKickOpen`)**: Despacha para o método nativo de arrombamento `Player.vmethod_0(data.Door, gstruct.Value, null)` se:
  1. Personalidade for agressiva com `KickOpenAllDoors == true` (`GigaChad` e `Wreckless`).
  2. O bot estiver sob fogo: `BotOwner.Memory.IsUnderFire == true`.
  3. O inimigo foi avistado há menos de 3 segundos (ou 5 segundos com linha de visão direta).
- **Opções de Configuração em [`DoorSettings.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Preset/GlobalSettings/Categories/General/DoorSettings.cs)**:
  - `NoDoorAnimations = true`: Abre portas instantaneamente sem travar a IA em animação (desativado automaticamente quando FIKA está ativo para evitar desync de coop).
  - `InvertDoors = true`: Força a folha a sempre abrir empurrando para a frente.
  - `DisableAllDoors = false`: Opção de emergência que remove todas as portas interativas do mapa.

---

## 5. Inércia Corporal, Força Muscular e o Dilema da Mochila

### 5.1 Inércia Real por Nível de Força (`EncumberedPatch` e `BotWeightManagement`)

Por padrão, a BSG desativa a inércia e o sobrepeso dos bots para simplificar o pathfinding. O SAIN reativa a inércia humana completa:

1. **Equiparação ao Player (`MovementContextIsAIPatch`)**:
   Em [`MovementPatches.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/MovementPatches.cs#L87-L100), força `MovementContext.IsAI = false`, fazendo o motor de física calcular inércia, inclinação e atrito idênticos aos de um operador humano.
2. **Ativação da Inércia Corporal**:
   Em [`BotWeightManagement.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/BotWeightManagement.cs#L23-L25), ativa `Player.Physical.EncumberDisabled = false` e injeta no delegate `TotalWeight` o cálculo da massa real de todos os 11 slots (`Backpack`, `TacticalVest`, `ArmorVest`, `Headwear`, armas primárias, secundárias, bolsos, etc.).
3. **Injeção de Limites Físicos de Força (`EncumberedPatch`)**:
   Em [`MovementPatches.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Patches/MovementPatches.cs#L250-L301), intercepta `BasePhysicalClass.UpdateWeightLimits`:
   - Aplica os limites reais de inércia escalonados pela habilidade de Força do bot:
     $$\vec{L}_{\text{inertia}} = \vec{L}_{\text{base}} + (\text{InertiaLimitsStep} \cdot \text{Skills.Strength.SummaryLevel})$$
   - **Bypass de Bloqueio de Sprint**: Para garantir que bots pesados não congelem sem conseguir correr, redefine os limites de penalidade de caminhada e corrida para **9.000 kg a 10.000 kg**:
     ```csharp
     __instance.WalkOverweightLimits.Set(9000f, 10000f);
     __instance.SprintOverweightLimits.Set(9000f, 10000f);
     ```
     Assim, o bot sofre a aceleração lenta e a frenagem pesada da inércia física, mas não é proibido de correr.

> [!WARNING]
> **Anti-Pattern de Estado no `BotWeightManagement`:**
> No método `GetBotTotalWeight()`, a lista `_slots` é esvaziada através de `_slots.Clear()`. Se a física do Unity consultar o delegate mais de uma vez no mesmo frame sem que `GetSlots()` tenha sido reinvocado, o peso retornado será **0.0 kg**, causando flutuações bizarras de inércia na IA.

### 5.2 O Descarte de Mochila em Combate (`BotBackpackDropClass`)

A classe [`BotBackpackDropClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/BotBackpackDropClass.cs) tentava implementar o descarte tático de mochila pesada ao iniciar tiroteios (`Player.DropBackpack()`).

**Por que a funcionalidade foi desativada permanentemente (`return false`):**
1. **Perda de Referência Vetorial**: Em combates móveis que se estendiam por mais de 50 metros, a IA não conseguia rastrear as coordenadas da mochila deixada para trás.
2. **Inexistência de Rotina de Reaquisição**: O método `RetreiveBackpack()` retorna permanentemente `false` porque o EFT não expõe rotinas seguras para que a IA recolha uma mochila do chão sem travar os slots do inventário.
3. **Quebra Econômica da Partida**: Jogadores humanos que matavam bots longe do local de início do combate encontravam os bots sem mochila, perdendo todo o loot gerado.

---

## 6. Sistema de Desatolamento Furtivo (Unstuck) e Transposição

Bots que colidem com obstáculos fora da malha do NavMesh (móveis, batentes, lixeiras, cercas) acionam a máquina de desatolamento de [`SAINBotUnstuckClass.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/Bot/SAINBotUnstuckClass.cs) e [`MoveSettings.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs).

```
                     [ Checagem a cada 0.5s (CheckPositionTimer) ]
                                          │
                                          ▼
                         Deslocamento < 0.1m em 0.5s?
                ┌─────────────────────────┴─────────────────────────┐
                ▼ Não                                               ▼ Sim
         Operação Normal                                  Acumula TimeSpentNotMoving
                                                                    │
                                          ┌─────────────────────────┼─────────────────────────┐
                                          ▼ (t >= 0.5s)             ▼ (t >= 1.0s)             ▼ (t >= 3.0s)
                                      TryAutoVault              Pulo (Jump)               RecalcPath
                                      (Transposição)            (Descolamento)            (Nova Rota)
                                          │
                                          ▼
                               Ainda Travado no Caminho?
                                          │
                                          ▼
                                  CheckIfTeleport()
                                          │
                        ┌─────────────────┴─────────────────┐
                        ▼                                   ▼
          HUMANO A < 100m EUCLIDIANO            NENHUM HUMANO PRÓXIMO
          OU < 125m POR NAVMESH               (Invisibilidade Acústica e Visual)
                        │                                   │
                        ▼                                   ▼
              TELETRANSPORTE ABORTADO             TELETRANSPORTE EXECUTADO
             (Preserva Imersão 100%)              (Move +0.25m na Quina Livre)
```

### 6.1 Frequência, Escalonamento de Ações e Ângulo de Quina

Configurado em [`MoveSettings.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Preset/GlobalSettings/Categories/MoveSettings.cs#L56-L112):
- **Detecção**: A cada **0.5 segundos**, se a distância percorrida for $< 0.1\text{m}$ (ou $< 0.5\text{m}^2$ em sprint), a IA entra em estado de estagnação (`TimeStartedChangingPosition`).
- **Nível 1 (0.5s de estagnação)**: `BOT_NOMOVE_TRYVAULT_TIME = 0.5f`. Se o vetor de olhar estiver alinhado à direção do próximo ponto ($\vec{D}_{\text{look}} \cdot \vec{D}_{\text{target}} > 0.85$), força a animação de vaulting/escalada (`TryAutoVault`).
- **Nível 2 (1.0s de estagnação)**: `BOT_NOMOVE_TRYJUMP_TIME = 1.0f`. O bot tenta saltar fisicamente (`Jump`).
- **Nível 3 (3.0s de estagnação)**: `BOT_NOMOVE_RECALC_TIME = 3.0f`. Cancela a rota atual e força o recálculo do caminho (`BotOwner.Mover.RecalcWay()`).
- **Controle de Curva em Sprint (`BotSprintCurrentCornerAngleMax = 25f`)**: Ao aproximar-se de uma curva cujo ângulo com a próxima quina seja $> 25^\circ$, o bot **pausa o sprint** para virar o corpo sem derrapar contra as paredes.

### 6.2 A Cerca de Proteção de Imersão Humana no Teletransporte

Se todas as tentativas físicas falharem e o bot continuar preso, o método `CheckIfTeleport()` avalia o teletransporte com cooldown de 3 segundos (`teleportTimer = Time.time + 3f`):

1. **Exceção Permanente**: Snipers de telhado (`WildSpawnType.marksman`) e atiradores do blindado BTR (`WildSpawnType.shooterBTR`) nunca são teletransportados (`DontUnstuckTheseTypes`).
2. **Barreira Euclidiana de 100 Metros**:
   Varrida a lista de todos os jogadores humanos vivos (`AllAlivePlayersList`). Se qualquer humano estiver a uma distância linear menor que **100 metros**, o teletransporte é **cancelado imediatamente**:
   $$\|\vec{P}_{\text{humano}} - \vec{P}_{\text{bot}}\| < 100.0\text{m} \implies \text{Bloqueado}$$
3. **Barreira Topológica de NavMesh de 125 Metros**:
   Se a distância estiver entre 100m e 300m, o SAIN calcula o caminho real de NavMesh (`CalcPath`). Se a extensão do caminho até o humano for menor que **125 metros** ($100\text{m} \times 1.25$), o teletransporte é **bloqueado** para evitar que passos ou ruídos de equipamento sejam ouvidos através de salas contíguas.
4. **Execução Furtiva**:
   Se nenhum humano estiver no alcance visual ou acústico, o bot é movido $+0.25\text{m}$ verticalmente sobre a próxima quina válida da rota:
   $$\vec{P}_{\text{bot}} = \vec{P}_{\text{corner}} + 0.25\hat{k}$$
   e tem seu caminho recalculado de forma imperceptível para os jogadores.

---

## 7. Arquitetura de Extração de Raid e Busca Topológica de Exfils

O sistema de saída da partida é gerenciado por uma arquitetura em quatro camadas: o detector espacial [`ExtractFinderComponent.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Components/ExtractFinderComponent.cs), a busca volumétrica [`ExtractPositionFinder.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/ExtractPositionFinder.cs), a central de esquadrão [`BotExtractManager.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/BotManager/BotExtractManager.cs) e a camada de ação [`ExtractLayer.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Extract/ExtractLayer.cs) / [`ExtractAction.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Extract/ExtractAction.cs).

### 7.1 Busca Topológica Tridimensional (`ExtractPositionFinder.cs`)

Em muitos mapas do Tarkov, os volumes de extração da BSG (`BoxCollider`) não possuem geometria de NavMesh em seu interior ou estão suspensos no ar (ex: saída do duto de ventilação do Labs). O SAIN soluciona isso com um algoritmo de busca volumétrica:

```
                  [ BoxCollider Privado do ExfiltrationPoint ]
                                       │
                                       ▼
                       GetColliderTestPoints(searchRadius)
         (Gera malha 3D adaptativa: density 1.0 -> 0.1, máx 25 pontos)
                                       │
                                       ▼
                   GetColliderTestPointsOnNavMesh(radius + 0.75m)
                 (Projeta pontos da malha 3D contra o NavMesh)
                                       │
                                       ▼
                     Ordenação por Proximidade do Centro
                 (Central mais próximo -> Extremidades -> Stack)
                                       │
                                       ▼
                         FindPathEndPoints(ExtractPosition)
        (Pega Spawn Points do mapa com distância >= 75m entre si e
         penalidade por desnível vertical: elevationPenalty = dy * 2)
                                       │
                                       ▼
                    DoesCompletePathExist(spawnPoint, exfilPoint)
               ┌───────────────────────┴───────────────────────┐
               ▼ Sim                                           ▼ Não
        ValidPathFound = true                         Aguarda 1 frame (yield)
      Grava Posição de Exfil                          e testa próximo ponto
```

- **Aguardando o Waypoints**: No método `ManualUpdate` de `ExtractFinderComponent`, a busca aguarda alguns frames para que o mod **Waypoints adicione os `NavMeshObstacles` às portas trancadas**, impedindo que a IA escolha extrações cujo caminho passe por portas com chaves que ela não possui.
- **Malha Volumétrica 3D**: Cria até 25 pontos de teste distribuídos no volume do colisor.
- **Penalidade de Elevação Vertical**: Ao selecionar spawn points remotos para validar a rota até a saída, aplica penalidade de altura: $\Delta H \times 2$. Isso impede que o teste selecione pontos em andares diferentes do mesmo prédio que exigiriam escadas inacessíveis.

### 7.2 Os 4 Pilares de Decisão e Valores de Patrimônio

Em [`ExtractLayer.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Extract/ExtractLayer.cs) e [`LootingBotsSettings.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Preset/GlobalSettings/Categories/General/LootingBotsSettings.cs):

| Gatilho | Condição Determinística | Comportamento e Limiares Financeiros |
| :--- | :--- | :--- |
| **Tempo de Raid (`Time`)** | $\text{Percentual Restante} \le \text{PercentageBeforeExtract}$<br>*(Anulado se QuestingBots estiver ativo)* | Inicia marcha de fuga se não houver inimigo ativo ou se faltar menos de 120 segundos para MIA. |
| **Ferimento Crítico (`Injured`)** | `Health.Dying == true` **E** sem itens de cura | Grita `NeedMedkit` para o esquadrão; se passar 30s sem ver inimigo, grita `OnYourOwn` e foge. |
| **Carga de Loot (`Loot`)** | Inventário cheio **E** Patrimônio $\ge \text{MinLootVal}$ (via `LootingBotsInterop`) | • **PMC**: 500.000 rublos $\times \text{Random}(0.75, 1.25)$ (375k a 625k).<br>• **Scav**: 200.000 rublos (150k a 250k).<br>• **Outros**: 350.000 rublos.<br>• **Gatilho de Fortuna Excepcional (`MinLootValException`)**: Se o valor for $\ge \mathbf{1.500.000}$ **rublos**, o bot **extrai imediatamente mesmo com espaço sobrando no inventário**! |
| **Ordem Externa (`External`)** | `Bot.Info.ForceExtract == true` | Forçado por chamadas de API externas (Fika em coop, comandos ou eventos de mod). |

### 7.3 Veículos Compartilhados (V-Ex) e Espalhamento de Esquadrão

- **Extrações com Carro (`SharedTimer`)**: Em [`BotExtractManager.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Classes/BotManager/BotExtractManager.cs#L92-L99), o SAIN simula o pagamento chamando `exfil.OnItemTransferred(Bot.Player)` e adiciona uma margem de segurança de **+0.2 segundos** ao tempo de partida (`exfilTime += 0.2f`). Isso garante que a IA não seja despawnada antes do carro partir, o que cancelaria o veículo para os demais jogadores.
- **Espalhamento Estocástico de Esquadrão**: O líder do grupo sorteia o exfil e o propaga aos companheiros. Para que os bots não colidam no mesmo ponto de parada, cada subordinado recebe um deslocamento radial de **2 metros** no plano horizontal:
  $$\vec{P}_{\text{membro}} = \vec{P}_{\text{lider}} + (\text{Random.onUnitSphere} \cdot 2.0\text{m}) \quad (\text{com } y = 0)$$

### 7.4 Despawn Seguro e Supressão de Fantasmas de Visão

Ao alcançar a área de extração ($<6\text{m}$ em [`ExtractAction.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/SAIN/modded/SAIN/Layers/Extract/ExtractAction.cs#L72-L98)):
- O bot se agacha (`SetTargetPose(0f)`), cessa a locomoção (`SetTargetMoveSpeed(0f)`) e emite a voiceline de rádio `EPhraseTrigger.ExitLocated`.
- Ao zerar a contagem regressiva, executa:
  ```csharp
  if (BotOwner.GetPlayer.HealthController is ActiveHealthController healthController)
  {
      healthController.IsAlive = false;
  }
  BotOwner.LeaveData.RemoveFromMap();
  ```
  Setar `IsAlive = false` manualmente antes de remover o bot do mapa é um ajuste de robustez do SAIN para limpar os registros de `EnemyInfo` na memória dos outros bots, impedindo que IAs vivas continuem atirando na posição onde o bot acabou de extrair.

---

## 8. Diagnóstico Consolidado de Gargalos e Anti-Patterns

A auditoria da Parte 6 revela os seguintes anti-patterns e gargalos na arquitetura do SAIN:

| Componente | Anti-Pattern / Gargalo Identificado | Impacto no Desempenho e Gameplay |
| :--- | :--- | :--- |
| **`DoorOpener.cs`** | Polling síncrono por Voxel e dois `SphereCast` a cada 0.5s na Main Thread para todos os bots. | Queda sensível de FPS em locais com alta densidade de portas (Dorms da Customs, Resort de Shoreline). |
| **`DoorOpener.cs`** | Desativação de colisão física via `IgnoreInteractionCollision(collider, true)`. | Efeito visual de "bot atravessando a porta fechada" caso a animação do jogo atrase ou o colisor demore a responder. |
| **`BotWeightManagement.cs`** | `_slots.Clear()` prematuro no delegate de massa corporal. | Zera a inércia do bot caso a propriedade de peso seja chamada mais de uma vez no mesmo frame pelo motor físico do EFT. |
| **`SAINBotUnstuckClass.cs`** | `CalcPath` e iteração síncrona sobre todos os players vivos dentro de corrotina com alocação no Heap. | Picos de frame time (*stutter*) durante situações de bots travados em quinas. |
| **`DoSurgeryAction.cs`** | Uso de `RestoreFullHealth()` como fail-safe arbitrário de 30 segundos. | Cura mágica instantânea de 100% do HP do bot caso o sistema nativo da BSG trave a animação de cura. |
| **`ExtractPositionFinder.cs`** | Geração e teste de malha 3D de até 25 pontos com ordenação LINQ (`OrderBy`) na thread principal. | Micro-travamento perceptível a cada 10 segundos quando o componente atualiza os pontos de extração. |

---

## 9. Diretrizes Arquiteturais para o TRL-Cortex

Para superar as limitações do SAIN e garantir a conformidade com a **Regra de Ouro da Proteção de FPS** ($\le 1.0\text{ms}$ de CPU), o **TRL-Cortex** implementará:

1. **Portas como Off-Mesh Links Nativos com Reserva por Token**:
   - Eliminar raycasts contínuos e desativação de colisores físicos. O TRL-Cortex tratará portas como nós dinâmicos integrados ao NavMesh; o Squad Coordinator concederá um **DoorToken** para que apenas um bot opere e atravesse a porta por vez, com abertura fluida e sem colisão mútua.
2. **Medicina Conduzida por Eventos e Zero Alocação**:
   - Eliminar a varredura periódica de inventário a cada 30s. A triagem será atualizada exclusivamente através do evento `OnDamageReceived` utilizando buffers estáticos pré-alocados de itens médicos.
3. **Desatolamento Físico Vetorial (Zero Teleport)**:
   - Eliminar teletransportes mágicos. O TRL-Cortex aplicará micro-impulsos angulares baseados na normal da colisão e reprojeção de vértices no NavMesh, mantendo a consistência visual mesmo na presença de jogadores humanos.
4. **Extração Tática Militar por Esquadrão (*Squad-First Extraction*)**:
   - A extração não será uma fuga individual e desordenada baseada em tempo de raid. O esquadrão avaliará de forma colegiada o estado de munição, baixas sofridas e conclusão de objetivos antes de iniciar uma marcha coordenada de retirada com formação tática e cobertura mútua até a exfiltração.

---

> 🏁 **Conclusão Definitiva da Engenharia Reversa do SAIN**: Com a revisão exaustiva desta Parte 6, o mapeamento arquitetural do SAIN (Partes 1 a 6) está **100% concluído**, municiando o desenvolvimento do **TRL-Cortex** com dados técnicos profundos para sua especificação no backlog oficial (`backlog/001-arquitetura-cortex/`).
