# 004 — Transição por curvas · Spec Técnica

**Mod:** TRL-Handling
**Spec funcional:** [004-transicao-curvas-01-spec.md](004-transicao-curvas-01-spec.md)
**Criado:** 2026-12-15
**Versão-alvo:** SPT 4.0.13 / EFT 0.16.9 / mod 0.5.0

Os stubs são o código: ele foi escrito e compilado junto com esta spec e passa por revisão independente antes de fechar. Memória do mod: não existe. Docs lidos: `spt-antipatterns.md`. `PWA` = `EFT.Animations/ProceduralWeaponAnimation.cs`; caminhos do jogo relativos a `references/eft-decompiled/Assembly-CSharp/`.

## 1. Estratégia

- **Curvas:** o motor do H-003 troca a transição única por uma curva por canal. O valor é função do tempo decorrido, então o resultado é o mesmo em qualquer FPS.
- **Câmera:** enquanto o jogo calcula a câmera da mira, o osso da arma fica onde estaria sem a postura, e volta ao lugar logo depois. Vale para todos os ramos do cálculo (normal, plano de mira, recarga mirando, ombro esquerdo) sem refazer nenhuma conta do jogo e sem campo privado. Corrigir o alvo da câmera por fórmula exigiria uma conta por ramo.
- **Compressão da mira:** postfix no método por evento em que o jogo calcula a velocidade de mira da arma.

## 2. Pontos de patch

| Alvo | Tipo | Referência | Uso |
|---|---|---|---|
| `PWA.ApplyComplexRotation(float dt)` | postfix do H-003 | `PWA:1749-1776` | Passa a receber `dt` e `_overweightAimingMultiplier` |
| `PWA.CalculateCameraPosition()` | prefix (`Priority.Last`) e finalizer | `PWA:1987-2053` | Tira e devolve a postura no osso da arma. Chamado em `GClass909.cs:80-84`, e de novo depois no quadro com ombro esquerdo ou tiro às cegas (`PWA:2264-2271`) |
| `PWA.UpdateWeaponVariables()` | postfix, `[HarmonyAfter("AdsSpeedCompressionPatch")]`, `[HarmonyBefore("AdsSpeedPatch")]` | `PWA:1194-1219` | Comprime `_aimingSpeed` |

Nenhum alvo é virtual. Todos filtram pela instância do jogador local (`ReferenceEquals`).

## 3. Contas

**Curva.** Pares (tempo, valor) do servidor, de (0, 0) a (fim, 1), valores entre 0 e 1. Interpolação cúbica com tangente interna pela média harmônica ponderada das inclinações vizinhas e zero nas pontas: passa pelos pontos sem ultrapassar nenhum. `AnimationCurve` da Unity foi descartada: com pares tempo/valor, para em cada ponto.

**Canal:** `x(t) = de + (para − de) · c(t + s) + v0 · t · (1 − t/R)²`, o último termo só com `t < R`.
- `v0`: velocidade visível no instante da troca; `R = min(0,12 s; 0,75 × duração do canal)`.
- `s`: atraso da curva, descontado só do canal que já vinha andando. Sem isso ele avançaria, voltaria e só então partiria.
- Limite de `v0`: mesmo sentido do alvo novo, `3 · distância / duração`; sentido oposto, o que faltava para o alvo antigo × `6,75 / R`.
- Cotovelos seguem a curva de altura; o ponto de giro segue a do cano.

**Duração da entrada na mira:** `2,3 / taxa`, entre 0,12 s e 0,45 s, com `taxa = _aimingSpeed × CameraSmoothSteady × redutor de sobrepeso × relógio`. É a taxa com que a câmera do jogo se aproxima da mira (`PWA:2070`); 2,3 equivale a 90% do caminho. `relógio` = tempo que o jogo passa às mãos ÷ tempo real, suavizado: acima de 60 FPS o jogo soma mais que o tempo real (`EFT/Player.cs:26255`). Calculada uma vez, no início.

**Câmera:** com `g` e `p` a posição local do osso antes e depois do motor, e `U = giro_antes · giro_depois⁻¹`: no prefix `pos = g + U · (pos − p)` e `giro = U · giro`; no finalizer, os valores guardados voltam. O espaço é o do pai do osso, porque no segundo caminho a raiz das mãos já girou. A mira lateral endireitada entra em `giro_antes`: faz parte da mira final.

