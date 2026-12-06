# 002 — Mão visível para outros jogadores no FIKA · Spec Técnica

**Mod:** Scope-Handjob
**Spec funcional:** [002-sync-mao-fika-01-spec.md](002-sync-mao-fika-01-spec.md)
**Criado:** 2026-12-06

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`. Wiki SPT e fontes externas só como complemento.

**Contexto consultado:** memória do mod (snapshot 2026-12-06, Sessão 1; nenhuma pendência afeta este item); `docs/technical/spt-antipatterns.md` (obrigatório; AP-02, AP-08 e AP-11 se aplicam); `docs/technical/fika-packet-desync-prevention-plan.md` (gatilho: pacote FIKA próprio). O servidor do grafo (`graphify-eft`) não conectou nesta sessão: a navegação foi feita por leitura e Grep.

## Termos criados nesta spec

- **Movimento:** uma ida da mão até a mira e a volta, do `Begin` ao `Stop` do `HandDriver`. Cada movimento ganha um número (`Move`) que vai em todo pacote dele.
- **Números da mão (`HandVisual`):** os três valores que bastam para outro PC desenhar a mão num frame: `Weight` (0 = na empunhadura, 1 = na peça), `Turn` (quanto a mão girou ou empurrou a peça) e `Lift` (quanto a mão se afastou do anel para pegar de novo).
- **Mão remota (`RemoteHand`):** o registro, no PC de quem assiste, de um movimento de outro jogador: a peça, a pose achada, a cópia dos dedos e os últimos números recebidos.

## 1. Estratégia

O PC de A continua decidindo tudo como hoje. No fim de cada frame do movimento, ele junta os **números da mão** e envia só quando mudaram, no máximo 20 vezes por segundo. Início, tranco e fim vão em pacotes confiáveis à parte.

O PC de B não repete a lógica de A (filas, esperas, temporizadores). Ao receber o início, B acha **no próprio PC** a mesma peça na cópia da arma de A e a mesma pose que vem dentro da DLL. A cada frame, B desenha a mão com a mesma matemática do PC de A, usando os números recebidos e suavizados.

O ponto de encaixe em B é o mesmo prefixo que o mod já tem em `Player.method_20` (o IK das mãos). O FIKA chama esse método no corpo remoto ([ObservedPlayer.cs:1981](../../../../references/fika-plugin/Fika.Core/Main/Players/ObservedPlayer.cs#L1981)), e hoje o mod sai na hora porque o jogador não é o dele ([HandDriver.cs:472](../../modded/source/src/HandDriver.cs#L472)).

**Alternativas descartadas:**
- **Repetir a máquina de estados do `HandDriver` em B**, com só início e fim pela rede. O `HandDriver` guarda estado estático de um jogador só (`HandDriver.cs:50-158`), e a máquina depende de entradas locais: roda do mouse, temporizador "Let Go After No Zoom" e ações do jogo segurando a mão. Transformar tudo em instância por jogador mexe em ~2.000 linhas que já foram validadas. Além disso, o giro do punho (decisão do usuário) exigiria enviar o andamento de qualquer jeito.
- **Enviar a posição da mão a cada frame:** contraria a spec funcional e gasta rede sem necessidade.
- **DLL separada só para o FIKA**, como o Climbable Ladders: descartada pelo usuário em 2026-12-06.

## 2. Pontos de patch

Nenhum alvo novo no EFT. O item reaproveita os dois patches que o mod já tem e muda só o que acontece dentro deles.

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`EFT/Player.cs:27020`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L27020) `method_20(float)` (IK das mãos) | Prefixo existente (`Patches.cs:38-40`, `Priority.Last`) | Passa a chamar `RemoteHands.BeforeIk` para jogadores que não são o meu. Em B, define `LeftHandInteractionTarget` e `ThirdIkWeight`, que o próprio método mistura na mão esquerda (`Player.cs:27039-27042`). |
| [`EFT/Player.cs:27116`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L27116) `method_24(float)` (cotovelos) | Postfix existente (`Patches.cs:31`) | Sem mudança neste item. A suavização do cotovelo não roda no corpo remoto (ver §7). |

**Fatos do jogo e do FIKA que sustentam o desenho:**

| Fato | Prova |
|---|---|
| O corpo remoto recebe os mesmos ossos de IK (`_limbs`) do corpo local | `Player.cs:28518` (`val._limbs = component.LimbIks`) e `ObservedPlayer.cs:278` (`_observedLimbs = PlayerPoolObject.LimbIks`) |
| O FIKA chama o IK das mãos no corpo remoto, depois de pôr o peso da mão pela curva do animador | `ObservedPlayer.cs:1978-1982` |
| O IK só aplica a mão se o peso do osso for maior que zero | `Player.cs:27024` |
| O corpo remoto só calcula as mãos visível e a até `CULL_GROUNDER` metros, que é 40 no código | `ObservedPlayer.cs:1944`; `EFTHardSettings.cs:197`. **TODO confirmar** se o arquivo de configurações do jogo muda esse valor. |
| A arma remota fica na posição da postura **antes** do IK das mãos, então a mão segue a postura do TRL-StancesAndMobility | `ObservedPlayer.cs:1973` (`ShiftWeaponRoot`) antes de `:1981`; o `ObservedStanceShiftPatch` do Stances é postfix de `ShiftWeaponRoot` |
| O tranco usa a mola `HandsRotation`; o corpo remoto processa essa mola e copia a rotação da arma para o corpo em terceira pessoa | `ProceduralWeaponAnimation.cs:1751` e `:1796` (mola aplicada à `WeaponRootAnim`); `ObservedPlayer.cs:1948-1950` (`ProcessEffectors` e cópia para `PlayerBones.DeltaRotation`). **TODO confirmar em jogo** que o tranco aparece. |
| Um pacote de cliente com `broadcast = true` é repassado pelo host a todos os outros, menos a quem enviou | `FikaClient.cs:365-377`; `FikaServer.cs:931-936` |
| **Um PC que recebe um pacote sem tê-lo registrado lança exceção, e a exceção descarta os outros pacotes daquele frame** | `NetPacketProcessor.cs:86-88`; AP-11 |
| O FIKA tem uma lista de mods obrigatórios na configuração do servidor | `fika-server/.../FikaConfigClient.cs:70-71` (`mods.required`) |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma. Decisão do usuário (2026-12-06): quem tem o mod sempre vê a mão dos outros. A opção `Enabled` só liga e desliga a própria animação, como já faz.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/source/ScopeHandjob.csproj` | MODIFICAR | `TargetFramework` de `net472` para `netstandard2.1`, como o TRL-StancesAndMobility e o ICM. Tira `AutomaticallyUseReferenceAssemblyPackages=false` e a referência manual a `netstandard.dll`. Acrescenta `Fika.Core.dll` (`$(BepInExDir)\plugins\Fika\`, `Private=false`). Versão 1.3.0 → 1.4.0. Motivo: em `net472` o compilador não acha o `ReadOnlySpan` que as funções de escrita do FIKA usam (erro CS0518, reproduzido). |
| `modded/source/src/HandNet.cs` | CRIAR | Os números da mão (`HandVisual`), a interface de envio sem nenhum tipo do FIKA (`IHandSink`) e os pontos de envio no `HandDriver`: início, números, tranco e fim. |
| `modded/source/src/FikaHands.cs` | CRIAR | Único arquivo com tipos do FIKA: os dois pacotes, o registro, o envio e a recepção. |
| `modded/source/src/RemoteHands.cs` | CRIAR | As mãos remotas: uma por jogador, e o desenho no IK do corpo remoto. |
| `modded/source/src/HandDraw.cs` | CRIAR | `BuildPlan`, tirada do `Begin` (`HandDriver.cs:917-951`): acha a pose salva, a pose de fechar e a alavanca da pose e devolve o `GripPlan`; `Begin` e `PlanForRemote` chamam a mesma função (PA-01-04). E a matemática do desenho tirada do `HandDriver` sem mudar o resultado, para A e B usarem a mesma: pose na peça a partir de `Turn`/`Lift` (hoje em `TargetPose`, `HandDriver.cs:644-736`), dedos (`:572-593`) e o caminho em volta da arma (`HandDriver.Path.cs:22`). |
| `modded/source/src/HandDriver.cs` | MODIFICAR | `TargetPose` passa a calcular `Turn`/`Lift` e chamar `HandDraw`. `Step` monta `HandVisual` e chama `NetPose`. `Begin` recebe o id da mira e chama `NetStart`. `Stop` chama `NetEnd`. |
| `modded/source/src/GunShake.cs` | MODIFICAR | `Shake` ganha uma versão `(Player, momento, lado, força)` usada por A e B; quando A dá o tranco, chama `NetShake`. |
| `modded/source/src/Patches.cs` | MODIFICAR | `IkProcessPrefix`: se não é o meu jogador e `RemoteHands.Count > 0`, chama `RemoteHands.BeforeIk`. |
| `modded/source/src/Plugin.cs` | MODIFICAR | No `Start`, se `com.fika.core` está carregado, chama `FikaHands.Init` por um método `NoInlining`. No `Update`, chama `RemoteHands.Tick()` e, com FIKA, `FikaHands.EnsureRegistered()`. |
| `mods/Scope-Handjob/PROPRIEDADES.md` e `README.md` | MODIFICAR | Nota: o mod precisa estar em todos os PCs da raid FIKA, inclusive no headless, na mesma versão. Regra do grupo; o servidor não confere (PT-01, PA-01-01). |

## 5. Stubs de código

Os três arquivos abaixo foram **compilados** numa cópia do projeto com as mudanças do `.csproj` da §4: 0 erros e 0 avisos (`dotnet build`, 2026-12-06). Os corpos de `DrawRemote` e `ShakeRemote` são mínimos: na implementação, eles chamam a matemática extraída para `HandDraw.cs` e a tabela de trancos de `GunShake.cs:64-73`.

```csharp
// modded/source/src/HandNet.cs
using EFT;
using UnityEngine;

namespace ScopeHandjob
{
    internal struct HandVisual
    {
        internal float Weight; // 0 = on the grip, 1 = on the part
        internal float Turn;   // knob / lever / button twist: degrees (after Unwound); button press: metres; magnifier: 0..1
        internal float Lift;   // knob only: letting go to grip again
    }

    internal interface IHandSink
    {
        void Start(ushort move, string sightItemId, string targetKey, bool knob, float holdSeconds);
        void Pose(ushort move, in HandVisual v);
        void Shake(ushort move, byte moment, float strength);
        void End(ushort move);
    }

    internal static class HandNet
    {
        internal static IHandSink Sink; // null = solo / no Fika
        internal const float SendInterval = 0.05f; // at most 20 pose packets a second (Climbable Ladders: 0.05 s)
        internal const float WeightStep = 0.01f, TurnStep = 0.25f, LiftStep = 0.01f;
    }

    internal static partial class HandDriver
    {
        private static ushort netMove;        // id of the move sent now; 0 = none sent
        private static ushort netNextMove = 1;
        private static float netLastSend;
        private static HandVisual netLast;

        private static void NetStart(string sightItemId)
        {
            if (HandNet.Sink == null || target == null) return;
            netMove = netNextMove++;
            if (netNextMove == 0) netNextMove = 1;
            netLast = default;
            netLastSend = -1f;
            HandNet.Sink.Start(netMove, sightItemId, target.Key, target.Kind == PartKind.Knob, Settings.HoldSeconds);
        }

        private static void NetPose(in HandVisual v)
        {
            if (HandNet.Sink == null || netMove == 0) return;
            bool moved = Mathf.Abs(v.Weight - netLast.Weight) > HandNet.WeightStep
                         || Mathf.Abs(v.Turn - netLast.Turn) > HandNet.TurnStep
                         || Mathf.Abs(v.Lift - netLast.Lift) > HandNet.LiftStep;
            if (!moved || Time.time - netLastSend < HandNet.SendInterval) return;
            netLast = v;
            netLastSend = Time.time;
            HandNet.Sink.Pose(netMove, v);
        }

        private static void NetShake(int moment, float strength)
        {
            if (HandNet.Sink == null || netMove == 0) return;
            HandNet.Sink.Shake(netMove, (byte)moment, strength);
        }

        private static void NetEnd()
        {
            if (HandNet.Sink == null || netMove == 0) return;
            HandNet.Sink.End(netMove);
            netMove = 0;
        }
    }
}
```

> Na implementação, o parâmetro `knob` do `Start` passa a significar "achado pelo caminho do anel (roda do mouse)" e vem de quem chama o `Begin` (`HandDriver.cs:228` = anel, `:375` = tecla de modo). O stub usa `target.Kind`, que dá errado no giro rápido pela tecla de modo, em que a peça também é um anel. O id da mira vem de `owner.SightMod.Item.Id` (anel) ou `vc.SightMod.Item.Id` (modo), o mesmo campo que `ScopeTargets.ForSight` compara (`ScopeTargets.cs:95-96`).

```csharp
// modded/source/src/FikaHands.cs (trechos; arquivo completo compilado)
using System;
using Comfort.Common;
using EFT;
using Fika.Core.Main.Components;
using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Modding;
using Fika.Core.Modding.Events;
using Fika.Core.Networking;
using Fika.Core.Networking.LiteNetLib;
using Fika.Core.Networking.LiteNetLib.Utils;

namespace ScopeHandjob
{
    internal sealed class FikaHands : IHandSink
    {
        private static IFikaNetworkManager registered; // by instance: Fika makes a new manager every session (guide §4 rule 1)
        private static readonly FikaHands Instance = new FikaHands();
        private static float lastErrorLog = -999f;

        internal static void Init()
        {
            // Once, never per raid: SubscribeEvent cannot be undone (guide §4.1 caveat 2).
            FikaEventDispatcher.SubscribeEvent<FikaNetworkManagerCreatedEvent>(OnManagerCreated); // ref: Fika.Core/Modding/FikaEventDispatcher.cs:38
            HandNet.Sink = Instance;
        }

        private static void OnManagerCreated(FikaNetworkManagerCreatedEvent e)
        {
            try { EnsureRegistered(); }
            catch (Exception ex) { Plugin.Log.LogError(Plugin.LogTag + " net: register on event failed: " + ex); }
        }

        internal static void EnsureRegistered()
        {
            if (!Singleton<IFikaNetworkManager>.Instantiated) { registered = null; return; }
            IFikaNetworkManager now = Singleton<IFikaNetworkManager>.Instance;
            if (now == null || ReferenceEquals(now, registered)) return;
            now.RegisterPacket<HandEventPacketV1>(OnEvent); // ref: Fika.Core/Networking/IFikaNetworkManager.cs:129
            now.RegisterPacket<HandPosePacketV1>(OnPose);
            registered = now;
            Plugin.Log.LogInfo(Plugin.LogTag + " net: hand packets registered");
        }

        private static int MyNetId()
        {
            Player me = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance.MainPlayer : null;
            return me is FikaPlayer fp ? fp.NetId : 0; // ref: Fika.Core/Main/Players/FikaPlayer.cs:55
        }

        private static void Send<T>(ref T packet, DeliveryMethod how) where T : INetSerializable
        {
            EnsureRegistered();
            if (registered == null) return;
            // broadcast: a client's packet goes to the host, which relays it to every other peer (FikaServer.cs:931-936)
            registered.SendData(ref packet, how, true); // ref: Fika.Core/Networking/IFikaNetworkManager.cs:77
        }

        public void Pose(ushort move, in HandVisual v)
        {
            var p = new HandPosePacketV1 { NetId = MyNetId(), Move = move, Weight = v.Weight, Turn = v.Turn, Lift = v.Lift };
            if (p.NetId != 0) Send(ref p, DeliveryMethod.ReliableSequenced); // only the newest matters, and it is resent if lost (PA-01-02; LiteNetPeer.cs:412)
        }
        // Start / Shake / End: same shape, HandEventPacketV1, DeliveryMethod.ReliableOrdered.

        private static Player Resolve(int netId)
        {
            if (!CoopHandler.TryGetCoopHandler(out CoopHandler coop) || coop.Players == null) return null; // ref: CoopHandler.cs:108
            return coop.Players.TryGetValue(netId, out FikaPlayer fp) && fp != null && !fp.IsYourPlayer && !fp.IsAI ? fp : null; // ref: CoopHandler.cs:46; Assembly-CSharp/EFT/Player.cs:25135
        }

        private static bool Ignore => FikaBackendUtils.IsHeadless || !Singleton<GameWorld>.Instantiated; // ref: FikaBackendUtils.cs:59

        private static void OnPose(HandPosePacketV1 p)
        {
            try
            {
                if (!p.Valid || Ignore) return;
                Player who = Resolve(p.NetId);
                if (who != null) RemoteHands.Pose(who, p.Move, new HandVisual { Weight = p.Weight, Turn = p.Turn, Lift = p.Lift });
            }
            catch (Exception ex) { Throttled("pose", ex); }
        }

        private static void Throttled(string what, Exception ex)
        {
            if (UnityEngine.Time.realtimeSinceStartup - lastErrorLog < 10f) return;
            lastErrorLog = UnityEngine.Time.realtimeSinceStartup;
            Plugin.Log.LogError(Plugin.LogTag + " net: " + what + " packet failed (next errors muted 10 s): " + ex);
        }
    }

    /// <summary>The hand's numbers while it moves, at most 20 a second, newest wins. Envelope + TryGet + Valid (guide §5.1).</summary>
    public struct HandPosePacketV1 : INetSerializable
    {
        public int NetId;
        public ushort Move;
        public float Weight, Turn, Lift;
        internal bool Valid; // not serialised

        [ThreadStatic] private static NetDataWriter inner;

        public void Serialize(NetDataWriter writer)
        {
            NetDataWriter w = inner ??= new NetDataWriter(true, 32);
            w.Reset();
            w.Put(NetId); w.Put(Move); w.Put(Weight); w.Put(Turn); w.Put(Lift);
            writer.PutBytesWithLength(w.Data, 0, checked((ushort)w.Length));
        }

        public void Deserialize(NetDataReader reader)
        {
            NetId = 0; Move = 0; Weight = Turn = Lift = 0f;
            Valid = false;
            if (!reader.TryGetBytesWithLength(out byte[] payload) || payload == null) return; // ref: NetDataReader.cs:978
            var r = new NetDataReader(payload);
            if (!r.TryGetInt(out NetId) || !r.TryGetUShort(out Move) || !r.TryGetFloat(out Weight) || !r.TryGetFloat(out Turn) || !r.TryGetFloat(out Lift)) return;
            Valid = true;
        }
    }

    // HandEventPacketV1: NetId, Move, Kind (1 Started / 2 Shook / 3 Ended); Started adds SightItemId, TargetKey, Knob,
    // HoldSeconds; Shook adds Moment, Strength. Same envelope; strings read into locals (TryGetString writes null on failure).
}
```

```csharp
// modded/source/src/RemoteHands.cs (trechos; arquivo completo compilado)
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using RootMotion.FinalIK;
using UnityEngine;

namespace ScopeHandjob
{
    internal sealed class RemoteHand
    {
        internal Player Owner;
        internal Player.FirearmController Controller; // the hands the move started on: anything else = drop
        internal ushort Move;
        internal ScopeTarget Target;
        internal GripPlan Plan;
        internal HandRig Rig;
        internal HandVisual Now, Wanted;
        internal float WeightVelocity, TurnVelocity, LiftVelocity;
        internal float LastPacket, Patience;      // drop after Patience s without a packet (lost "end")
        internal bool Ended;
        internal Vector3 BonePos;
        internal Quaternion BoneRot;
    }

    internal static class RemoteHands
    {
        private const float Smooth = 0.08f;          // Climbable Ladders' ObservedPlayerLadderController.SmoothTime
        private const float EndedReturn = 0.15f;     // "end" arrived before the last poses: back quickly
        private static readonly Dictionary<Player, RemoteHand> Hands = new Dictionary<Player, RemoteHand>();
        private static GameWorld world;              // entries belong to this raid only
        private static readonly List<Player> gone = new List<Player>();

        internal static int Count => Hands.Count;

        internal static void Start(Player who, ushort move, string sightItemId, string key, bool knob, float holdSeconds)
        {
            // PA-01-03: the entry belongs to this raid. PA-01-07: a hand still out keeps its weight and finger copy (no jump).
            world = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance : null;
            Drop(who); // implementation: reuse the old entry's Rig and Now instead of dropping it
            if (who.GetComponent("ObservedPlayerLadderController") != null) return; // Climbable Ladders owns both hands
            if (!(who.HandsController is Player.FirearmController fc)) return;
            if (!HandDriver.PlanForRemote(who, fc, sightItemId, key, knob, out ScopeTarget t, out GripPlan plan, out HandRig rig)) return;
            Hands[who] = new RemoteHand
            {
                Owner = who, Controller = fc, Move = move, Target = t, Plan = plan, Rig = rig,
                LastPacket = Time.time, Patience = Mathf.Max(3f, holdSeconds + 2f),
            };
        }

        internal static void Tick() // Plugin.Update
        {
            if (Hands.Count == 0) return;
            GameWorld now = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance : null;
            if (now != world) { world = now; Clear(); return; }
            gone.Clear();
            foreach (KeyValuePair<Player, RemoteHand> kv in Hands)
            {
                RemoteHand h = kv.Value;
                if (kv.Key == null || h.Owner.HealthController == null || !h.Owner.HealthController.IsAlive
                    || !ReferenceEquals(h.Owner.HandsController, h.Controller) || !h.Target.Alive
                    || (!h.Ended && Time.time - h.LastPacket > h.Patience))
                    gone.Add(kv.Key);
            }
            foreach (Player p in gone) Drop(p);
        }

        internal static void BeforeIk(Player p, float distance2Camera) // Patches.IkProcessPrefix, players other than mine
        {
            if (!Hands.TryGetValue(p, out RemoteHand h)) return;
            h.Now.Weight = Mathf.SmoothDamp(h.Now.Weight, h.Wanted.Weight, ref h.WeightVelocity, h.Ended ? EndedReturn : Smooth);
            h.Now.Turn = Mathf.SmoothDamp(h.Now.Turn, h.Wanted.Turn, ref h.TurnVelocity, Smooth);
            h.Now.Lift = Mathf.SmoothDamp(h.Now.Lift, h.Wanted.Lift, ref h.LiftVelocity, Smooth);
            if (h.Ended && h.Now.Weight < 0.005f) { Drop(p); return; }
            HandDriver.DrawRemote(p, h, distance2Camera);
        }
        // Pose / Shake / End: check Move, then update Wanted / call HandDriver.ShakeRemote / set Ended.
    }

    internal static partial class HandDriver
    {
        internal static bool PlanForRemote(Player p, Player.FirearmController fc, string sightItemId, string key, bool knob,
            out ScopeTarget t, out GripPlan found, out HandRig remoteRig)
        {
            t = null; found = null; remoteRig = null;
            WeaponManagerClass firearms = FirearmsOf(fc);
            if (firearms == null || WeaponRoot(fc, firearms) == null) return false;
            SightModVisualControllers vc = ScopeTargets.ForSight(firearms, sightItemId);
            if (vc == null) return false;
            ScopeZoomHandler zoom = knob ? ScopeTargets.ZoomOf(vc) : null;
            t = knob ? (zoom != null ? ScopeTargets.ForKnob(zoom, vc) : null) : ScopeTargets.ForMode(vc);
            if (t == null || !t.Alive || t.Key != key) return false; // other mode / other mod version here: no hand
            LimbIK[] limbs = Limbs(p);
            if (limbs == null || limbs.Length == 0 || limbs[0] == null) return false;
            SavedPose saved = PoseStore.Find(t, HandSide.Left, out _);
            // ... closing pose for an open magnifier, as Begin (HandDriver.cs:919-929)
            if (saved == null) return false;
            remoteRig = HandRig.Build(p, HandSide.Left);
            if (remoteRig == null || remoteRig.FingersTakenByOther) { remoteRig?.Destroy(); remoteRig = null; return false; }
            remoteRig.Sync(limbs[0].solver.bone3.transform, PoseStore.BaseFor(saved, remoteRig));
            // Their view, not this PC's camera: left / right of the gun as they hold it. ref: Assembly-CSharp/EFT/Player.cs:24733, :26664
            Transform view = p.CameraContainer != null ? p.CameraContainer.transform : p.gameObject.transform;
            PoseFrame frame = PoseFrame.Create(t, fc, view, HandSide.Left, t.Kind == PartKind.Lever ? t.Part : null);
            found = PoseBuilder.Build(remoteRig, frame, saved.Values, saved.LeverPush, saved.Face, saved.ButtonTwist, saved.Axis, saved.Follow, saved.Mover);
            remoteRig.LoadFingers(found.Fingers);
            remoteRig.HoldFingers();
            return true;
        }

        internal static void ReleaseRemote(Player p, RemoteHand h)
        {
            if (p != null && h.Rig != null && h.Rig.IkTarget != null && LeftTarget(p) == h.Rig.IkTarget)
            {
                LeftTarget(p) = null;
                ThirdIkWeight(p).Value = 0f;
            }
            h.Rig?.ReleaseFingers();
            h.Rig?.Destroy();
        }
        // DrawRemote: BasePose + HandDraw (same as Step's end, HandDriver.cs:568-609) with h.Now, then
        // LeftTarget(p) = h.Rig.IkTarget; ThirdIkWeight(p).Value = 1f;  ref: Assembly-CSharp/EFT/Player.cs:27039-27042
    }
}
```

### Valor de `Turn` por tipo de peça (PA-01-08)

O PC de A calcula `Turn` no mesmo ponto em que `TargetPose` calcula o giro hoje, **depois** do `Unwound` quando a linha usa `Unwound` (ele guarda estado no primeiro frame, `HandDriver.cs:740-749`). O PC de B usa o valor como chega.

| Peça | `Turn` | Linha |
|---|---|---|
| Anel | `Unwound(Clamp(knobTwist, TwistMin, TwistMax))`; `Lift = lift` | `HandDriver.cs:657-666` |
| Alavanca empurrada | `Unwound(SteppedLever ? SteppedLeverAngle(actProgress) : amount × throw01)` | `:680` |
| Alavanca girada | `Unwound(LeverAngle × throw01)` | `:686` |
| Botão giratório | `angle` | `:692-694` |
| Botão de apertar | `ButtonOffset(actProgress)` (metros) | `:706` |
| Magnificador, mão inteira | `Unwound(hand)` | `:727` |
| Magnificador, só o dedo | `hand` sem `Unwound`; B calcula o dedo como `Turn − posed` | `:720-723` |

### Outros ajustes da review 01

- **PA-01-05:** `NetStart(string sightItemId, bool viaRing)`, chamado em `HandDriver.cs:228` (`viaRing = true`) e `:375` (`false`). O pacote leva `viaRing`, não o tipo da peça.
- **PA-01-06:** o pacote de início leva `Mathf.Max(Settings.HoldSeconds, ShortStockLetGo, ZoomKeyLetGo)` (`HandDriver.Grip.cs:142-147`) como tempo de soltar.

## 6. Fluxo de dados

```mermaid
sequenceDiagram
    autonumber
    participant DA as HandDriver (PC de A)
    participant FA as FikaHands (PC de A)
    participant H as Host / headless
    participant FB as FikaHands (PC de B)
    participant RB as RemoteHands (PC de B)
    participant IK as IK do corpo de A visto por B

    rect rgba(138, 180, 248, 0.12)
    Note over DA,FA: Início do movimento
    DA->>DA: Begin acha peça e pose (HandDriver.cs:902)
    DA->>FA: NetStart(id da mira, chave da peça, anel ou modo, tempo de soltar)
    FA->>H: HandEventPacketV1 Started, ReliableOrdered, broadcast
    H->>FB: repassa (FikaServer.cs:933-936)
    FB->>RB: Start, com o jogador achado pelo NetId (CoopHandler.cs:46)
    RB->>RB: PlanForRemote: mesma peça na cópia da arma; chave diferente = sem mão
    end

    rect rgba(253, 214, 99, 0.12)
    Note over DA,IK: Durante o movimento
    loop cada frame de A, envio só se mudou, no máximo a cada 0,05 s
        DA->>FA: NetPose(Weight, Turn, Lift)
        FA->>H: HandPosePacketV1, ReliableSequenced
        H->>FB: repassa
        FB->>RB: Pose: guarda como alvo
    end
    loop cada frame de B, só com o corpo de A visível e a até 40 m (ObservedPlayer.cs:1944)
        IK->>RB: method_20 chama o prefixo do mod (ObservedPlayer.cs:1981)
        RB->>RB: suaviza os números (0,08 s)
        RB->>IK: alvo da mão esquerda e peso 1 (Player.cs:27039-27042)
    end
    DA->>FA: NetShake(momento, força de A)
    FA->>RB: HandEventPacketV1 Shook (via host)
    RB->>IK: mola HandsRotation da arma de A (ProceduralWeaponAnimation.cs:1751)
    end

    rect rgba(129, 201, 149, 0.12)
    Note over DA,RB: Fim
    DA->>FA: NetEnd (Stop, HandDriver.cs:1013)
    FA->>RB: HandEventPacketV1 Ended (via host)
    RB->>IK: volta à empunhadura em 0,15 s e solta alvo e dedos
    end

    rect rgba(242, 139, 130, 0.12)
    Note over RB: Tick do Plugin.Update: raid trocou, A morreu, A trocou de arma, peça sumiu<br/>ou ficou sem pacote mais que max(3 s, tempo de soltar + 2 s): solta na hora
    end
```

## 7. Riscos e dependências

**Ponto que precisa de decisão do usuário:**

- **PT-01 — O mod precisa estar em todos os PCs da raid, inclusive no headless.** ✅ **Decidido pelo usuário em 2026-12-06: caminho (a), como regra do grupo (PA-01-01, a1).** A lista `mods.required` do FIKA **não** é usada: preenchida, ela barra todo mod de cliente que não esteja listado (`ClientService.cs:16`, `:26-37`, `:104-110`). O README avisa a regra; o servidor não confere. A spec funcional pede que um convidado sem o mod jogue sem erro. Com pacote próprio isso não acontece de graça: o host repassa o pacote a todos, e quem não registrou o tipo lança exceção que descarta os outros pacotes daquele frame, como movimento e inventário (`NetPacketProcessor.cs:86-88`, AP-11). O mesmo vale para a versão 1.3.0, que não registra os pacotes novos. Caminhos:
  - **(a) Recomendado:** exigir o mod em todos. Pôr o GUID `scopehandjob.spt416` na lista `mods.required` da configuração do servidor FIKA (`FikaConfigClient.cs:70`), que barra quem entrar sem ele. É o mesmo regime dos outros mods TRL com pacote próprio. A spec funcional troca o critério "convidado sem o mod joga sem erro" por "convidado sem o mod é barrado ao entrar, com mensagem do FIKA".
  - **(b) Aperto de mão:** cada cliente avisa o host que tem o mod; o host repassa os pacotes só para quem avisou e responde a cada cliente se ele próprio tem o mod. Funciona com convidados sem o mod, mas o host ou headless continua precisando dele. É mais código e mais pontos de falha. **TODO confirmar** se o `RegisterPacket<T, TUserData>` do FIKA (`IFikaNetworkManager.cs:137`) entrega o `NetPeer` de quem enviou, que esse caminho exige.

**Outros riscos:**

- **Mudança de `net472` para `netstandard2.1`.** É exigida pelo `Fika.Core`. O mod inteiro compilou nela na cópia de teste, mas não foi testado em jogo nesse formato. Outros mods do repositório (TRL-StancesAndMobility, ICM) já rodam em `netstandard2.1` no mesmo jogo.
- **FIKA ausente.** Os tipos do FIKA ficam só em `FikaHands.cs`, chamado por um método `NoInlining` depois de conferir `com.fika.core` no `Chainloader`, como faz o TRL-StancesAndMobility (`Plugin.cs:1575` e `:1700-1704` dele). Um mod de terceiros que listar todos os tipos da DLL por reflexão sem tratar erro pode falhar com o FIKA ausente; é o mesmo risco que o Stances já tem.
- **Ordem de chegada.** Início e fim vão em `ReliableOrdered`; os números da mão vão em `ReliableSequenced` (só o mais novo vale, e ele é reenviado se se perder; PA-01-02). Um número que chega antes do início é ignorado (o número do movimento ainda não existe em B). Um número que chega depois do fim também é ignorado.
- **Lado e cima da arma em B.** `PoseFrame.Create` usa a câmera para escolher esquerda e direita (`Poses.cs:258-282`). Em B, a câmera é a de B, que pode estar de frente para A. O stub passa o `CameraContainer` do corpo de A. **TODO confirmar** em jogo que o `CameraContainer` do corpo remoto acompanha o olhar de A.
- **Magnificador basculante (HHS-1).** Em A, as peças do magnificador giram junto com a mão (`HandDriver.cs:819-866`). Em B, só a mão faz o arco; o magnificador troca de posição de uma vez, quando chega a troca de modo do FIKA. Não está nos critérios; registrar no teste.
- **Wait For Hand desligado em A.** A troca de modo sai na hora e pode chegar a B antes do início. B então acha a peça já no modo novo; se a chave for a mesma e o magnificador estiver do outro lado, a pose de fechar pode não ser a de A. A comparação da chave da peça reduz, mas não elimina.
- **Cotovelo.** A suavização do cotovelo (`ElbowSmoothing.cs:24`) é só do jogador local. Em B, o cotovelo de A pode dar pequenos saltos. Fica para outro item se aparecer no teste.
- **Custo em B.** Na primeira vez que B vê A mexer num magnificador ou alavanca, `PoseFrame.Create` mede o movimento da peça pelos vértices do modelo (`Poses.cs:286-300`) e guarda o resultado. Pode dar um pequeno engasgo único por mira.
- **Prefixo do IK roda para todo corpo, bots inclusive.** A saída rápida é `RemoteHands.Count == 0` antes de qualquer consulta ao dicionário.
- **Climbable Ladders.** No corpo de A na escada, o componente `ObservedPlayerLadderController` está presente e B não começa a mão. Se A entrar na escada no meio do movimento, o `HandsController` de A muda e o `Tick` solta a mão.
- **TRL-StancesAndMobility.** Sem conflito de ordem: a postura move a arma antes do IK (§2). Pacotes dos dois mods são tipos diferentes; conferir colisão de número com `node scripts/check-packet-hashes.js`.

## 8. Checklist de implementação

- [x] **0.** Decisão PT-01 registrada (caminho a); spec funcional ajustada em 2026-12-06.
- [ ] **1.** *(código feito 2026-12-06; falta o teste em raid solo)* `.csproj`: `netstandard2.1`, sem `AutomaticallyUseReferenceAssemblyPackages=false`, sem a referência manual a `netstandard.dll`, com `Fika.Core.dll`; versão 1.4.0 (`.csproj` e `Plugin.Version`). Compilar sem nenhuma outra mudança e testar uma raid solo: o mod tem que se comportar igual à 1.3.0.
- [ ] **2.** *(código feito 2026-12-06; falta o teste em raid solo)* Criar `HandDraw.cs` tirando de `TargetPose`/`Step`/`RoundTheGun` a parte de desenho, que passa a receber peça, pose, lado, `HandVisual` e controlador. Testar em raid solo que a mão local fica idêntica (anel, alavanca, botão, magnificador, tampa de lente).
- [x] **3.** *(o "`BuildPlan`" virou o par `PoseInputs` + `PlanFrom`, em `HandDraw.cs`)* `HandNet.cs`, com os pontos de envio no `HandDriver` (`Begin` com `viaRing` vindo das linhas 228/375, fim de `Step`, `Stop`) e no `GunShake`. `BuildPlan` compartilhado entre `Begin` e `PlanForRemote`.
- [x] **4.** `FikaHands.cs`: pacotes, registro híbrido (evento + `Update`) e recepção com proteção contra erro e log limitado.
- [x] **5.** `RemoteHands.cs` e a chamada no `IkProcessPrefix`.
- [x] **6.** `Plugin.cs`: `Init` sob `NoInlining` com FIKA, `Tick` e `EnsureRegistered` no `Update`.
- [x] **7.** `node scripts/check-packet-hashes.js` sem colisão (`HandEventPacketV1` = 2429, `HandPosePacketV1` = 41491).
- [x] **8.** Log de diagnóstico: contagem de pacotes enviados por segundo (critério de limite da spec funcional) e linha de "mão remota começou / soltou e por quê".
- [ ] **9.** Teste com dois jogadores: critérios da spec funcional, um por um.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes (`GameWorld.OnDestroy` + `BaseLocalGame.Stop`) — AP-01 | ✅ | Sem gancho novo de fim de raid: `RemoteHands.Tick` compara a instância do `GameWorld` a cada `Update` e solta tudo quando muda (§5). As cópias dos dedos ficam penduradas no corpo do jogador (`HandRig.cs:86-91`) e somem com ele. Do lado de A, o mod já descarta movimento velho em `DropStale` (`HandDriver.cs:1051`). |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | Envio só sai do `HandDriver`, que só age no jogador local (`HandDriver.cs:472`, `TryGetMainController` `:1115`). Recepção descarta o próprio jogador e bots (`!fp.IsYourPlayer && !fp.IsAI`) e não faz nada no headless (`FikaBackendUtils.IsHeadless`). |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | ✅ | Nenhum alvo novo. `method_20` e `method_24` já são resolvidos por nome + parâmetro `float` (`Patches.cs:31`, `:38`); são métodos não virtuais de `Player` (`Player.cs:27020`, `:27116`), chamados direto pelo FIKA no corpo remoto (`ObservedPlayer.cs:1981-1982`). |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Em B, a mão é posta pelo mesmo caminho que o jogo usa para interações (`LeftHandInteractionTarget` + `ThirdIkWeight`, `Player.cs:27039-27042`), como o mod já faz em A. O tranco usa a mola do próprio jogo (`AddAcceleration`). Nada de inventário ou modo da mira é tocado em B. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | Raid nova: `Tick` limpa ao trocar o `GameWorld`. Morte de A: `HealthController.IsAlive`. A saiu (alt-F4/MIA): o corpo some, ou fica sem pacote e passa do tempo máximo. Em A, o contador `netMove` não guarda nada de um jogador. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade (incl. estado neutro) — AP-05 | N/A | Nenhuma `ConfigEntry` nova (§3). |
| 7 | Re-invocação de método patcheado tem reentry-guard/`ReversePatch` (sem recursão infinita) — AP-07 | N/A | Nada novo chama de volta `method_20` nem os métodos segurados. |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca (arma/operação/tela) — AP-08 | ✅ | `RemoteHand.Controller` guarda o `HandsController` do início; `Tick` solta se mudou (troca de arma, escada) ou se a peça sumiu (`Target.Alive`). Número de movimento (`Move`) separa pacotes de movimentos antigos. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump (não só no recon); "não existe" conferido no `types-index.json`, nunca num grep vazio — AP-09 | ✅ | Linhas da §2 lidas no dump nesta sessão. Nenhuma afirmação de "não existe" nesta spec. |
| 10 | Skill EFT usada como lever confirmada **não-inerte** — AP-10 | N/A | Nenhuma skill do EFT é usada. |
| 11 | Pacote FIKA próprio: envelope + `TryGet*` + `Valid`, campos resetados, main thread, registro por instância/evento, zero `UnregisterPacket`, airbag com throttle — AP-11 | ✅ | Os dois pacotes seguem o template do guia §5.1 (stubs da §5). Envio sai do `Step` e do `Stop` do `HandDriver`, que rodam no IK e no `Update` (main thread). Registro por instância + evento (§4.1 do guia). Nenhum `UnregisterPacket`. Callbacks com `try/catch` e log limitado a 1 por 10 s. Pendente: `check-packet-hashes.js` (checklist 7). PT-01 decidido: mod obrigatório em todos os PCs. |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-06 | Spec técnica criada via `/create-technical-spec`; stubs compilados numa cópia do projeto (0 erros, 0 avisos) |
| 2026-12-06 | PT-01 decidido pelo usuário: caminho (a), mod obrigatório em todos os PCs |
| 2026-12-06 | Review 01 aplicada: PA-01-01 (regra do grupo, sem `mods.required`), PA-01-02 (`ReliableSequenced`), PA-01-03 (`world` gravado no `Start`), PA-01-04 (`BuildPlan` único), PA-01-05 a 08 |
| 2026-12-06 | `/code-mod`: itens 3 a 8 feitos; 1 e 2 com código feito e teste em raid solo pendente; 9 (teste com dois jogadores) pendente. Compilação 0 erros, 0 avisos |
