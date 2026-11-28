---
title: EFT núcleo — N04b — Mira e tiro
fonte: references/eft-decompiled/Assembly-CSharp (EFT 0.16.9, build 40087)
date: 2026-10-28
authors: [Saraiva, Claude]
status: aprovado
executor: Claude
---

# EFT núcleo — N04b — Mira e tiro

> Caminhos relativos a `references/eft-decompiled/Assembly-CSharp/`. Chamadas, campos, eventos e patches confirmados com `scripts/il-index`. Valores de configuração lidos dos arquivos que o servidor SPT envia (`references/spt-source/Libraries/SPTarkov.Server.Assets/SPT_Data/database/bots/types/*.json` e `globals.json`). Inventário: [`N04b-inventario-membros.md`](N04b-inventario-membros.md) (19 arquivos, lista em [`N04b-lista-arquivos.txt`](N04b-lista-arquivos.txt)).
> **Escopo:** além do previsto na divisão (`AimingManager`, `ShootData`, `RecoilData`, `BotSuppressShoot`, `BotDogFight`, `BotWeaponManager`), entram as classes reais de mira (`BotAimingClass`, `GClass605`, `BotHitAffectClass`), o nó de disparo (`GClass275`), a base da supressão (`GClass519`), a lanterna (`BotLight`, que estava no catálogo F2/N11–N12 e sai de lá) e, a pedido do usuário (2026-10-28), o **modelo antigo de mira** (`GClass530` + `BotScatteringDataClass`), com o comparativo da §9. As classes de configuração (`BotGlobalAimingSettings`, `BotGlobalsScatteringSettings`, `GClass615`, `GClass612`, `ScatteringSettingsClass`) foram **consultadas** para ler fórmulas e valores, mas não inventariadas: são listas de números, sem comportamento.

## Resumo em linguagem simples

**Como o bot atira (mira atual):**
1. Um nó do cérebro diz "mira ali" (`SetTarget`). A mira calcula **quanto tempo** o bot leva para mirar: depende do ângulo que ele precisa girar, da distância, de estar em cobertura e de estar andando. O teto é 1,5 s.
2. Ao mesmo tempo, sorteia **um erro** (um ponto ao redor do alvo). O erro cresce com a distância e diminui se o bot mira pela luneta, está deitado ou parado.
3. Durante o tempo de mira, a arma **gira suavemente** até o alvo. Quando o tempo acaba, a mira está "pronta" e o nó dispara.
4. Enquanto continua mirando, o erro **encolhe com o tempo** (até 75% menor para PMC, 15% para Scav).
5. Há **erros de propósito**: os primeiros tiros contra um alvo vão de 0 a 3 tiros para fora conforme a distância, e no primeiro contato com visão ruim o tiro sai alto.
6. Ao levar um tiro, o bot "se assusta": a mira pula de 4° a 18° e volta em ~0,8 s.

**O modelo antigo (`GClass530`, ninguém cria):**
- Funciona como um **círculo de precisão** que fecha com o tempo e abre com o recuo de cada tiro, com o movimento, com giros rápidos, com tiros recebidos e com troca de postura. Ele para de fechar se o bot está cego, na fumaça ou com a perna ferida andando.
- O bot **só atira quando o círculo fecha o bastante para a distância**: espera o tiro bom.
- A mira **balança** de um lado para o outro do alvo; com pouca munição, o bot fica mais exigente.
- Está incompleto, tem um bug de cálculo e **os valores que o servidor envia hoje desligam o balanço** (velocidade 0,001). Detalhes e comparativo na §9.

**Outros achados:**
- O **SAIN não substitui a mira vanilla**: usa a `BotAimingClass` como esqueleto e troca 7 pedaços dela por patch, além de reescrever o disparo (`ShootData.Shoot`). Ao reescrever o disparo, ele pula um evento que 10 classes vanilla escutam.
- O sistema de **pânico da mira está morto** (`Panic` nunca é chamado).
- A cada 2 ou 3 puxadas de gatilho, a mira **recomeça do zero** (tempo de mira inteiro de novo): isso dá o ritmo de rajadas curtas do bot vanilla.
- Na primeira vez que o bot passa para o automático, a dispersão dele **piora 50% para sempre**, mesmo depois de voltar ao semiautomático.
- A supressão em lista de pontos tem um bug: o bot fica preso no primeiro ponto.
- `ShootData` assina o mesmo evento **duas vezes** e só cancela uma.

---

## 1. O caminho de um tiro

Fluxo vanilla, do cérebro até a bala (chamadas confirmadas com il-index):

1. **Nó de mira** `GClass178` ("Aiming", base dos nós de tiro, catálogo N10) → `method_0` → `IBotAiming.SetTarget(ponto)` + `AimingManager.NodeUpdate()`; também liga a lanterna (`BotLight.TurnOn(AlwaysTurnOnLight)`) **em todo frame do nó**. Se `IsReady`, chama o nó de disparo `GClass275.UpdateNodeByBrain`. O nó de tiro em corpo morto, `GClass190`, faz o mesmo direto na mira e espera 1,7 s depois de pronta.
2. **Disparo** `GClass275.UpdateNodeByBrain` → confere fogo amigo (`ShootData.CheckFriendlyFire`) → `ShootData.Shoot()` → `FirearmController.SetTriggerPressed(true)` + `IBotAiming.TriggerPressedDone()` + evento `ShootData.OnTriggerPressed`.
3. **Bala saindo**: `Player.OnMakingShot` → `ShootData.ShootDoneWeapon` → `BotEnemiesController.ShootDone`, `BotPersonalStats.ShootToTarget`, `IBotAiming.ShootDone`.
4. **Soltar o gatilho**: `ShootData.ManualUpdate` (todo frame) solta quando vence `NextFingerUpTime` ou acaba a munição.
5. **Recuo** (só no automático): enquanto o gatilho está apertado, `ShootData.method_2` chama `RecoilData.Recoil` a cada `RECOIL_DELTA_PRESS`; `RecoilData.LosingRecoil` (todo frame) desfaz o recuo.

**Por frame, todo bot ativo e acordado** (`EFT/BotOwner.cs:1033-1048`): `SuppressShoot.ManualUpdate`, `ShootData.ManualUpdate`, `DogFight.ManualUpdate`, `RecoilData.LosingRecoil`, `AimingManager.ManualUpdate` (vazio com a mira atual) e `WeaponManager.ManualUpdate`.

---

## 2. A moldura da mira — `AimingManager`, `IBotAiming`, `EAimingType`, `AimStatus`

**`AimingManager`** (`AimingManager.cs`, subsistema do `BotOwner`):
- `AimingTypes` (`:12`): dicionário tipo → mira. O construtor (`:16-22`) registra **só duas**: `CommonAiming` → `BotAimingClass` e `UnderbarrelLauncher` → `GClass605`. O `GClass530` não está aqui; por isso nunca roda.
- `Current` (`:9`) e `CurrentAiming` (`:14`, lookup no dicionário a cada acesso): a mira ativa.
- `SetAimingType` (`:24-28`): troca e chama `Activate` da nova. Chamado no construtor e pelo controle do lança-granadas (`BotUnderbarrelLauncherController`, closures `Class203`/`Class204`).
- `SetWeapon` (`:30-33`): repassa a arma (chamado por `BotWeaponManager.method_4` ao trocar de arma).
- `ManualUpdate` (`:35-38`): todo frame, repassa para a mira ativa (corpo vazio na `BotAimingClass`).
- `NodeUpdate` (`:40-43`): repassa; chamado só pelo nó `GClass178`.
- Sem `Dispose`: nenhuma mira recebe `Dispose` no fim da vida do bot (il-index `callers IBotAiming::Dispose` → nenhum).

**`IBotAiming`** (`IBotAiming.cs:5-57`), o contrato que o cérebro, o SAIN, o ORBIT, o MoreBots e o ICM usam:
- Leitura: `EndTargetPoint` (ponto final com erro), `RealTargetPoint` (alvo real), `IsReady`, `HardAim` (mirando pela luneta), `AlwaysTurnOnLight`, `LastDist2Target`.
- Comandos: `SetTarget`, `NodeUpdate`, `LoseTarget`, `Activate`, `SetWeapon`, `SetTracers`, `Dispose`.
- Reações: `GetHit`, `TriggerPressedDone`, `ShootDone`, `SetNextAimingDelay`, `NextShotMiss`, `Move`, `RotateX`, `RotateY`, `ManualUpdate`.
- Depuração: `DrawGizmosSelected`, `OnDrawGizmos`, `DebugDraw`; evento `OnSettingsTarget`.
- Quem chama o quê: `RotateX`/`RotateY` vêm do `BotSteering` (giro do corpo; o SAIN também chama); `Move` vem do `BotMover.method_16` (o ORBIT e o SAIN também chamam); `GetHit` vem de `BotMemoryClass.method_8`; `NextShotMiss`, de `EnemyInfo.method_18`/`method_19` (primeiro contato); `SetNextAimingDelay`, de `EnemyInfo.SetVisible` e `BotGesture.TryGestus`; `LoseTarget`, da memória ao trocar de inimigo, de `BotOwner.Sprint` e `BotRun`, e de **MoreBots, UNTAR e ICM**. `SetTracers` não tem chamador. O evento `OnSettingsTarget` não tem assinante.

