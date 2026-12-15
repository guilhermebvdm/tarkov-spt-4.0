# 001 — Esqueleto do mod · Spec Técnica

**Mod:** TRL-Mobility
**Spec funcional:** [001-esqueleto-mod-01-spec.md](001-esqueleto-mod-01-spec.md)
**Criado:** 2026-12-14

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`.

Memória do mod: não existe (`mods/TRL-Mobility/memory/` ainda não foi criada). Lições usadas de outro mod: `mods/TRL-StancesAndMobility/memory/sessions.md` (chave com `=` derrubou o carregamento; configuração lida antes dos patches desde a v2.3.0). Docs técnicos lidos: `docs/technical/spt-antipatterns.md` (obrigatório). Sem pacote FIKA neste item.

Mesma arquitetura da base do TRL-Handling (`mods/TRL-Handling/backlog/001-base-mod/001-base-mod-02-spec-tech.md`), para os dois mods se comportarem igual no ciclo de sessão e no F12. As linhas do Assembly abaixo foram relidas nesta spec, não copiadas de lá.

### Termos criados nesta spec

**Sessão** — período em que o jogador está numa raid ou com o hideout na tela; único período em que recursos do mod rodam.<br>
**Recurso** — parte do mod que liga e desliga sozinha (patches, componentes e estado próprios); cada mecânica dos itens 002 a 009 é um recurso.<br>
**Recurso de mecânica** — recurso que age no próprio personagem; obedece à chave geral. A tela de depuração não é de mecânica.<br>
**Sincronizar** — recalcular quais recursos devem estar ligados (sessão ativa, chave própria, chave geral, jogador local existe) e ligar ou desligar só a diferença.

## 1. Estratégia

O `Awake` registra a configuração primeiro; se falhar, o mod fica desligado no boot inteiro e o jogo segue vanilla. Depois liga **só os cinco patches de ciclo**, que disparam por evento e nunca por quadro:

- **Início da raid:** postfix em `GameWorld.OnGameStarted` ([GameWorld.cs:2584](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2584)). Nenhum override no Assembly (busca por `override void OnGameStarted` vazia no Assembly e no FIKA). O mod ignora `NarrateGameWorld` ([NarrateGameWorld.cs:1](../../../../references/eft-decompiled/Assembly-CSharp/NarrateGameWorld.cs#L1), cenas de comerciante) e `HideoutGameWorld` ([HideoutGameWorld.cs:3](../../../../references/eft-decompiled/Assembly-CSharp/HideoutGameWorld.cs#L3)).
- **Fim da raid:** prefix em `GameWorld.Dispose` ([GameWorld.cs:2115](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2115)), que o jogo registra para descarte antes do trecho que destrói o objeto do mundo ([TarkovApplication.cs:2734-2740](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L2734)); assim os jogadores ainda existem quando a sessão termina (ordem de descarte ⚠️ não verificada em jogo). Overrides chamam a base: [ClientGameWorld.cs:324-328](../../../../references/eft-decompiled/Assembly-CSharp/EFT/ClientGameWorld.cs#L324), `references/fika-plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:121-123`, `references/fika-plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:109-111`. Prefix em `GameWorld.OnDestroy` ([GameWorld.cs:2111](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2111)) fica como sinal de reserva (overrides chamam a base: [ClientGameWorld.cs:219-223](../../../../references/eft-decompiled/Assembly-CSharp/EFT/ClientGameWorld.cs#L219), [ClientNetworkGameWorld.cs:61-65](../../../../references/eft-decompiled/Assembly-CSharp/ClientNetworkGameWorld.cs#L61)). Achado trazido pela sessão TRL-Handling e conferido aqui. A destruição do mundo acontece em todos os jeitos de sair (extração, morte, MIA, menu, fim da sessão FIKA, desconexão), por isso `BaseLocalGame.Stop` não é usado.
- **Hideout:** a sessão segue a tela, não o mundo, porque o mundo do hideout continua carregado no menu. Controle do hideout = tipo aninhado de `TarkovApplication` (`GClass2301` nesta build; `HideoutControllerAccess`, [TarkovApplication.cs:1308](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L1308)), achado pelos métodos públicos `HideHideout` + `UnloadHideout`.
  - **Abrir:** postfix em `method_10` ([TarkovApplication.cs:467-477](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L467)), chamado em `:213`; recria o `Singleton<GameWorld>` em `:469` e a câmera do jogador.
  - **Fechar:** prefix em `HideHideout` (`:461-465`).
  - **Descarregar:** prefix em `UnloadHideout` (`:415`, `async`; o prefix roda antes do primeiro `await`).
- **Jogador local:** `GameWorld.MainPlayer` ([GameWorld.cs:572](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L572)), gravado em `RegisterPlayer` ([GameWorld.cs:2260](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2260), atribuição em `:2277` quando `IsYourPlayer`). Se não existir no início da sessão (entrada tardia no FIKA), o mod assina `GameWorld.OnPersonAdd` ([GameWorld.cs:991](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L991), disparado em `:2305`, depois da atribuição) **só enquanto espera**, e sincroniza quando o jogador local chega. No hideout o jogador é `HideoutPlayer` com `IsYourPlayer = true` ([HideoutPlayer.cs:325](../../../../references/eft-decompiled/Assembly-CSharp/EFT/HideoutPlayer.cs#L325)).

**Identificador de cada patch no Harmony:** o `ModulePatch` do SPT usa o nome curto da classe como identificador, e `Disable()` remove todos os patches do alvo com esse identificador (`SPT.Reflection.Patching.ModulePatch`, construtor `new Harmony(name ?? GetType().Name)` e `Disable`, lidos na DLL instalada). Dois mods com uma classe de patch de mesmo nome (o TRL-Handling também tem `RaidStartPatch`) desligariam o patch um do outro. Todo patch do TRL-Mobility herda de `MobilityPatch`, que usa `com.trl.mobility.<Nome>`. Achado trazido pela sessão TRL-Handling e conferido aqui.

Os recursos ligam e desligam os próprios patches com `ModulePatch.Enable()`/`Disable()`, no modelo do `SyncPatches` do BodyCamera (`mods/BodyCamera/modded-V2/Plugin.cs:471-588`).

**Alternativa descartada:** ligar todos os patches no `Awake` e conferir a sessão dentro de cada um (`spt-mod-best-practices` §2). A reanálise (§5.1 regra 1) decidiu o contrário: patch desligado custa zero.

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`EFT/GameWorld.cs:2584`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2584) `GameWorld.OnGameStarted` | Postfix | Início da sessão de raid |
| [`EFT/GameWorld.cs:2115`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2115) `GameWorld.Dispose` | Prefix | Fim da sessão de raid, com os jogadores ainda existindo |
| [`EFT/GameWorld.cs:2111`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2111) `GameWorld.OnDestroy` | Prefix | Sinal de reserva do fim (o `End` é idempotente) |
| [`EFT/TarkovApplication.cs:467`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L467) `GClass2301.method_10` | Postfix | Início da sessão de hideout |
| [`EFT/TarkovApplication.cs:461`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L461) `GClass2301.HideHideout` | Prefix (R-08: `ApplyChanges()` vem antes e uma exceção nele pularia um postfix) | Fim da sessão de hideout (mundo continua carregado) |
| [`EFT/TarkovApplication.cs:415`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L415) `GClass2301.UnloadHideout` | Prefix | Fim da sessão de hideout antes de ir para a raid |

Evento (sem patch): [`EFT/GameWorld.cs:991`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L991) `GameWorld.OnPersonAdd`, assinado só enquanto o jogador local não existe.

## 3. Novas propriedades F12 (BepInEx)

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `1. General` | `Enable Mod (Global)` | bool | `true` | — | — | Chave geral. Desligada, nenhuma mecânica do TRL-Mobility age no seu personagem; você continua vendo os outros jogadores usarem as mecânicas. Vale na hora, também no meio da raid. |
| `9. Debug` | `Debug Overlay` | bool | `false` | — | — | Mostra na tela o custo de cada recurso do TRL-Mobility em ms por quadro (média e pico) e o total contra a meta de 0,05 ms. Só aparece na raid e no hideout. Desligado, a tela não existe e nada é medido. |
| `9. Debug` | `Dev Test Feature` | bool | `false` | — | sim | Teste de desenvolvimento: recurso vazio que liga e desliga sem efeito no jogo, para conferir o ciclo de raid e hideout no log. |
| `9. Debug` | `Dev Test Feature Fails` | bool | `false` | — | sim | Teste de desenvolvimento: faz o recurso de teste falhar ao ligar, para conferir que a falha fica isolada e gera um único aviso no log. |

Nenhum nome usa os caracteres proibidos pelo BepInEx (`= \n \t \ " ' [ ]`, conferido em `BepInEx.Configuration.ConfigDefinition` do BepInEx instalado). As chaves de teste ficam na build publicada (e não só com o símbolo `DEBUG`) porque o `/compile-mod` compila sempre em `Release` (`.agents/scripts/compile-mod.sh:519`); com padrão desligado e marcadas como avançadas, não aparecem para quem não marca "Advanced settings".

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `mods/TRL-Mobility/mod.json` | CRIAR | Metadados do repo: `spt_version` 4.0.13, `version_base` 0.1.0, licença a decidir na publicação |
| `mods/TRL-Mobility/README.md` | CRIAR | O que o mod é, instalação, obrigatoriedade no FIKA (`client.mods.required`) |
| `mods/TRL-Mobility/PROPRIEDADES.md` | CRIAR | As quatro chaves da §3 |
| `mods/TRL-Mobility/CHANGELOG.md` | CRIAR | 0.1.0 |
| `modded/TRL-Mobility.csproj` | CRIAR | `netstandard2.1`, `AssemblyName` TRL-Mobility, versão 0.1.0 nos três campos, só 8 referências (sem Fika.Core) |
| `modded/Plugin.cs` | CRIAR | `BepInPlugin`, configuração primeiro, registro dos recursos, patches de ciclo |
| `modded/Core/MobilityConfig.cs` | CRIAR | `Config.Bind` das quatro chaves; evento único de mudança |
| `modded/Core/MobilitySession.cs` | CRIAR | Estado da sessão num objeto só: tipo, mundo, jogador local |
| `modded/Core/SessionLifecycle.cs` | CRIAR | `Begin`/`End` idempotentes, `Sync`, espera do jogador local |
| `modded/Core/Feature.cs` | CRIAR | Base dos recursos: patches próprios, liga e desliga com falha isolada |
| `modded/Core/CostMeter.cs` | CRIAR | Medição por recurso sem alocação (`Stopwatch.GetTimestamp`), só com a tela ligada |
| `modded/Core/ThrottledLog.cs` | CRIAR | Log de erro com limite de repetição |
| `modded/Features/DebugOverlayFeature.cs` | CRIAR | Recurso da tela de depuração + componente criado e destruído com ele |
| `modded/Features/DevTestFeature.cs` | CRIAR | Recurso de teste |
| `modded/Patches/SessionPatches.cs` | CRIAR | Base `MobilityPatch` (identificador único no Harmony) e os seis patches de ciclo da §2 |

