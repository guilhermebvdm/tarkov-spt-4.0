---
title: TRL-Mobility — Reanálise das partes de corpo do TRL-StancesAndMobility
date: 2026-12-14
status: 🔵 Em andamento (aguarda revisão do Guilherme)
authors: [Guilherme, Claude]
---

# Reanálise das partes de corpo do TRL-StancesAndMobility

## 1. Resumo

O TRL-Mobility substitui a parte de **corpo** do TRL-StancesAndMobility (`mods/TRL-StancesAndMobility/modded/`, v2.29, SPT 4.0.13 / EFT 0.16.9): stamina, limites de velocidade, inércia, correr agachado, rastejar rápido e prender a respiração. A parte da **arma** vai para o TRL-WeaponHandling, em outra sessão.

Li cada arquivo de corpo e o histórico dos itens 001, 003, 005, 007, 011, 012, 018, 022, 024 e 025 do backlog dele. Os quatro achados que mudam o plano:

1. **A inércia de 3,0 não chega ao jogador local.** O `PhysicalInertiaPatch` mira `BasePhysicalClass.OnWeightUpdated`, mas o jogador local é um `PlayerPhysicalClass` (no FIKA, `FikaClientPhysical`, que herda dele), que sobrescreve o método **sem chamar a base** (`references/eft-decompiled/Assembly-CSharp/PlayerPhysicalClass.cs:951-990`). O patch só roda para os outros jogadores vistos no FIKA (`ObservedPlayer.CreatePhysical` cria um `BasePhysicalClass`, `references/fika-plugin/Fika.Core/Main/Players/ObservedPlayer.cs:417-419`). ⚠️ Conclusão por leitura de código; não medi em jogo. Consequência: a soma com o Weapon Inertia do BodyCamera, que a sessão anterior registrou, não acontece no jogador local hoje.
2. **Mesmo que o patch rodasse, ele saturaria.** `Inertia` é um número de 0 a 1 (`BasePhysicalClass.CalculateValue`, linha 953) e todo leitor usa `Mathf.Lerp`, que corta em 1. Multiplicar por 3 a 9 (slider 3,0 × curva de peso 1 a 3) leva quase qualquer carga ao máximo.
3. **Os multiplicadores de andar (0,9) e correr (0,8) valem para todo mundo**, bots e outros jogadores inclusive: os postfixes em `MovementContext.MaxSpeed` e `SprintSpeed` não filtram o jogador local (`Patches/MovementContextSpeedPatch.cs`).
4. **A stamina de braço não tem chave de desligar.** Com os multiplicadores em 1,0, o `StaminaController` não escreve nada, mas os dois patches que bloqueiam o cálculo do jogo continuam ativos: a stamina de braço fica **congelada**. Para a troca por partes, o StancesAndMobility precisa de uma chave nova (alteração nele, a combinar com você).

## 2. Termos criados nesta reanálise

**Fonte de postura**: de onde o Mobility lê a postura ativa (TRL-WeaponHandling, StancesAndMobility ou nenhuma).
**Contrato de postura**: a interface pública que o WeaponHandling expõe e o Mobility lê (§6).
**Patch de raid**: patch Harmony ligado ao entrar na raid e desligado ao sair, como o `SyncPatches` do BodyCamera (`mods/BodyCamera/modded-V2/Plugin.cs:563`).
**Filtro por referência**: comparar o objeto recebido pelo patch com o `MovementContext`/`Physical` do jogador local guardado no início da raid, em vez de buscar o jogador por reflection a cada chamada.
**Canal nativo de consumo**: `PlayerPhysicalClass.GClass773` + `AddConsumption`, o mecanismo do próprio jogo para gastar stamina, já usado pela sobretaxa do correr agachado.

## 3. Decisões pendentes