**`EAimingType`** (`EAimingType.cs`): `CommonAiming`, `UnderbarrelLauncher`.

**`AimStatus`** (`AimStatus.cs`): `Aiming` (girando até o alvo), `NoTarget`, `AimComplete` (pronta).

---

## 3. `BotAimingClass` — a mira atual

Rótulo comunitário: "BotAimingData". Implementa `IBotAiming`. Criada no construtor do `AimingManager`.

### 3.1 Estado (campos e propriedades)
- **Constantes** `Float_0` (60), `Float_1` (0,4), `Float_2` (0,9), `Float_3` (2,25), `Float_4` (1,5) (`:12-24`): o compilador copiou os valores como literais em `method_2` e `method_9`; os nomes não são lidos.
- **Alvo e direção:** `RealTargetPoint`/`Vector3_7` (alvo real); `EndTargetPoint`/`Vector3_1` (alvo com erro; o setter recalcula a origem via `method_2`, `:232-243`); `Vector3_0` (direção da origem até o ponto final); `Vector3_3` (origem usada, para depuração); `Vector3_2` (última direção mandada ao `Steering`, só para gizmo); `Vector3_6` (para onde o bot olhava quando começou a mirar); `BifacialTransform_0` (raiz da arma); `LastDist2Target`/`Float_16`.
- **Tempo de mira:** `Float_5` (quanto já mirou), `Float_7` (tempo total previsto), `LastAimTime`/`Float_15` (cópia de `Float_7`; nunca lida), `Float_10` (atraso extra pedido de fora, zerado ao usar), `Float_9` (hora do último cálculo de erro).
- **Erro:** `Vector3_4` (erro sorteado), `Vector3_5` (desvio de "tiro ruim" proposital), `LastSpreadCount`/`Float_14` (raio de dispersão do último cálculo), `Float_13` (multiplicador do erro que cai com o tempo mirando; começa em `START_TIME_COEF`), `Int_0` (tiros forçados para cima restantes), `Int_4` (base de tiros ruins, sorteada em `Activate`).
- **Recálculo forçado:** `Int_1` (puxadas de gatilho desde o último recálculo), `Int_3` (limite, sorteado entre `RECALC_MUST_TIME_MIN` e `MAX`), `Bool_2` (pede recálculo completo).
- **Mira pela luneta (ADS):** `HardAim`/`Bool_4`; `Bool_0` (sorteio `AIMING_ON_WAY`, padrão 50%: "mira andando"); `Bool_3` e `Float_11` (sorteio `HARD_AIM_CHANCE_100` refeito a cada 10 s).
- **Movimento:** `Float_8` (deslocamento suavizado), `Bool_1` (está andando).
- **Pânico:** `Float_12` (pânico até) e `Boolean_0` (pânico ativo). **Morto**: só `Panic` escreve em `Float_12`, e ninguém chama `Panic` (il-index).
- **Status:** `AimStatus_0` + propriedade `Status` (§3.5); `IsReady` = `AimComplete` (`:245`).
- **Outros:** `AimingSettings`/`BotGlobalAimingSettings_0` (configuração do arquivo), `BotDifficultySettingsClass` (configurações do bot), `BotOwner_0`, `BotHitAffectClass` (§4), `AlwaysTurnOnLight`/`Bool_5` (sorteio `ANYTIME_LIGHT_WHEN_AIM_100`; padrão −1 = nunca), `action_0` (fundo do evento `OnSettingsTarget`).
- **Campos sem uso** (nenhuma leitura ou escrita no IL): `CanChangePart`, `Float_6`, `Int_2`.

### 3.2 Construção e ativação
- Construtor (`:319-326`): cria o `BotHitAffectClass`, guarda raiz da arma e configurações.
- `Activate` (`:328-335`): lê `AimingSettings`, sorteia `Bool_0`, `AlwaysTurnOnLight` e `Int_4`, e define `Float_13 = START_TIME_COEF`.

### 3.3 Receber um alvo — `SetTarget` e o recálculo
- `SetTarget` (`:384-400`): dispara `OnSettingsTarget` se o alvo mudou (sem assinantes). Sem alvo anterior → `method_5` (mira do zero); mirando ou pronta → `method_4`.
- `method_4` (`:553-572`): se `Bool_2` está ligado, ou o alvo subiu/desceu mais que `RECLC_Y_DIST` (1,2 m), ou andou mais que `RECALC_DIST` (0,7 m) no plano → `method_5`. Senão, `method_12`. No fim, `method_13`.
- `method_5` (`:574-584`): **mira do zero**. Tira o bot da corrida (`Mover.Sprint(false)`), zera `Int_1` e `Float_5`, status `Aiming`, guarda a direção atual em `Vector3_6` e chama `method_6(true)`.
- `method_6` (`:586-597`): mede distância e ângulo até o alvo, sorteia o erro (`method_9`) e, se pedido, recalcula o tempo de mira (`method_7`).
- `method_12` (`:721-728`): alvo andou pouco; a cada `OFFSET_RECAL_ANYWAY_TIME` (1 s) sorteia um erro novo **sem** reiniciar o tempo.
- `method_13` (`:730-740`): ponto final = alvo + desvio de tiro ruim + `Float_13` × (erro + recuo do `RecoilData`). Com a depuração `TrueAim`, mira perfeita.
- `TriggerPressedDone` (`:470-478`): a cada puxada, `Int_1++`; passou de `Int_3` (1 ou 2 por padrão), sorteia novo limite e liga `Bool_2`. **Efeito:** a cada 2–3 puxadas, o próximo `SetTarget` reinicia a mira do zero (tempo inteiro de novo). É isso que quebra o fogo em rajadas curtas com pausas.

### 3.4 Tempo de mira — `method_7` (`:599-625`)
Fórmula: `(base + curva_ângulo × curva_distância × velocidade_de_precisão × pânico + atraso_extra) × fator_movimento`, com teto `MAX_AIM_TIME`.
- base = `BOTTOM_COEF` × `COEF_FROM_COVER` se em cobertura (Scav normal: 0,25 × 0,75);
- curvas `AimAngCoef` e `AimTime2Dist` (de `BotDifficultySettingsClass.Curv`);
- `CurrentAccuratySpeed` (0,3 no Scav);
- `TIME_COEF_IF_MOVE` (1,5) se `Bool_1`;
- teto 1,5 s em todos os papéis conferidos (Scav, BEAR, USEC, raider, marksman, Killa; dificuldade normal).
- `SetNextAimingDelay` (`:402-408`) guarda o maior atraso pedido em `Float_10`; usado no primeiro contato (`FIRST_CONTACT_ADD_SEC`) e quando o bot faz um gesto.

### 3.5 O erro — `method_8`, `method_9`, `method_10`
- `method_8` (`:627-634`): raio-base = `(BaseShift da arma + distância) ^ SCATTERING_DIST_MODIF` × `CurrentScattering` (versões "close" para pistola, escopeta e revólver).
- `method_9` (`:636-707`):
  - Até `DIST_TO_SHOOT_NO_OFFSET` (3 m) não há erro.
  - Multiplicadores do raio: pânico (morto), `HARD_AIM` 0,75 com ADS, `LAY_AIM` deitado e `COEF_IF_MOVE` 1,5 andando.
  - Largura horizontal = `2·d·sen(ângulo/2)·XZ_COEF + raio` (ângulo limitado a 60°): **girar muito para o alvo aumenta o erro lateral**.
  - Vertical entre `−raio·Y_BOTTOM_OFFSET_COEF` e `+raio·Y_TOP_OFFSET_COEF`.
  - Sorteio uniforme (`AimingType.regular`) ou normal (`AimingType.normal`, o usado por todos os papéis conferidos).
  - Com `Int_0 > 0` (tiro forçado para fora), o Y vira `NEXT_SHOT_MISS_Y_OFFSET` (1 m acima).
  - Tiros ruins por distância: enquanto os disparos contra esse inimigo (`BotPersonalStats.GetShootByTarget`) forem menos que `method_10(d)`, soma ±`BAD_SHOOTS_OFFSET` (1 m) em X e Z (`Vector3_5`).
