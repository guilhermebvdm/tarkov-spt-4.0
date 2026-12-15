# 001 — Base do mod · Spec Técnica

**Mod:** TRL-Handling
**Spec funcional:** [001-base-mod-01-spec.md](001-base-mod-01-spec.md)
**Criado:** 2026-12-14

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`.

Memória do mod: não existe (`mods/TRL-Handling/memory/` ainda não foi criada). Docs técnicos lidos: `docs/technical/spt-antipatterns.md` (obrigatório). Não há pacote FIKA neste item, então o `fika-packet-desync-prevention-plan.md` não é lido.

### Termos criados nesta spec

**Sessão** — o período em que o jogador está numa raid ou com o hideout na tela; é o único período em que recursos do mod rodam.<br>
**Recurso** — uma parte do mod que liga e desliga sozinha (seus patches, componentes e estado); cada mecânica futura é um recurso.<br>
**Recurso de mecânica** — recurso que age no próprio personagem; obedece à chave geral. O cronômetro não é de mecânica.<br>
**Sincronizar** — recalcular quais recursos devem estar ligados (sessão ativa, chave geral, chave própria) e ligar ou desligar só a diferença.

## 1. Estratégia

O `Awake` registra a configuração primeiro (se falhar, o mod fica inerte, lição do incidente de 12/07/2026, `mods/TRL-StancesAndMobility/modded/Plugin.cs:286-306`) e depois liga **só os patches de ciclo**, que são baratos e disparam por evento:

- **Início da raid:** postfix em `GameWorld.OnGameStarted` ([GameWorld.cs:2584](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2584)). É chamado pelo jogo na raid local ([TarkovApplication.cs:3066](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L3066)), na raid de rede (`:2945`, `:797`) e pelo FIKA (`references/fika-plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:220`). Também é chamado nas cenas de comerciante ([TarkovApplication.cs:569](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L569), mundo `NarrateGameWorld`, [NarrateGameWorld.cs:1](../../../../references/eft-decompiled/Assembly-CSharp/NarrateGameWorld.cs#L1)), que o mod ignora pelo tipo do mundo.
- **Fim da sessão (PA-01-04):** prefix em `GameWorld.Dispose` ([GameWorld.cs:2115](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2115)) como fim principal. Na raid, o fim chama `method_51` ([TarkovApplication.cs:3076-3078](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L3076)), que descarta primeiro o mundo (e com ele os jogadores, `GameWorld.cs:2179-2190`) e só depois destrói o objeto (`TarkovApplication.cs:2739`); no hideout só há descarte (`:309-313`, `:434`). Os overrides do FIKA chamam a base (`FikaClientGameWorld.cs:121-123`, `FikaHostGameWorld.cs:109-111`). Reserva: prefix em `GameWorld.OnDestroy` ([GameWorld.cs:2111](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2111)); os overrides chamam a base ([ClientGameWorld.cs:219-223](../../../../references/eft-decompiled/Assembly-CSharp/EFT/ClientGameWorld.cs#L219), `ClientNetworkGameWorld.cs:61-65`). O fim é idempotente, então o segundo não faz nada. O StancesAndMobility usa `OnDestroy` em produção (`mods/TRL-StancesAndMobility/modded/Patches/RaidLifecyclePatches.cs:14-58`, reanálise PL-08).
- **Hideout (✅ provado no código, sem teste):** o hideout **não** chama `OnGameStarted`. O mundo do hideout é criado na primeira abertura ([TarkovApplication.cs:298-327](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L298); o pré-carregamento do boot, `:1822-1825`, só carrega cenas e bundles, `:247-263`, `:2044`) e **continua carregado** quando o jogador volta ao menu: "esconder" só destrói a câmera e silencia o personagem (`:461-489`). Então a sessão do hideout segue a tela, não o mundo:
  - **Mostrar:** postfix em `GClass2301.method_10` ([TarkovApplication.cs:467-479](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L467)), chamado ao abrir o hideout (`:213`); cria a câmera do jogador.
  - **Esconder:** postfix em `GClass2301.HideHideout` (`:461-465`), ao voltar ao menu ou ir a um comerciante (`:522`).
  - **Descarregar:** prefix em `GClass2301.UnloadHideout` (`:415`), antes de ir para a raid e em outras saídas (`:973`, `:1503`, `:1517`, `:1643`, `:2299`, `:2717`; `MainMenuControllerClass.cs:1006-1007`). Todo jeito de abrir o hideout passa por `HideoutSelectedHandler` → `method_10` (`MainMenuControllerClass.cs:1133`, `:1148`; visita em `OtherPlayerProfileScreen.cs:363`).
  - `GClass2301` = HideoutController na tabela da 4.1 (`docs/files-from-4.1/consolidated-mappings.txt:4022`; nome 4.1, não pinar, AP-09); o conceito é "controle do hideout" (`TarkovApplication.HideoutControllerAccess`, `:1308`). Resolvido por assinatura: o tipo aninhado de `TarkovApplication` que tem os métodos públicos `HideHideout` e `UnloadHideout`.

No início da sessão, o mod cria o estado da sessão (`HandlingSession`) e **sincroniza** os recursos. No fim, desliga todos e descarta o estado. Os recursos ligam e desligam os próprios patches com `ModulePatch.Enable()`/`Disable()`, no padrão do `SyncPatches` do BodyCamera (`mods/BodyCamera/modded-V2/Plugin.cs:563-620`, cada patch falha sozinho).

**Alternativa descartada:** ligar todos os patches no `Awake` e conferir a raid dentro de cada um (`spt-mod-best-practices` §2). Descartada porque a reanálise decidiu o oposto (§5.1 item 1; PL-03): patch desligado custa zero, e o StancesAndMobility mostrou o custo de 78 patches sempre ligados.

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`EFT/GameWorld.cs:2584`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2584) `GameWorld.OnGameStarted` | Postfix | Início da sessão de raid; ignora `NarrateGameWorld` e `HideoutGameWorld` |
| [`EFT/GameWorld.cs:2115`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2115) `GameWorld.Dispose` | Prefix | Fim principal da sessão (raid e hideout), antes de descartar os jogadores |
| [`EFT/GameWorld.cs:2111`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2111) `GameWorld.OnDestroy` | Prefix | Reserva do fim (idempotente) |
| [`EFT/TarkovApplication.cs:467`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L467) `GClass2301.method_10` | Postfix | Início da sessão de hideout (tela aberta) |
| [`EFT/TarkovApplication.cs:461`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L461) `GClass2301.HideHideout` | Postfix | Fim da sessão de hideout (tela fechada, mundo continua) |
| [`EFT/TarkovApplication.cs:415`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L415) `GClass2301.UnloadHideout` | Prefix | Fim da sessão de hideout antes de descarregar (método `async`; o prefix roda de forma síncrona antes do primeiro `await`) |

Jogador local: `GameWorld.MainPlayer` ([GameWorld.cs:572](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L572)), atribuído em [GameWorld.cs:2277](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2277). No hideout, o jogador é um `HideoutPlayer` ([HideoutPlayer.cs:15](../../../../references/eft-decompiled/Assembly-CSharp/EFT/HideoutPlayer.cs#L15)) criado em [HideoutGame.cs:64](../../../../references/eft-decompiled/Assembly-CSharp/EFT/HideoutGame.cs#L64). O jogador local **já existe quando a sessão começa** (PA-01-05, leitura de código): solo, `localGame.method_4` termina antes de `OnGameStarted` (`TarkovApplication.cs:3061-3066`); FIKA, `CreateLocalPlayer` (`references/fika-plugin/.../CoopGame.cs:350`) roda antes (`TarkovApplication_LocalGameCreator_Patch.cs:216-220`), também na reconexão (`:345-348`); hideout, `RegisterPlayer` grava `MainPlayer` (`GameWorld.cs:2275-2277`) antes de `method_10` (`TarkovApplication.cs:184-213`). O headless não cria jogador local (`HeadlessGame.cs:271-330`). O código tolera `null` mesmo assim, e o roteiro de teste confere em jogo.

## 3. Novas propriedades F12 (BepInEx)

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `1. General` | `Enable Mod (Global)` | bool | `true` | — | — | Chave geral. Desligada, nenhuma mecânica do TRL-Handling age no seu personagem; você continua vendo os outros jogadores usarem as mecânicas. Vale na hora, também no meio da raid. |
| `9. Debug` | `Cost Overlay` | bool | `false` | — | sim | Mostra na tela o custo de cada recurso do mod em ms por quadro (média e pico) e o total contra a meta de 0,05 ms. Só aparece na raid e no hideout. Desligado, não existe na cena. |
| `9. Debug` | `Dev Test Resource` | bool | `true` | — | sim | Só na build de desenvolvimento: recurso de teste que liga e desliga sem efeito no jogo, para conferir o ciclo. |
| `9. Debug` | `Dev Test Resource Fails` | bool | `false` | — | sim | Só na build de desenvolvimento: faz o recurso de teste falhar ao ligar, para conferir que a falha não derruba os outros. |

Nomes sem `=`, `\n`, `\t`, `\`, `"`, `'`, `[` ou `]` (restrição do BepInEx que causou o incidente de 12/07/2026). Parênteses passam: o StancesAndMobility usa a chave `Stance Kick Intensity (Toward the Chest)` em produção (`mods/TRL-StancesAndMobility/modded/Plugin.cs:629`). As duas chaves de desenvolvimento só são registradas com o símbolo `DEBUG`, então não aparecem no `.cfg` da build publicada. Tudo entra no `PROPRIEDADES.md` do mod (criado neste item).

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `mods/TRL-Handling/mod.json` | CRIAR | Metadados do repo: nome, licença (a decidir no item de publicação; o código é próprio, D-1), `spt_version` 4.0.13, `version_base` 0.1.0 |
| `mods/TRL-Handling/README.md` | CRIAR | O que o mod é, que é obrigatório para todos na raid FIKA, onde está o guia de convivência |
| `mods/TRL-Handling/PROPRIEDADES.md` | CRIAR | As quatro chaves da §3 |
| `mods/TRL-Handling/CHANGELOG.md` | CRIAR | 0.1.0 |
| `mods/TRL-Handling/docs/02-convivencia-stancesandmobility.md` | CRIAR | Guia: chaves do F12 do StancesAndMobility e valores que desligam cada parte de arma dele (§7) |
| `modded/TRL-Handling.csproj` | CRIAR | `netstandard2.1`, `AssemblyName` TRL-Handling, versão 0.1.0 nos três campos; referências como `mods/TRL-StancesAndMobility/modded/*.csproj:25-100` sem Fika.Core, mais `<Nullable>enable</Nullable>` (PA-01-18) |
| `modded/Plugin.cs` | CRIAR | `BepInPlugin`, configuração primeiro, registro dos recursos, ciclo |
| `modded/Core/HandlingConfig.cs` | CRIAR | `Config.Bind` de todas as chaves |
| `modded/Core/HandlingSession.cs` | CRIAR | Estado da sessão num objeto só: tipo (raid ou hideout), mundo, jogador local |
| `modded/Core/SessionLifecycle.cs` | CRIAR | `Begin`/`End` idempotentes; `Sync` dos recursos |
| `modded/Core/HandlingPatch.cs` | CRIAR | Base dos patches com ID do Harmony prefixado pelo GUID (PA-01-07) |
| `modded/Core/Feature.cs` | CRIAR | Base dos recursos: patches próprios, liga e desliga com falha isolada |
| `modded/Core/CostMeter.cs` | CRIAR | Medição por recurso sem alocação (`Stopwatch.GetTimestamp`) |
| `modded/Core/ThrottledLog.cs` | CRIAR | Log de erro com limite de repetição (ideia do `mods/TRL-StancesAndMobility/modded/ThrottledLog.cs`, código próprio) |
| `modded/Features/CostOverlayFeature.cs` | CRIAR | Recurso do cronômetro + componente de tela criado e destruído com ele |
| `modded/Features/DevTestFeature.cs` | CRIAR | Recurso de teste, só com `DEBUG` |
| `modded/Patches/SessionPatches.cs` | CRIAR | Os seis patches de ciclo da §2 |