| ID | Pergunta | Recomendação |
|---|---|---|
| D1 | A stamina de braço (15 cenários: postura, mira, apoio, prender a respiração) fica no Mobility ou no WeaponHandling? | **Mobility.** É a regra de stamina; da arma ele só precisa ler a postura e o apoio passivo pelo contrato. Mira, mount nativo, prone e respiração o jogo já expõe. |
| D2 | Formato do contrato de postura (§6). | WeaponHandling publica uma classe estática com estado e evento; o Mobility se liga por reflection uma vez por raid. |
| D3 | O CustomClasses lê `CameraRotationMod.StaminaController.ExternalHandsDrainMult` por reflection (perks Steady Arms/Tireless Arms). Se a stamina de braço sai do StancesAndMobility, o CustomClasses precisa ler o nome novo. | Mobility expõe o mesmo gancho com nome próprio; o CustomClasses passa a procurar primeiro o Mobility e, sem ele, o nome antigo. Alteração no CustomClasses = outro mod, pede sua autorização. |
| D4 | Rastejar rápido (450 linhas, 12 rodadas de correção, 🟡 nunca validado no FIKA, pacote de rede próprio) entra na primeira versão? | **Não.** Fica num item posterior; a primeira versão nasce sem rede. |
| D5 | Andar/correr mais devagar e inércia valem só para o jogador local? Hoje andar e correr afetam bots também. | **Só o jogador local.** Velocidade de bot é assunto do Cortex. |
| D6 | Orçamento de custo por quadro do Mobility inteiro. | **0,05 ms/quadro** em raid, medido; zero fora da raid. O item 024 do StancesAndMobility mediu 0,50 ms só no `StanceManager.Update`. |

## 4. Inventário das partes de corpo

Veredito: ✅ manter como está · 🔧 manter com correção · ♻️ refazer · ❌ descartar · ⚠️ hipótese a provar.