- `method_10` (`:709-712`): `Int_4 + int(BAD_SHOOTS_MAIN_COEF · ln(1,2 + 0,2·d))`. Com os padrões (o servidor não envia `BAD_SHOOTS_*`): **0 tiro ruim a 1 m, 1 a 10 m, 2 a 50 m, 3 a 100 m.**
- `NextShotMiss` (`:465-468`): define `Int_0`; chamado no primeiro contato com visão ruim (`EnemyInfo`, catálogo N06).
- `GetCurRadius` (`:480-483`): `Float_13 × LastSpreadCount`; só usado pelo gizmo.

### 3.6 Girar até o alvo — `NodeUpdate`, `method_11`, `method_2`, `method_3`
- `NodeUpdate` (`:418-439`), a cada frame do nó de mira:
  - soma `Float_5`;
  - **antes do tempo:** status `Aiming`, direção = `Lerp(Vector3_6, Vector3_0, (Float_5/Float_7)²)` (gira devagar no começo e rápido no fim);
  - **depois do tempo:** status `AimComplete`; `Float_13 = clamp((MAX_AIM_PRECICING − Float_5·CurrentPrecicingSpeed)/MAX_AIM_PRECICING, MAX_AIMING_UPGRADE_BY_TIME, 1)`. É o **"assentar a mira com o tempo"**, contado desde o início da mira: no PMC (piso 0,25, `BETTER_PRECICING_COEF` 0,9) o erro cai até 75% em ~1,7 s; no Scav (piso 0,85, coeficiente 0,8), só 15% em ~0,4 s;
  - nos dois casos passa pelo "susto" (`BotHitAffectClass.Affect`) e chama `method_11`.
- `method_11` (`:714-719`): `Steering.LookToDirection(dir, 500)` e `SetYByDir`.
- `method_2` (`:518-546`):
  - Alvo a mais de 1,5 m: a origem é a raiz da arma.
  - Alvo muito perto: a origem vira a altura do ombro (1,5 m; 0,9 m agachado), deslocada 0,4 m para a direita se o alvo não está colado. Assim o bot não "mira com o pé" em quem está encostado nele.
- `method_3` (`:548-551`): distância² no plano.

### 3.7 Mira pela luneta — `Status`, `method_0`, `method_1`
- Setter de `Status` (`:207-230`), só quando muda e o bot está ativo:
  - ADS = (`Bool_0` **ou** em cobertura **ou** `method_1`) **e** com alvo **e** `method_0`;
  - chama `ShootController.SetAim` se mudou;
  - ao chegar em `AimComplete`, registra em `BotPersonalStats.Aim`.
- `method_0` (`:490-503`): `HARD_AIM_CHANCE_100` acima de 100 → sempre; senão sorteia de novo a cada 10 s (Scav: 10%/50%/80% fácil/normal/difícil; BEAR 20%).
- `method_1` (`:505-516`): a última decisão do cérebro é `shootFromPlace`, `dogFight` ou `lay`.
- `LoseTarget` (`:377-382`): status `NoTarget`, tira o ADS.

### 3.8 Reações e métodos de apoio
- `GetHit` (`:337-347`): com chance `DAMAGE_TO_DISCARD_AIM_0_100` (86–96%), dispara o "susto" (§4); senão, soma 0,3–1,3 s ao tempo de mira.
- `Move(speed)` (`:458-463`): `Float_8` suavizado; `Bool_1` = andou mais que `BOT_MOVE_IF_DELTA` (0,01) no frame.
- `Panic` (`:441-444`): liga o pânico por `PANIC_TIME`; **sem chamador** (os coeficientes `PANIC_COEF` e `PANIC_ACCURATY_COEF` não têm efeito).
- `ShootDone` (`:410-416`): só desenho de depuração (`Debug.DrawRay`, `Debug.DrawLine`) e uma subtração descartada; roda **a cada bala**.
- Corpo vazio: `ManualUpdate`, `RotateX`, `RotateY`, `SetWeapon`, `SetTracers`, `Dispose`.
- Depuração: `DrawGizmosSelected` (`:349-355`), `OnDrawGizmos` (`:446-450`), `DebugDraw` (`:452-456`), `ToString` (`:485-488`, "% de mira + status").

---

## 4. `BotHitAffectClass` — o susto ao levar tiro

Rótulo: "AimingAffection". Um por mira (criado pela `BotAimingClass` e pela `GClass605`).
- `DoAffection` (`BotHitAffectClass.cs:41-50`): sorteia uma rotação de 4° a 18° (sinal aleatório) em cada eixo (`Vector3_0`), liga `Bool_0` e marca o fim em `Float_2` = agora + `BASE_HIT_AFFECTION_DELAY_SEC` (0,77 s, `Float_1`) × 0,8–1,2.
- `Affect(dir)` (`:31-39`): enquanto ativo, gira a direção pela rotação × fração restante (`Float_0`); a mira volta suavemente.
- `method_0` (`:52-66`): atualiza a fração e desliga ao vencer.
- `BotOwner_0`: dono. Construtor `:26-29`.
- O SAIN intercepta `Affect` e `DoAffection` (§17).

---

## 5. `GClass605` — mira do lança-granadas

Rótulo: "UnderbarrelLauncherBotAiming". Registrada como `UnderbarrelLauncher` no `AimingManager`. **É uma cópia da `BotAimingClass`**: o `diff` dos dois arquivos (trocando o nome da classe) mostra só três diferenças:
1. `AimingSettings` é um campo público do tipo `BotUnderbarrelLauncherAimingSettings`, lido de `FileSettings.Aiming.UnderbarrelLauncherAiming` (`GClass605.cs:133`, `:314`), em vez da propriedade sobre `BotGlobalAimingSettings_0`;
2. o tiro forçado para fora sobe o dobro (`NEXT_SHOT_MISS_Y_OFFSET * 2f`, `:678`);
3. o comentário de rótulo.

Cada membro tem o mesmo papel do homônimo da §3, na mesma ordem (linha na `GClass605` ≈ linha na `BotAimingClass` − 16 depois da `:133`):

| Membro na `GClass605` | Papel (ver §3) |
|---|---|
| `Float_0`, `Float_1`, `Float_2`, `Float_3`, `Float_4` | constantes copiadas como literais |
| `CanChangePart` | sem uso |
| `Bool_0` | sorteio de mirar andando |
| `Float_5`, `Float_7`, `Float_10`, `Float_9` | tempo mirado, tempo total, atraso extra, hora do último erro |
| `Float_6`, `Int_2` | sem uso |
| `Vector3_0`, `Vector3_1`, `Vector3_2`, `Vector3_3`, `Vector3_6`, `Vector3_7` | direção, ponto final, gizmo, origem, olhar inicial, alvo real |
| `Vector3_4`, `Vector3_5` | erro sorteado, desvio de tiro ruim |
| `Bool_1`, `Float_8` | andando, deslocamento suavizado |
| `BifacialTransform_0`, `BotOwner_0`, `BotDifficultySettingsClass`, `BotHitAffectClass` | referências |
| `Bool_2`, `Int_1`, `Int_3` | recálculo forçado por puxadas |
| `Int_0`, `Int_4` | tiros para fora, base de tiros ruins |
| `Float_11`, `Bool_3` | sorteio de ADS a cada 10 s |
| `Float_12`, `Boolean_0` | pânico (morto) |
| `AimStatus_0`, `IsReady` | status, pronta |
| `Float_13` | assentar com o tempo |
| `action_0` | evento sem assinante |
| `Float_14`, `Float_15`, `Float_16`, `Bool_4`, `Bool_5` | raio, tempo (nunca lido), distância, ADS, lanterna |
| `AimingSettings` | configuração do lança-granadas |
| `GClass605` (construtor), `Activate`, `GetHit`, `SetTarget`, `NodeUpdate`, `LoseTarget`, `Move`, `NextShotMiss`, `TriggerPressedDone`, `SetNextAimingDelay`, `Panic`, `ShootDone`, `GetCurRadius`, `ToString` | idênticos aos da §3 |
| `ManualUpdate`, `RotateX`, `RotateY`, `SetWeapon`, `SetTracers`, `Dispose` | vazios |
| `DrawGizmosSelected`, `OnDrawGizmos`, `DebugDraw` | depuração |
| `method_0` a `method_13`: `method_0`, `method_1`, `method_2`, `method_3`, `method_4`, `method_5`, `method_6`, `method_7`, `method_8`, `method_9`, `method_10`, `method_11`, `method_12`, `method_13` | idênticos, exceto o `* 2f` no `method_9` |

**Para o Cortex:** qualquer mudança na mira comum precisa ser replicada aqui, ou o bot com lança-granadas volta ao comportamento vanilla. Nenhum mod instalado faz patch na `GClass605`.

---

## 6. `GClass530` — o modelo antigo de mira