## 5. Stubs de código

```csharp
// modded/Plugin.cs
using System;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using TarkovRedLine.Handling.Core;
using TarkovRedLine.Handling.Features;
using TarkovRedLine.Handling.Patches;

namespace TarkovRedLine.Handling;

[BepInPlugin(Guid, Name, Version)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string Guid = "com.trl.handling";
    public const string Name = "TRL-Handling";
    public const string Version = "0.1.0";

    internal static ManualLogSource Log = null!;
    internal static HandlingConfig Cfg = null!;
    internal static readonly List<Feature> Features = new List<Feature>();
    internal static bool IsHeadless;

    private void Awake()
    {
        Log = Logger;
        IsHeadless = BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.fika.headless"); // PA-01-06
        try
        {
#if DEBUG
            // PA-01-08: arquivo-sinal ao lado da DLL força a falha de config, para testar o critério "mod inerte".
            bool forceFail = File.Exists(Path.Combine(Path.GetDirectoryName(Info.Location)!, "fail-config.flag"));
#else
            const bool forceFail = false;
#endif
            Cfg = new HandlingConfig(Config, forceFail);   // primeiro: se falhar, nada liga (PL-01)
        }
        catch (Exception ex)
        {
            Log.LogError("[TRL-Handling] Configuração falhou ao registrar; o mod está DESLIGADO neste boot. " + ex);
            enabled = false;
            return;
        }

        Features.Add(new CostOverlayFeature());
#if DEBUG
        Features.Add(new DevTestFeature());
#endif
        Cfg.AnyToggleChanged += SessionLifecycle.Sync;   // F12 no meio da sessão liga ou desliga na hora

        SessionPatches.EnableAll();   // só os patches de ciclo; cada um falha sozinho
        Log.LogInfo("[TRL-Handling] 0.1.0 carregado; 0 recursos ligados (fora da sessão).");
    }
}
```

