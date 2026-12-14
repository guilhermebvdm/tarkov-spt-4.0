---
title: TRL-Mobility — Reanálise das partes de corpo do TRL-StancesAndMobility
date: 2026-12-14
status: 🔵 Em andamento (aguarda revisão do Guilherme)
authors: [Guilherme, Claude]
---

# Reanálise das partes de corpo do TRL-StancesAndMobility

## 1. Resumo

O TRL-Mobility substitui a parte de **corpo** do TRL-StancesAndMobility (`mods/TRL-StancesAndMobility/modded/`, v2.29, SPT 4.0.13 / EFT 0.16.9): limites de velocidade, inércia, correr agachado, rastejar rápido, oxigênio ao prender a respiração e as sobretaxas de stamina de perna. A parte da **arma**, inclusive a stamina de braço (D1), vai para o TRL-WeaponHandling, em outra sessão.

Li cada arquivo de corpo e o histórico dos itens 001, 003, 005, 007, 011, 012, 018, 022, 024 e 025 do backlog dele. Os quatro achados que mudam o plano:

1. **A inércia de 3,0 não chega ao jogador local.** O `PhysicalInertiaPatch` mira `BasePhysicalClass.OnWeightUpdated`, mas o jogador local é um `PlayerPhysicalClass` (no FIKA, `FikaClientPhysical`, que herda dele), que sobrescreve o método **sem chamar a base** (`references/eft-decompiled/Assembly-CSharp/PlayerPhysicalClass.cs:951-990`). O patch só roda para os outros jogadores vistos no FIKA (`ObservedPlayer.CreatePhysical` cria um `BasePhysicalClass`, `references/fika-plugin/Fika.Core/Main/Players/ObservedPlayer.cs:417-419`). ⚠️ Conclusão por leitura de código; não medi em jogo. Consequência: a soma com o Weapon Inertia do BodyCamera, que a sessão anterior registrou, não acontece no jogador local hoje.
2. **Mesmo que o patch rodasse, ele saturaria.** `Inertia` é um número de 0 a 1 (`BasePhysicalClass.CalculateValue`, linha 953) e todo leitor usa `Mathf.Lerp`, que corta em 1. Multiplicar por 3 a 9 (slider 3,0 × curva de peso 1 a 3) leva quase qualquer carga ao máximo.
3. **Os multiplicadores de andar (0,9) e correr (0,8) valem para todo mundo**, bots e outros jogadores inclusive: os postfixes em `MovementContext.MaxSpeed` e `SprintSpeed` não filtram o jogador local (`Patches/MovementContextSpeedPatch.cs`).
4. **A stamina de braço não tem chave de desligar.** Com os multiplicadores em 1,0, o `StaminaController` não escreve nada, mas os dois patches que bloqueiam o cálculo do jogo continuam ativos: a stamina de braço fica **congelada**. Para a troca por partes, o StancesAndMobility precisa de uma chave nova (alteração nele, a combinar com você). Pela decisão D1, essa parte vai para o TRL-WeaponHandling.
5. **O multiplicador de correr (0,8) provavelmente não chega aos bots, e o efeito dele no jogador é incerto.** `MovementContext.SprintSpeed` é uma propriedade com valor guardado (`MovementContext.cs:781-791`): o setter manda ao Animator o valor **guardado**, não o lido pelo getter que o mod altera. Os bots gravam esse valor direto (`BotMover.cs:843` e `:922`, que fixa 2,0), então o ×0,8 não alcança a animação de corrida deles. No jogador, a única leitura do jogo é a rampa de aceleração `MovementContext.SprintAcceleration` (`MovementContext.cs:2550`); se o patch pegasse essa leitura, a rampa travaria num valor muito baixo, o que não se vê em jogo. O mais provável é que essa leitura não passe pelo patch (getter de uma linha, que o compilador pode embutir em quem chama). ⚠️ Leitura de código, não medido. Encaixa no relato dos amigos de que os bots correm rápido.
6. **No FIKA, os bots rodam no host (headless), não no cliente.** O que o mod faz com bots depende de ele estar instalado no headless. ⚠️ Não conferi a lista de mods do headless.