Rótulo comunitário: "BotTargeting". Implementa `IBotAiming` e herda `GClass429` (base de subsistema). **Nunca é criado** (il-index `callers GClass530::.ctor` → nenhum): não está no `AimingManager`.

### 6.1 Estado
- `RealTargetPoint`/`Vector3_4` (alvo), `LastDist2Target`/`Float_3`, `Vector3_0` (direção normalizada até o alvo).
- **Balanço:** `From`/`Vector3_1` e `To`/`Vector3_2` (pontos à esquerda e à direita do alvo), `TargetToLook`/`Vector3_3` (para onde a arma aponta agora; é também o `EndTargetPoint`, `:158`), `SinDist`/`Float_2` (amplitude vertical), `Float_1` (fase do balanço, 0→1), `Bool_3` (sentido).
- **Prontidão:** `Float_0` (círculo exigido para a distância atual), `Bool_0` (alvo pulou mais de `DIST_FROM_OLD_POINT_TO_NOT_AIM`, 15 m: "não mirado"), `Bool_1` (alvo a menos de `DIST_NOT_TO_SHOOT`, 0,3 m: não atira).
- **ADS:** `HardAim`/`Bool_4`; `Bool_2` (sorteio único de 50% em `Activate`: personalidade "mira pela luneta"), `IfirearmHandsController_0` (controlador da arma capturado em `Activate`).
- `AimStatus_0`, `action_0` (evento `OnSettingsTarget`, **nunca disparado** nesta classe), `_alwaysTurnOnLight` (serializado, nunca definido; `AlwaysTurnOnLight` lê ele).
- `BotScatteringDataClass`/`ScatteringData` (§7) e `BotLastBlindEffectModifierClass` (modificador de economia de munição, §8).

### 6.2 Funcionamento
- Construtor (`GClass530.cs:237-241`): cria o `BotScatteringDataClass`.
- `Activate` (`:248-257`): captura o controlador da arma, sorteia `Bool_2`, assina três eventos (`ShootData.OnTriggerPressed` → `method_3`, `Mover.OnPoseChange` → `method_2`, `BotLay.OnLay` → `method_1`), ativa o círculo e cria o modificador de economia (`PriorityScatteringCoef = ToCaution`).
- `SetTarget` (`:275-280`): só guarda o alvo e liga `Bool_0` se o pulo foi grande. Não sorteia nada.
- `NodeUpdate` (`:259-263`): status `Aiming` (**nunca vira `AimComplete`**) e chama `method_6` a partir da cabeça.
- `method_6` (`:425-441`), o coração:
  - a meia-largura do balanço é `distância × círculo atual`;
  - `From`/`To` ficam à esquerda e à direita do alvo;
  - `SinDist` = meia-largura × `AMPLITUDE_FACTOR`;
  - avança o balanço (`method_7`);
  - define o círculo exigido (`method_4`);
  - aponta para `TargetToLook` + recuo vertical acumulado (`ScatteringData.YRecoil`) via `method_8`.
- `method_7` (`:443-457`): fase += `AMPLITUDE_SPEED` × dt; ao passar de 1, inverte o sentido. A mira anda em linha de `From` a `To` e volta, com uma onda senoidal vertical por cima.
- `method_8` (`:459-463`): `Steering.LookToDirection(dir, 500)` + `SetYByDir`. É a mesma chamada da mira atual, sem tempo de giro próprio.
- `IsReady` (`:162-177`): pronto se o alvo não pulou, não está colado, **e** o círculo atual ≤ o exigido (ou já no mínimo).
- `method_4` (`:402-417`): círculo exigido por distância, a partir de `PriorityScatter1meter`/`10meter`/`100meter` (0,2 / 0,1 / 0,03, de `globals.json` → `BotWeaponScatterings`). ⚠️ **Bug** (`:414`): na faixa de 10–100 m interpola entre os valores de **1 m e 10 m**, em vez de 10 m e 100 m. Resultado: o bot a 50 m exige um círculo de ~0,14, quando deveria exigir ~0,07, e atira antes da hora. `method_5` (`:419-423`) é a interpolação linear.
- `method_0` (`:368-376`), chamado por `ManualUpdate` todo frame: ADS = (`Bool_2` **e** tática `Attack`) **ou** em cobertura, com alvo.
- `method_3` (`:388-400`), a cada puxada: com munição abaixo de `Caution` × capacidade, aplica o modificador de economia (círculo exigido 40% menor: o bot fica mais exigente); senão o retira.
- `method_1` (`:378-381`) e `method_2` (`:383-386`): deitar e trocar de postura abrem o círculo.
- `ManualUpdate` (`:319-323`): `method_0` + `ScatteringData.ManualUpdate(HardAim)`.
- `GetHit` (`:243-246`), `ShootDone` (`:290-293`), `RotateX` (`:325-328`), `RotateY` (`:330-333`), `SetTracers` (`:347-350`): repassam ao círculo.
- `SetWeapon` (`:335-345`): vê se a última bala do carregador é traçante e escolhe a tabela de círculo exigido pela classe da arma (`ScatteringSettingsClass.SetWeapon`, `ScatteringSettingsClass.cs:38-48`). **O servidor só envia tabela para `AssaultCarbine`, `AssaultRifle` e `GrenadeLauncher `** (com espaço no fim); qualquer outra arma gera `Debug.LogError` a cada troca de arma.
- `LoseTarget` (`:265-273`): `NoTarget` e tira o ADS.
- `Dispose` (`:465-471`): cancela os três eventos. Como o `AimingManager` não tem `Dispose`, **ninguém chamaria isso**.
- Corpo vazio: `SetNextAimingDelay` (`:282-284`), `TriggerPressedDone` (`:286-288`), `Move` (`:352-354`), `NextShotMiss` (`:356-358`), `OnDrawGizmos` (`:360-362`), `DebugDraw` (`:364-366`). `DrawGizmosSelected` (`:295-317`) desenha os círculos e a linha do balanço.

---

## 7. `BotScatteringDataClass` — o círculo de precisão do modelo antigo

Rótulo: "BotScatteringData". Herda `GClass429`. Só o `GClass530` cria (il-index); morto junto com ele.
- `CurScatering` (`BotScatteringDataClass.cs:57-97`, fundo `Float_0`): o círculo atual (em "metros por metro de distância"), preso entre `CurrentMinScatter` e `CurrentMaxScatter`. Em paz, não desce abaixo de `CurrentWorkingScatter`. `IsMinScattering`/`Bool_6` marca que chegou no mínimo.
- `YRecoil`/`Float_1`: subida do cano acumulada.
- Flags do frame: `Bool_0` (traçante), `Bool_1` (não fechar neste frame), `Bool_2` (andando devagar), `Bool_3` (abrir neste frame), `Bool_4` (perna ferida), `Bool_5` (andando).
- `Activate` (`:118-125`): começa no máximo; assina `FirstAid.OnNoDamagedParts` (`method_0`, curado → tira os efeitos de ferimento); prepara o modificador de braço ferido (`BotLastBlindEffectModifierClass`: velocidade de fechar × 1,3, círculo × 0,7).
- `ManualUpdate(hardAim)` (`:136-168`), **todo frame** se estivesse vivo:
  - o recuo vertical desce;
  - cego, na fumaça ou com a perna ferida andando → não fecha;
  - velocidade de fechar = `SpeedUp` × (1,4 com ADS) × (1,3 com traçante) × (1,5 andando devagar; "maior é pior" pelo comentário do arquivo);
  - correndo ou girando muito rápido → **abre** (`SpeedDown`).
- `ShootDone` (`:127-134`): cada bala abre o círculo proporcional ao **recuo real da arma** (`weapon.RecoilTotal`), menos no automático, e soma subida do cano.
- `GetHit` (`:170-181`): abre `dano × FromShot`; braço ferido aplica o modificador; perna ferida liga `Bool_4`.
- `BotMove(dist)` (`:192-215`): faixas de velocidade (`ToSlowBotSpeed` 1,5, `ToLowBotSpeed` 2,4, `ToUpBotSpeed` 3,6) → fechar mais devagar, parar de fechar ou abrir. ⚠️ **Sem chamador**: o `GClass530.Move` é vazio, então o movimento nunca chegaria aqui.
- `RotateX` → `method_1` (`:257-268`): giro acima de 80°/s abre; acima de 40°/s para de fechar. `RotateY` (`:188-190`) vazio.
- `PoseChange` (`:235-238`) e `Lay` (`:240-243`): abrem o círculo.
- `SetTracers` (`:230-233`), `DrawGizmosSelected` (`:217-228`), `method_0` (`:245-255`, curado), `Dispose` (`:270-273`). Construtor `:113-116`.

---

## 8. `BotLastBlindEffectModifierClass` — modificadores temporários das configurações

