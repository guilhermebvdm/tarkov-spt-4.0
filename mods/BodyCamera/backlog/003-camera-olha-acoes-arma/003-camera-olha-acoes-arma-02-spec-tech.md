# 003 — camera-olha-acoes-arma · Spec Técnica

**Mod:** BodyCamera (fork `modded-V2`)
**Spec funcional:** [003-camera-olha-acoes-arma-01-spec.md](003-camera-olha-acoes-arma-01-spec.md)
**Criado:** 2026-12-13

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`. O sandbox deste item é `mods/BodyCamera/modded-V2/` (o `modded/` é o port puro e não muda).

## Termos criados nesta spec

- **Olhar da ação**: o giro da câmera em direção ao ponto da arma onde a ação acontece, com entrada e saída suaves (mesmo termo da spec funcional).
- **Ponto do olhar**: o lugar da arma para onde a câmera se vira (encaixe do carregador, janela de ejeção, centro da arma, carregador sendo carregado).
- **Curva vertical reduzida**: a quarta lista de valores de cada clipe do balanço (`Clip.LivePitch` em `BodyCamHandling.cs`), que é a parte vertical do balanço sem a descida grande. O mod já a usa na checagem de carregador.

## 1. Estratégia

**Nenhum patch Harmony novo.** O olhar da ação é calculado por quadro no mesmo lugar onde o "Mag Check Look" já é calculado: dentro do pós-processamento da câmera do BodyCam (`Plugin.cs:2103`, que soma `BodyCamMagCheck.LookOffset` aos ângulos da câmera). Uma classe nova, `BodyCamActionLook`, faz três coisas:

1. **Reconhece a ação** lendo a operação atual da arma do jogador local (`FirearmController.CurrentOperation`, [Player.cs:12118](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L12118)) e comparando o **tipo** da operação com as classes do jogo listadas na §2. A comparação por tipo substitui a comparação por nome que o balanço usa hoje (ver achado abaixo).
2. **Acha o ponto do olhar** uma vez por ação, procurando pelo nome um objeto dentro do modelo da arma nas mãos (`ControllerGameObject`, [Player.cs:20006](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L20006)): `mod_magazine` para o encaixe do carregador, `shellport` (e `patron_in_weapon` como reserva, a mesma ordem que o jogo usa em [WeaponManagerClass.cs:322](../../../../references/eft-decompiled/Assembly-CSharp/WeaponManagerClass.cs#L322)) para a janela de ejeção, e o centro das peças visíveis da arma para o centro da arma.
3. **Gira a câmera** com a mesma conta do "Mag Check Look" (`BodyCamMagCheck.cs:87-128`): ângulo até o ponto, limitado a 60°, entrada em 0,3 s e saída em 0,4 s, multiplicado pela força da opção (0–1).

**Por que sem patch:** o jogo já expõe a operação atual como propriedade pública, e o mod já roda um cálculo por quadro só enquanto o BodyCam está ativo. Um Postfix em cada `Start` das 11 operações da §2 daria o mesmo dado com 11 pontos de quebra a mais e sem ganho de custo (a leitura de `CurrentOperation` é um campo).

**Achado no código atual (defeito do port 4.1 → 4.0):** o balanço gravado ("Handling Camera") reconhece a recarga procurando a palavra "Reload" no nome da classe da operação (`BodyCamHandling.cs:258-270`). No 4.1 a recarga com carregador se chama `ReloadExternalMagOperation`; no 4.0 a mesma classe se chama `GClass2016` ([Player.cs:8433](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L8433)), sem "Reload" no nome. A recarga com a tecla R passa por `GClass2016` ([Player.cs:5652-5677](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L5652)). Resultado: no 4.0, **a recarga com carregador destacável não ganha balanço hoje**. Só as recargas cujo nome foi traduzido pelo SPT (`AmmoPackReloadOperationClass`, `SingleBarrelReloadOperationClass` etc.) são reconhecidas. Este item troca a comparação por nome pela comparação por tipo (`op is GClass2015`), o que corrige o balanço da recarga como efeito colateral. Isso **muda o comportamento** do "Handling Camera" com padrão 1,00: a recarga com carregador passa a ter balanço, como no mod original.

## 2. Pontos de leitura no jogo (sem patch)

Todas as classes abaixo ficam dentro de `Player.FirearmController`. O conceito vem de [consolidated-mappings.txt](../../../../docs/files-from-4.1/consolidated-mappings.txt) (nome do 4.1, rótulo, não pinado — AP-09).

| Ação | Classe no jogo (4.0) | Conceito (4.1) | Onde o jogo inicia | Ponto do olhar |
|---|---|---|---|---|
| Recarga (todas as variantes) | `GClass2015` e subclasses: `GClass2016`, `AmmoPackReloadOperationClass`, `CylinderReloadOperationClass`, `AmmoPackReloadInternalOneChamberOperationClass`, `AmmoPackReloadInternalBoltOpenOperationClass`, `MutliBarrelReloadOperationClass`, `SingleBarrelReloadOperationClass` | BaseReloadOperation | [Player.cs:3039](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L3039) (base); [Player.cs:5660](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L5660) (tecla R) | `mod_magazine` se a arma tem carregador destacável; senão janela de ejeção |
| Recarga pelo inventário (arrastar carregador para a arma) | `GClass2039` | InsertMagOperation | [Player.cs:5996](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L5996) | `mod_magazine` |
| Checar câmara | `GClass2038` com `EutilityType_0 == CheckChamber` | UtilityOperation | [Player.cs:11399-11429](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L11399) | janela de ejeção |
| Inspeção | `GClass2038` com `EutilityType_0 == ExamineWeapon` | UtilityOperation | [Player.cs:11401-11408](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L11401) (enum) | centro da arma |
| Esvaziar câmara com carregador na arma | `RechamberOperationClass` | RechamberOperation | `Class1730.method_9` → `InventoryController.RechamberWeapon` ([Class1730.cs:843](../../../../references/eft-decompiled/Assembly-CSharp/Class1730.cs#L843), [Player.cs:5912](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L5912)) | janela de ejeção |
| Esvaziar câmara sem carregador | `GClass2024` (e a subclasse `GClass2025`, arma de vários canos) | DischargeOperation | [Player.cs:5944](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L5944) | janela de ejeção |
| Esvaziar câmara em revólver | `GClass2023`, `GClass2054` | DischargeAmmoFromCamoraOperation, RollCylinderOperation | [Player.cs:3233](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L3233); [Class1730.cs:818-825](../../../../references/eft-decompiled/Assembly-CSharp/Class1730.cs#L818) | centro da arma |
| Desengasgar | `FixMalfunctionOperationClass` | FixMalfunctionOperation | [Player.cs:5826](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L5826) | janela de ejeção |
| Examinar a pane (antes de desengasgar) | `GClass2047` | ExamineMalfunctionTypeOperation | [Player.cs:5613](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L5613); [Class1730.cs:880](../../../../references/eft-decompiled/Assembly-CSharp/Class1730.cs#L880) | janela de ejeção |
| Carregar munição no carregador | `Player.PlayerInventoryController.Class1204` no campo público `Interface19_0` | LoadMagazineProcess | [Player.cs:853](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L853), [Player.cs:1270](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L1270) | objeto `Magazine` dentro do modelo nas mãos (só existe com o mod Load Ammo Anim) |

**Classes deixadas de fora de propósito:**

- `GClass2049` (StartMalfunction, [Player.cs:10713](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L10713)): é a pane acontecendo durante o tiro, não uma ação do jogador.
- `GClass2041` (LauncherUtilityOperation, [Player.cs:7060](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L7060)) e `GClass2042` (LauncherReload): lança-granadas acoplado ao fuzil; fora do escopo da spec funcional.
- O movimento do ferrolho depois de cada tiro em arma de ferrolho: não passa por `RechamberOperationClass` (os únicos dois inícios dessa operação, [Player.cs:5912](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L5912) e [Player.cs:6076](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L6076), vêm de operação de inventário, e o único chamador de `RechamberWeapon` é o comando de esvaziar câmara, [Class1730.cs:843](../../../../references/eft-decompiled/Assembly-CSharp/Class1730.cs#L843)). Fica fora, como a spec funcional pede.

**Leituras auxiliares:**

| Dado | Onde |
|---|---|
| Arma tem carregador destacável | `Weapon.ReloadMode` é `ExternalMagazine` ou `ExternalMagazineWithInternalReloadSupport` ([Weapon.cs:31-37](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Weapon.cs#L31), [Weapon.cs:551](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Weapon.cs#L551)) |
| Arma é revólver | `Weapon is RevolverItemClass` ([RevolverItemClass.cs:4](../../../../references/eft-decompiled/Assembly-CSharp/RevolverItemClass.cs#L4)) |
| Arma nas mãos | `FirearmController.Weapon` ([Player.cs:12092](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L12092)) |
| Inventário do jogador | `Player.InventoryController` ([Player.cs:25175](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25175)) |
| Modelo nas mãos | `AbstractHandsController.ControllerGameObject` ([Player.cs:20006](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L20006)) |

**Load Ammo Anim** (mod externo, `mods/LoadAmmoAnim/modded-V2`): durante a animação ele troca as mãos por `LoadAmmoBundleController` (um `Player.UsableItemController`, `LoadAmmoBundleController.cs:11`) e o carregador fica no objeto `Magazine` (`LoadAmmoBundleController.cs:21`). O BodyCamera reconhece esse caso **pelo nome da classe** (`"LoadAmmoBundleController"`), sem referência ao assembly do Load Ammo Anim.

## 3. Novas propriedades (BepInEx, só no menu F8)

Todas na seção `Plugin.SecWeapon`, ocultas do F12 pelo `ConfigMigration.Bind` (`Plugin.cs:3527`, `Browsable = false`), grupo "RELOAD & CHECKS" do F8 (`BodyCamMenuText.cs:47`). A posição no F8 vem da ordem da lista do grupo, não do número `order`.

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `Weapon` | `Reload Look` | float | `0.50` | 0 a 1 | — | Na recarga a câmera olha o encaixe do carregador (ou a janela de ejeção, se a arma não tem carregador destacável). Também vale ao carregar munição no carregador com o Load Ammo Anim. 0 = desligado, 1 = ponto no centro da tela. |
| `Weapon` | `Chamber Check Look` | float | `0.50` | 0 a 1 | — | Ao checar a câmara a câmera olha a janela de ejeção (o centro da arma, se ela não tem janela). 0 = desligado, 1 = ponto no centro da tela. |
| `Weapon` | `Unload Chamber Look` | float | `0.50` | 0 a 1 | — | Ao esvaziar a câmara a câmera olha a janela de ejeção (o centro da arma, se ela não tem janela). 0 = desligado, 1 = ponto no centro da tela. |
| `Weapon` | `Malfunction Look` | float | `0.50` | 0 a 1 | — | Ao examinar e desengasgar a arma a câmera olha a janela de ejeção (o centro da arma, se ela não tem janela). 0 = desligado, 1 = ponto no centro da tela. |
| `Weapon` | `Inspect Look` | float | `0.50` | 0 a 1 | — | Na inspeção a câmera acompanha o centro da arma. 0 = desligado, 1 = centro da arma no centro da tela. |

Texto do F8 (EN / RU), acrescentado ao dicionário de `BodyCamMenuText.cs:149-150`:

| Chave | EN | RU |
|---|---|---|
| `Reload Look` | Look at the mag well when reloading. | Взгляд на шахту магазина при перезарядке. |
| `Chamber Check Look` | Look at the ejection port when checking the chamber. | Взгляд на окно выброса при проверке патронника. |
| `Unload Chamber Look` | Look at the ejection port when unloading the chamber. | Взгляд на окно выброса при разрядке патронника. |
| `Malfunction Look` | Look at the ejection port when clearing a malfunction. | Взгляд на окно выброса при устранении задержки. |
| `Inspect Look` | Follow the weapon while inspecting. | Взгляд на оружие при осмотре. |

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V2/BodyCamActionLook.cs` | CRIAR | Reconhece a ação, acha o ponto do olhar e devolve o giro da câmera; 5 opções novas. |
| `modded-V2/Plugin.cs` | MODIFICAR | Registra as opções (após `Plugin.cs:437`), soma o olhar da ação logo depois do `magLook` (`Plugin.cs:2103-2107`), zera o estado junto com `BodyCamHandling.Reset()` (`Plugin.cs:2216`); versão 2.1.0. |
| `modded-V2/BodyCamHandling.cs` | MODIFICAR | Recarga reconhecida por tipo (`GClass2015`, `GClass2039`); curva vertical reduzida passa a valer para recarga, checar câmara e inspeção quando o olhar da ação está ligado. |
| `modded-V2/BodyCamRaid.cs` | MODIFICAR | Passo `"action look"` no fim de raid; `ActionLook` na lista de diagnóstico de objetos presos. |
| `modded-V2/BodyCamMenuText.cs` | MODIFICAR | 5 chaves no grupo "RELOAD & CHECKS" e os textos EN/RU. |
| `modded-V2/BodyCamera.csproj` | MODIFICAR | Versão 2.1.0. |
| `PROPRIEDADES.md` | MODIFICAR | Seção nova "Arma — recarga e checagens" com as 5 opções. |