## 5. Stubs de código

Os stubs são o próprio código em `mods/TRL-Mobility/modded/`, compilado com `/compile-mod TRL-Mobility` (sem `--install`) em 2026-12-14 22:06: `TRL-Mobility.dll` 0.1.0, 20.992 bytes, 0 avisos, 0 erros. Trechos centrais:

```csharp
// modded/Core/SessionLifecycle.cs (decisão de cada recurso)
bool want = s != null
            && f.ToggleOn
            && (!f.IsMechanic || Plugin.Cfg.MasterEnabled.Value)
            && (!f.NeedsLocalPlayer || s.TryResolvePlayer());
f.SetActive(want, s);
```

```csharp
// modded/Core/SessionLifecycle.cs (jogador local que chega depois do início)
// ref: Assembly-CSharp/EFT/GameWorld.cs:991 (OnPersonAdd), invocado em :2305 depois de MainPlayer ser gravado em :2277
private static void WaitForPlayer(GameWorld world)
{
    if (_waitingWorld != null) return;
    _waitingWorld = world;
    world.OnPersonAdd += OnPersonAdd;
}
```

```csharp
// modded/Patches/SessionPatches.cs (fim da sessão só para o mundo da sessão)
// ref: Assembly-CSharp/EFT/GameWorld.cs:2111; overrides chamam a base: ClientGameWorld.cs:219-223, ClientNetworkGameWorld.cs:61-65
[PatchPrefix]
private static void Prefix(GameWorld __instance)
{
    MobilitySession? s = SessionLifecycle.Current;
    if (s != null && ReferenceEquals(s.World, __instance)) SessionLifecycle.End("world destroyed");
}
```