## 2. Termos criados nesta reanálise

**Fonte de postura**: de onde o Mobility lê a postura ativa (TRL-WeaponHandling, StancesAndMobility ou nenhuma).
**Contrato de postura**: a interface pública que o WeaponHandling expõe e o Mobility lê (§6).
**Patch de raid**: patch Harmony ligado ao entrar na raid e desligado ao sair, como o `SyncPatches` do BodyCamera (`mods/BodyCamera/modded-V2/Plugin.cs:563`).
**Filtro por referência**: comparar o objeto recebido pelo patch com o `MovementContext`/`Physical` do jogador local guardado no início da raid, em vez de buscar o jogador por reflection a cada chamada.
**Canal nativo de consumo**: `PlayerPhysicalClass.GClass773` + `AddConsumption`, o mecanismo do próprio jogo para gastar stamina, já usado pela sobretaxa do correr agachado.

## 3. Decisões

| ID | Pergunta | Situação |
|---|---|---|
| D1 | A stamina de braço (15 cenários: postura, mira, apoio, prender a respiração) fica no Mobility ou no WeaponHandling? | ✅ **WeaponHandling** (Guilherme, 2026-12-14). Sai do Mobility o C1 inteiro, inclusive os cenários de prender a respiração. |
| D2 | Como o Mobility lê a postura do WeaponHandling (§6): reflection uma vez por raid, ou referência direta de compilação com guarda? | 🟡 Pendente. |
| D3 | O gancho `ExternalHandsDrainMult` que o CustomClasses usa (perks Steady Arms/Tireless Arms). | ➡️ Vai com a stamina de braço para o WeaponHandling. O Guilherme não quer reflection; o mecanismo segue a resposta da D2. |
| D4 | Rastejar rápido entra na primeira versão? | ✅ **Sim, com o pacote FIKA** (Guilherme, 2026-12-14). |
| D5 | Velocidade e inércia valem para quem? | ✅ **Para todos, como hoje** (Guilherme, 2026-12-14), **depois de medir** se hoje chega mesmo aos bots: os amigos relatam bots correndo rápido, e os achados 5 e 6 indicam que a corrida não chega a eles. Item 002 de §8. |
| D6 | Orçamento de custo por quadro do Mobility inteiro. | 🟡 Pendente. Proposta: **0,05 ms/quadro** em raid, medido; zero fora da raid. O item 024 do StancesAndMobility mediu 0,50 ms só no `StanceManager.Update`. |
| D7 | O limite de velocidade por postura (C2) fica no Mobility? | 🟡 Pendente. Proposta: **sim**, é velocidade do corpo; o Mobility só lê a postura. |

## 4. Inventário das partes de corpo

Veredito: ✅ manter como está · 🔧 manter com correção · ♻️ refazer · ❌ descartar · ⚠️ hipótese a provar.

