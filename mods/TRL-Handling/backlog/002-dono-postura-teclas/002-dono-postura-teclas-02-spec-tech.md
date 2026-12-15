# 002 — Dono da postura e teclas · Spec Técnica

**Mod:** TRL-Handling
**Spec funcional:** [002-dono-postura-teclas-01-spec.md](002-dono-postura-teclas-01-spec.md)
**Criado:** 2026-12-14

> Fonte primária: `references/eft-decompiled/Assembly-CSharp/` (EFT 0.16.9) e `mods/Climbable Ladders/modded/ladders.bep/`. Comportamento de referência: `mods/TRL-StancesAndMobility/modded/StanceManager.cs` (código novo, D-1).

Memória do mod: não existe. Docs técnicos lidos: `docs/technical/spt-antipatterns.md` (obrigatório), `docs/technical/trl-mechanic-usage-registry.md` (mecânica nova). Sem pacote FIKA neste item. Os pontos de evento foram levantados por um subagente de pesquisa e as linhas principais foram conferidas pelo Claude.

**Stubs = código.** Os stubs da §5 foram escritos direto em `modded/` e compilados (0 erros, 0 avisos) antes da revisão, para provar que compilam. A revisão técnica lê o código; as correções dela entram no código e na seção "Revisão 01 aplicada".

### Termos criados nesta spec

**Instância local** — o objeto do jogador local (o `Player`, o `MovementContext` ou o `ProceduralWeaponAnimation` dele). Patch em método compartilhado com bots e observados compara a instância recebida com a instância local antes de agir.

## 1. Estratégia

- **Uma mecânica `StancesFeature`** (`Features/StancesFeature.cs`) liga com a sessão do H-001, `Enable Stances`, a chave geral e os valores do servidor (`IsMechanic`, `NeedsServerValues`, `NeedsLocalPlayer`). Ao ligar, cria um `PostureOwner` (o dono da postura), assina dois eventos na instância local, lê o estado atual das travas uma vez, aplica o Low Ready inicial e cria o componente de entrada `StanceInput`. Ao desligar, desfaz tudo e o dono volta à Stance 0 com evento (motivo `Off`).
- **Travas por evento**, nunca por quadro:

| Trava | Gancho | Tipo |
|---|---|---|
| Deitar | `MovementContext.OnPoseChanged` na instância local | evento |
| Arma fixa | `Player.OnHandsControllerChanged` na instância local, recalculando `MovementContext.IsStationaryWeaponInHands` | evento |
| Apoio ativo | postfix em `ProceduralWeaponAnimation.SetMountingData` | patch, filtro de instância |
| Bipé | postfix no setter `ProceduralWeaponAnimation.IsBipodUsed` | patch, filtro de instância |
| Escada | postfix em `PlayerLadderController.Init` e prefix em `OnDestroy` (Climbable Ladders, tipo resolvido uma vez) | patch opcional, filtro pelo gameObject |

- **Teclas por quadro** no `StanceInput` (MonoBehaviour num GameObject próprio, só com a mecânica ligada). Sem tecla apertada, o custo é ler até 5 `GetKeyDown` e um `GetKey`. As condições (vivo, sem trava, não deitado, arma de fogo, não mirando) só são lidas quando há tecla. A mira não precisa de evento neste item: é conferida no momento da tecla (o reenvio ao mirar, ST-04, é do H-007).
- **Bloqueio da velocidade pela roda:** prefix em `Player.ChangeSpeed` (como o `PlayerChangeSpeedPatch` do StancesAndMobility), com saída rápida por `IsYourPlayer`. **Ligado uma vez no `Awake`** (PA-01-01: alvo pequeno), inerte sem a mecânica ligada; única exceção ao princípio "patches só na sessão".
- **Bloqueio do apoio ativo (PM-07):** mecânica própria `ActiveMountBlockFeature` (chave própria, padrão TRL R1), prefix em `Player.TryMountWeapon`.
- **Ponto público:** `HandlingApi` (`Api/HandlingApi.cs`) com `ApiVersion`, `Posture` e o evento `PostureChanged`.

