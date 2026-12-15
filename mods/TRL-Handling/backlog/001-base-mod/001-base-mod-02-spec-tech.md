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
- **Fim da raid:** prefix em `GameWorld.OnDestroy` ([GameWorld.cs:2111](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2111)); o override de `ClientGameWorld` chama a base ([ClientGameWorld.cs:219-223](../../../../references/eft-decompiled/Assembly-CSharp/EFT/ClientGameWorld.cs#L219)). É o mesmo par que o StancesAndMobility usa em produção (`mods/TRL-StancesAndMobility/modded/Patches/RaidLifecyclePatches.cs:14-58`, reanálise PL-08).
- **Hideout (✅ provado no código, sem teste):** o hideout **não** chama `OnGameStarted`. O mundo do hideout é criado uma vez ([TarkovApplication.cs:298-327](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L298)), pode ser pré-carregado no boot quando a opção do jogo `EnableHideoutPreload` está ligada (`:1822-1825`) e **continua carregado** quando o jogador volta ao menu: "esconder" só destrói a câmera e silencia o personagem (`:461-489`). Então a sessão do hideout segue a tela, não o mundo:
  - **Mostrar:** postfix em `GClass2301.method_10` ([TarkovApplication.cs:467-479](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L467)), chamado ao abrir o hideout (`:213`); cria a câmera do jogador.
  - **Esconder:** postfix em `GClass2301.HideHideout` (`:461-465`), ao voltar ao menu ou ir a um comerciante (`:522`).
  - **Descarregar:** prefix em `GClass2301.UnloadHideout` (`:415`), antes de ir para a raid (`:1503`, `:1517`, `:2717`) e no fim do jogo.
  - `GClass2301` não está na tabela de nomes da 4.1 (`docs/files-from-4.1/consolidated-mappings.txt`); o conceito é "controle do hideout" (`TarkovApplication.HideoutControllerAccess`, `:1308`). Resolvido por assinatura: o tipo aninhado de `TarkovApplication` que tem os métodos públicos `HideHideout` e `UnloadHideout`.

No início da sessão, o mod cria o estado da sessão (`HandlingSession`) e **sincroniza** os recursos. No fim, desliga todos e descarta o estado. Os recursos ligam e desligam os próprios patches com `ModulePatch.Enable()`/`Disable()`, no padrão do `SyncPatches` do BodyCamera (`mods/BodyCamera/modded-V2/Plugin.cs:563-620`, cada patch falha sozinho).

**Alternativa descartada:** ligar todos os patches no `Awake` e conferir a raid dentro de cada um (`spt-mod-best-practices` §2). Descartada porque a reanálise decidiu o oposto (§5.1 item 1; PL-03): patch desligado custa zero, e o StancesAndMobility mostrou o custo de 78 patches sempre ligados.

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`EFT/GameWorld.cs:2584`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2584) `GameWorld.OnGameStarted` | Postfix | Início da sessão de raid; ignora `NarrateGameWorld` e `HideoutGameWorld` |
| [`EFT/GameWorld.cs:2111`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2111) `GameWorld.OnDestroy` | Prefix | Fim da sessão (raid e hideout); roda antes de o mundo sumir |
| [`EFT/TarkovApplication.cs:467`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L467) `GClass2301.method_10` | Postfix | Início da sessão de hideout (tela aberta) |
| [`EFT/TarkovApplication.cs:461`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L461) `GClass2301.HideHideout` | Postfix | Fim da sessão de hideout (tela fechada, mundo continua) |
| [`EFT/TarkovApplication.cs:415`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L415) `GClass2301.UnloadHideout` | Prefix | Fim da sessão de hideout antes de descarregar (método `async`; o prefix roda de forma síncrona antes do primeiro `await`) |

Jogador local: `GameWorld.MainPlayer` ([GameWorld.cs:572](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L572)), atribuído em [GameWorld.cs:2277](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2277). No hideout, o jogador é um `HideoutPlayer` ([HideoutPlayer.cs:15](../../../../references/eft-decompiled/Assembly-CSharp/EFT/HideoutPlayer.cs#L15)) criado em [HideoutGame.cs:64](../../../../references/eft-decompiled/Assembly-CSharp/EFT/HideoutGame.cs#L64). **TODO confirmar em jogo:** que `MainPlayer` está atribuído no hideout quando `method_10` roda, e o que o headless do FIKA tem em `MainPlayer`. O código trata `null` nos dois casos (§5, `HandlingSession.TryResolvePlayer`).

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
| `modded/TRL-Handling.csproj` | CRIAR | `netstandard2.1`, `AssemblyName` TRL-Handling, versão 0.1.0 nos três campos; referências como `mods/TRL-StancesAndMobility/modded/*.csproj:25-100` sem Fika.Core |
| `modded/Plugin.cs` | CRIAR | `BepInPlugin`, configuração primeiro, registro dos recursos, ciclo |
| `modded/Core/HandlingConfig.cs` | CRIAR | `Config.Bind` de todas as chaves |
| `modded/Core/HandlingSession.cs` | CRIAR | Estado da sessão num objeto só: tipo (raid ou hideout), mundo, jogador local |
| `modded/Core/SessionLifecycle.cs` | CRIAR | `Begin`/`End` idempotentes; `Sync` dos recursos |
| `modded/Core/Feature.cs` | CRIAR | Base dos recursos: patches próprios, liga e desliga com falha isolada |
| `modded/Core/CostMeter.cs` | CRIAR | Medição por recurso sem alocação (`Stopwatch.GetTimestamp`) |
| `modded/Core/ThrottledLog.cs` | CRIAR | Log de erro com limite de repetição (ideia do `mods/TRL-StancesAndMobility/modded/ThrottledLog.cs`, código próprio) |
| `modded/Features/CostOverlayFeature.cs` | CRIAR | Recurso do cronômetro + componente de tela criado e destruído com ele |
| `modded/Features/DevTestFeature.cs` | CRIAR | Recurso de teste, só com `DEBUG` |
| `modded/Patches/SessionPatches.cs` | CRIAR | Os cinco patches de ciclo da §2 |

## 5. Stubs de código

```csharp
// modded/Plugin.cs
using System;
using System.Collections.Generic;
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

    private void Awake()
    {
        Log = Logger;
        try
        {
            Cfg = new HandlingConfig(Config);   // primeiro: se falhar, nada liga (PL-01)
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

        SessionPatches.EnableAll();   // só os cinco patches de ciclo; cada um falha sozinho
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

    internal HandlingConfig(ConfigFile cfg)
    {
        MasterEnabled = cfg.Bind("1. General", "Enable Mod (Global)", true,
            "Chave geral. Desligada, nenhuma mecânica do TRL-Handling age no seu personagem; você continua vendo os outros jogadores usarem as mecânicas. Vale na hora, também no meio da raid.");
        CostOverlay = cfg.Bind("9. Debug", "Cost Overlay", false,
            new ConfigDescription("Mostra na tela o custo de cada recurso do mod em ms por quadro (média e pico) e o total contra a meta de 0,05 ms. Só aparece na raid e no hideout.",
                null, new ConfigurationManagerAttributes { IsAdvanced = true }));
        MasterEnabled.SettingChanged += (_, _) => AnyToggleChanged?.Invoke();
        CostOverlay.SettingChanged += (_, _) => AnyToggleChanged?.Invoke();
#if DEBUG
        DevTest = cfg.Bind("9. Debug", "Dev Test Resource", true, "Só na build de desenvolvimento: recurso de teste que liga e desliga sem efeito no jogo.");
        DevTestFails = cfg.Bind("9. Debug", "Dev Test Resource Fails", false, "Só na build de desenvolvimento: faz o recurso de teste falhar ao ligar.");
        DevTest.SettingChanged += (_, _) => AnyToggleChanged?.Invoke();
        DevTestFails.SettingChanged += (_, _) => AnyToggleChanged?.Invoke();
#endif
    }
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
    /// ref: Assembly-CSharp/EFT/GameWorld.cs:572 (MainPlayer), :2277 (atribuição).
    /// Pode ser null no headless do FIKA ou antes de o jogador existir (TODO confirmar em jogo).
    /// </summary>
    internal bool TryResolvePlayer()
    {
        if (LocalPlayer != null) return true;
        Player? p = World.MainPlayer;
        if (p == null || !p.IsYourPlayer) return false;
        LocalPlayer = p;
        return true;
    }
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
        Plugin.Log.LogInfo($"[TRL-Handling] Sessão {Current.Serial} ({kind}) começou; jogador local: {(hasPlayer ? Current.LocalPlayer!.ProfileId : "ainda não existe")}.");
        Sync();
    }

    internal static void End(string reason)
    {
        if (Current == null) return;                 // idempotente: fim duplo não faz nada
        int serial = Current.Serial;
        Current = null;                              // Sync abaixo vê "sem sessão" e desliga tudo
        Sync();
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
// modded/Core/Feature.cs
using System;
using System.Collections.Generic;
using SPT.Reflection.Patching;

namespace TarkovRedLine.Handling.Core;

internal abstract class Feature
{
    internal abstract string Id { get; }
    internal abstract bool ToggleOn { get; }
    internal virtual bool IsMechanic => true;        // o cronômetro sobrescreve com false
    internal virtual bool NeedsLocalPlayer => true;
    internal bool IsActive { get; private set; }
    internal readonly int CostSlot;                  // índice no CostMeter
    private bool _broken;                            // falhou ao ligar: não tenta de novo nesta execução do jogo
    protected readonly List<ModulePatch> Patches = new List<ModulePatch>();

    protected Feature() { CostSlot = CostMeter.Register(this); }

    internal void SetActive(bool want, HandlingSession? session)
    {
        if (_broken || want == IsActive) return;
        try
        {
            if (want)
            {
                OnEnable(session!);
                for (int i = 0; i < Patches.Count; i++) if (!Patches[i].IsActive) Patches[i].Enable();
                IsActive = true;
                Plugin.Log.LogInfo($"[TRL-Handling] Ligou: {Id}.");
            }
            else
            {
                for (int i = 0; i < Patches.Count; i++) if (Patches[i].IsActive) Patches[i].Disable();
                OnDisable();
                IsActive = false;
                Plugin.Log.LogInfo($"[TRL-Handling] Desligou: {Id}.");
            }
        }
        catch (Exception ex)
        {
            _broken = true;
            for (int i = 0; i < Patches.Count; i++) { try { if (Patches[i].IsActive) Patches[i].Disable(); } catch { /* já registrado abaixo */ } }
            try { OnDisable(); } catch { }
            IsActive = false;
            Plugin.Log.LogWarning($"[TRL-Handling] Recurso {Id} falhou ao ligar e fica desligado até reiniciar o jogo: {ex.GetType().Name}: {ex.Message}");
        }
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

    /// <summary>Fecha o quadro: média móvel exponencial e pico com decaimento. Chamado uma vez por quadro pelo overlay.</summary>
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
using TarkovRedLine.Handling.Core;
using UnityEngine;

namespace TarkovRedLine.Handling.Features;

internal sealed class CostOverlayFeature : Feature
{
    private GameObject? _go;

    internal override string Id => "Cronômetro de custo";
    internal override bool ToggleOn => Plugin.Cfg.CostOverlay.Value && !Application.isBatchMode; // headless sem tela
    internal override bool IsMechanic => false;
    internal override bool NeedsLocalPlayer => false;

    protected override void OnEnable(HandlingSession session)
    {
        _go = new GameObject("TRL-Handling.CostOverlay");
        Object.DontDestroyOnLoad(_go);       // vida controlada por este recurso, não pela cena
        _go.AddComponent<CostOverlay>();
        CostMeter.Enabled = true;
    }

    protected override void OnDisable()
    {
        CostMeter.Enabled = false;
        if (_go != null) Object.Destroy(_go);
        _go = null;
    }
}

internal sealed class CostOverlay : MonoBehaviour
{
    private readonly System.Text.StringBuilder _sb = new System.Text.StringBuilder(256);
    private string _text = string.Empty;
    private float _nextText;

    private void LateUpdate()
    {
        CostMeter.CloseFrame();
        if (Time.unscaledTime < _nextText) return;   // texto refeito 4 vezes por segundo, não por quadro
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
using SPT.Reflection.Patching;
using TarkovRedLine.Handling.Core;

namespace TarkovRedLine.Handling.Patches;

internal static class SessionPatches
{
    internal static void EnableAll()
    {
        TryEnable(new RaidStartPatch());
        TryEnable(new WorldDestroyPatch());
        TryEnable(new HideoutShowPatch());
        TryEnable(new HideoutHidePatch());
        TryEnable(new HideoutUnloadPatch());
    }

    private static void TryEnable(ModulePatch p)
    {
        try { p.Enable(); }
        catch (Exception ex) { Plugin.Log.LogError($"[TRL-Handling] Patch de ciclo {p.GetType().Name} indisponível: {ex.Message}"); }
    }

    /// <summary>
    /// Tipo aninhado de TarkovApplication que controla o hideout (GClass2301 nesta build; sem entrada na tabela 4.1).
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
}

internal sealed class RaidStartPatch : ModulePatch
{
    // ref: Assembly-CSharp/EFT/GameWorld.cs:2584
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

internal sealed class WorldDestroyPatch : ModulePatch
{
    // ref: Assembly-CSharp/EFT/GameWorld.cs:2111; ClientGameWorld.cs:219-223 chama a base
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnDestroy));

    [PatchPrefix]
    private static void Prefix(GameWorld __instance)
    {
        try
        {
            HandlingSession? s = SessionLifecycle.Current;
            if (s != null && ReferenceEquals(s.World, __instance)) SessionLifecycle.End("mundo destruído");
        }
        catch (Exception ex) { ThrottledLog.Error("fim da raid", ex); }
    }
}

internal sealed class HideoutShowPatch : ModulePatch
{
    // ref: Assembly-CSharp/EFT/TarkovApplication.cs:467 (method_10: recria o singleton do mundo e a câmera)
    protected override MethodBase GetTargetMethod() => AccessTools.Method(SessionPatches.HideoutController(), "method_10");

    [PatchPostfix]
    private static void Postfix()
    {
        try
        {
            GameWorld? world = Comfort.Common.Singleton<GameWorld>.Instance;   // recriado em :469
            if (world != null) SessionLifecycle.Begin(SessionKind.Hideout, world);
        }
        catch (Exception ex) { ThrottledLog.Error("hideout aberto", ex); }
    }
}

internal sealed class HideoutHidePatch : ModulePatch
{
    // ref: Assembly-CSharp/EFT/TarkovApplication.cs:461
    protected override MethodBase GetTargetMethod() => AccessTools.Method(SessionPatches.HideoutController(), "HideHideout");

    [PatchPostfix]
    private static void Postfix()
    {
        try { if (SessionLifecycle.Current?.Kind == SessionKind.Hideout) SessionLifecycle.End("hideout fechado"); }
        catch (Exception ex) { ThrottledLog.Error("hideout fechado", ex); }
    }
}

internal sealed class HideoutUnloadPatch : ModulePatch
{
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
         fim (sair, morte, MIA, menu, FIKA): mundo destruído → GameWorld.OnDestroy (:2111) → End → Sync desliga tudo

Hideout: abrir → GClass2301.method_10 (TarkovApplication.cs:467, chamado em :213) → Begin(Hideout) → Sync
         fechar → HideHideout (:461) → End           |  ir para a raid → UnloadHideout (:415) → End (se ainda ativa)

F12:     SettingChanged de qualquer chave de recurso → Sync (só a diferença liga ou desliga)
Custo:   recurso: t = CostMeter.Begin(); trabalho; CostMeter.End(slot, t)  → CostOverlay.LateUpdate fecha o quadro
```

`Begin` com sessão já aberta para outro mundo encerra a anterior antes (protege contra fim perdido). `End` é idempotente.

## 7. Riscos e dependências

- **Nomes gerados do hideout:** `method_10` e `GClass2301` mudam entre versões do jogo; o SPT 4.0 está preso ao EFT 0.16.9, então valem nesta build. A resolução do tipo é por assinatura (`HideHideout` + `UnloadHideout`); o método `method_10` é por nome, com falha isolada: se não existir, o hideout fica sem sessão e a raid segue funcionando (log de erro único no boot).
- **`MainPlayer` no hideout e no headless:** TODO confirmar em jogo (§2). Com `null`, recursos que precisam do jogador ficam desligados e o log diz "ainda não existe". **Gap conhecido:** o jogador pode surgir depois do `Begin` (entrada tardia no FIKA); esta base não tem gatilho para religar quando ele aparece. Proposta para a revisão: assinar `GameWorld.OnPersonAdd` (`GameWorld.cs:991`, `IPlayer`) só enquanto houver recurso esperando jogador, e chamar `Sync` quando chegar o jogador local.
- **Ordem início × destruição:** o hideout continua carregado no menu; se o jogador vai do hideout direto para a raid, `UnloadHideout` encerra a sessão do hideout antes de `OnGameStarted` abrir a da raid. Se a ordem falhar, `Begin` encerra a anterior (§6).
- **TRL-StancesAndMobility:** os patches de ciclo dele (`RaidLifecyclePatches.cs:14-58`) usam os mesmos alvos; postfix e prefix de mods diferentes convivem no Harmony. Esta base não muda mecânica nenhuma. **Guia de convivência** (`docs/02-convivencia-stancesandmobility.md`), levantado de `mods/TRL-StancesAndMobility/modded/Plugin.cs`:
  - **postura:** `Include Stance 0 - Vanilla in Cycle` = true (`:540`); `Enable Stance 1 - High Ready in Cycle`, `Enable Stance 2 - Low Ready in Cycle`, `Enable Stance 3 - Custom in Cycle` = false (`:551`, `:559`, `:567`); `Stance Toggle Hotkey` e `Stance 0` a `3 Hotkey` = None (`:575`, `:772-808`); `Enable Mouse Wheel Stance Cycle` = false (`:583`); `Start In Low Ready On Raid Begin` = false (`:843`);
  - **movimento:** `Stance Kick Intensity (Toward the Chest)` = 0 (`:629`); demais itens do movimento a confirmar ao escrever o guia (waypoint da mira, `:613-657`);
  - **mira:** `ADS Speed Compression (%)` = 0 (`:749`); `Reset Positions When Aiming` (`:856`) e os seis valores de `ADS ...` = 0 (`:864-904`);
  - **câmera:** `Enable Camera Position` (`:502`) fica fora da troca (não é parte do Handling).
  - Os nomes das seções (constantes `Settings`, `GeneralSection`, `ADSDefaults` etc.) são resolvidos para o texto exibido no F12 ao escrever o guia. Cada linha diz qual parte do Handling a substitui, para aplicar aos poucos.
- **BodyCamera:** nenhum contato nesta base.
- **FIKA:** nenhum pacote. O mod entra na lista de mods obrigatórios **pela configuração do servidor FIKA** (`config.Client.Mods.Required`, lida em `references/fika-server/FikaServer/Services/ClientService.cs:23-33`), com o GUID `com.trl.handling`; o cliente envia a lista de plugins carregados por GUID e o servidor devolve os que faltam (`references/fika-plugin/Fika.Core/Main/Utils/FikaModHandler.cs:35-60`). É configuração de quem hospeda o servidor; o README do mod diz como.

## 8. Checklist de implementação

- [ ] Criar `mod.json`, `README.md`, `CHANGELOG.md`, `PROPRIEDADES.md` e o `.csproj` (versão 0.1.0 nos três lugares).
- [ ] `Plugin.cs` + `HandlingConfig.cs`; compilar (`/compile-mod TRL-Handling`, sem instalar).
- [ ] `HandlingSession`, `SessionLifecycle`, `Feature`, `ThrottledLog`; compilar.
- [ ] `SessionPatches` (cinco patches); compilar.
- [ ] `CostMeter`, `CostOverlayFeature`, `DevTestFeature`; compilar nas duas builds (Release sem `DEBUG`, Debug com).
- [ ] Conferir no `.cfg` da build Release que as chaves de desenvolvimento não aparecem.
- [ ] Escrever o guia `docs/02-convivencia-stancesandmobility.md` com os nomes de seção resolvidos.
- [ ] Teste do Guilherme em jogo, roteiro: menu → hideout → menu → raid (sair) → raid (morrer) → hideout → raid; ligar e desligar a chave geral, o cronômetro e o recurso de teste no meio da raid; recurso de teste com falha; raid FIKA com headless e um jogador com tudo desligado; um jogador sem o mod tentando entrar.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes (`GameWorld.OnDestroy` + `BaseLocalGame.Stop`) — AP-01 | ✅ | Início: §2 `GameWorld.cs:2584` + hideout `:467`. Fim: `GameWorld.cs:2111`, `HideHideout :461`, `UnloadHideout :415`; `End` idempotente (§5 `SessionLifecycle.End`). `BaseLocalGame.Stop` não é usado de propósito: na morte o FIKA mantém a raid para assistir (spec funcional, corner case), e o fim da sessão é a destruição do mundo, que ocorre em todos os jeitos de terminar |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | Nenhum patch reage a ação de jogador nesta base; o jogador local é resolvido por `MainPlayer` + `IsYourPlayer` (§5 `TryResolvePlayer`) |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | ✅ | `OnGameStarted`: nenhum override no Assembly (grep `override void OnGameStarted` vazio, conferido nos 4 chamadores, §1). `OnDestroy`: o override em `ClientGameWorld.cs:219-223` chama a base. Controle do hideout resolvido por assinatura; `method_10` por nome com falha isolada (§7) |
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