| # | Parte | Onde está hoje | O que faz | Problemas encontrados | Veredito |
|---|---|---|---|---|---|
| C1 | Stamina de braço por cenário | `StaminaController.cs` (187 linhas), `Patches/StanceStaminaRecoveryPatch.cs`, `Plugin.BindStaminaManagement` (`Plugin.cs:1906`) | A cada quadro escolhe 1 de 15 cenários e escreve `HandsStamina.Current` com `AimDrainRate × (multiplicador − 1)`; bloqueia `GClass774.Process`/`Consume` só para a stamina de braço do jogador local; reenvia os eventos da barra e do tremor por reflection (`action_1`, `action_3`) | Roda todo quadro inclusive parado; reflection em campos ofuscados; ignora buffs e skills de braço (aceito no item 012, PA-01-03); sem chave de desligar; contrato externo com o CustomClasses | ➡️ **WeaponHandling** (D1). Sugestão repassada: testar o canal nativo de consumo antes de portar a escrita direta |
| C2 | Limite de velocidade por postura | `StanceManager.ApplyStaminaStance` e `EvaluateProneSuspensionTick` (`StanceManager.cs:1283-1426`), causa própria 9001 (`Plugin.cs:39`) | `AddStateSpeedLimit(% × MaxSpeed)` por postura; suspende em prone; reconfere a cada quadro porque `MaxSpeed` muda com a skill Strength | Conferência a cada quadro; depende da postura do mod de arma | ♻️ Por evento: troca de postura (contrato), entrada/saída do prone e mudança da skill Strength (`SkillManager.Strength.SkillLevelChanged`, que o próprio `MovementContext` assina, `MovementContext.cs:1927`) |
| C3 | Multiplicadores globais de andar e correr | `Patches/MovementContextSpeedPatch.cs` | Postfix nos getters `MaxSpeed` (×0,9) e `SprintSpeed` (×0,8) | Filtro nenhum (D5 mantém para todos); o getter `MaxSpeed` tem **três** postfixes (este, correr agachado, rastejar rápido); o de `SprintSpeed` provavelmente não age (achado 5) | 🔧 Um único postfix em `MaxSpeed`; correr refeito num ponto que o jogo realmente usa (a definir na spec técnica, depois da medição do item 002) |
| C4 | Bloqueio de troca de velocidade com Ctrl+roda | `PlayerChangeSpeedPatch` (mesmo arquivo) | Impede a roda do mouse de mudar a velocidade quando o modificador de troca de postura está pressionado | É regra da tecla de postura | ❌ no Mobility → vai para o **WeaponHandling** (dono das teclas) |
| C5 | Inércia | `Patches/PhysicalInertiaPatch.cs` | Multiplica `Inertia` e `WalkSpeedLimit` | Não roda no jogador local (achado 1); saturaria (achado 2); também muda `WeaponFlipSpeed` (`MovementContext.cs:1937`) | ♻️ ⚠️ Ver §5.3 |
| C6 | Correr agachado | `Patches/CrouchRunPatch.cs` (199 linhas) | Segurar correr agachado mantém a postura e acelera; sobretaxa de stamina opcional | `Traverse.Create` a cada leitura de `MaxSpeed` (aloca memória, vários por quadro, por jogador); braços abaixados não resolvidos (limitação do Animator) | 🔧 Mesma lógica, com filtro por referência e dentro do postfix único de C3 |
| C7 | Rastejar rápido | `Patches/ProneRunPatch.cs` (450 linhas), `Networking/ProneRunSpeedSyncPacket.cs` | Acelera o rastejo mudando `Animator.speed` (alavanca global do Animator) e sincroniza no FIKA | Piso e reset obrigatórios; status 🟡; pendências P-17.1, P-17.2, P-17.4; `Traverse` a cada leitura de `MaxSpeed` | 🔧 Primeira versão, com pacote FIKA próprio do Mobility (D4) |
| C8 | Bloquear movimento em prone com a mão ocupada | `Patches/ProneHandsBusyMovementBlockPatch.cs` | Zera o movimento em prone enquanto a animação de mão roda (checar carregador, câmara) | Prefix em `MovementState.ApplyMotion`, chamado para todo jogador a cada quadro; `Traverse` para bots deitados; sem chave de desligar | 🔧 Filtro por referência antes de qualquer outra leitura; chave no F12 |
| C9 | Velocidade de agachar e inclinar | `Plugin.ApplyMovementSpeeds` (`Plugin.cs:1762`) | Grava `EFTHardSettings.POSE_CHANGING_SPEED` e `TILT_CHANGING_SPEED` | Configuração global do jogo: vale para bots; se o StancesAndMobility e o Mobility gravarem valores diferentes, vence o último | ✅ Mudança só no momento da raid; registrar que é global |
| C10 | Dreno extra de oxigênio ao prender a respiração | Dentro do patch de rotação da **arma** (`Patches/ApplyComplexRotationPatch.cs:272-287`) | Tira `Oxygen Drain / sec × dt` a cada quadro com a respiração presa | Lógica de corpo escondida num patch de arma | ♻️ ⚠️ Canal nativo de consumo no `Oxygen`, ligado e desligado pelo `HoldBreath`; sem código por quadro. O dreno de **braço** ao prender a respiração vai com o C1 para o WeaponHandling |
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
| `Player.ToggleSprint`, `Player.EnableSprint`, `ProneMoveStateClass.ManualAnimatorMoveUpdate`, `ProneMoveStateClass.Exit` | Prefix/Postfix | C7 | ao apertar correr; todo quadro só rastejando |
| ⚠️ `MovementContext.Inertia` (getter) | Postfix | C5 | ao entrar em estados de movimento |