## 6. Fluxo de dados

```
Boot:    Plugin.Awake → MobilityConfig (falhou? mod desligado) → registra recursos → liga só os 6 patches de ciclo
Raid:    GameWorld.OnGameStarted (GameWorld.cs:2584) → RaidStartPatch → SessionLifecycle.Begin(Raid)
           → MobilitySession (jogador: GameWorld.cs:572; ausente? assina OnPersonAdd :991)
           → Sync → para cada recurso: sessão? chave própria? chave geral (se mecânica)? jogador? → SetActive
         fim (qualquer jeito): GameWorld.Dispose (:2115), reserva GameWorld.OnDestroy (:2111) → End → Sync desliga tudo → CostMeter.Reset
Hideout: abrir → method_10 (TarkovApplication.cs:467) → Begin(Hideout) → Sync
         fechar → HideHideout (:461) → End   |   ir para a raid → UnloadHideout (:415) → End (se ainda aberta)
F12:     SettingChanged de qualquer das quatro chaves → Sync (liga ou desliga só a diferença)
Custo:   recurso: t = CostMeter.Begin(); trabalho; CostMeter.End(slot, t)  → DebugOverlay.LateUpdate fecha o quadro
```

`Begin` com sessão aberta em outro mundo encerra a anterior antes. `End` é idempotente e desassina `OnPersonAdd` se ainda estiver esperando.