```csharp
// modded/Core/HandlingConfig.cs
using System;
using BepInEx.Configuration;

namespace TarkovRedLine.Handling.Core;

internal sealed class HandlingConfig
{
    internal readonly ConfigEntry<bool> MasterEnabled;
    internal readonly ConfigEntry<bool> CostOverlay;
#if DEBUG
    internal readonly ConfigEntry<bool> DevTest;
    internal readonly ConfigEntry<bool> DevTestFails;
#endif
    internal event Action? AnyToggleChanged;

    internal HandlingConfig(ConfigFile cfg, bool forceFail)
    {
        if (forceFail) cfg.Bind("9. Debug", "Broken=Key", false, "teste: o BepInEx recusa '=' no nome");

        MasterEnabled = cfg.Bind("1. General", "Enable Mod (Global)", true,
            "Chave geral. Desligada, nenhuma mecânica do TRL-Handling age no seu personagem; você continua vendo os outros jogadores usarem as mecânicas. Vale na hora, também no meio da raid.");
        CostOverlay = cfg.Bind("9. Debug", "Cost Overlay", false,
            new ConfigDescription("Mostra na tela o custo de cada recurso do mod em ms por quadro (média e pico) e o total contra a meta de 0,05 ms. Só aparece na raid e no hideout.",
                null, new ConfigurationManagerAttributes { IsAdvanced = true }));
        MasterEnabled.SettingChanged += OnChanged;
        CostOverlay.SettingChanged += OnChanged;
#if DEBUG
        DevTest = cfg.Bind("9. Debug", "Dev Test Resource", true, "Só na build de desenvolvimento: recurso de teste que liga e desliga sem efeito no jogo.");
        DevTestFails = cfg.Bind("9. Debug", "Dev Test Resource Fails", false, "Só na build de desenvolvimento: faz o recurso de teste falhar ao ligar.");
        DevTest.SettingChanged += OnChanged;
        DevTestFails.SettingChanged += OnChanged;
#endif
    }

    // Assinado uma vez por boot, em entradas que vivem o jogo todo: não acumula.
    private void OnChanged(object sender, EventArgs e) => AnyToggleChanged?.Invoke();
}

// Classe mínima reconhecida pelo ConfigurationManager por nome (padrão do BepInEx; sem dependência).
internal sealed class ConfigurationManagerAttributes
{
    public bool? IsAdvanced;
}
```

```csharp
// modded/Core/HandlingSession.cs
using EFT;

namespace TarkovRedLine.Handling.Core;

internal enum SessionKind { Raid, Hideout }

/// <summary>Estado da sessão num lugar só (ST-05); descartado inteiro em SessionLifecycle.End.</summary>
internal sealed class HandlingSession
{
    internal readonly SessionKind Kind;
    internal readonly GameWorld World;
    internal readonly int Serial;            // contador de sessões, para o log
    internal Player? LocalPlayer { get; private set; }

    internal HandlingSession(SessionKind kind, GameWorld world, int serial)
    {
        Kind = kind;
        World = world;
        Serial = serial;
    }

    /// <summary>
    /// ref: Assembly-CSharp/EFT/GameWorld.cs:572 (MainPlayer), :2275-2277 (gravado quando IsYourPlayer).
    /// O jogador local já existe quando a sessão começa (PA-01-05): solo, TarkovApplication.cs:3061-3066;
    /// FIKA, CoopGame.cs:350 antes de TarkovApplication_LocalGameCreator_Patch.cs:220; hideout, antes de
    /// TarkovApplication.cs:213. No headless não há jogador local (HeadlessGame.cs:271-330): retorna false.
    /// </summary>
    internal bool TryResolvePlayer()
    {
        if (LocalPlayer != null) return true;
        Player? p = World.MainPlayer;
        if (p == null || !p.IsYourPlayer) return false;
        LocalPlayer = p;
        return true;
    }

    /// <summary>PA-01-15: recursos de mecânica não agem no personagem morto (no FIKA a raid continua para assistir).</summary>
    internal bool IsLocalAlive => LocalPlayer != null && LocalPlayer.HealthController != null && LocalPlayer.HealthController.IsAlive;
}
```