| # | Parte | Onde está hoje | O que faz | Problemas encontrados | Veredito |
|---|---|---|---|---|---|
| C1 | Stamina de braço por cenário | `StaminaController.cs` (187 linhas), `Patches/StanceStaminaRecoveryPatch.cs`, `Plugin.BindStaminaManagement` (`Plugin.cs:1906`) | A cada quadro escolhe 1 de 15 cenários e escreve `HandsStamina.Current` com `AimDrainRate × (multiplicador − 1)`; bloqueia `GClass774.Process`/`Consume` só para a stamina de braço do jogador local; reenvia os eventos da barra e do tremor por reflection (`action_1`, `action_3`) | Roda todo quadro inclusive parado; reflection em campos ofuscados; ignora buffs e skills de braço (aceito no item 012, PA-01-03); sem chave de desligar; contrato externo com o CustomClasses | ♻️ ⚠️ Testar primeiro o canal nativo de consumo: um consumo com taxa pelo cenário, trocado só quando o cenário muda, deixaria o jogo aplicar a taxa e disparar os próprios eventos. Se não der para **recuperar** por esse canal, mantém a escrita direta do item 012 |
| C2 | Limite de velocidade por postura | `StanceManager.ApplyStaminaStance` e `EvaluateProneSuspensionTick` (`StanceManager.cs:1283-1426`), causa própria 9001 (`Plugin.cs:39`) | `AddStateSpeedLimit(% × MaxSpeed)` por postura; suspende em prone; reconfere a cada quadro porque `MaxSpeed` muda com a skill Strength | Conferência a cada quadro; depende da postura do mod de arma | ♻️ Por evento: troca de postura (contrato), entrada/saída do prone e mudança da skill Strength (`SkillManager.Strength.SkillLevelChanged`, que o próprio `MovementContext` assina, `MovementContext.cs:1927`) |
| C3 | Multiplicadores globais de andar e correr | `Patches/MovementContextSpeedPatch.cs` | Postfix nos getters `MaxSpeed` (×0,9) e `SprintSpeed` (×0,8) | Vale para bots e outros jogadores; o getter `MaxSpeed` tem **três** postfixes (este, correr agachado, rastejar rápido) | 🔧 Um único postfix em `MaxSpeed` para tudo, só no jogador local por filtro por referência |
| C4 | Bloqueio de troca de velocidade com Ctrl+roda | `PlayerChangeSpeedPatch` (mesmo arquivo) | Impede a roda do mouse de mudar a velocidade quando o modificador de troca de postura está pressionado | É regra da tecla de postura | ❌ no Mobility → vai para o **WeaponHandling** (dono das teclas) |
| C5 | Inércia | `Patches/PhysicalInertiaPatch.cs` | Multiplica `Inertia` e `WalkSpeedLimit` | Não roda no jogador local (achado 1); saturaria (achado 2); também muda `WeaponFlipSpeed` (`MovementContext.cs:1937`) | ♻️ ⚠️ Ver §5.3 |
| C6 | Correr agachado | `Patches/CrouchRunPatch.cs` (199 linhas) | Segurar correr agachado mantém a postura e acelera; sobretaxa de stamina opcional | `Traverse.Create` a cada leitura de `MaxSpeed` (aloca memória, vários por quadro, por jogador); braços abaixados não resolvidos (limitação do Animator) | 🔧 Mesma lógica, com filtro por referência e dentro do postfix único de C3 |
| C7 | Rastejar rápido | `Patches/ProneRunPatch.cs` (450 linhas), `Networking/ProneRunSpeedSyncPacket.cs` | Acelera o rastejo mudando `Animator.speed` (alavanca global do Animator) e sincroniza no FIKA | Piso e reset obrigatórios; status 🟡; pendências P-17.1, P-17.2, P-17.4 | 🔧 Item posterior (D4) |
| C8 | Bloquear movimento em prone com a mão ocupada | `Patches/ProneHandsBusyMovementBlockPatch.cs` | Zera o movimento em prone enquanto a animação de mão roda (checar carregador, câmara) | Prefix em `MovementState.ApplyMotion`, chamado para todo jogador a cada quadro; `Traverse` para bots deitados; sem chave de desligar | 🔧 Filtro por referência antes de qualquer outra leitura; chave no F12 |
| C9 | Velocidade de agachar e inclinar | `Plugin.ApplyMovementSpeeds` (`Plugin.cs:1762`) | Grava `EFTHardSettings.POSE_CHANGING_SPEED` e `TILT_CHANGING_SPEED` | Configuração global do jogo: vale para bots; se o StancesAndMobility e o Mobility gravarem valores diferentes, vence o último | ✅ Mudança só no momento da raid; registrar que é global |
| C10 | Dreno extra de oxigênio ao prender a respiração | Dentro do patch de rotação da **arma** (`Patches/ApplyComplexRotationPatch.cs:272-287`) | Tira `Oxygen Drain / sec × dt` a cada quadro com a respiração presa | Lógica de corpo escondida num patch de arma | ♻️ ⚠️ Canal nativo de consumo no `Oxygen`, ligado e desligado pelo `HoldBreath`; sem código por quadro |
| C11 | Áudio de inspirar, expirar e batimento | `Patches/HoldBreathPatch.cs` (227 linhas) | Postfix em `PlayerPhysicalClass.HoldBreath`; OGG carregado no início da raid | `GameObject` com `DontDestroyOnLoad` nunca destruído; log a cada troca; o BodyCamera também tem respiração própria (`BodyCamBreath`), possível som duplicado | 🔧 Conferir com o BodyCamera antes de portar |
| C12 | Barra de oxigênio | `UI/OxygenUI.cs` | Barra branca ao prender a respiração | `OnGUI` ativo também no menu; `SetPixel`+`Apply` (envio de textura à GPU) duas vezes por chamada, e o `OnGUI` roda várias vezes por quadro | ♻️ Componente criado só na raid; textura fixa e cor por `GUI.color` |
| C13 | Telas de depuração | `SpeedLimitDebugUI.cs`, `StaminaDebugUI.cs`, `ProneRunDebugUI.cs` | Mostram causa de limite de velocidade, cenário de stamina e estado do rastejo rápido | Os três `OnGUI` ficam vivos o tempo todo, mesmo desligados | ♻️ Uma tela só, criada quando a chave de depuração liga. `ProneRunDebugUI` volta só com o C7 |

Fora do escopo: o resto de `StanceManager.cs` e `Plugin.cs` (postura, teclas, mira, Manual Chambering, apoio passivo) é do WeaponHandling.

## 5. Arquitetura proposta

### 5.1 Regras

1. **Patches de raid.** Só dois patches ficam sempre ligados: início (`GameWorld.OnGameStarted`) e fim (`GameWorld.OnDestroy`) da raid. Todos os outros ligam no início e desligam no fim, e cada recurso desligado no F12 desliga o próprio patch (modelo `SyncPatches` + `SetPatchActive` do BodyCamera).
2. **Nada por quadro sem motivo.** Sem `Plugin.Update`. O que precisa rodar por quadro (C1 se o canal nativo falhar) vive num componente criado no início da raid e destruído no fim.
3. **Reagir a eventos.** Troca de postura (contrato), entrada e saída do prone, `HoldBreath`, mudança de peso (`Physical.WeightRelatedValuesUpdated`), mudança da skill Strength.
4. **Filtro por referência** em todo patch de método chamado para todos os jogadores. Nenhum `Traverse`/reflection no caminho quente.
5. **Orçamento medido** (D6): cronômetro de depuração em cada patch quente, ligado por chave, com média e pico na tela de depuração.
6. **Independente do WeaponHandling e em harmonia com o BodyCamera**: o Mobility não muda nada que o BodyCamera muda (câmera, movimento da arma, `WeaponFlipSpeed`).