Rótulo: "BotSettingsInGameModif". **Vivo**: usado também por flashbang (`BotFlashGrenade`), fumaça (`BotSmokeGrenade`), memória (`BotMemoryClass`) e `GClass436`. Um "pacote" de multiplicadores que `GClass615.Apply` multiplica nas configurações correntes do bot e `Dismiss` divide de volta.
- Campos (`BotLastBlindEffectModifierClass.cs:4-24`): `PrecicingSpeedCoef`, `AccuratySpeedCoef`, `LayChanceDangerCoef`, `VisibleDistCoef`, `RuntimeVisionEffectK`, `ScatteringCoef`, `PriorityScatteringCoef`, `HearingDistCoef`, `TriggerDownDelay`, `WaitInCoverCoef` (todos 1 por padrão) e `IsApplyed` (evita aplicar duas vezes).
- Dois construtores: vazio (`:26-28`) e com 9 coeficientes (`:30-41`; `WaitInCoverCoef` fica fora).

---

## 9. Comparativo: mira atual × modelo antigo

> Pedido do usuário (2026-10-28): comparar as mecânicas, dizer qual parece mais realista em combate e o esforço de cada caminho, **sem decidir**. A decisão fica para a fase de discussão ponto a ponto.

### 9.1 Mecânica a mecânica

| Mecânica | Mira atual | Modelo antigo | Mais realista |
|---|---|---|---|
| **Tempo de reação** | Calculado ao ver o alvo: ângulo a girar × distância × cobertura × movimento, até 1,5 s. A arma gira suavemente. | Não tem: a arma aponta direto (giro do `Steering`), e a espera vem do círculo. | **Atual** (humanos levam tempo para girar e enquadrar) |
| **Origem do erro** | Um ponto sorteado ao redor do alvo, refeito a cada 1 s ou a cada 2–3 puxadas. | Um círculo contínuo que fecha e abre conforme o que o bot está fazendo. | **Antigo** |
| **Recuo afetando a precisão** | Só no automático, com valor fixo por metro de distância, igual para toda arma. | A cada bala, proporcional ao recuo real da arma; inclui subida do cano. | **Antigo** |
| **Movimento** | Erro × 1,5 e tempo × 1,5 se andou, decidido no momento do sorteio. | Três faixas de velocidade: fecha devagar, para de fechar ou abre (fiação incompleta). | **Antigo** (se ligado) |
| **Giro rápido** | Aumenta o erro lateral conforme o ângulo girado. | Giro acima de 40–80°/s para de fechar ou abre o círculo. | Empate (abordagens diferentes) |
| **Assentar com o tempo** | Erro cai até 75% (PMC) segurando a mira. | O círculo fecha até o mínimo. | Empate |
| **Quando atirar** | Quando acaba o tempo de mira. | Quando o círculo fica pequeno o bastante **para aquela distância**. | **Antigo** ("disciplina de tiro") |
| **Levar tiro** | Susto: mira pula 4–18° e volta em ~0,8 s, ou atraso no tempo de mira. | Círculo abre proporcional ao dano; braço e perna feridos pioram. | Antigo nos ferimentos; atual no susto. O melhor seria os dois. |
| **Cego / fumaça** | (tratado em outros sistemas) | Para de fechar o círculo. | **Antigo** |
| **Mirar pela luneta** | Em cobertura, parado atirando, deitado ou "andando" (50%), com sorteio a cada 10 s. | 50% dos bots (fixo), quando atacam ou estão em cobertura. | **Atual** (mais contextos) |
| **Economia de munição** | Não tem. | Com pouca munição, exige tiro melhor. | **Antigo** (no servidor, desligado: só aciona com 3% do carregador) |
| **Traçante** | Não tem. | Fecha 30% mais rápido. | Antigo |
| **Erros de propósito** | Primeiros tiros por distância (0–3), tiro alto no primeiro contato com visão ruim. | Não tem. | **Nenhum**: não é realismo, é uma ferramenta de **justiça para o jogador** (dar tempo de reagir). |
| **Mira balançando** | Não tem. | Varre de um lado ao outro do alvo com onda vertical. | Discutível: parece "mão tremendo", mas a varredura é uma linha fixa esquerda-direita, previsível. |

### 9.2 Qual é mais realista em combate (opinião)

- **O modelo antigo modela melhor o "corpo" do atirador.** A precisão reage o tempo todo ao recuo da arma de verdade, ao movimento, ao giro, ao ferimento, à cegueira e à fumaça. E o bot **espera o tiro bom de acordo com a distância**: dispara rápido de perto e tem paciência de longe. É assim que um jogador humano atira.
- **A mira atual modela melhor a "cabeça" do atirador e a justiça do jogo.** Ela tem tempo de reação pelo ângulo e pela distância, giro suave, susto ao levar tiro e mais contextos para mirar pela luneta. O ponto fraco é que a precisão é um **dado jogado** a cada 1 s: entre um sorteio e outro, o bot pode correr, girar e levar recuo sem que o erro mude, e ele atira porque o relógio mandou, não porque o tiro está bom.
- **Os erros de propósito** da mira atual não são realistas, mas existem para o jogador ter chance. Tirar tudo deixaria os bots "aimbot" de longe.
- **Minha leitura:** o mais realista seria **juntar as duas**: a reação, o giro e o susto da atual, mais o círculo contínuo, a disciplina de tiro por distância, o recuo real da arma e a economia de munição do antigo. Os erros de propósito ficariam como configuração.

### 9.3 Esforço de cada caminho

**A. Manter a mira atual como está.**
- Esforço: **nenhum** no código.
- É o esqueleto que o resto do ecossistema conhece: o SAIN faz 7 patches nela (§17); MoreBots, UNTAR, ORBIT e ICM chamam a interface.
- O Cortex herda todas as limitações da §9.1 e a parte morta (pânico).

**B. Ressuscitar o `GClass530`.**
- Ligar é fácil: um postfix no construtor do `AimingManager` trocaria a entrada `CommonAiming` por um `GClass530`. **O problema é o que vem depois:**
  1. corrigir o bug do `method_4` (patch no método);
  2. ligar o movimento: o `Move` vazio nunca chama o `BotMove`, então o movimento não afeta o círculo;
  3. garantir o `Dispose` (o `AimingManager` não tem), senão os três eventos ficam assinados até o fim da raid;
  4. **recalibrar tudo**: os valores que o servidor envia hoje neutralizam o modelo antigo. `AMPLITUDE_SPEED` 0,001 congela o balanço (uma varredura levaria ~17 min); com o balanço congelado, a mira fica **sempre no lado esquerdo do alvo**, a uma distância de `distância × círculo`. `Caution` 0,03 desliga a economia de munição. A seção `Scattering` é **idêntica em todas as dificuldades** (nunca foi ajustada por dificuldade). A tabela do círculo exigido só existe para 3 classes de arma;
  5. **repor o que falta**: tempo de reação, susto, erros de propósito, `SetNextAimingDelay` (primeiro contato e gestos), status `AimComplete` e estatística pessoal;
  6. compatibilidade: com o SAIN instalado na transição, os 7 patches dele (alvo `BotAimingClass`) deixam de valer para os bots com o modelo antigo;
  7. testes em raid para calibrar a sensação.
- **Na prática, "ressuscitar" vira reescrever metade do comportamento.** O código em si é a parte fácil; a calibração é a parte cara.

**C. Híbrido: manter a moldura atual e trazer as ideias do antigo para dentro do Cortex.**
- O Cortex mantém a `BotAimingClass`, com reação, giro, susto e erros de propósito, e acrescenta um **"estado de estabilidade" próprio por bot**: um número que fecha com o tempo e abre com recuo, movimento, giro, dano, flash e fumaça.
- Esse número é usado para: (1) escalar o erro sorteado (`Float_13` ou o raio), e (2) segurar o disparo até a estabilidade atingir o exigido para a distância (condição extra no `IsReady`).
- Esforço **médio**: a lógica é pequena e as ideias já estão desenhadas e comentadas no código antigo. A calibração continua sendo o custo principal, mas parte de um modelo que já funciona.
- Pontos de atenção: com o SAIN presente, há conflito nos mesmos pontos (`method_7`, `method_13`); e a `GClass605` precisa receber a mesma lógica.

**Custo de CPU:** irrelevante nos três caminhos. O modelo antigo faz ~20 operações de ponto flutuante por bot por frame, e a mira atual quase nada; os dois somem perto do custo da visão (raycasts). **A escolha é de comportamento, não de desempenho.**

### 9.4 Opinião

Pelos critérios do projeto (realismo + otimização + não depender do SAIN para sempre), eu iria no **C**: é onde se ganha mais realismo por esforço, sem perder o que a mira atual faz bem, e sem herdar um modelo incompleto com dados de servidor que o desligam. O **B** só faria sentido se o objetivo fosse reproduzir fielmente o "jeito antigo" do Tarkov, e mesmo assim exigiria reescrever metade. O **A** é o ponto de partida natural enquanto o Cortex não tem a camada de combate. **Decisão do usuário, na fase de discussão.**