```csharp
// modded/Core/SessionLifecycle.cs
using System.Collections.Generic;
using EFT;

namespace TarkovRedLine.Handling.Core;

internal static class SessionLifecycle
{
    internal static HandlingSession? Current { get; private set; }
    private static int _serial;

    internal static void Begin(SessionKind kind, GameWorld world)
    {
        if (Current != null)
        {
            if (ReferenceEquals(Current.World, world) && Current.Kind == kind) return; // mesma sessão: nada a fazer
            End("nova sessão sem fim da anterior");                                   // nunca duas sessões
        }
        Current = new HandlingSession(kind, world, ++_serial);
        bool hasPlayer = Current.TryResolvePlayer();
        Plugin.Log.LogInfo($"[TRL-Handling] Sessão {Current.Serial} ({kind}) começou; jogador local: {(hasPlayer ? Current.LocalPlayer!.ProfileId : "nenhum (headless)")}.");
        Sync();
    }

    internal static void End(string reason)
    {
        if (Current == null) return;                 // idempotente: fim duplo não faz nada
        int serial = Current.Serial;
        Current = null;                              // Sync abaixo vê "sem sessão" e desliga tudo
        Sync();
        List<Feature> features = Plugin.Features;
        for (int i = 0; i < features.Count; i++) features[i].ClearSessionFailure(); // PA-01-10
        CostMeter.Reset();
        Plugin.Log.LogInfo($"[TRL-Handling] Sessão {serial} terminou ({reason}); 0 recursos ligados.");
    }

    /// <summary>Liga ou desliga só a diferença. Chamado no início, no fim e em toda mudança do F12.</summary>
    internal static void Sync()
    {
        HandlingSession? s = Current;
        List<Feature> features = Plugin.Features;
        int on = 0;
        for (int i = 0; i < features.Count; i++)
        {
            Feature f = features[i];
            bool want = s != null
                        && f.AllowedIn(s.Kind)
                        && f.ToggleOn
                        && (!f.IsMechanic || Plugin.Cfg.MasterEnabled.Value)
                        && (!f.NeedsLocalPlayer || s.TryResolvePlayer());
            f.SetActive(want, s);
            if (f.IsActive) on++;
        }
        if (s != null) Plugin.Log.LogInfo($"[TRL-Handling] Recursos ligados: {on}.");
    }
}
```

```csharp
// modded/Core/HandlingPatch.cs
using SPT.Reflection.Patching;

namespace TarkovRedLine.Handling.Core;

/// <summary>
/// PA-01-07: o ModulePatch do SPT usa como ID do Harmony o nome curto da classe, e Disable() remove todos os
/// patches do alvo com esse ID. Prefixar com o GUID evita remover patch de outro mod com classe de mesmo nome.
/// </summary>
internal abstract class HandlingPatch : ModulePatch
{
    protected HandlingPatch() : base("com.trl.handling." + nameof(HandlingPatch)) { }
    protected HandlingPatch(string name) : base("com.trl.handling." + name) { }
}
```

> Cada patch concreto chama `: base(nameof(<Classe>))`, porque `GetType()` não pode ser usado no inicializador do construtor base.

```csharp
// modded/Core/Feature.cs
using System;
using System.Collections.Generic;
using HarmonyLib;

namespace TarkovRedLine.Handling.Core;

internal abstract class Feature
{
    internal abstract string Id { get; }
    internal abstract bool ToggleOn { get; }
    internal virtual bool IsMechanic => true;        // o cronômetro sobrescreve com false
    internal virtual bool NeedsLocalPlayer => true;
    internal virtual bool AllowedIn(SessionKind kind) => true;   // PA-01-15: recurso que não roda no hideout sobrescreve
    internal virtual bool Measured => true;                       // PA-01-16: o cronômetro não se mede
    internal bool IsActive { get; private set; }
    internal readonly int CostSlot;                  // índice no CostMeter; -1 se não é medido
    private bool _brokenForGame;                     // alvo de patch inexistente nesta build: não tenta de novo
    private bool _brokenForSession;                  // OnEnable falhou: tenta de novo na próxima sessão
    protected readonly List<HandlingPatch> Patches = new List<HandlingPatch>();

    protected Feature() { CostSlot = Measured ? CostMeter.Register(this) : -1; }

    internal void ClearSessionFailure() => _brokenForSession = false;

    internal void SetActive(bool want, HandlingSession? session)
    {
        if (_brokenForGame || _brokenForSession || want == IsActive) return;
        if (want) TurnOn(session!); else TurnOff();
    }

    private void TurnOn(HandlingSession session)
    {
        try
        {
            OnEnable(session);
            for (int i = 0; i < Patches.Count; i++) if (!Patches[i].IsActive) Patches[i].Enable();
            IsActive = true;
            Plugin.Log.LogInfo($"[TRL-Handling] Ligou: {Id}.");
        }
        catch (Exception ex)
        {
            // PA-01-10: Enable pode falhar no meio (prefix aplicado, postfix não) com IsActive ainda false;
            // Disable() pelo próprio ID desfaz o que tiver sido aplicado.
            for (int i = 0; i < Patches.Count; i++) { try { Patches[i].Disable(); } catch { } }
            try { OnDisable(); } catch { }
            IsActive = false;
            bool missingTarget = ex is HarmonyException || ex is MissingMemberException;
            if (missingTarget) _brokenForGame = true; else _brokenForSession = true;
            Plugin.Log.LogWarning($"[TRL-Handling] Recurso {Id} falhou ao ligar ({(missingTarget ? "até reiniciar o jogo" : "nesta sessão")}): {ex.GetType().Name}: {ex.Message}");
        }
    }

    private void TurnOff()
    {
        try
        {
            for (int i = 0; i < Patches.Count; i++) if (Patches[i].IsActive) Patches[i].Disable();
            OnDisable();
            Plugin.Log.LogInfo($"[TRL-Handling] Desligou: {Id}.");
        }
        catch (Exception ex)
        {
            Plugin.Log.LogWarning($"[TRL-Handling] Recurso {Id} falhou ao desligar: {ex.GetType().Name}: {ex.Message}");
        }
        IsActive = false;   // desligado de qualquer jeito: nunca fica marcado como ligado sem sessão
    }

    protected virtual void OnEnable(HandlingSession session) { }
    protected virtual void OnDisable() { }
}
```