## 5. Stubs de código

```csharp
// modded-V2/BodyCamActionLook.cs — versão final (2.1.1), com PA-01-01/02/03/05 e CR-01-01/02/03 aplicados
using System;
using BepInEx.Configuration;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

namespace BodyCamera
{
    // Item 003: the camera turns to where each weapon action happens.
    // The mag check keeps its own look in BodyCamMagCheck; this class covers the other actions.
    // No Harmony patch: the current firearm operation is read every frame from the local player.
    internal static class BodyCamActionLook
    {
        internal enum Action { None, Reload, ChamberCheck, UnloadChamber, Malfunction, Inspect, AmmoLoad }

        private enum Target { None, Fixed, Follow, WeaponCenter }

        internal static ConfigEntry<float> CfgReload;
        internal static ConfigEntry<float> CfgChamber;
        internal static ConfigEntry<float> CfgUnload;
        internal static ConfigEntry<float> CfgMalfunction;
        internal static ConfigEntry<float> CfgInspect;

        // Same timing and limit as the mag check look (BodyCamMagCheck.cs:18-20).
        private const float LookIn = 0.3f;
        private const float LookOut = 0.4f;
        private const float LookMaxDeg = 60f;
        private const float AimSmooth = 0.08f;
        private const float MaxPartSize = 1.5f;   // ref: PA-01-02 — drops laser/flashlight beams and effects

        private static Action _action;
        private static object _source;            // operation (or hands) the point was resolved for (AP-08)
        private static Target _target;
        private static Transform _root;           // anchor: Weapon_root, or the followed transform
        private static Vector3 _local;            // ref: PA-01-01 — point fixed in weapon space
        private static Renderer[] _renderers;
        private static float _look;
        private static float _k;
        private static Vector2 _angles;
        private static int _missLogged;           // one bit per Action, cleared per raid

        // ref: PA-01-03 — hands type checked once per type change, not every frame.
        private static Type _handsType;
        private static bool _handsIsLoadAmmo;

        internal static bool HoldsRaidObjects
        {
            get { return _root != null || _renderers != null || _source != null; }
        }

        internal static void BindConfig()
        {
            CfgReload = ConfigMigration.Bind(
                Plugin.SecWeapon, "Reload Look", 0.50f,
                "On a reload the camera turns to the mag well (ejection port if the gun has no detachable mag); also when loading a magazine with Load Ammo Anim (0 = off, 1 = centred).",
                new AcceptableValueRange<float>(0f, 1f), 74, null, null);
            CfgChamber = ConfigMigration.Bind(
                Plugin.SecWeapon, "Chamber Check Look", 0.50f,
                "On a chamber check the camera turns to the ejection port, or the weapon centre without one (0 = off, 1 = centred).",
                new AcceptableValueRange<float>(0f, 1f), 74, null, null);
            CfgUnload = ConfigMigration.Bind(
                Plugin.SecWeapon, "Unload Chamber Look", 0.50f,
                "When unloading the chamber the camera turns to the ejection port, or the weapon centre without one (0 = off, 1 = centred).",
                new AcceptableValueRange<float>(0f, 1f), 74, null, null);
            CfgMalfunction = ConfigMigration.Bind(
                Plugin.SecWeapon, "Malfunction Look", 0.50f,
                "When examining or clearing a malfunction the camera turns to the ejection port, or the weapon centre without one (0 = off, 1 = centred).",
                new AcceptableValueRange<float>(0f, 1f), 74, null, null);
            CfgInspect = ConfigMigration.Bind(
                Plugin.SecWeapon, "Inspect Look", 0.50f,
                "While inspecting the camera follows the centre of the weapon (0 = off, 1 = centred).",
                new AcceptableValueRange<float>(0f, 1f), 74, null, null);
        }

        internal static void Reset()
        {
            _action = Action.None;
            _source = null;
            _target = Target.None;
            _root = null;
            _local = Vector3.zero;
            _renderers = null;
            _look = 0f;
            _k = 0f;
            _angles = Vector2.zero;
            _missLogged = 0;
            _handsType = null;
            _handsIsLoadAmmo = false;
        }

        internal static float StrengthFor(Action a)
        {
            ConfigEntry<float> e;

            switch (a)
            {
                case Action.Reload:
                case Action.AmmoLoad: e = CfgReload; break;
                case Action.ChamberCheck: e = CfgChamber; break;
                case Action.UnloadChamber: e = CfgUnload; break;
                case Action.Malfunction: e = CfgMalfunction; break;
                case Action.Inspect: e = CfgInspect; break;
                default: return 0f;
            }

            return e != null ? Mathf.Clamp01(e.Value) : 0f;
        }

        // Called every frame from Plugin.cs, right after BodyCamMagCheck.LookOffset.
        // camRot is the camera rotation before the added offsets, so the look has no feedback loop.
        internal static Vector3 Evaluate(Quaternion camRot, Vector3 camPos)
        {
            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0f, 0.1f);
            bool on = false;
            Vector3 aim = Vector3.zero;

            try
            {
                Player player = Singleton<GameWorld>.Instance?.MainPlayer;
                object source;
                Action now = CurrentAction(player, out source);

                if (now != _action || !ReferenceEquals(source, _source))
                    Resolve(now, source, player);

                float k = StrengthFor(_action);
                on = _action != Action.None && k > 0.001f && TryAim(out aim);

                if (on)
                    _k = k;   // keep the strength of the last action while fading out
            }
            catch (Exception ex)
            {
                // ref: CR-01-02 — repeated errors: at most 1 line per second, with the suppressed count.
                BodyCamLogThrottle.Error("action look", "[BodyCamera] Action look: " + ex.Message);

                _action = Action.None;
                _source = null;
                _target = Target.None;
                _root = null;
                _renderers = null;
                on = false;
            }

            _look = Mathf.MoveTowards(_look, on ? 1f : 0f, dt / (on ? LookIn : LookOut));

            if (on)
            {
                Vector3 local = Quaternion.Inverse(camRot) * (aim - camPos);

                if (local.z > 0.02f)
                {
                    float yaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
                    float pitch = -Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg;
                    var goal = new Vector2(
                        Mathf.Clamp(pitch, -LookMaxDeg, LookMaxDeg),
                        Mathf.Clamp(yaw, -LookMaxDeg, LookMaxDeg));

                    _angles = _look <= dt / LookIn + 0.0001f
                        ? goal
                        : Vector2.Lerp(_angles, goal, 1f - Mathf.Exp(-dt / AimSmooth));
                }
            }

            if (_look <= 0f)
            {
                _angles = Vector2.zero;
                return Vector3.zero;
            }

            float w = Mathf.SmoothStep(0f, 1f, _look) * _k;
            return new Vector3(_angles.x * w, _angles.y * w, 0f);
        }

        internal static Action CurrentAction(Player player, out object source)
        {
            source = null;

            if (player == null || BodyCamMagCheck.Checking)
                return Action.None;   // the mag check has its own look (BodyCamMagCheck)

            var fc = player.HandsController as Player.FirearmController;

            if (fc != null)
            {
                // ref: Assembly-CSharp/EFT/Player.cs:12118 — FirearmController.CurrentOperation
                var op = fc.CurrentOperation;

                if (op != null)
                {
                    Action a = ActionFor(op);

                    if (a != Action.None)
                    {
                        source = op;
                        return a;
                    }
                }
            }

            // ref: CR-01-03 — with the gun in the hands (plain game) the magazine is not visible,
            // so loading ammo is not an action at all (accepted 2026-12-13: no look there).
            if (fc == null && IsLoadingMagazine(player))
            {
                source = player.HandsController;
                return Action.AmmoLoad;
            }

            return Action.None;
        }

        private static Action ActionFor(Player.FirearmController.GClass2013 op)
        {
            // ref: Player.cs:11399 — GClass2038 = UtilityOperation (4.1 label; resolve in the table, do not pin — AP-09)
            var util = op as Player.FirearmController.GClass2038;

            if (util != null)
            {
                switch (util.EutilityType_0)   // ref: Player.cs:11420
                {
                    case Player.FirearmController.GClass2038.EUtilityType.ExamineWeapon: return Action.Inspect;
                    case Player.FirearmController.GClass2038.EUtilityType.CheckChamber: return Action.ChamberCheck;
                    default: return Action.None;   // CheckMagazine is the mag check look
                }
            }

            // ref: Player.cs:3039 — GClass2015 = BaseReloadOperation (covers GClass2016 = ReloadExternalMagOperation
            //      and the client subclasses in ClientFirearmController.cs:80-137);
            //      Player.cs:6209 — GClass2039 = InsertMagOperation
            if (op is Player.FirearmController.GClass2015 || op is Player.FirearmController.GClass2039)
                return Action.Reload;

            // ref: Player.cs:7879 RechamberOperationClass; 3383 GClass2024 = DischargeOperation;
            //      3233 GClass2023 = DischargeAmmoFromCamoraOperation; 10390 GClass2054 = RollCylinderOperation
            if (op is Player.FirearmController.RechamberOperationClass ||
                op is Player.FirearmController.GClass2024 ||
                op is Player.FirearmController.GClass2023 ||
                op is Player.FirearmController.GClass2054)
                return Action.UnloadChamber;

            // ref: Player.cs:10200 FixMalfunctionOperationClass; 3555 GClass2047 = ExamineMalfunctionTypeOperation
            if (op is Player.FirearmController.FixMalfunctionOperationClass ||
                op is Player.FirearmController.GClass2047)
                return Action.Malfunction;

            return Action.None;
        }

        // Reload of internal ammo -> mag works through the profile's load process; Load Ammo Anim swaps the hands.
        // ref: PA-01-03 — reads at most one field and one cached type test per frame.
        private static bool IsLoadingMagazine(Player player)
        {
            var hands = player.HandsController;
            Type type = hands != null ? hands.GetType() : null;

            if (!ReferenceEquals(type, _handsType))
            {
                _handsType = type;
                _handsIsLoadAmmo = type != null && type.Name == "LoadAmmoBundleController";   // no assembly reference
            }

            if (_handsIsLoadAmmo)
                return true;

            // ref: Player.cs:853 Interface19_0; Player.cs:1270 — Class1204 = LoadMagazineProcess
            var inv = player.InventoryController as Player.PlayerInventoryController;
            return inv != null && inv.Interface19_0 is Player.PlayerInventoryController.Class1204;
        }

        private static void Resolve(Action action, object source, Player player)
        {
            _action = action;
            _source = source;
            _target = Target.None;
            _root = null;
            _renderers = null;

            if (action == Action.None || player == null || player.HandsController == null)
                return;

            GameObject go = player.HandsController.ControllerGameObject;   // ref: Player.cs:20006

            if (go == null)
            {
                LogMissOnce(action);
                return;
            }

            Transform root = go.transform;
            var fc = player.HandsController as Player.FirearmController;
            Weapon weapon = fc != null ? fc.Weapon : null;                  // ref: Player.cs:12092

            switch (action)
            {
                case Action.Reload:
                    // ref: CR-01-01 — only a magazine reload looks at the mag well. Loading rounds into the
                    // fitted magazine (AmmoPackReloadOperationClass, Player.cs:5686-5694) goes through the
                    // ejection port. GClass2016 = ReloadExternalMagOperation, GClass2039 = InsertMagOperation.
                    bool byMag = source is Player.FirearmController.GClass2016 ||
                                 source is Player.FirearmController.GClass2039;

                    if (byMag && weapon != null && HasDetachableMag(weapon) &&
                        SetFixed(root, BodyCamMagCheck.FindByName(root, "mod_magazine")))
                        break;

                    SetEjectionPortOrCenter(root, weapon);   // ref: PA-01-05
                    break;

                case Action.ChamberCheck:
                case Action.UnloadChamber:
                case Action.Malfunction:
                    SetEjectionPortOrCenter(root, weapon);
                    break;

                case Action.Inspect:
                    SetCenter(root);
                    break;

                case Action.AmmoLoad:
                    // Only Load Ammo Anim shows the magazine in the hands (socket "Magazine").
                    SetFollow(BodyCamMagCheck.FindByName(root, "Magazine"));
                    break;
            }

            if (_target == Target.None)
                LogMissOnce(action);
        }

        private static bool HasDetachableMag(Weapon weapon)
        {
            // ref: Assembly-CSharp/EFT.InventoryLogic/Weapon.cs:31-37, 551
            return weapon.ReloadMode == Weapon.EReloadMode.ExternalMagazine ||
                   weapon.ReloadMode == Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport;
        }

        private static void SetEjectionPortOrCenter(Transform root, Weapon weapon)
        {
            // Decision 2026-12-13: a weapon without an ejection port (revolver) looks at the weapon centre.
            if (!(weapon is RevolverItemClass))
            {
                // ref: WeaponManagerClass.cs:322 — same names and order the game uses
                Transform port = BodyCamMagCheck.FindByName(root, "shellport") ??
                                 BodyCamMagCheck.FindByName(root, "patron_in_weapon");

                if (SetFixed(root, port))
                    return;
            }

            SetCenter(root);
        }

        // ref: PA-01-01 — the point is stored in weapon space (Weapon_root, WeaponPrefab.cs:575), so an
        // animated bone (the magazine leaving with the hand) does not drag the look; the point moves
        // only with the weapon. Captured when the action starts, before the animation moves the bone.
        private static bool SetFixed(Transform root, Transform t)
        {
            if (t == null)
                return false;

            Transform anchor = BodyCamMagCheck.FindByName(root, "Weapon_root") ?? root;
            _root = anchor;
            _local = anchor.InverseTransformPoint(t.position);
            _target = Target.Fixed;
            return true;
        }

        // The magazine Load Ammo Anim holds is what the player looks at, so it is followed as it moves.
        private static bool SetFollow(Transform t)
        {
            if (t == null)
                return false;

            _root = t;
            _local = Vector3.zero;
            _target = Target.Follow;
            return true;
        }

        private static void SetCenter(Transform root)
        {
            Renderer[] all = root.GetComponentsInChildren<Renderer>(false);
            int n = 0;

            for (int i = 0; i < all.Length; i++)
                if (IsSolidPart(all[i]))
                    all[n++] = all[i];

            if (n == 0)
                return;

            Array.Resize(ref all, n);
            _renderers = all;
            _root = root;
            _target = Target.WeaponCenter;
        }

        // ref: PA-01-02 — only solid weapon parts; beams and effects are other renderer types or much larger.
        private static bool IsSolidPart(Renderer r)
        {
            return r != null && (r is MeshRenderer || r is SkinnedMeshRenderer) &&
                   r.bounds.size.magnitude < MaxPartSize;
        }

        private static bool TryAim(out Vector3 aim)
        {
            aim = Vector3.zero;

            if (_root == null)   // Unity null check also catches a destroyed weapon model
                return false;

            if (_target == Target.Fixed)
            {
                aim = _root.TransformPoint(_local);
                return true;
            }

            if (_target == Target.Follow)
            {
                aim = _root.position;
                return true;
            }

            if (_target == Target.WeaponCenter && _renderers != null)
            {
                bool any = false;
                Bounds b = default(Bounds);

                for (int i = 0; i < _renderers.Length; i++)
                {
                    Renderer r = _renderers[i];

                    if (r == null || !r.enabled)
                        continue;

                    if (!any)
                    {
                        b = r.bounds;
                        any = true;
                    }
                    else
                    {
                        b.Encapsulate(r.bounds);
                    }
                }

                aim = b.center;
                return any;
            }

            return false;
        }

        private static void LogMissOnce(Action action)
        {
            int bit = 1 << (int)action;

            if ((_missLogged & bit) != 0)
                return;

            _missLogged |= bit;

            if (Plugin.DebugLogging != null && Plugin.DebugLogging.Value)
                Plugin.Log.LogInfo("[BodyCamera] Action look: no point found for " + action +
                                   "; the camera keeps only the handling motion.");
        }
    }
}
```