### 5.2 Patches previstos

| Alvo do jogo | Tipo | Usado por | Frequência estimada |
|---|---|---|---|
| `GameWorld.OnGameStarted` / `GameWorld.OnDestroy` | Postfix | ciclo de raid | 1 vez por raid |
| `MovementContext.MaxSpeed` (getter) | Postfix | C3, C6 | várias vezes por quadro por jogador → filtro por referência na 1ª linha |
| `MovementContext.SprintSpeed` (getter) | Postfix | C3 | idem |
| `RunStateClass.EnableSprint`, `SprintStateClass.EnableSprint` | Prefix/Postfix | C6 | ao apertar/soltar correr |
| `MovementState.ApplyMotion` | Prefix | C8 | todo quadro por jogador → filtro por referência |
| `PlayerPhysicalClass.HoldBreath` | Postfix | C10, C11, C12 | ao prender/soltar |
| `GClass774.Process`/`Consume` | Prefix | C1 (só se o canal nativo falhar) | todo quadro, braço e perna de todos |
| ⚠️ `MovementContext.Inertia` (getter) | Postfix | C5 | ao entrar em estados de movimento |

### 5.3 Inércia só no corpo (C5)

Quem lê a inércia no jogo:

| Leitor | Onde | É corpo? |
|---|---|---|
| `SprintAcceleration`, `PreSprintAcceleration`, `MoveSideInertia`, `MoveDiagonalInertia`, curva global `MovementAccelerationRange` | `PlayerPhysicalClass.OnWeightUpdated` (linhas 956-966) | sim |
| `WalkInertia`, `SprintBrakeInertia`, `TiltInertia` | `MovementContext.WeightRelatedValuesUpdated` (`MovementContext.cs:1940-1942`) | sim |
| `WeaponFlipSpeed` | idem, linha 1937, lê `_player.Physical.Inertia` direto | **não, é a arma** |
| tempos de diagonal, aceleração em prone, tempo sem comando, pulo, `Single_0`, `Single_2` | `RunStateClass.cs:179-302`, `JumpLandingStateClass.cs:35`, `MovementContext.cs:760-764`, lidos pelo getter `MovementContext.Inertia` | sim |

Proposta: **não mexer em `Physical.Inertia`** (assim `WeaponFlipSpeed` fica intocado) e:
1. postfix em `PlayerPhysicalClass.OnWeightUpdated` (o alvo certo) recalcula os valores do corpo da linha 1 com a inércia ajustada;
2. postfix em `MovementContext.WeightRelatedValuesUpdated` recalcula os da linha 2;
3. postfix no getter `MovementContext.Inertia` devolve a inércia ajustada aos leitores da linha 4.

Ajuste sem saturar: `ajustada = Lerp(nativa, 1, força)`, com força de 0 a 1 no F12 (0 = vanilla), em vez de multiplicar.

⚠️ Riscos a provar numa prova de conceito antes da spec técnica: (a) o getter `MovementContext.Inertia` é uma linha só e o compilador do Mono pode embuti-lo em quem chama, caso em que o patch não pega; (b) a curva `MovementAccelerationRange` é **global** e o jogo a regrava a cada `OnWeightUpdated` de qualquer jogador; (c) no FIKA com "Use Inertia" desligado, o jogador usa `NoInertiaMovementContext` (`references/fika-plugin/Fika.Core/Main/Players/FikaPlayer.cs:739-746`) e a inércia do Mobility deve se desligar.

## 6. Contrato de postura com o TRL-WeaponHandling (proposta)

O Mobility funciona sem o WeaponHandling. Quando ele existe, o Mobility lê a postura ativa e o apoio passivo. Mira, mount nativo, prone e respiração vêm do próprio jogo.

**Lado do WeaponHandling** — classe estática pública, nome estável, sem dependência do Mobility:

| Membro | Tipo | Significado |
|---|---|---|
| `ApiVersion` | `const int` | Versão do contrato; o Mobility recusa versão maior que a que conhece |
| `Posture` | `int` | 0 = neutra (Stance 0), 1 a 3 = posturas do mod |
| `IsPassiveBracing` | `bool` | Arma apoiada passivamente |
| `PostureChanged` | `event Action<int>` | Disparado na thread principal a cada troca e uma vez no início da raid |
| `PassiveBracingChanged` | `event Action<bool>` | Idem para o apoio passivo |

**Lado do Mobility:** no início da raid confere se o plugin do WeaponHandling está carregado (`Chainloader.PluginInfos`), acha a classe por reflection **uma vez**, assina os dois eventos e lê os valores iniciais; no fim da raid cancela as assinaturas. Nada por quadro.

**Ordem das fontes de postura** (permite a troca por partes):
1. TRL-WeaponHandling, se carregado;
2. senão, TRL-StancesAndMobility, lendo `CameraRotationMod.StanceManager.CurrentStance` e `PassiveMountState.IsBracing` (sem evento: leitura no ponto de uso, que é barata);
3. senão, postura 0 e sem apoio.

**Divisão de dono:** o efeito de postura no corpo (multiplicador de stamina e limite de velocidade por postura) e a configuração dele no F12 ficam no Mobility. O WeaponHandling não aplica stamina nem limite de velocidade.

```mermaid
sequenceDiagram
    participant Jogo as EFT (GameWorld)
    participant Mob as TRL-Mobility
    participant WH as TRL-WeaponHandling
    Jogo->>Mob: OnGameStarted
    Mob->>WH: lê ApiVersion, Posture, IsPassiveBracing
    Mob->>WH: assina PostureChanged e PassiveBracingChanged
    Note over WH: jogador troca de postura
    WH-->>Mob: PostureChanged(2)
    Mob->>Jogo: troca o limite de velocidade (causa própria)
    Mob->>Jogo: troca a taxa de stamina de braço
    Jogo->>Mob: OnDestroy
    Mob->>WH: cancela as assinaturas
```

## 7. Troca por partes (StancesAndMobility instalado junto)

| Parte | Como desligar no StancesAndMobility | Precisa alterar o StancesAndMobility? |
|---|---|---|
| C1 stamina de braço | não existe chave; multiplicadores em 1,0 congelam a stamina | **sim**: chave nova que desliga o `StaminaController` e os dois patches de bloqueio |
| C2 limite por postura | `Stance N Modifies Movement Speed` = false nas 4 posturas | não |
| C3 andar/correr | multiplicadores em 1,0 | não |
| C5 inércia | já não age no jogador local; deixar 1,0 | não |
| C6/C7 correr agachado, rastejar rápido | `Enable Crouch Run` / `Enable Prone Run` = false | não (os postfixes continuam rodando, com custo) |
| C8 bloqueio em prone | não existe chave | **sim** |
| C9 agachar/inclinar | multiplicadores em 1,0 nos dois mods, ou só em um | não |
| C10–C12 respiração | `Oxygen Drain / sec` = 0, `Enable Custom Breath Audio` = false, `Enable Oxygen UI Bar` = false | não |

## 8. Itens de backlog propostos para o TRL-Mobility

| Ordem | Item | Conteúdo | Depende de |
|---|---|---|---|
| 001 | Esqueleto | Identidade TRL (skill `trl-mod-publishing`), ciclo de raid, patches de raid, filtro por referência, tela de depuração única com cronômetro | — |
| 002 | Fonte de postura | Contrato §6 do lado do Mobility, com as três fontes | 001; contrato acertado com o WeaponHandling |
| 003 | Stamina de braço | Porta do C1 (prova do canal nativo de consumo primeiro) + gancho externo do CustomClasses (D3) | 002 |
| 004 | Velocidade | C2 por evento + C3 só no jogador local | 002 |
| 005 | Inércia só no corpo | Prova de conceito §5.3, depois C5 | 001 |
| 006 | Prender a respiração | C10, C11, C12 (conferir com o `BodyCamBreath`) | 001 |
| 007 | Correr agachado | C6 | 004 |
| 008 | Mão ocupada em prone | C8 | 001 |
| 009 | Agachar e inclinar | C9 | 001 |
| 010 | Rastejar rápido | C7 + pacote FIKA | 004, 007 |

Alterações no StancesAndMobility (chaves de C1 e C8) e no CustomClasses (D3) ficam fora deste backlog e só com sua autorização.

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-14 | Claude | Criação: inventário, achados, arquitetura, contrato de postura e itens propostos |