```csharp
// modded/Core/CostMeter.cs
using System.Collections.Generic;
using System.Diagnostics;

namespace TarkovRedLine.Handling.Core;

/// <summary>
/// Mede o custo por recurso sem alocar: o recurso chama Begin/End em volta do trabalho do quadro.
/// Só mede quando o cronômetro está ligado; desligado, Begin retorna 0 e End não faz nada.
/// </summary>
internal static class CostMeter
{
    internal const double BudgetMs = 0.05;   // D-12
    internal static bool Enabled;            // escrito pelo CostOverlayFeature
    private static readonly List<Feature> _owners = new List<Feature>();
    private static long[] _frameTicks = new long[8];
    internal static double[] AvgMs = new double[8];
    internal static double[] PeakMs = new double[8];

    internal static int Register(Feature f)
    {
        _owners.Add(f);
        int slot = _owners.Count - 1;
        if (slot >= _frameTicks.Length)
        {
            System.Array.Resize(ref _frameTicks, slot * 2);
            System.Array.Resize(ref AvgMs, slot * 2);
            System.Array.Resize(ref PeakMs, slot * 2);
        }
        return slot;
    }

    internal static int Count => _owners.Count;
    internal static string NameOf(int slot) => _owners[slot].Id;

    internal static long Begin() => Enabled ? Stopwatch.GetTimestamp() : 0L;

    internal static void End(int slot, long started)
    {
        if (started == 0L) return;
        _frameTicks[slot] += Stopwatch.GetTimestamp() - started;
    }

    /// <summary>Fecha o quadro: média móvel e pico com decaimento. Chamado no fim do quadro pelo overlay.</summary>
    internal static void CloseFrame()
    {
        double toMs = 1000.0 / Stopwatch.Frequency;
        for (int i = 0; i < _owners.Count; i++)
        {
            double ms = _frameTicks[i] * toMs;
            _frameTicks[i] = 0L;
            AvgMs[i] += (ms - AvgMs[i]) * 0.05;
            PeakMs[i] = ms > PeakMs[i] ? ms : PeakMs[i] * 0.995;
        }
    }

    internal static void Reset()
    {
        for (int i = 0; i < _frameTicks.Length; i++) { _frameTicks[i] = 0L; AvgMs[i] = 0; PeakMs[i] = 0; }
    }
}
```

```csharp
// modded/Features/CostOverlayFeature.cs
using System.Collections;
using TarkovRedLine.Handling.Core;
using UnityEngine;

namespace TarkovRedLine.Handling.Features;

internal sealed class CostOverlayFeature : Feature
{
    private GameObject? _go;

    internal override string Id => "Cronômetro de custo";
    internal override bool ToggleOn => Plugin.Cfg.CostOverlay.Value && !Plugin.IsHeadless; // headless sem tela (PA-01-06)
    internal override bool IsMechanic => false;
    internal override bool NeedsLocalPlayer => false;
    internal override bool Measured => false;

    protected override void OnEnable(HandlingSession session)
    {
        CostMeter.Reset();                    // PA-01-16: nada de média velha ao religar
        _go = new GameObject("TRL-Handling.CostOverlay");
        UnityEngine.Object.DontDestroyOnLoad(_go);   // vida controlada por este recurso, não pela cena
        _go.AddComponent<CostOverlay>();
        CostMeter.Enabled = true;
    }

    protected override void OnDisable()
    {
        CostMeter.Enabled = false;
        if (_go != null) UnityEngine.Object.Destroy(_go);
        _go = null;
    }
}

internal sealed class CostOverlay : MonoBehaviour
{
    private static readonly WaitForEndOfFrame EndOfFrame = new WaitForEndOfFrame();
    private readonly System.Text.StringBuilder _sb = new System.Text.StringBuilder(256);
    private string _text = string.Empty;
    private float _nextText;

    private void Awake() => useGUILayout = false;

    private void OnEnable() => StartCoroutine(FrameCloser());

    // PA-01-16: fecha o quadro depois de todo Update/LateUpdate, para não dividir o trabalho de um quadro em dois.
    private IEnumerator FrameCloser()
    {
        while (true)
        {
            yield return EndOfFrame;
            CostMeter.CloseFrame();
            if (Time.unscaledTime < _nextText) continue;   // texto refeito 4 vezes por segundo, não por quadro
            _nextText = Time.unscaledTime + 0.25f;
            _sb.Length = 0;
            double total = 0;
            for (int i = 0; i < CostMeter.Count; i++)
            {
                total += CostMeter.AvgMs[i];
                _sb.Append(CostMeter.NameOf(i)).Append(": ").Append(CostMeter.AvgMs[i].ToString("F4"))
                   .Append(" ms (pico ").Append(CostMeter.PeakMs[i].ToString("F4")).Append(")\n");
            }
            _sb.Append("Total: ").Append(total.ToString("F4")).Append(" ms / meta ").Append(CostMeter.BudgetMs.ToString("F2")).Append(" ms");
            _text = _sb.ToString();
        }
    }

    private void OnGUI() => GUI.Label(new Rect(10, 10, 420, 200), _text);
}
```

```csharp
// modded/Features/DevTestFeature.cs
#if DEBUG
using System;
using TarkovRedLine.Handling.Core;

namespace TarkovRedLine.Handling.Features;

internal sealed class DevTestFeature : Feature
{
    internal override string Id => "Recurso de teste";
    internal override bool ToggleOn => Plugin.Cfg.DevTest.Value;
    internal override bool NeedsLocalPlayer => false;   // liga também no headless, para conferir o ciclo lá

    protected override void OnEnable(HandlingSession session)
    {
        if (Plugin.Cfg.DevTestFails.Value) throw new InvalidOperationException("falha de teste pedida no F12");
    }
}
#endif
```