## 2. Pontos de patch e eventos

| Alvo | Arquivo:linha | Virtual? | Dispara para outros? | Uso |
|---|---|---|---|---|
| `MovementContext.OnPoseChanged` (`Action<int>`) | [MovementContext.cs:1517](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1517); chamado no setter `IsInPronePose` depois de gravar (`:676-720`) | evento | sim, mas assinado só na instância local | trava Prone = `IsInPronePose` |
| `Player.OnHandsControllerChanged` | [Player.cs:25532](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25532); setter `HandsController` `:25149` (overrides `ClientPlayer`, `NetworkPlayer`, FIKA `ObservedPlayer` chamam base) | evento | assinado só na instância local | trava Stationary |
| `MovementContext.IsStationaryWeaponInHands` | [MovementContext.cs:1446](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1446) | calculado | — | lido no evento de mãos |
| `ProceduralWeaponAnimation.SetMountingData(bool,bool)` | [ProceduralWeaponAnimation.cs:866](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Animations/ProceduralWeaponAnimation.cs#L866); entrada `MovementContext.cs:2982`, início da saída `:2989`, saída final `:3012` | não | sim (bots; FIKA observado em `ObservedMovementContext.cs:327`) | trava Mount; filtro `__instance == local.ProceduralWeaponAnimation` |
| setter `ProceduralWeaponAnimation.IsBipodUsed` | [ProceduralWeaponAnimation.cs:715](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Animations/ProceduralWeaponAnimation.cs#L715); gravado em `Player.cs:10783`, `:12893`, `PWA :1146` | não (corpo grande) | sim | trava Bipod; mesmo filtro |
| `Player.ChangeSpeed(float)` | [Player.cs:25795](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25795) | não | sim, bots com frequência (`BotMover.cs:930`, `:985`) | prefix; `IsYourPlayer` primeiro |
| `Player.TryMountWeapon()` | [Player.cs:26218](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L26218); chamado só pela entrada local (`Class1728.cs:154`) | não | não | prefix PM-07; `IsYourPlayer` por segurança |
| `tarkin.ladders.bep.PlayerLadderController.Init(Ladder)` | `mods/Climbable Ladders/modded/ladders.bep/PlayerLadderController.cs:86`; componente criado só no jogador local (`Patch_InteractionContextHelper_GetAvailableActions.cs:52`) | não | não | trava Ladder ligada; filtro pelo gameObject |
| `PlayerLadderController.OnDestroy()` (privado) | mesmo arquivo `:728` (sempre roda) | não | não | trava Ladder desligada |

Escolhas e diferenças em relação ao StancesAndMobility:
- O apoio usa `PWA.IsMountedState` (como o mod antigo), que cai para `false` já no **início** da saída (`MovementContext.cs:2989`); a trava solta antes de a animação de saída terminar. Igual ao comportamento atual.
- O bipé trava quando está **aberto** (`IsBipodUsed` espelha `BipodState`, `Player.cs:12220`), igual ao mod antigo.
- `GameWorld.MainPlayer` (`GameWorld.cs:572`) e `Player.IsYourPlayer` (`Player.cs:25372`) vêm da sessão do H-001 (`HandlingSession.TryResolvePlayer`).

## 3. Novas propriedades F12 (BepInEx)

Seção `2. Stances`, todas não avançadas. Textos completos em [PROPRIEDADES.md](../../PROPRIEDADES.md).

| Chave | Tipo | Padrão |
|---|---|---|
| `Enable Stances` | bool | `true` |
| `Stance 0 - Vanilla In Cycle` | bool | `false` |
| `Stance 1 - High Ready In Cycle` / `Stance 2 - Low Ready In Cycle` / `Stance 3 - Custom In Cycle` | bool | `true` |
| `Stance Cycle Hotkey` | KeyCode | `None` |
| `Stance 0 - Vanilla Hotkey` … `Stance 3 - Custom Hotkey` | KeyCode | `None` |
| `Mouse Wheel Stance Change` | bool | `true` |
| `Mouse Wheel Modifier Key` | KeyCode | `LeftAlt` |
| `Mouse Wheel Scroll Mode` | `Linear` / `Cycle` | `Linear` |
| `Start In Low Ready` | bool | `true` |
| `Block Active Mount In Stance` | bool | `true` |
| `9. Debug` / `Debug Log H-002 (Stance Owner)` (avançada) | bool | `false` |

Padrões iguais aos do StancesAndMobility 2.29.1 (`SAM/Plugin.cs:537-608`, `:769-816`, `:840`, `:1054`). `Enable Stances` e `Block Active Mount In Stance` assinam `AnyToggleChanged` (ligam e desligam na hora).

## 4. Arquivos do mod

| Ação | Arquivo | Resumo |
|---|---|---|
| CRIAR | `modded/Core/PostureOwner.cs` | `PostureLock` (bits), `PostureOwner` (`Request`, `SetLock`, `TurnOff`) |
| CRIAR | `modded/Api/HandlingApi.cs` | `PostureChangeReason` e `HandlingApi` públicos |
| CRIAR | `modded/Features/StancesFeature.cs` | mecânica, eventos, travas iniciais, Low Ready, `StanceInput` |
| CRIAR | `modded/Features/ActiveMountBlockFeature.cs` | mecânica PM-07 |
| CRIAR | `modded/Patches/StancePatches.cs` | `MountingDataPatch`, `BipodUsedPatch`, `ChangeSpeedPatch`, `TryMountWeaponPatch`, `LadderPatches` + `LadderEnterPatch`/`LadderExitPatch` |
| MODIFICAR | `modded/Core/HandlingConfig.cs` | chaves da seção `2. Stances`; `Order` no `ConfigurationManagerAttributes` |
| MODIFICAR | `modded/Core/ItemLog.cs` | `ItemLog.Stances` (H-002) |
| MODIFICAR | `modded/Core/HandlingSession.cs` | `StartPostureDone` |
| MODIFICAR | `modded/Plugin.cs` | 0.3.0; registra as duas mecânicas |
| MODIFICAR | `modded/TRL-Handling.csproj` | 0.3.0; referência `UnityEngine.InputLegacyModule` |
| MODIFICAR | `modded/Server/TRL-Handling.Server.csproj`, `HandlingServerMetadata.cs` | 0.3.0 (versão das duas partes andando junto; sem mudança de código) |

## 5. Stubs de código

Escritos e compilados em `modded/` (arquivos da §4). Pontos de desenho:

- `PostureOwner.Request` recusa todo motivo diferente de `Off` e `Lock` enquanto há trava; `SetLock` só age quando o conjunto de travas muda e força a Stance 0 se alguma ficou ativa.
- `HandlingApi.RaisePostureChanged` chama cada assinante num `try/catch` próprio (`GetInvocationList`, só na troca).
- `StancesFeature.OnDisable` é seguro com estado parcial (o `Feature.TurnOn` chama `OnDisable` quando `OnEnable` falha no meio).
- Patches da escada entram na lista de patches da mecânica dentro do `OnEnable`, antes de o `Feature.TurnOn` ligar a lista; sem o Climbable Ladders, não existem (um alvo ausente quebraria a mecânica inteira).
- O alvo dos patches da escada fica em campos estáticos de `LadderPatches`, para não depender de quando o `ModulePatch` pede o alvo (não conferido no código do SPT).

## 6. Fluxo de dados

```
Tecla/roda ─► StanceInput.Update (por quadro, medido) ─► CanUseKeys ─► PostureOwner.Request(alvo, Key)
Deitar      ─► MovementContext.OnPoseChanged ─┐
Mãos        ─► Player.OnHandsControllerChanged ┼► PostureOwner.SetLock ─► (trava) Set(0, Lock)
Apoio/bipé  ─► postfix PWA (instância local) ──┤
Escada      ─► postfix Init / prefix OnDestroy ┘
PostureOwner.Set ─► log [H-002] ─► HandlingApi.PostureChanged (CustomClasses, H-003, H-007…)
Sync (F12, chave geral, valores, fim da sessão) ─► StancesFeature.On/OnDisable ─► TurnOff ─► Set(0, Off)
```

## 7. Riscos e dependências

- **Inline do JIT** em `Player.ChangeSpeed` (método pequeno): por isso o patch liga no `Awake`, como no StancesAndMobility (PA-01-01); confirmar no teste T-002-02.
- **Hideout:** o `HideoutPlayer` tem `MovementContext` e `ProceduralWeaponAnimation`; se algo faltar, o `OnEnable` falha, a mecânica fica desligada na sessão e o log avisa.
- **Mecânica ligando em cima da escada:** leitura única do componente no `OnEnable` (PA-01-10).
- **StancesAndMobility instalado** com a roda dele ligada: os dois reagem ao Alt + roda (guia de convivência).
- **Ordem no `Sync`:** `ActiveMountBlockFeature` vem depois da `StancesFeature`; o patch dele lê `StancesFeature.CurrentOwner` e deixa passar quando é nulo.

## 8. Checklist de implementação

- [x] `PostureOwner` e `PostureLock`
- [x] `HandlingApi` público
- [x] Chaves do F12 e `ItemLog.Stances`
- [x] `StancesFeature` com eventos, travas iniciais, Low Ready e `StanceInput`
- [x] Patches de apoio, bipé, velocidade, apoio ativo e escada
- [x] `ActiveMountBlockFeature`
- [x] Versão 0.3.0 nas duas partes; compilar Release e Debug sem avisos

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | Usa a sessão do H-001; `OnDisable` desfaz assinaturas, destrói o GameObject e solta o dono |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | Eventos só na instância local; patches de PWA por instância, `ChangeSpeed`/`TryMountWeapon` por `IsYourPlayer`, escada pelo gameObject |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | ✅ | Nenhum alvo ofuscado; alvos não virtuais; setter `HandsController` virtual com todos os overrides chamando base (§2) |
| 4 | Mudança de estado via API canônica do EFT — AP-04 | ✅ | Não muda estado do jogo; só recusa `ChangeSpeed` e `TryMountWeapon` (pedidos de entrada) |
| 5 | Estado entre raids | ✅ | Dono e travas por ligação da mecânica; `StartPostureDone` na sessão |
| 6 | Semântica/defaults/faixas de cada ConfigEntry — AP-05 | ✅ | §3, iguais ao StancesAndMobility |
| 7 | Re-invocação de método patcheado — AP-07 | N/A | Nenhum patch chama o próprio alvo |
| 8 | Flags/caches validados contra o contexto atual — AP-08 | ✅ | Instância local relida em cada patch (`Active.LocalPlayer.ProceduralWeaponAnimation`) |
| 9 | Patch-point reconfirmado no dump — AP-09 | ✅ | Linhas da §2 lidas no Assembly 0.16.9 |
| 10 | Skill EFT como lever — AP-10 | N/A | Nenhuma |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote (H-007) |

## Revisão 01 aplicada (2026-12-14)

Os 13 pontos da [review 01](002-dono-postura-teclas-03-spec-tech-review-01.md) entraram no código, versão 0.3.1. Mudanças que alteram esta spec:
- `ChangeSpeedPatch` sai da lista de patches da mecânica e liga no `Plugin.Awake` (PA-01-01).
- Base (`Core/Feature.cs`, `Core/HandlingPatch.cs`, `Core/ThrottledLog.cs`): `OnEnabled` depois de ligado, trava de reentrada, alvo conferido antes de ligar, desligar à prova de falha por patch, limite de log por item e contexto (PA-01-02, 04, 05, 07, 08).
- Escada resolvida pelo plugin carregado e lida uma vez ao ligar (PA-01-06, 10).
- `HandlingApi.ApiVersion` passa a ser propriedade (PA-01-03).
- Só a entrada de teclas é medida no cronômetro (PA-01-12).

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec técnica criada; código escrito e compilado como stubs (0.3.0) |
| 2026-12-14 | Review 01 aplicada (PA-01-01 a PA-01-13), 0.3.1 |