**Compressão:** `centro · (v ÷ centro)^(1 − % ÷ 100)`, centro 1,2 (a média geométrica de 147 armas de fábrica é 1,22). O jogo também deriva daí o balanço da entrada na mira (`PWA:1210`): a mesma conta é refeita. Ligar, mudar e desligar chamam `UpdateWeaponVariables()`, público.

## 4. Valores do servidor

Sem mudança de código no servidor. Saem os cinco `pose.*.seconds`. Entram:
- 42 curvas: `curve.sN.in.*`, `curve.sN.out.*` (N = 1 a 3, em segundos) e `curve.aim.*` (fração do tempo de mira), com `*` = `side`, `up`, `forward`, `muzzleUp`, `muzzleRight`, `rollCw`;
- escalares `aim.endPhase` 2,3, `aim.minSeconds` 0,12, `aim.maxSeconds` 0,45, `ads.compression` 0, `ads.compressionPivot` 1,2.

Atraso + duração de fábrica, em segundos. Forma de todas: 6% do caminho em 15% da duração, 55% em 45%, 92% em 75%.

| Transição | Lado | Altura | Frente | Cano sobe | Aponta | Tomba | Total |
|---|---|---|---|---|---|---|---|
| Entrar na 1 (High) | 0,02+0,26 | 0,02+0,30 | 0+0,18 | 0,06+0,30 | 0,08+0,28 | 0,10+0,28 | 0,38 |
| Sair da 1 | 0,02+0,26 | 0,05+0,28 | 0,10+0,26 | 0+0,28 | 0+0,24 | 0,04+0,26 | 0,36 |
| Entrar na 2 (Low) | 0,02+0,22 | 0,04+0,22 | 0+0,16 | 0,02+0,28 | 0,04+0,24 | 0,04+0,24 | 0,30 |
| Sair da 2 | 0,03+0,22 | 0,03+0,22 | 0,08+0,22 | 0+0,24 | 0+0,20 | 0+0,24 | 0,30 |
| Entrar na 3 (Custom) | 0,02+0,26 | 0,02+0,26 | 0+0,18 | 0,04+0,28 | 0,04+0,28 | 0,04+0,28 | 0,32 |
| Sair da 3 | 0,03+0,26 | 0,03+0,26 | 0,08+0,24 | 0+0,24 | 0+0,26 | 0+0,26 | 0,32 |
| Mira (fração) | 0+1 | 0+1 | 0+1 | 0+0,7 | 0+0,7 | 0+0,7 | 1 |

São um ponto de partida: o Guilherme fecha no editor do H-005.

## 5. Novas propriedades F12

| Seção | Chave | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `4. Aiming` | `ADS Speed Compression (%)` | int | `0` | 0 a 100 | Ver `PROPRIEDADES.md` |
| `9. Debug` | `Debug Log H-004 (Transition Curves)` | bool | `false` | — | idem |

## 6. Arquivos do mod

| Ação | Arquivo | Resumo |
|---|---|---|
| CRIAR | `modded/Core/MonotoneCurve.cs` | Curva de um canal; recusa curva com defeito |
| CRIAR | `modded/Core/CurveTable.cs` | Conjuntos de curvas e duração da entrada na mira |
| CRIAR | `modded/Core/PoseMotion.cs` | Movimento dos 15 canais; só números, testável fora do jogo |
| CRIAR | `modded/Core/TransitionRuler.cs` | Régua no log |
| CRIAR | `modded/Features/AdsSpeedFeature.cs` | Compressão da velocidade de mira |
| MODIFICAR | `modded/Core/PoseEngine.cs`, `Core/PoseTable.cs`, `Patches/PosePatches.cs`, `Features/PoseFeature.cs` | Motor usa `PoseMotion`; câmera; patches |
| MODIFICAR | `modded/Features/CameraPositionFeature.cs` | Avisa no log que o FOVFix anula a chave |
| MODIFICAR | `Core/HandlingConfig.cs`, `Core/ItemLog.cs`, `Plugin.cs`, `Server/config/values.json` | Chave, log, registro, valores, versão 0.5.0 |

## 7. Fluxo de dados

tecla ou mira → `PoseEngine.UpdateTarget` escolhe o conjunto e a duração → `PoseMotion.Start` → por quadro, `PoseMotion.Advance` → osso da arma → prefix da câmera tira a postura → o jogo calcula o alvo da câmera (`PWA:2002-2046`) → finalizer devolve → `LerpCamera` do jogo ou do FOVFix.

## 8. Verificação fora do jogo