> **Inclinação do usuário (2026-10-28, ainda não é decisão formal):** manter a mira original (A), com ajustes pontuais só se necessário. O foco do Cortex é o tático: posicionamento, CQB, progressão, invasão e recuo. Argumento registrado: a mira atual já premia o bom posicionamento (o tempo de mira cresce com o ângulo a girar e cai em cobertura), e quase tudo nela se ajusta pela configuração do servidor. Ajustes pontuais candidatos: o +50% permanente do automático (C6), o recomeço da mira a cada 2–3 puxadas (C5) no CQB e os erros de primeiro contato. O híbrido (C) fica como opção futura.

---

## 10. `GClass275` — o nó de disparo

Rótulo: "Shoot". Herda `GClass177<GClass26>` (nó). Criado pelos nós `GClass178` (mira) e `GClass190` (tiro em corpo morto).
- `UpdateNodeByBrain` (`GClass275.cs:55-88`):
  - recarrega ou desliga o lança-granadas se preciso, ou tenta recarregar a arma sem munição;
  - confere fogo amigo do cano até o **alvo real** (não o ponto com erro) e, se houver amigo na linha, solta o gatilho;
  - fala (`method_0`) e chama `ShootData.Shoot()`;
  - se disparou, dispara `OnShootDone`.
  - As checagens de recarga se repetem dentro do `Shoot` (trabalho dobrado a cada frame do nó).
- `method_0` (`:90-100`): fora do silêncio (`SilentUntil`), 50% de chance de dizer a frase de combate (`EPhraseTrigger.OnFight`, com atraso de grupo); silêncio de 15 s. `WithTalk` (sempre `true`) liga isso.
- `Int_0` (`:15`): limitado à munição restante, mas começa em 0 e nunca cresce: lógica sem efeito.
- `OnShootDone` (`:20-48`, fundo `action_0`): **sem assinantes** (il-index `events`).
- Construtor `:50-53`.

---

## 11. `ShootData` — o gatilho

Subsistema criado no `BotOwner` com o `RecoilData`.
- **Estado:** `Owner`, `Player`, `GameWorld`, `RecoilData`; tempos do gatilho `NextFingerUpTime` (quando soltar), `TimeFingerDown` (última batida de recuo), `NextFingerDownCan` (quando pode apertar de novo), `LastTriggerPressd` (lido por 9 nós e camadas para decidir sair da cobertura ou parar de atacar andando), `NextLongWaitBegin` (série de tiros únicos); `Shooting`; `CanShootByState`; contadores `TriggersDownBetweenStops` e `TriggersTimeToRun` (sorteado do `Core`); `WeaponRootOffset`/`WeaponRootOffset_1` (altura da raiz da arma, usada nos cálculos de posição de tiro); `ShootController` (atalho para o controlador da arma); `BotGlobalAimingSettings_0` (atalho para a configuração de mira, sem leitura no próprio arquivo); evento `OnTriggerPressed`.
- Construtor (`ShootData.cs:59-66`).
- `Activate` (`:68-81`): ⚠️ com `CAN_STOP_SHOOT_CAUSE_ANIMATOR` ligado (Scav: `true`), assina `MovementContext.OnStateChanged` **na linha 72 e de novo na 79**. O `Dispose` (`:328-331`) cancela uma vez só: sobra uma assinatura, e o `method_1` roda duas vezes por troca de estado. Com a opção desligada, a linha 79 assina mesmo assim, ou seja, **a opção não tem efeito** além de duplicar. Também agenda `method_0` para 1 s depois no `AITaskManager` (mede a altura real da raiz da arma). ⚠️ HIPÓTESE (vazamento): a assinatura que sobra prende o `ShootData` (e por ele o `BotOwner`) ao `MovementContext` do `Player`; se o corpo do bot morto fica na raid, o grafo pode viver até o fim dela. A medir.
- `method_1` (`:93-119`): em corrida, pulo, queda, transição, porta, loot, pegar item, instalar etc. → solta o gatilho e bloqueia o tiro; nos outros estados, libera. `SetCanShootByState` (`:83-86`): o BTR força o valor.
- `Shoot` (`:164-228`):
  - não atira se: BTR bloqueou, arma branca (tenta trocar), arma não pronta, recarregando, estado bloqueado ou lança-granadas sem condição;
  - pode **disparar recarga** se a munição estiver abaixo do mínimo;
  - ao apertar: avisa o perigo (`DangerData.ShootDone`), conta tiro da cobertura, define quando soltar (`method_6`), conta `TriggersDownBetweenStops` se fora de cobertura e em pé, aperta o gatilho, chama `TriggerPressedDone` e dispara `OnTriggerPressed` (**10 assinantes vanilla**, il-index: supressão, corpo morto, `GClass168`, `GClass360`, `GClass479`, `GClass56`, `GClass597`, `GClass67`, `WarnPlayerRequest`, e o `GClass530` morto).
- `ManualUpdate` (`:126-140`), todo frame: com o gatilho apertado, faz o recuo (`method_2`) e solta quando vence o tempo ou acaba a munição.
- `EndShoot` (`:237-245`): solta e calcula a pausa até o próximo aperto (`method_5`).
- `method_5` (`:309-326`): pausa = tempo do preset da arma; para atirador de elite (`marksman`), proporcional à distância (`MARKSMAN_DIST_SEK_COEF`, entre `WAIT_NEXT_SINGLE_SHOT_LONG_MIN` e `MAX`); com `USE_SINGLE_SHOT_SERIES`, pausas longas entre séries; × 0,5–1,5 aleatório.
- `method_6` (`:333-337`): quanto tempo segurar o gatilho (`WeaponAIPreset.TriggerDownTime`).
- `method_2` (`:252-259`): bate o recuo a cada `RECOIL_DELTA_PRESS`.
- `CheckFriendlyFire` (`:142-162`) → `method_3` (`:262-301`): `Linecast` (padrão: `SHPERE_FRIENDY_FIRE_SIZE` = −1) ou `SphereCastNonAlloc` contra jogadores, começando 0,6 m à frente do cano; quem for do mesmo lado e não for o inimigo-alvo é "amigo". `method_4` (`:304-307`): jogador pelo colisor. O ramo de esfera aloca um `RaycastHit[1]` a cada chamada (não usado com o padrão).
- `ShootDoneWeapon` (`:230-235`): chamado pelo `Player` a cada bala.
- `NullShootsBetween` (`:121-124`): zera o contador ao chegar na cobertura ou deitar. `IsManySHootsOnAttack` (`:247-250`): passou do limite → `BotRun.CheckRunByShoots` manda o bot correr.
- `BlockFor` (`:339-343`): bloqueia o gatilho por um período (usado pelo `GClass109` e pelo `GClass441` ao levar dano).
- `method_0` (`:88-91`): mede a altura da raiz da arma.

---

## 12. `RecoilData` — o recuo

- `Recoil` (`RecoilData.cs:55-72`), **só no automático**: soma ao deslocamento um sorteio proporcional à distância do alvo (`RECOIL_PER_METER`; horizontal × `HORIZONT_RECOIL_COEF`; vertical limitado a `MAX_RECOIL_PER_METER`) e estende o tempo de recuperação (`RECOIL_TIME_NORMALIZE`). Guarda `LastRecoilFullOffset`, `LastRecoilSetTime` e `EndRecoilTime`.
- `LosingRecoil` (`:35-44`), **todo frame**: reduz `RemainRecoilTime` e encolhe `RecoilOffset_1` na mesma proporção.
- `RecoilOffset` (`:28`): lido pela mira (`method_13`).
- `CheckEndRecoil` (`:46-53`): **sem chamador**, e `EndRecoilCheck` nunca é escrito. `Info` (`:74-81`): sem chamador (e com a lógica invertida: devolve "-" quando há recuo).
- `Owner`; construtor `:30-33`.
- **Com o SAIN:** o `AimOffsetPatch` do SAIN monta o ponto final **sem** o recuo vanilla (`mods/SAIN/modded-multithread/SAIN/Patches/Shoot/AimDataPatches.cs:177-185`). O `LosingRecoil` continua rodando todo frame, mas o resultado é descartado.

---

## 13. Fogo de supressão — `GClass519` e `BotSuppressShoot`