```csharp
// modded/Patches/SessionPatches.cs
using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using TarkovRedLine.Handling.Core;

namespace TarkovRedLine.Handling.Patches;

internal static class SessionPatches
{
    internal static void EnableAll()
    {
        TryEnable(new RaidStartPatch());
        TryEnable(new WorldDisposePatch());
        TryEnable(new WorldDestroyPatch());
        TryEnable(new HideoutShowPatch());
        TryEnable(new HideoutHidePatch());
        TryEnable(new HideoutUnloadPatch());
    }

    private static void TryEnable(HandlingPatch p)
    {
        try { p.Enable(); }
        catch (Exception ex) { Plugin.Log.LogError($"[TRL-Handling] Patch de ciclo {p.GetType().Name} indisponível: {ex.Message}"); }
    }

    /// <summary>
    /// Controle do hideout: tipo aninhado de TarkovApplication (GClass2301 nesta build; HideoutController na
    /// tabela 4.1, consolidated-mappings.txt:4022). Resolvido pelos métodos públicos HideHideout e UnloadHideout.
    /// ref: Assembly-CSharp/EFT/TarkovApplication.cs:1308 (HideoutControllerAccess), :415, :461.
    /// </summary>
    internal static Type HideoutController()
    {
        foreach (Type t in typeof(TarkovApplication).GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
        {
            if (t.GetMethod("HideHideout", BindingFlags.Public | BindingFlags.Instance) != null
                && t.GetMethod("UnloadHideout", BindingFlags.Public | BindingFlags.Instance) != null)
                return t;
        }
        throw new MissingMemberException("TarkovApplication", "controle do hideout");
    }

    internal static void EndIfWorld(GameWorld world, string reason)
    {
        HandlingSession? s = SessionLifecycle.Current;
        if (s != null && ReferenceEquals(s.World, world)) SessionLifecycle.End(reason);
    }
}

internal sealed class RaidStartPatch : HandlingPatch
{
    public RaidStartPatch() : base(nameof(RaidStartPatch)) { }

    // ref: Assembly-CSharp/EFT/GameWorld.cs:2584 (sem override no Assembly nem no FIKA)
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnGameStarted));

    [PatchPostfix]
    private static void Postfix(GameWorld __instance)
    {
        try
        {
            if (__instance is NarrateGameWorld || __instance is HideoutGameWorld) return; // cenas de comerciante e hideout
            SessionLifecycle.Begin(SessionKind.Raid, __instance);
        }
        catch (Exception ex) { ThrottledLog.Error("início da raid", ex); }
    }
}

/// <summary>
/// PA-01-04: fim principal. Na raid o Dispose roda antes do Destroy (TarkovApplication.cs:3076-3078 → GameWorld.cs:2179-2190
/// descarta os jogadores); no hideout só há Dispose (TarkovApplication.cs:309-313, :434).
/// Overrides do FIKA chamam a base: FikaClientGameWorld.cs:121-123, FikaHostGameWorld.cs:109-111.
/// </summary>
internal sealed class WorldDisposePatch : HandlingPatch
{
    public WorldDisposePatch() : base(nameof(WorldDisposePatch)) { }

    // ref: Assembly-CSharp/EFT/GameWorld.cs:2115
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(GameWorld), nameof(GameWorld.Dispose));

    [PatchPrefix]
    private static void Prefix(GameWorld __instance)
    {
        try { SessionPatches.EndIfWorld(__instance, "mundo descartado"); }
        catch (Exception ex) { ThrottledLog.Error("fim da sessão (descarte)", ex); }
    }
}

internal sealed class WorldDestroyPatch : HandlingPatch
{
    public WorldDestroyPatch() : base(nameof(WorldDestroyPatch)) { }

    // Reserva. ref: Assembly-CSharp/EFT/GameWorld.cs:2111; overrides chamam a base: ClientGameWorld.cs:219-223,
    // ClientNetworkGameWorld.cs:61-65.
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnDestroy));

    [PatchPrefix]
    private static void Prefix(GameWorld __instance)
    {
        try { SessionPatches.EndIfWorld(__instance, "mundo destruído"); }
        catch (Exception ex) { ThrottledLog.Error("fim da sessão (destruição)", ex); }
    }
}

internal sealed class HideoutShowPatch : HandlingPatch
{
    public HideoutShowPatch() : base(nameof(HideoutShowPatch)) { }

    // ref: Assembly-CSharp/EFT/TarkovApplication.cs:467 (method_10: recria o singleton do mundo e a câmera)
    protected override MethodBase GetTargetMethod() => AccessTools.Method(SessionPatches.HideoutController(), "method_10");

    [PatchPostfix]
    private static void Postfix(GameWorld ___GameWorld_0)   // PA-01-14: campo público GameWorld_0, TarkovApplication.cs:166
    {
        try { if (___GameWorld_0 != null) SessionLifecycle.Begin(SessionKind.Hideout, ___GameWorld_0); }
        catch (Exception ex) { ThrottledLog.Error("hideout aberto", ex); }
    }
}

internal sealed class HideoutHidePatch : HandlingPatch
{
    public HideoutHidePatch() : base(nameof(HideoutHidePatch)) { }

    // ref: Assembly-CSharp/EFT/TarkovApplication.cs:461
    protected override MethodBase GetTargetMethod() => AccessTools.Method(SessionPatches.HideoutController(), "HideHideout");

    [PatchPostfix]
    private static void Postfix()
    {
        try { if (SessionLifecycle.Current?.Kind == SessionKind.Hideout) SessionLifecycle.End("hideout fechado"); }
        catch (Exception ex) { ThrottledLog.Error("hideout fechado", ex); }
    }
}

internal sealed class HideoutUnloadPatch : HandlingPatch
{
    public HideoutUnloadPatch() : base(nameof(HideoutUnloadPatch)) { }

    // ref: Assembly-CSharp/EFT/TarkovApplication.cs:415 (async; prefix roda antes do primeiro await)
    protected override MethodBase GetTargetMethod() => AccessTools.Method(SessionPatches.HideoutController(), "UnloadHideout");

    [PatchPrefix]
    private static void Prefix()
    {
        try { if (SessionLifecycle.Current?.Kind == SessionKind.Hideout) SessionLifecycle.End("hideout descarregado"); }
        catch (Exception ex) { ThrottledLog.Error("hideout descarregado", ex); }
    }
}
```