### 5.3 Inércia só no corpo (C5)

Quem lê a inércia no jogo:

| Leitor | Onde | É corpo? |
|---|---|---|
| `SprintAcceleration`, `PreSprintAcceleration`, `MoveSideInertia`, `MoveDiagonalInertia`, curva global `MovementAccelerationRange` | `PlayerPhysicalClass.OnWeightUpdated` (linhas 956-966) | sim |
| `WalkInertia`, `SprintBrakeInertia`, `TiltInertia` | `MovementContext.WeightRelatedValuesUpdated` (`MovementContext.cs:1940-1942`) | sim |
| `WeaponFlipSpeed` | idem, linha 1937, lê `_player.Physical.Inertia` direto | **não, é a arma** |
| tempos de diagonal, aceleração em prone, tempo sem comando, pulo, `Single_0`, `Single_2` | `RunStateClass.cs:179-302`, `JumpLandingStateClass.cs:35`, `MovementContext.cs:760-764`, lidos pelo getter `MovementContext.Inertia` | sim |
| curva de velocidade de corrida ao virar | `MovementContext.SprintAcceleration` (`MovementContext.cs:2548`), lê `_player.Physical.Inertia` direto | sim, mas **escapa do getter** |

Proposta: **não mexer em `Physical.Inertia`** (assim `WeaponFlipSpeed` fica intocado) e:
1. postfix em `PlayerPhysicalClass.OnWeightUpdated` (o alvo certo) recalcula os valores do corpo da linha 1 com a inércia ajustada;
2. postfix em `MovementContext.WeightRelatedValuesUpdated` recalcula os da linha 2;
3. postfix no getter `MovementContext.Inertia` devolve a inércia ajustada aos leitores da linha 4;
4. a linha 5 precisa de tratamento próprio ou fica vanilla (decidir na spec técnica).

Ajuste sem saturar: `ajustada = Lerp(nativa, 1, força)`, com força de 0 a 1 no F12 (0 = vanilla), em vez de multiplicar.

⚠️ Riscos a provar numa prova de conceito antes da spec técnica: (a) o getter `MovementContext.Inertia` é uma linha só e o compilador do Mono pode embuti-lo em quem chama, caso em que o patch não pega; (b) a curva `MovementAccelerationRange` é **global** e o jogo a regrava a cada `OnWeightUpdated` de qualquer jogador; (c) no FIKA com "Use Inertia" desligado, o jogador usa `NoInertiaMovementContext` (`references/fika-plugin/Fika.Core/Main/Players/FikaPlayer.cs:739-746`) e a inércia do Mobility deve se desligar.

## 6. Contrato de postura com o TRL-WeaponHandling (proposta)

O Mobility funciona sem o WeaponHandling. Quando ele existe, o Mobility lê a postura ativa, só para o limite de velocidade por postura (C2, se a D7 confirmar). Com a stamina de braço no WeaponHandling (D1), o Mobility não precisa mais do apoio passivo; o campo fica no contrato só se outro consumidor pedir.

**Mecanismo (D2, pendente):**
- **Referência direta com guarda** (sem reflection): o Mobility compila referenciando a DLL do WeaponHandling; todo acesso fica numa classe separada que só é tocada depois de conferir que o plugin está carregado. Erro de nome aparece na compilação, não em jogo. Custo: o build do Mobility precisa da DLL do WeaponHandling.
- **Reflection uma vez por raid**: o custo de reflection acontece só na ligação (microssegundos, uma vez); depois disso é assinatura de evento comum, sem reflection por quadro. Erro de nome só aparece em jogo.