**`GClass519`** (rótulo "BotSuppressData"), base abstrata da supressão por tiro e por granada (`BotSuppressGrenade`, catálogo):
- Estado: `Bool_0` (suprimindo), `EnemyInfo_0` ou `Nullable_0` (alvo: inimigo ou ponto), `CustomNavigationPoint_0`/`PointToSuppressFrom` (de onde suprimir; lido pelo nó `GClass220`), `Float_1` (limite de 15 s), `Float_0` (fim da última supressão), `Complete`/`Bool_1`.
- `method_0` (`GClass519.cs:59-68`) e `method_1` (`:70-79`): iniciam contra um inimigo ou um ponto, com 15 s de limite.
- `GetPoint` (`:81-100`): ponto a suprimir (o ponto dado, ou a última posição real do inimigo, do inimigo-alvo ou do último inimigo, à altura do peito, exceto com lança-granadas).
- `method_2` (`:102-108`): encerra, marca a hora e avisa o inimigo até quando foi suprimido (`SetSuppressEndTime`).
- `DeltaLastSupperss` (`:52-55`): tempo desde a última supressão (lido pela camada `GClass131`). `Activate`, `Dispose` abstratos; construtor `:47-50`.

**`BotSuppressShoot`**:
- `Init` (`BotSuppressShoot.cs:32-38`), `InitToPoint` (`:40-46`), `InitToPoints` (`:48-58`): iniciam a supressão; chamados por várias camadas de combate (N07).
- `Activate` (`:60-63`): assina `ShootData.OnTriggerPressed` → `method_3`.
- `method_3` (`:73-97`): conta `Shoots`; em modo lista avança `ShootIndex` até `LimitShots`; no modo simples encerra depois de `SUPPRESS_TRIGGERS_DOWN` (3) puxadas, com `SUPPRESS_BY_SHOOT_TIME` (6 s) de efeito.
- ⚠️ **Bug do modo lista:** `InitToPoints` guarda a lista em `Points` e chama `InitToPoint`, que **zera `Points`** (`:45`). O `method_3` também chama `InitToPoint` e zera de novo. Resultado: a supressão em vários pontos nunca percorre a lista; ela vira supressão simples no primeiro ponto.
- `ManualUpdate` (`:65-71`), todo frame: encerra ao vencer os 15 s.
- `Dispose` (`:99-102`). Campos sem uso: `CanShootLastTime`, `NextShootTimeCheck`. Construtor `:27-30`.
- **Com o SAIN:** o `BotShootPatch` do SAIN não dispara `OnTriggerPressed`, então a supressão vanilla não conta as puxadas e só termina pelos 15 s (§17).

---

## 14. Combate colado — `BotDogFight` e `BotDogFightStatus`

**`BotDogFightStatus`**: `none`, `dogFight` (recuar e lutar), `shootFromPlace` (atirar parado).

**`BotDogFight`**:
- `ManualUpdate` (`BotDogFight.cs:86-136`), todo frame:
  - sem inimigo-alvo → `none`;
  - saindo da cobertura com `DOG_FIGHT_AFTER_LEAVE` → `dogFight`;
  - em `none` com inimigo visível a menos de `DOG_FIGHT_IN` (3 m): tenta achar um ponto para recuar (`method_1`); achou → `dogFight`; não achou → `shootFromPlace` (`method_0`);
  - em `shootFromPlace` reavalia o recuo a cada 1 s (`PosibleCheckCanGo`);
  - acima de `DOG_FIGHT_OUT` (6 m) → `none`.
- `method_1` (`:38-73`): sem porta próxima, procura no NavMesh um ponto 1 m e depois 2 m (`DIST_TO_BACK`) **na direção oposta ao inimigo**, mais longe que `REACH_DIST`, com caminho completo (`NavMesh.CalculatePath` em `PathCached`) e não mais que 20% maior que a linha reta (`method_2`, `:167-174`).
- `ShallStartCauseHavePlace` (`:75-84`): mesma condição; chamado pelas funções `End*` de **9 camadas** (`EndShootFromPlace`, `EndLayNode`, `EndGoToEnemy`…). Como as `End*` rodam **todo frame** (N01), em combate a ≤3 m com inimigo visível isso vira `NavMesh.CalculatePath` **por frame por bot**, e cada acesso a `PathCached.corners` aloca um array novo.
- `Fight` (`:138-165`), chamado pelo nó `GClass203` uma vez por segundo (`NextRecalc`): recua se der; senão atira parado se pode acertar; senão persegue (`PursuitInProgress`, `MoveToEnemyData.TryMoveToEnemy`).
- `DogFightState`; construtor `:27-31`.

---

## 15. `BotWeaponManager` — o gerente de armas

Subsistema que agrega as armas do bot.
- **Partes** criadas no construtor (`BotWeaponManager.cs:157-185`): `PresetCollection` (`GClass465`, presets de IA por arma → `WeaponAIPreset`), `Melee`, `Stationary`, `Grenades`, `Malfunctions`, `UnderbarrelLauncherController` e `Selector` (por papel: infectados → `GClass467`, `followerBigPipe` → `GClass466`, demais → `BotWeaponSelector`). `PeriodCheckAutoFire` (`GClass25`, a cada 3 s → `method_6`).
- **Estado:** `Info` (slot → `BotWeaponInfo`), `CurrentWeaponInfo`, `ShootController`, `CurrentWeapon`, `Reload`, `IsReady`, `IsWeaponReady`, `IsMelee`, `IsNowAutomatic`, `CanBeAutomatic`, `IsCloseWeapon`, `AmbushDistance` (lido pela visão no `LookSensor.method_3`, N04a), `HaveBullets` (munição > `CriticalBulletCount`; este campo nunca é escrito, então o limite é 0), `BlockAutoFireUntil`, `BLOCK_AUTO_FIRE_PERIOD` (60, copiado como literal), `IsScatteringFixed`, `Disposed`; `Single_0`/`Single_1` (distâncias de desligar/ligar o automático). Atalhos por slot: `PistolWeaponInfo`, `MainWeaponInfo`, `SecondWeaponInfo`, `MeleeWeaponInfo`.
- `PreActivate` (`:223-228`): prepara presets, adianta o estado das mãos e pega a arma principal. `Activate` (`:187-196`): ativa as partes e assina "levei tiro" (`BeingHitAction` → `method_2`) e "bala passou perto" (`Memory.OnBulletNear` → `method_1`).
- `method_1` (`:198-204`) e `method_2` (`:206-212`) → `method_3` (`:214-221`): se o tiro veio de mais longe que `DITANCE_TO_OFF_AUTO_FIRE` (95 m), passa para **tiro único por 60 s**.
- `ManualUpdate` (`:235-243`), **todo frame**: período do automático, seletor, granadas (2 chamadas), recarga, lança-granadas.
- `method_6` (`:364-371`) → `method_7` (`:373-414`), a cada 3 s:
  - liga o automático com chance `CHANCE_TO_CHANGE_TO_AUTOMATIC_FIRE_100` (76% Scav, 94% PMC) quando o inimigo está perto o bastante;
  - volta ao único e bloqueia 60 s quando longe.
  - ⚠️ Na **primeira** troca para automático, multiplica `ScatteringPerMeter` por `AUTOMATIC_FIRE_SCATTERING_COEF` (1,5) e marca `IsScatteringFixed`. **Nunca desfaz:** o bot fica 50% mais impreciso no resto da vida, mesmo de volta ao tiro único. (As configurações são cópia por bot, `LocalBotSettingsProviderClass.GetSettings` → `.Copy()`, então o efeito não vaza para outros bots.)
- `method_4` (`:304-357`), ao pegar uma arma de fogo:
  - troca a assinatura de pane (`OnMalfunctionValidate`) e reinicia a visão (`LookSensor.Init`);
  - define arma curta/longa, distância de emboscada, tipo de cobertura (longa/curta) e a arma da mira (`AimingManager.SetWeapon`);
  - procura lanterna (`BotLight.FindLight`), atualiza o preset, recalcula o "poder" (`AIData.CalcPower`) e dispara `WeaponHandsChangedEvent` (**sem assinantes**).
  - ⚠️ Usa `ShootController.Item` (`:315`) antes de checar se `ShootController` é nulo (`:322`). O **TRL-Fixes** já protege o `UpdateHandsController` com prefix + finalizer (§17).
- `UpdateHandsController` (`:283-302`): arma de fogo → `method_4`; faca → registra a faca. `StationaryTaken` (`:230-233`) e `CheckCurMainWeapon` (`:245-259`, com duas comparações calculadas e descartadas) também chamam `method_4`.
- `method_0` (`:149-155`): troca de slot ativo → `CurrentWeaponInfo`. `method_5` (`:359-362`): troca o modo de fogo.
- `UpdateWeaponsList` (`:261-264`), `CheckWeaponReady` (`:266-272`), `InIdleState` (`:274-281`, lê o estado do Animator; usado na decisão de recarregar), `TryReloadWeaponOrUnderbarrelLauncher` (`:440-453`), `CanChangeHands` (`:455-487`).
- `Dispose` (`:416-438`): cancela as assinaturas e zera tudo.