> O bloco acima é o arquivo entregue (`/code-mod`, 2026-12-13). Os pontos fixos ficam no espaço da peça `Weapon_root` ([WeaponPrefab.cs:575](../../../../references/eft-decompiled/Assembly-CSharp/WeaponPrefab.cs#L575)); `FindByName` é o de `BodyCamMagCheck`, agora `internal`.

```csharp
// modded-V2/Plugin.cs — junto ao magLook (Plugin.cs:2103-2107)
Vector3 actionLook = BodyCamActionLook.Evaluate(bodyCameraRotation, current.CurrentPosition) *
                     (1f - Mathf.Clamp01(current.AdsBlend)) * (1f - third);

shakePitch += actionLook.x;
shakeYaw += actionLook.y;

// modded-V2/Plugin.cs — após BodyCamHandling.BindConfig() (Plugin.cs:437)
BodyCamActionLook.BindConfig();

// modded-V2/Plugin.cs — ao lado de BodyCamHandling.Reset() (Plugin.cs:2216)
BodyCamActionLook.Reset();
```

```csharp
// modded-V2/BodyCamHandling.cs — CurrentKind: recarga por tipo (corrige o port, ver §1)
if (op is Player.FirearmController.GClass2015 || op is Player.FirearmController.GClass2039 ||
    IsReloadOperation(op.GetType()))
{
    // ... corpo atual (BodyCamHandling.cs:244-249)
}

// modded-V2/BodyCamHandling.cs — Sample: curva vertical reduzida quando o olhar daquela ação está ligado
private static bool UseLivePitch(Kind kind)
{
    switch (kind)
    {
        case Kind.Magazine:
            return BodyCamMagCheck.CfgLook != null && BodyCamMagCheck.CfgLook.Value > 0.001f;
        case Kind.Chamber:
            return BodyCamActionLook.StrengthFor(BodyCamActionLook.Action.ChamberCheck) > 0.001f;
        case Kind.ReloadEmpty:
        case Kind.ReloadPartial:
            return BodyCamActionLook.StrengthFor(BodyCamActionLook.Action.Reload) > 0.001f;
        case Kind.Inspect:
            return BodyCamActionLook.StrengthFor(BodyCamActionLook.Action.Inspect) > 0.001f;
        default:
            return false;
    }
}

// em Sample(): float[] pc = UseLivePitch(_kind) && _clip.LivePitch != null ? _clip.LivePitch : _clip.Pitch;
```

```csharp
// modded-V2/BodyCamRaid.cs — RaidTeardown, depois de Step("gun cam", ...) (BodyCamRaid.cs:44)
Step("action look", BodyCamActionLook.Reset);

// modded-V2/BodyCamRaid.cs — Diagnostic, junto às linhas 86-92
if (BodyCamActionLook.HoldsRaidObjects) _held.Add("ActionLook");
```

```csharp
// modded-V2/BodyCamMenuText.cs:47 — grupo RELOAD & CHECKS
new[] { "ПЕРЕЗАРЯДКА И ПРОВЕРКА", "RELOAD & CHECKS", "Handling Camera", "Mag Check Look",
        "Reload Look", "Chamber Check Look", "Unload Chamber Look", "Malfunction Look", "Inspect Look" }
```

## 6. Fluxo de dados

```mermaid
sequenceDiagram
    participant J as Jogador local
    participant EFT as FirearmController (jogo)
    participant P as Plugin.cs (câmera do BodyCam, por quadro)
    participant AL as BodyCamActionLook
    participant H as BodyCamHandling (balanço)

    J->>EFT: tecla (R, checar câmara, esvaziar câmara, inspecionar, desengasgar)
    EFT->>EFT: InitiateOperation<...>().Start (Player.cs:5660, 5944, 5826, 11427)
    loop cada quadro com o BodyCam ativo
        P->>AL: Evaluate(rotação base, posição) (Plugin.cs:2103)
        AL->>EFT: lê CurrentOperation (Player.cs:12118)
        alt operação nova ou outra instância
            AL->>AL: Resolve: acha mod_magazine / shellport / centro (ControllerGameObject, Player.cs:20006)
        end
        AL-->>P: giro (pitch, yaw) × força da opção × peso de entrada/saída
        P->>H: Evaluate(peso) (Plugin.cs:2109)
        H-->>P: balanço gravado (curva vertical reduzida se o olhar da ação está ligado)
        P->>P: soma tudo, limita o pitch a ±88° (Plugin.cs:2122)
    end
    EFT->>EFT: operação termina (CurrentOperation volta a Idling)
    AL-->>P: giro volta a 0 em 0,4 s
```

Passo a passo:

1. O jogador aperta a tecla; o jogo inicia a operação da arma (§2).
2. A cada quadro, `Plugin.cs` pede o giro ao `BodyCamActionLook.Evaluate`, logo depois do giro da checagem de carregador.
3. `CurrentAction` lê `CurrentOperation` e compara o tipo. Na checagem de carregador devolve "nenhuma ação", porque o `BodyCamMagCheck` já cuida dela.
4. Quando a ação ou a instância da operação muda, `Resolve` procura o ponto do olhar no modelo nas mãos. A busca roda uma vez por ação, não por quadro.
5. A conta do ângulo é a mesma do "Mag Check Look": ângulo até o ponto, relativo à rotação base da câmera (antes dos giros somados, sem realimentação), limitado a 60°.
6. O balanço gravado é somado depois; quando o olhar daquela ação está acima de 0, a parte vertical do balanço usa a curva vertical reduzida.
7. A soma passa pelo limite de ±88° de pitch que já existe (`Plugin.cs:2122`).

## 7. Riscos e dependências

- **Patches existentes no `modded-V2`:** nenhum é tocado. O ponto de soma (`Plugin.cs:2103-2122`) já recebe o `magLook`, o balanço e o ajuste; o olhar da ação entra no mesmo lugar.
- **Mudança de comportamento do "Handling Camera"** (§1): com o padrão 1,00, a recarga com carregador passa a ter balanço. É a correção de um defeito do port, mas o jogador vai notar a diferença. Aceito pelo usuário em 2026-12-13.
- **Soma de olhar com balanço na inspeção:** o balanço de inspeção tem giro lateral grande (clipe de 5,2 s). O critério de aceite da inspeção mede com "Handling Camera" = 0; com o balanço ligado, o centro da arma pode sair do círculo central. Comportamento esperado pela decisão "o balanço soma ao olhar".
- **Load Ammo Anim:** reconhecido pelo nome da classe `LoadAmmoBundleController` e pelo objeto `Magazine`. Se o autor renomear, o olhar da carga de munição para em silêncio (cai no caso "ponto não encontrado"), sem erro.
- **Carregar munição sem o Load Ammo Anim:** o carregador não aparece nas mãos, então não há ponto e não há olhar. A spec funcional pede o olhar "no carregador que está sendo carregado"; no jogo puro esse carregador não está visível. Aceito pelo usuário em 2026-12-13: sem o Load Ammo Anim, carregar munição não tem olhar.
- **SPT-ContinuousLoadAmmo:** deixa carregar munição fora do inventário; ele usa o mesmo processo `Class1204`, então entra no mesmo caso acima. **TODO confirmar** no jogo que o processo do jogo é o mesmo com esse mod.
- **Pane de falha de disparo já conhecida (PA-01-04):** o comando de esvaziar câmara vira checagem de câmara ([Class1730.cs:874-877](../../../../references/eft-decompiled/Assembly-CSharp/Class1730.cs#L874)); o olhar usa a força do "Chamber Check Look". Aceito em 2026-12-13.
- **`GClass2054` (girar o tambor):** além do esvaziar câmara do revólver, o jogo também gira o tambor no lugar de recarregar quando não há munição ([Class1730.cs:1134](../../../../references/eft-decompiled/Assembly-CSharp/Class1730.cs#L1134)). Os dois casos ficam com o "Unload Chamber Look" e olham o centro da arma; a diferença é só qual opção controla a força.
- **FIKA:** o mod só lê `GameWorld.MainPlayer` (o jogador local em cada cliente). Ações de outros jogadores e de bots rodam em outros `Player` e não entram. O headless não tem câmera do BodyCam.
- **Ordem de inicialização:** `BindConfig` roda depois de `BodyCamHandling.BindConfig()` (`Plugin.cs:437`), porque `BodyCamHandling.UseLivePitch` lê as opções novas; antes do bind, `StrengthFor` devolve 0.

## 8. Checklist de implementação

- [x] Tornar `BodyCamMagCheck.FindByName` `internal` e criar `modded-V2/BodyCamActionLook.cs` a partir do stub da §5, guardando o ponto de `TryAim` numa variável (uma chamada por quadro).
- [x] `Plugin.cs`: `BodyCamActionLook.BindConfig()` após a linha 437; soma do `actionLook` após o `magLook` (linhas 2103-2107); `BodyCamActionLook.Reset()` ao lado da linha 2216.
- [x] `BodyCamHandling.cs`: recarga por tipo em `CurrentKind`; `UseLivePitch` em `Sample`, com reserva para `LivePitch` nulo.
- [x] `BodyCamRaid.cs`: passo `"action look"` e linha `ActionLook` no diagnóstico.
- [x] `BodyCamMenuText.cs`: 5 chaves no grupo da linha 47 e 5 textos EN/RU junto às linhas 149-150.
- [x] Versão 2.1.0 em `Plugin.cs` (`BepInPlugin` e linha de log) e no `BodyCamera.csproj`.
- [x] `PROPRIEDADES.md`: seção "Arma — recarga e checagens" com as 5 opções da §3.
- [x] `dotnet build` sem erro e sem aviso novo.
- [ ] Teste em jogo (usuário): cada linha da tabela da spec funcional com a opção em 1, em 0,50 e em 0; recarga com carregador antes e depois para conferir o balanço que passou a existir; fim de raid com a linha `holds=none`.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes (`GameWorld.OnDestroy` + `BaseLocalGame.Stop`) — AP-01 | ✅ | Sem hook de início próprio: o estado nasce na primeira ação. Fim de raid pelo `RaidTeardown` já existente (`BodyCamRaid.cs:25-44`), passo novo `"action look"` (§5); `Reset()` é idempotente (só atribui valores). |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | Sem patch; a leitura é sempre de `Singleton<GameWorld>.Instance?.MainPlayer` (`BodyCamActionLook.Evaluate`, §5). Ações de outros `Player` não são lidas (§7, FIKA). |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | ✅ | Sem alvo de patch. As comparações por tipo usam a classe base `GClass2015` para pegar todas as recargas; subclasses listadas na §2 (Player.cs:3039, 8072, 8433, 8890, 8976, 9204, 9434, 9743) por `grep "class .* : GClass2015\|AmmoPackReloadOperationClass"`. O grafo `graphify-eft` não conectou nesta sessão; a busca foi por grep e leitura. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | N/A | O item só lê estado do jogo (operação atual, arma, transformações); não muda nada no jogo. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Todo estado é estático e zerado em `Reset()` pelo `RaidTeardown` (`BodyCamRaid.cs`) e por `ResetSharedState` (`Plugin.cs:2216`); `HoldsRaidObjects` entra no diagnóstico para conferir `holds=none` no fim de raid. Morte: o BodyCam desliga a câmera e `Evaluate` deixa de ser chamado; o reset de fim de raid limpa. Alt-F4 não deixa estado em disco. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade (incl. estado neutro) — AP-05 | ✅ | §3: faixa 0–1, padrão 0,50, 0 = desligado (estado neutro: `StrengthFor` ≤ 0,001 → nenhum giro e o balanço volta à curva normal), 1 = ponto no centro, valor intermediário = fração do ângulo (multiplicador `w` em `Evaluate`). |
| 7 | Re-invocação de método patcheado tem reentry-guard/`ReversePatch` (sem recursão infinita) — AP-07 | N/A | Nenhum método patcheado é chamado. |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca (arma/operação/tela) — AP-08 | ✅ | O ponto guardado é ligado à instância da operação (`_source`); qualquer troca de ação ou de instância chama `Resolve` de novo. Transformação destruída é pega pelo teste de nulo do Unity em `TryAim`. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump (não só no recon); "não existe" conferido no `types-index.json`, nunca num grep vazio — AP-09 | ✅ | Toda classe e campo da §2 foi lido no `.cs` (linhas citadas). Nomes ofuscados com conceito da tabela de deofuscação. A afirmação "a recarga com R usa `GClass2016`" vem da leitura de Player.cs:5652-5677, não de grep vazio. |
| 10 | Skill EFT usada como lever confirmada **não-inerte** — AP-10 | N/A | O item não usa skill do jogo. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | O item não envia nada pela rede. |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-13 | Spec técnica criada via `/create-technical-spec`; stub principal (`BodyCamActionLook.cs`) compilado contra o modded-V2 sem erro nem aviso e removido em seguida |
| 2026-12-13 | Usuário aceitou as duas consequências da §7: balanço na recarga com carregador e carga de munição sem olhar no jogo puro |
| 2026-12-13 | PA-01-01 a 05 aplicados; §5 trocada pelo arquivo entregue; checklist marcado (falta o teste em jogo) |
| 2026-12-13 | §5 sincronizada com o código depois da code review 01 (2.1.1) |