**Lado do WeaponHandling** — classe estática pública, nome estável, sem dependência do Mobility:

| Membro | Tipo | Significado |
|---|---|---|
| `ApiVersion` | `const int` | Versão do contrato; o Mobility recusa versão maior que a que conhece |
| `Posture` | `int` | 0 = neutra (Stance 0), 1 a 3 = posturas do mod |
| `IsPassiveBracing` | `bool` | Arma apoiada passivamente |
| `PostureChanged` | `event Action<int>` | Disparado na thread principal a cada troca e uma vez no início da raid |
| `PassiveBracingChanged` | `event Action<bool>` | Idem para o apoio passivo |

**Lado do Mobility:** no início da raid confere se o plugin do WeaponHandling está carregado (`Chainloader.PluginInfos`), liga-se à classe (pelo mecanismo da D2), assina os eventos e lê os valores iniciais; no fim da raid cancela as assinaturas. Nada por quadro.

**Ordem das fontes de postura** (permite a troca por partes):
1. TRL-WeaponHandling, se carregado;
2. senão, TRL-StancesAndMobility, lendo `CameraRotationMod.StanceManager.CurrentStance` e `PassiveMountState.IsBracing` (sem evento: leitura no ponto de uso, que é barata);
3. senão, postura 0 e sem apoio.

**Divisão de dono:** o limite de velocidade por postura e a configuração dele no F12 ficam no Mobility (D7); o WeaponHandling não aplica limite de velocidade. A stamina de braço por postura fica no WeaponHandling (D1).

```mermaid
sequenceDiagram
    participant Jogo as EFT (GameWorld)
    participant Mob as TRL-Mobility
    participant WH as TRL-WeaponHandling
    Jogo->>Mob: OnGameStarted
    Mob->>WH: lê ApiVersion e Posture
    Mob->>WH: assina PostureChanged
    Note over WH: jogador troca de postura
    WH-->>Mob: PostureChanged(2)
    Mob->>Jogo: troca o limite de velocidade (causa própria)
    Jogo->>Mob: OnDestroy
    Mob->>WH: cancela as assinaturas
```

## 7. Troca por partes (StancesAndMobility instalado junto)

| Parte | Como desligar no StancesAndMobility | Precisa alterar o StancesAndMobility? |
|---|---|---|
| C1 stamina de braço (WeaponHandling) | não existe chave; multiplicadores em 1,0 congelam a stamina | **sim**: chave nova que desliga o `StaminaController` e os dois patches de bloqueio |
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
| 002 | Medir velocidade de bots e jogador | Tela de depuração mostra velocidade real (m/s) e `MaxSpeed`/`SprintSpeed` do jogador e do bot mais próximo; medir solo e FIKA, com e sem o StancesAndMobility, e conferir a lista de mods do headless. Responde à D5 antes de portar o C3 | 001 |
| 003 | Fonte de postura | Contrato §6 do lado do Mobility, com as três fontes | 001; D2 e contrato acertados com o WeaponHandling |
| 004 | Velocidade | C2 por evento + C3 refeito pelo resultado do 002 | 002, 003 |
| 005 | Correr agachado | C6 | 004 |
| 006 | Rastejar rápido | C7 + pacote FIKA próprio | 004, 005 |
| 007 | Inércia só no corpo | Prova de conceito §5.3, depois C5 | 001 |
| 008 | Prender a respiração | C10, C11, C12 (conferir com o `BodyCamBreath`) | 001 |
| 009 | Mão ocupada em prone | C8 | 001 |
| 010 | Agachar e inclinar | C9 | 001 |

Alterações no StancesAndMobility (chaves de C1 e C8) ficam fora deste backlog e só com sua autorização.

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-14 | Claude | Criação: inventário, achados, arquitetura, contrato de postura e itens propostos |
| 2026-12-14 | Claude | Respostas D1, D3, D4, D5 do Guilherme; achados 5 e 6 (corrida e bots); item de medição; stamina de braço passa ao WeaponHandling |