---

## 16. `BotLight` — a lanterna

- `FindLight` (`BotLight.cs:123-135`), ao trocar de arma: procura o primeiro `LightComponent` nos acessórios (LINQ `ToList`, aloca; raro). `HaveLight`, `LightMod`.
- `UpdateLightEnable(dist)` (`:96-121`), chamado pela visão a cada 10 s (`LookSensor.method_2`, N04a):
  - se a distância de visão está abaixo de `LightOnVisionDistance` (30 m Scav, 45 m PMC), pode usar (`CanUseNow`); liga **em paz**, desliga quando não pode;
  - com a lanterna acesa, a distância de visão vira `VISIBLE_DISNACE_WITH_LIGHT` (`method_1`, `:185-192`: 43 m Scav, 100 m PMC);
  - `CurLightDist` guarda a última distância.
- `TurnOn` (`:157-175`) e `TurnOff` (`:137-155`): respeitam `CanUseBySettings` (`CAN_USE_LIGHT`), um intervalo de 3 s entre trocas (`NextCanToggleTime`, `DELAY`) e, ao desligar, não apagam com inimigo visível. Cada troca aloca um array de 1 estado. `TurnOn` é chamado **todo frame** pelo nó de mira (§1); quase sempre sai cedo.
- `IsInDarkPlace` (`:67-81`, fundo `IsInDarkPlace_1`): em lugar escuro liga sempre; ao sair, `method_0` (`:177-183`) apaga se a visão passou do limite.
- `IsEnable` (`:42-53`): estado real da lanterna.
- `FirearmController_0` (`:55-65`, fundo `FirearmController`): ⚠️ HIPÓTESE: o controlador fica guardado na primeira leitura e nunca é renovado. Se o bot troca de arma, os comandos de lanterna podem ir para o controlador antigo. A conferir em jogo.
- `Stroboscope`/`Stroboscope_1` (`BotStroboscopeLight`, catálogo) e `UpdateStrope` (`:85-88`): estroboscópio, lido por camadas de tiro e chamado pela visão.
- `NextTimeUpdaDist`: sem uso. Construtor `:90-94`.

---

## 17. Patches de mods nesta área

Lidos com `il-index patches` (123 DLLs instaladas), mais a leitura direta do `RateofFirePatch.cs` do SAIN (o alvo dele, `ShootData.Shoot`, não apareceu no índice de patches; vem por `AccessTools.Method(typeof(ShootData), nameof(ShootData.Shoot))`).

| Alvo | Mod | Patch | O que muda (resumo; detalhe no bloco do SAIN) |
|---|---|---|---|
| `BotAimingClass.method_7` | SAIN | `AimTimePatch` (prefix) | tempo de mira próprio |
| `BotAimingClass.method_13` | SAIN | `AimOffsetPatch` (prefix) | ponto final = alvo + erro × assentar; **sem recuo e sem tiro ruim vanilla** |
| `BotAimingClass.method_11` | SAIN | `BotAimSteerPatch` (prefix) | giro da mira |
| `BotAimingClass.LoseTarget` / `set_Status` | SAIN | `HardAimDisablePatch1` / `2` | ADS próprio |
| `BotHitAffectClass.Affect` / `DoAffection` | SAIN | `HitAffectApplyPatch` / `DoHitAffectPatch` | susto próprio |
| `ShootData.Shoot` | SAIN | `BotShootPatch` (prefix, substitui) | cadência e rajada próprias |
| `BotLight.TurnOn` / `UpdateLightEnable` / `method_0` | SAIN | `BotLightTurnOnPatch` / `UpdateLightEnablePatch` / `2` | lanterna própria |
| `BotSteering.SetYAngle` / `Steering` | SAIN | `BotSteeringPitchLimitPatch` / `SmoothTurnPatch` | giro do corpo (N05) |
| `BotWeaponManager.UpdateHandsController` | TRL-Fixes | `BotWeaponManagerSafetyPatch` (prefix + finalizer) | protege o nulo do `method_4` |

**Achado (a confirmar no bloco do SAIN):** o `BotShootPatch` reescreve o `Shoot` e **pula** quatro efeitos vanilla:
1. o evento `OnTriggerPressed` (10 assinantes vanilla, incluindo a contagem da supressão);
2. `DangerData.ShootDone`;
3. `ShootsFromCover++`;
4. `TriggersDownBetweenStops` (que faz o bot correr depois de muitos tiros, `BotRun.CheckRunByShoots`).

Com o SAIN, esses comportamentos vanilla ficam mudos.

---

## 18. Conclusões do bloco para o Cortex

| # | Conclusão | Uso |
|---|---|---|
| C1 | O SAIN **não substitui** a mira vanilla: usa a `BotAimingClass` como esqueleto e troca 7 pontos + o `Shoot`. | Ao substituir o SAIN, o Cortex herda a moldura vanilla e precisa decidir a própria mira em cima dela (caminhos da §9.3). |
| C2 | A mira atual já tem reação por ângulo e distância, giro suave, assentar com o tempo, susto e erros de propósito. | Base reaproveitável; não reinventar. |
| C3 | O modelo antigo tem as mecânicas mais "físicas" (círculo contínuo, disciplina de tiro por distância, recuo real da arma, economia de munição), mas está incompleto e desligado pelos dados do servidor. | Fonte de ideias para o híbrido (§9.3 C). Decisão do usuário. |
| C4 | Pânico da mira morto (`Panic` sem chamador). | Se o Cortex quiser pânico, precisa ligar (ou fazer o próprio). |
| C5 | Recálculo completo a cada 2–3 puxadas define o ritmo de rajadas do vanilla. | Conhecer antes de mexer em cadência. |
| C6 | Automático piora a dispersão 50% para sempre na primeira troca. | Bug de design; o Cortex pode corrigir (desfazer ao voltar ao único). |
| C7 | `ShootData` assina `OnStateChanged` duas vezes e cancela uma; a opção `CAN_STOP_SHOOT_CAUSE_ANIMATOR` não tem efeito. | Candidato a correção; medir retenção. |
| C8 | Supressão em lista presa no primeiro ponto. | Bug vanilla; corrigir se o Cortex usar supressão em lista. |
| C9 | `BotDogFight` faz `NavMesh.CalculatePath` por frame em combate a ≤3 m (via `End*`), com alocação de `corners`. | Custo localizado; limitar a frequência no Cortex. |
| C10 | Código morto: `GClass530`, `BotScatteringDataClass`, `ScatteringSettingsClass.SetWeapon`, `PriorityScatter*`, `RecoilData.CheckEndRecoil`/`Info`, eventos `OnShootDone`/`OnSettingsTarget`/`WeaponHandsChangedEvent`, vários campos; desenho de depuração a cada bala (`ShootDone`). | Inventário de corte; sem custo relevante exceto o `ShootDone`. |
| C11 | Com o SAIN, o recuo vanilla é calculado todo frame e descartado; e o `Shoot` dele pula 4 efeitos vanilla. | Confirmar no bloco do SAIN; o Cortex deve decidir quais efeitos manter. |
| C12 | A `GClass605` é cópia da mira comum. | Toda mudança de mira precisa ser feita nas duas. |

## 19. Pendências para os próximos blocos
1. **N05:** `BotMover.method_16` (quem chama `Move` da mira), `BotSteering.SetXAngle`/`SetYAngle` (giro do corpo, `RotateX`/`RotateY`), `BotMemoryClass.method_8` (`GetHit`), `DangerData.ShootDone`.
2. **N06:** `EnemyInfo.method_18`/`method_19`/`SetVisible` (erros de primeiro contato e atraso de mira), `BotRun.CheckRunByShoots`, `BotLay.CanShootPos`.
3. **N07/N10:** camadas que iniciam supressão e dogfight; nós `GClass178` (e filhos), `GClass190`, `GClass191`, `GClass203`, `GClass220`.
4. **Catálogo (N11–N12):** `BotWeaponSelector`, `BotReload`, `BotWeaponInfo`, `BotUnderbarrelLauncherController`, `GClass465`/`WeaponAIPreset` (tempos de gatilho), `BotStroboscopeLight`, `BotGrenadeController`, `BotSuppressGrenade`. **Avisar o Gemini que o `BotLight` saiu do catálogo** (está aqui).
5. **SAIN:** confirmar os 4 efeitos pulados pelo `BotShootPatch` e o descarte do recuo vanilla; ler os 7 patches de mira.
6. **Em jogo:** medir a retenção da assinatura dupla do `ShootData` e testar a hipótese do controlador de lanterna guardado.

## Checklist de cobertura (N04b)
Conferida com `checar_cobertura.py` contra [`N04b-inventario-membros.md`](N04b-inventario-membros.md), por seção de tipo, com a checagem de frases-padrão.