## 7. Riscos e dependências

- **Nomes gerados do hideout:** `GClass2301` e `method_10` mudam entre versões do jogo; o SPT 4.0 está preso ao EFT 0.16.9. O tipo é resolvido por assinatura; `method_10` por nome, com falha isolada (o hideout fica sem sessão, a raid segue funcionando, um erro no log do boot).
- **`MainPlayer` no hideout e no headless:** ⚠️ não verificado em jogo. Se o hideout não chamar `RegisterPlayer`, `MainPlayer` fica `null` e recursos que precisam do jogador ficam desligados no hideout (log "local player: not yet"). O teste do Guilherme confirma.
- **Headless do FIKA:** a tela de depuração nunca liga (`Application.isBatchMode`). Se o headless não tiver jogador local, recursos de mecânica não ligam nele; os itens que agem em bots (002, 003) tratam isso nas próprias specs.
- **Ordem hideout → raid:** `UnloadHideout` encerra a sessão do hideout antes de `OnGameStarted` abrir a da raid; se a ordem falhar, `Begin` encerra a anterior.
- **Regra para os itens 002 a 009 (R-03):** a sessão termina quando o jogo descarta o mundo, não quando o jogador morre ou começa a extrair; durante a espera de saída as mecânicas continuam ligadas sobre um jogador morto ou extraindo. Cada mecânica trata isso na própria spec (por exemplo, não agir com o jogador morto). O `OnDisable` de um recurso nunca depende de mundo ou jogador vivos (comentário em `Feature.OnDisable`).
- **Headless do FIKA (R-06):** o headless tem jogador local próprio (`references/fika-plugin/Fika.Core/Main/GameMode/CoopGame.cs:529-537`, `IsYourPlayer` em `FikaPlayer.cs:173`), então recursos de mecânica ligam nele; cada mecânica decide o que fazer ali. ⚠️ Não verificado: se o headless roda com `Application.isBatchMode` verdadeiro.
- **TRL-StancesAndMobility e TRL-Handling:** usam os mesmos alvos de ciclo; prefix e postfix de mods diferentes convivem no Harmony. Esta base não muda mecânica nenhuma.
- **FIKA:** nenhum pacote. A obrigatoriedade é configuração do servidor FIKA (`client.mods.required`, `references/fika-server/FikaServer/Models/Fika/Config/FikaConfigClient.cs:68-72`); o servidor rejeita mod ausente e hash diferente (`references/fika-server/FikaServer/Services/ClientService.cs:70-116`), então todos precisam da **mesma DLL**.
- **Diferença com o TRL-Handling:** lá a chave da tela se chama `Cost Overlay` e as chaves de teste só existem com `DEBUG`; aqui `Debug Overlay` (nome aprovado pelo Guilherme) e chaves de teste na build publicada (§3). Alinhar os dois é decisão fora deste item.