> `[PatchPrefix]`/`[PatchPostfix]` vêm de `SPT.Reflection.Patching` (mesmo namespace do `ModulePatch`), importado em `HandlingPatch.cs`; cada arquivo de patch acrescenta `using SPT.Reflection.Patching;`.

```csharp
// modded/Core/ThrottledLog.cs
using System;
using System.Collections.Generic;

namespace TarkovRedLine.Handling.Core;

/// <summary>Primeira ocorrência de cada tipo de exceção sai completa; as seguintes, no máximo uma a cada 5 s, com a contagem.</summary>
internal static class ThrottledLog
{
    private const int IntervalMs = 5000;
    private static readonly HashSet<Type> _traced = new HashSet<Type>();
    private static int _lastTick;
    private static int _suppressed;

    internal static void Error(string context, Exception ex)
    {
        if (_traced.Add(ex.GetType())) { Plugin.Log.LogError($"[TRL-Handling] {context}: {ex}"); return; }
        int now = Environment.TickCount;
        if (unchecked(now - _lastTick) < IntervalMs) { _suppressed++; return; }
        _lastTick = now;
        Plugin.Log.LogError($"[TRL-Handling] {context}: {ex.GetType().Name}: {ex.Message} (+{_suppressed} suprimidos)");
        _suppressed = 0;
    }
}
```

## 6. Fluxo de dados

```
Boot: Plugin.Awake → HandlingConfig (falhou? mod inerte) → registra recursos → liga só os 5 patches de ciclo

Raid:    TarkovApplication.cs:3066 / :2945 / FIKA :220 → GameWorld.OnGameStarted (GameWorld.cs:2584)
           → RaidStartPatch → SessionLifecycle.Begin(Raid) → HandlingSession (jogador: GameWorld.cs:572)
           → Sync → cada recurso: sessão? chave própria? chave geral (se mecânica)? jogador? → SetActive
         fim (sair, morte, MIA, menu, FIKA): mundo descartado → GameWorld.Dispose (:2115) → End → Sync desliga tudo; OnDestroy (:2111) é reserva

Hideout: abrir → GClass2301.method_10 (TarkovApplication.cs:467, chamado em :213) → Begin(Hideout) → Sync
         fechar → HideHideout (:461) → End           |  ir para a raid → UnloadHideout (:415) → End (se ainda ativa)

F12:     SettingChanged de qualquer chave de recurso → Sync (só a diferença liga ou desliga)
Custo:   recurso: t = CostMeter.Begin(); trabalho; CostMeter.End(slot, t)  → CostOverlay.LateUpdate fecha o quadro
```

`Begin` com sessão já aberta para outro mundo encerra a anterior antes (protege contra fim perdido). `End` é idempotente.

## 7. Riscos e dependências

- **Nomes gerados do hideout:** `method_10` e `GClass2301` mudam entre versões do jogo; o SPT 4.0 está preso ao EFT 0.16.9, então valem nesta build. A resolução do tipo é por assinatura (`HideHideout` + `UnloadHideout`); o método `method_10` é por nome, com falha isolada: se não existir, o hideout fica sem sessão e a raid segue funcionando (log de erro único no boot).
- **`MainPlayer`:** existe no início da sessão (§2); no headless é `null`, e recursos que precisam do jogador ficam desligados, sem erro.
- **Ordem início × destruição:** o hideout continua carregado no menu; se o jogador vai do hideout direto para a raid, `UnloadHideout` encerra a sessão do hideout antes de `OnGameStarted` abrir a da raid. Se a ordem falhar, `Begin` encerra a anterior (§6).
- **TRL-StancesAndMobility:** os patches de ciclo dele (`RaidLifecyclePatches.cs:14-58`) usam os mesmos alvos; postfix e prefix de mods diferentes convivem no Harmony. Esta base não muda mecânica nenhuma. **Guia de convivência** (`docs/02-convivencia-stancesandmobility.md`), levantado de `mods/TRL-StancesAndMobility/modded/Plugin.cs`:
  - **postura:** `Include Stance 0 - Vanilla in Cycle` = true; `Enable Stance 1 - High Ready in Cycle`, `Enable Stance 2 - Low Ready in Cycle`, `Enable Stance 3 - Custom in Cycle` = false; `Stance Toggle Hotkey` e `Stance 0` a `3 Hotkey` = None; `Enable Mouse Wheel Stance Cycle` = false; `Start In Low Ready On Raid Begin` = false;
  - **limite de velocidade (PA-01-02):** `Stance 0 Modifies Movement Speed` = false (a Stance 0 limita a 80%: `Plugin.cs:54`, `:1847-1856`; `StanceManager.cs:1300-1305`). Substituído pelo H-026;
  - **movimento:** `Stance Kick Intensity (Toward the Chest)` = 0 (impulso 0, `ApplyKick`); `Straighten Weapon On Canted Sights` = false. O waypoint da mira é por postura (`Plugin.cs:1863-1876`) e não age sem as Stances 1 a 3;
  - **mira:** `ADS Speed Compression (%)` = 0 (sem efeito, `AdsSpeedCompressionPatch.cs:98`); `Reset Positions When Aiming` e os seis valores de `ADS ...` = 0;
  - **outras partes de arma (PA-01-03):** `Enable Passive Mount` = false (H-010); `Enable Magazine Check Delay` = false (H-011); `Enable Manual Chambering` = false (H-012 em diante). Cada uma só se desliga quando o Handling assumir a parte;
  - **stamina de braço:** continua alterada (Stance 0 com multiplicador 0,5) até o H-025, que precisa de chave nova no código do StancesAndMobility;
  - **câmera:** `Enable Camera Position` fica fora da troca (não é parte do Handling);
  - **o que o guia não resolve (PA-01-17):** o postfix de pose do StancesAndMobility continua rodando a cada quadro com reflexão (`ApplyComplexRotationPatch.cs:198-218`), mas escreve a mesma pose do jogo (`:343-396` × `ProceduralWeaponAnimation.cs:1774-1775`, leitura de código). O guia anula o comportamento, não o custo. A mola dele não zera entre raids: pode haver um retorno breve se a raid anterior terminou fora da Stance 0.
  - Os números de linha de cada chave são conferidos ao escrever o guia (a revisão achou as linhas anteriores de 1 a 3 abaixo do nome).
  - Os nomes das seções (constantes `Settings`, `GeneralSection`, `ADSDefaults` etc.) são resolvidos para o texto exibido no F12 ao escrever o guia. Cada linha diz qual parte do Handling a substitui, para aplicar aos poucos.