Programa de teste que compila os arquivos reais (`MonotoneCurve`, `CurveTable`, `PoseTable`, `PoseMotion`) e lê o `values.json` real. Passou:
- curvas sem recuo e entre 0 e 1; fim exato no alvo;
- entrada na High Ready em 0,38 s a 30, 60 e 144 FPS, com diferença menor que um quadro;
- 20.000 sequências aleatórias com 37.984 interrupções: 0° além do alvo novo; ao inverter, o canal ainda avança até 7,3° e 28 mm no sentido antigo, sem passar do alvo antigo;
- reversão no meio: o cano vai de −181 para −164 °/s no passo seguinte, sem parada seca;
- ao voltar da High Ready, aos 0,12 s o cano andou 52% e a frente 2%; ao entrar, aos 0,09 s, 3% e 64%;
- duração da mira a 60 FPS: Glock 17 0,12 s, MP5 0,19 s, AK-74M 0,28 s, PKM 0,45 s;
- 5 curvas com defeito recusadas; sem alocação por passo; 121 ns por passo em .NET 9 (o Mono do jogo não foi medido).

## 9. Riscos e dependências

- **Nada foi testado em jogo**, e o custo no jogo não foi medido.
- **Interior da arma:** ao mirar da Low Ready, o olho chega primeiro e pode ver por baixo da linha de mira por um instante. Conferir no T-004-03.
- **Luneta durante a subida:** mostra para onde o cano aponta, já era assim (`EFT.CameraControl/OpticComponentUpdater.cs:205-212`).
- **FOVFix 4.0.1:** troca `LerpCamera` e lê o mesmo alvo, então a correção vale. Ele grava `CameraOffset` a cada quadro, e `Enable Camera Position` (H-003) fica sem efeito; hoje acontece o mesmo com a chave do StancesAndMobility.
- **TRL-ActionPOV:** escreve no osso da arma num postfix de `CalculateCameraPosition`; durante a entrada na mira vinda de postura, o finalizer sobrescreve o que ele escreveu.
- **StancesAndMobility com waypoint:** segura `_aimingSpeed` durante 120 ms; só a partir das posturas dele, que o guia manda desligar.
- **Renomear** as classes de patch dos outros mods desfaz a ordem sem aviso.

## 10. Checklist de implementação

- [x] `MonotoneCurve`, `CurveTable`, `PoseMotion`, valores no `values.json`
- [x] `PoseEngine` com curvas, duração da mira e mira no meio da volta
- [x] `CameraTargetPatch`
- [x] `AdsSpeedFeature`, `AimingSpeedPatch`, chave F12
- [x] `TransitionRuler` e log H-004
- [x] Versão 0.5.0; Release e Debug com 0 erros e 0 avisos; programa de teste
- [x] PROPRIEDADES, CHANGELOG, README, convivência, testes

## 11. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid — AP-01 | ✅ | `OnEnable`/`OnDisable` da base H-001; motor novo a cada ligação |
| 2 | Filtro MainPlayer/Fika — AP-02 | ✅ | `ReferenceEquals` nos quatro corpos de patch de `PosePatches.cs` |
| 3 | Alvos ofuscados/virtuais — AP-03 | ✅ | Alvos não virtuais, por nome; `GInterface200` só como tipo de parâmetro |
| 4 | API canônica — AP-04 | ✅ | `UpdateWeaponVariables()` para ligar e desligar a compressão; osso devolvido no finalizer |
| 5 | Estado entre raids | ✅ | Estado só no motor; `Pwa` da compressão volta a null no `OnDisable` |
| 6 | Semântica de cada ConfigEntry — AP-05 | ✅ | §5; 0 desliga o recurso |
| 7 | Re-invocação de método patcheado — AP-07 | ✅ | Só `OnEnabled`, `OnDisable` e mudança da chave chamam `UpdateWeaponVariables`; o postfix não chama |
| 8 | Caches validados contra o contexto — AP-08 | ✅ | Correção da câmera refeita a cada quadro (`_canUndo`); troca de arma zera |
| 9 | Patch-point reconfirmado — AP-09 | ✅ | `PWA:1194-1219`, `:1749-1776`, `:1987-2053`, `:2257-2271` lidos em 15/12/2026 |
| 10 | Skill EFT como lever — AP-10 | N/A | Nenhuma |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote (H-007) |

## Histórico

| Data | Evento |
| --- | --- |
| 2026-12-15 | Spec técnica criada com o código 0.5.0 |