## 8. Checklist de implementação

- [x] `mod.json`, `README.md`, `CHANGELOG.md`, `PROPRIEDADES.md`, `.csproj` (0.1.0 nos três campos e no `BepInPlugin`).
- [x] `Plugin.cs`, `MobilityConfig.cs`, `MobilitySession.cs`, `SessionLifecycle.cs`, `Feature.cs`, `CostMeter.cs`, `ThrottledLog.cs`.
- [x] `SessionPatches.cs` (cinco patches), `DebugOverlayFeature.cs`, `DevTestFeature.cs`.
- [x] Compilar com `/compile-mod TRL-Mobility` sem instalar.
- [ ] Teste do Guilherme em jogo (roteiro no as-built).

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | Início `GameWorld.cs:2584` e hideout `TarkovApplication.cs:467`; fim `GameWorld.cs:2115` (reserva `:2111`), `:461`, `:415`; `End` idempotente (`SessionLifecycle.End`). `BaseLocalGame.Stop` não usado: a destruição do mundo cobre todos os jeitos de sair (§1) |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | Nenhum patch reage a ação de jogador; jogador local por `MainPlayer` + `IsYourPlayer` (`MobilitySession.TryResolvePlayer`); `OnPersonAdd` filtra `IsYourPlayer` |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | ✅ | `OnGameStarted` sem override (EFT e FIKA); `Dispose` com overrides no EFT e no FIKA que chamam a base; `OnDestroy` com dois overrides que chamam a base (§1); controle do hideout por assinatura; identificador do Harmony único por mod (§1) |
| 4 | Mudança de estado via API canônica — AP-04 | N/A | A base não muda estado do jogo |
| 5 | Estado entre raids | ✅ | Estado num objeto só, descartado em `End`; `CostMeter.Reset`; `OnPersonAdd` desassinado em `End`; `Begin` encerra sessão anterior não terminada |
| 6 | Semântica/defaults de cada ConfigEntry — AP-05 | ✅ | §3: quatro bools com padrão e efeito |
| 7 | Reentry-guard — AP-07 | N/A | Nenhum patch chama o próprio alvo |
| 8 | Flags/caches validados contra o contexto atual — AP-08 | ✅ | `End` só para o mundo da sessão (`ReferenceEquals`); hideout só encerra sessão do tipo hideout |
| 9 | Patch-points reconfirmados no `.cs` do dump — AP-09 | ✅ | Linhas da §2 relidas no dump local em 2026-12-14 |
| 10 | Skill EFT como lever — AP-10 | N/A | Nenhuma skill do EFT usada |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote neste item (o primeiro vem no 005) |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec técnica criada via `/create-technical-spec`, junto com o código compilado |
| 2026-12-14 | Fim da raid em `GameWorld.Dispose` e identificador único no Harmony (`MobilityPatch`), achados da sessão TRL-Handling conferidos no código |
| 2026-12-14 | Ajustes da revisão 01 (R-02, R-04, R-05, R-07, R-08, R-09) aplicados no código e na spec |