- **BodyCamera:** nenhum contato nesta base.
- **FIKA:** nenhum pacote. **Decidido (PA-01-01, Guilherme, 22:02 de 14/12/2026: "Vamos usar a lista"):** o mod é obrigatório pela lista do servidor FIKA. Quem hospeda põe `com.trl.handling` em `Required` e os demais mods de cliente do grupo em `Optional`; todos usam as mesmas DLLs (launcher do TRL). O README explica. Efeito da lista: A lista `Required` do servidor FIKA (`references/fika-server/FikaServer/Services/ClientService.cs:23-37`) liga uma **lista branca**: todo mod de cliente fora de `Required` e `Optional` passa a ser recusado (`:113-118`), e o hash de cada DLL tem de ser igual ao do primeiro cliente que conectou (`:120-126`). A recusa é no boot do jogo, com o jogo fechando (`references/fika-plugin/Fika.Core/Main/Utils/FikaModHandler.cs:76-100`), não na entrada da raid.

## 8. Checklist de implementação

- [x] Criar `mod.json`, `README.md`, `CHANGELOG.md`, `PROPRIEDADES.md` e o `.csproj` (versão 0.1.0 nos três lugares).
- [x] `Plugin.cs` + `HandlingConfig.cs`; compilar (`/compile-mod TRL-Handling`, sem instalar).
- [x] `HandlingSession`, `SessionLifecycle`, `Feature`, `ThrottledLog`; compilar.
- [x] `HandlingPatch` e `SessionPatches` (seis patches); compilar.
- [x] `CostMeter`, `CostOverlayFeature`, `DevTestFeature`; compilar Release pelo `/compile-mod` (sem instalar) e Debug por `dotnet build -c Debug -o mods/TRL-Handling/builds/debug/` (PA-01-09). A build Debug é só para teste solo do Guilherme, nunca para amigos ou headless (hash diferente).
- [x] Conferir no `.cfg` da build Release que as chaves de desenvolvimento não aparecem. Conferido na DLL (2026-12-14): os textos `Dev Test` aparecem 2 vezes na Debug e 0 na Release; o `.cfg` gerado só existe depois de rodar o jogo.
- [x] Escrever o guia `docs/02-convivencia-stancesandmobility.md` com os nomes de seção resolvidos.
- [ ] Teste do Guilherme em jogo, roteiro: menu → hideout → menu → raid (sair) → raid (morrer) → hideout → raid; ligar e desligar a chave geral, o cronômetro e o recurso de teste no meio da raid; recurso de teste com falha; config com defeito (arquivo `fail-config.flag` ao lado da DLL Debug, PA-01-08); raid FIKA com headless e um jogador com tudo desligado; transição entre raids do FIKA e entrada como espectador (PA-01-19); conferir no log que o jogador local aparece no início da sessão (raid, hideout) e que no headless não há; com a lista configurada no servidor de teste, um jogador sem o mod é recusado no boot.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes (`GameWorld.OnDestroy` + `BaseLocalGame.Stop`) — AP-01 | ✅ | Início: §2 `GameWorld.cs:2584` + hideout `:467`. Fim: `GameWorld.Dispose` `:2115` (principal) e `OnDestroy` `:2111` (reserva), `HideHideout :461`, `UnloadHideout :415`; `End` idempotente (§5 `SessionLifecycle.End`). `BaseLocalGame.Stop` não é usado de propósito: na morte o FIKA mantém a raid para assistir (spec funcional, corner case), e o fim da sessão é a destruição do mundo, que ocorre em todos os jeitos de terminar |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | Nenhum patch reage a ação de jogador nesta base; o jogador local é resolvido por `MainPlayer` + `IsYourPlayer` (§5 `TryResolvePlayer`) |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | ✅ | `OnGameStarted`: nenhum override no Assembly (grep `override void OnGameStarted` vazio, conferido nos 4 chamadores, §1). `Dispose` e `OnDestroy`: todos os overrides chamam a base (`FikaClientGameWorld.cs:121-123`, `FikaHostGameWorld.cs:109-111`, `ClientGameWorld.cs:219-223`, `ClientNetworkGameWorld.cs:61-65`). Controle do hideout resolvido por assinatura; `method_10` por nome com falha isolada (§7) |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | N/A | A base não muda estado do jogo |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Estado da sessão num objeto só, descartado em `End` (§5); `CostMeter.Reset`; `Begin` encerra sessão anterior não terminada (§6) |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade (incl. estado neutro) — AP-05 | ✅ | §3: quatro bools com padrão e efeito descritos; chaves de desenvolvimento só com `DEBUG` |
| 7 | Re-invocação de método patcheado tem reentry-guard/`ReversePatch` — AP-07 | N/A | Nenhum patch chama o próprio alvo |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | ✅ | `End` só age se o mundo destruído é o da sessão (`ReferenceEquals`, §5 `WorldDestroyPatch`); hideout só encerra sessão do tipo hideout |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | Todas as linhas da §2 lidas no dump local nesta data |
| 10 | Skill EFT usada como lever não-inerte — AP-10 | N/A | Nenhuma skill do EFT usada |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote nesta base (o primeiro vem no H-007) |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec técnica criada via `/create-technical-spec` |
| 2026-12-14 | Chave geral renomeada para `Enable Mod (Global)` (Guilherme, 21:37) |
| 2026-12-14 | Review 01 aplicada (PA-01-02 a PA-01-19); PA-01-01 decidido: lista Required/Optional do FIKA |
| 2026-12-14 | Código entregue via `/code-mod`; checklist marcado, falta o teste em jogo |
