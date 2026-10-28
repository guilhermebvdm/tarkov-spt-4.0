using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;

using EFT;
using UnityEngine;

namespace tarkin.ladders.bep
{
    // ref: 002-diag-maos-travadas-escada — diagnóstico TEMPORÁRIO [Hands-Diag:Ladders].
    // Somente leitura + log; não altera nenhum estado do jogo. Uma instância por ação de escada.
    internal sealed class LadderHandsDiag
    {
        private const string Tag = "[Hands-Diag:Ladders]";
        private const float SnapshotDelay = 1.5f;
        private const float CallbackTimeout = 3f;
        private const float NetHeightThreshold = 0.5f;

        private const BindingFlags AllFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        // ref: Assembly-CSharp/EFT/Player.cs:24420 — _leftHandController (protected); só fallback de LeftHandController
        private static readonly FieldInfo LeftHandField = typeof(Player).GetField("_leftHandController", AllFlags);

        private readonly Player player;
        private readonly string acao;
        private readonly string motivo;
        private readonly float dh;

        // ref: 004-diag-etapa-pedido-maos-travado — observador do pedido de arma (marcos M1..M6)
        private static int nextExitId;                       // contador por sessão; um int, não segura Player
        private const int MaxOpLines = 2;                    // 6 marcos + 3 fotos + 2 op + 1 RESUMO = 12 linhas novas
        private static readonly float[] SampleAt = { 0.25f, 0.5f, 1f };
        private static readonly string[] MarcoNomes =
        {
            "nenhum", "pedido-aceito", "dispensa-inicio", "dispensa-fim", "criacao-inicio", "criacao-fim", "processo-fim"
        };

        private readonly int exitId;

        private Player.AbstractHandsController oldHands;     // controle de mãos no instante do pedido
        private Type oldOpType;                              // operação atual do controle antigo (última leitura)
        private Player.EOperationState oldOpState;
        private object requestedItem;                        // LastEquippedWeaponOrKnifeItem no pedido
        private float requestAt;
        private int opLines;
        private readonly bool[] marco = new bool[7];         // índices 1..6
        private readonly float[] marcoT = new float[7];
        private bool m5Logged;
        private bool terceiros;

        private float reequipAt;
        private bool callbackArrived;

        private LadderHandsDiag(Player player, string acao, string motivo, float dh)
        {
            exitId = ++nextExitId;
            this.player = player;
            this.acao = acao;
            this.motivo = motivo;
            this.dh = dh;
        }

        // Retorna null se não for o jogador local vivo (observados/mortos nunca geram log).
        public static LadderHandsDiag TryCreate(Player player, string motivo, float dh)
        {
            try
            {
                if (player == null || !player.IsYourPlayer) // ref: Assembly-CSharp/EFT/Player.cs:25372
                    return null;
                if (player.HealthController == null || !player.HealthController.IsAlive)
                    return null;

                return new LadderHandsDiag(player, Classify(motivo, dh), motivo ?? "externo", dh);
            }
            catch (Exception ex)
            {
                Warn($"{Tag} falha ao criar diagnóstico: {ex.Message}");
                return null;
            }
        }

        private static string Classify(string motivo, float dh)
        {
            switch (motivo)
            {
                case "topo": return "saiu-topo";
                case "base": return "saiu-base";
                case "space":
                    if (float.IsNaN(dh)) return "interrompido";
                    if (dh >= NetHeightThreshold) return "subiu";
                    if (dh <= -NetHeightThreshold) return "desceu";
                    return "caiu";
                default: return "interrompido";
            }
        }

        public void Snapshot(string fase, string extra = null)
        {
            try
            {
                var sb = new StringBuilder(512);
                sb.Append(Tag).Append(" saida=").Append(exitId).Append(" fase=").Append(fase)
                  .Append(" acao=").Append(acao)
                  .Append(" motivo=").Append(motivo)
                  .Append(" dh=").Append(float.IsNaN(dh) ? "?" : dh.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture))
                  .Append(" t=").Append(Time.time.ToString("F2", CultureInfo.InvariantCulture));
                if (extra != null)
                    sb.Append(' ').Append(extra);
                sb.Append(" | ");
                AppendState(sb, player);
                Info(sb.ToString());
            }
            catch (Exception ex)
            {
                Warn($"{Tag} falha no snapshot '{fase}': {ex.Message}");
            }
        }

        public void BeforeReequip()
        {
            reequipAt = Time.time;
            requestAt = Time.time;
            try
            {
                oldHands = player.HandsController;                        // ref: Assembly-CSharp/EFT/Player.cs:31652
                requestedItem = player.LastEquippedWeaponOrKnifeItem;     // ref: Player.cs:25471
                ReadOp(oldHands, out oldOpType, out oldOpState);
            }
            catch (Exception ex)
            {
                Warn($"{Tag} saida={exitId} falha ao capturar estado inicial: {ex.Message}");
            }
        }

        // Chamado logo depois de TrySetLastEquippedWeapon: snapshot "pos-reequip" + corrotina de 1,5 s / 3 s.
        public void AfterReequipRequested()
        {
            try
            {
                Snapshot("pos-reequip");
                player.StartCoroutine(Watch());
                player.StartCoroutine(Observe());
            }
            catch (Exception ex)
            {
                Warn($"{Tag} falha ao iniciar acompanhamento: {ex.Message}");
            }
        }

        public void OnReequipCallback(bool failed, object error)
        {
            try
            {
                callbackArrived = true;
                if (!marco[5]) { marco[5] = true; marcoT[5] = Time.time; }
                float dt = Time.time - reequipAt;
                Info($"{Tag} saida={exitId} fase=resultado-reequip acao={acao} Result={(failed ? "FALHA" : "OK")} erro={error ?? "-"} apos={dt.ToString("F2", CultureInfo.InvariantCulture)}s{(dt > CallbackTimeout ? " (TARDIO)" : "")}");
            }
            catch (Exception ex)
            {
                Warn($"{Tag} falha ao logar resultado do reequip: {ex.Message}");
            }
        }

        public void OnFallbackResult(bool ok, object error)
        {
            try
            {
                Info($"{Tag} saida={exitId} fase=resultado-fallback acao={acao} Result={(ok ? "OK" : "FALHA")} erro={error ?? "-"}");
            }
            catch (Exception ex)
            {
                Warn($"{Tag} falha ao logar resultado do fallback: {ex.Message}");
            }
        }

        private IEnumerator Watch()
        {
            yield return new WaitForSeconds(SnapshotDelay);
            if (!CheckAliveAndSnapshot())
                yield break;

            yield return new WaitForSeconds(CallbackTimeout - SnapshotDelay);
            if (!callbackArrived)
                Warn($"{Tag} saida={exitId} fase=resultado-reequip acao={acao} SEM RESPOSTA do callback de TrySetLastEquippedWeapon em {CallbackTimeout.ToString("F1", CultureInfo.InvariantCulture)}s");
        }

        // Sem yield aqui dentro: try/catch não pode envolver yield.
        private bool CheckAliveAndSnapshot()
        {
            try
            {
                if (player == null || player.HealthController == null || !player.HealthController.IsAlive)
                {
                    Info($"{Tag} saida={exitId} fase=+1.5s acao={acao} jogador indisponível/morto; acompanhamento encerrado");
                    return false;
                }

                Snapshot("+1.5s");
                if (player.HandsIsEmpty)
                {
                    Warn($"{Tag} saida={exitId} MÃO VAZIA após {acao} (motivo={motivo}) ultima={ItemName(player.LastEquippedWeaponOrKnifeItem)} buffer={player.IsInBufferZone} proc={player.ProcessStatus}");
                }
                return true;
            }
            catch (Exception ex)
            {
                Warn($"{Tag} falha na checagem de +1.5s: {ex.Message}");
                return false;
            }
        }

        // ---- 004: observador do pedido de arma (≤ CallbackTimeout depois do TrySetLastEquippedWeapon) ----

        private IEnumerator Observe()
        {
            int sampleIdx = 0;
            while (Time.time - requestAt < CallbackTimeout)
            {
                if (!Step(ref sampleIdx))
                    yield break;
                yield return null;
            }
            Summarize();
        }

        // `oldHands != null` usaria o operador do Unity: o controle antigo é destruído em Player.cs:31686
        private bool HasOld { get { return !ReferenceEquals(oldHands, null); } }

        private bool OldDestroyed()
        {
            try { return HasOld && oldHands.Destroyed; } // ref: Player.cs:20008 (auto-propriedade gerenciada)
            catch (Exception) { return false; }
        }

        // Um passo de leitura (sem yield aqui dentro: try/catch não pode envolver yield).
        private bool Step(ref int sampleIdx)
        {
            try
            {
                if (player == null || player.HealthController == null || !player.HealthController.IsAlive)
                {
                    Line("observacao encerrada: jogador indisponível/morto");
                    return false;
                }

                float dt = Time.time - requestAt;
                var cur = player.HandsController; // ref: Player.cs:31652

                if (!marco[1] && player.ProcessStatus != Player.EProcessStatus.None) // ref: Player.cs:25452
                    Mark(1, "proc=" + player.ProcessStatus + " jogador=" + player.GetType().Name);

                if (!marco[2] && OldDestroyed()) // ref: Player.cs:2376 — Drop marca Destroyed
                    Mark(2, null);

                if (!marco[3] && !ReferenceEquals(cur, oldHands))
                    Mark(3, "maos=" + (cur == null ? "null" : cur.GetType().Name));

                if (!marco[4] && cur != null && !ReferenceEquals(cur, oldHands))
                {
                    bool esperado = requestedItem == null || ReferenceEquals(cur.Item, requestedItem);
                    if (!esperado) terceiros = true;
                    Mark(4, "maos=" + cur.GetType().Name + "/" + ItemName(cur.Item) + (esperado ? "" : " TERCEIROS"));
                }

                if (marco[5] && !m5Logged) // M5 é marcado por OnReequipCallback
                {
                    m5Logged = true;
                    LineMarco(5, "ausentes=" + Missing());
                }

                // M6 não depende de M1: o processo pode concluir no mesmo frame do pedido
                if (!marco[6] && (marco[1] || marco[5]) && player.ProcessStatus == Player.EProcessStatus.None)
                    Mark(6, null);

                Type opType;
                Player.EOperationState opState;
                ReadOp(oldHands, out opType, out opState);
                if (opType != oldOpType || opState != oldOpState)
                {
                    oldOpType = opType;
                    oldOpState = opState;
                    if (opLines < MaxOpLines)
                    {
                        opLines++;
                        Line("op-controle-antigo=" + (opType == null ? "-" : opType.Name) + " estado=" + opState + " +" + Ms(dt) + "ms");
                    }
                }

                if (sampleIdx < SampleAt.Length && dt >= SampleAt[sampleIdx])
                {
                    Line("t+" + SampleAt[sampleIdx].ToString("0.00", CultureInfo.InvariantCulture) + "s"
                         + " proc=" + player.ProcessStatus
                         + " pendente=" + DescribeProcess(player.AbstractProcess_0)
                         + " maos=" + (cur == null ? "null" : cur.GetType().Name)
                         + " antigoDestruido=" + OldDestroyed()
                         + " op=" + (oldOpType == null ? "-" : oldOpType.Name) + "/" + oldOpState
                         + " callback=" + marco[5]);
                    sampleIdx++;
                }

                return !(marco[5] && marco[6]);
            }
            catch (Exception ex)
            {
                Warn($"{Tag} saida={exitId} falha no observador: {ex.Message}");
                return false;
            }
        }

        // ItemHandsController expõe CurrentHandsOperation (público, nome estável) — ref: Player.cs:17733
        private static void ReadOp(Player.AbstractHandsController hands, out Type type, out Player.EOperationState state)
        {
            type = null;
            state = Player.EOperationState.Ready;
            var op = (hands as Player.ItemHandsController)?.CurrentHandsOperation;
            if (op == null)
                return;

            type = op.GetType();
            state = op.State; // ref: Player.cs:20912
        }

        private void Summarize()
        {
            try
            {
                if (marco[5])
                    return; // callback recebido: nunca acusar trava
                if (requestedItem == null && !marco[1])
                    return; // mão vazia legítima: sem pedido real

                int last = marco[6] ? 6 : marco[4] ? 4 : marco[3] ? 3 : marco[2] ? 2 : marco[1] ? 1 : 0;
                var cur = player != null ? player.HandsController : null;
                Type curOp;
                Player.EOperationState curState;
                ReadOp(cur, out curOp, out curState);

                bool armaAtiva = false; // H4: objeto da arma inativo
                try { armaAtiva = cur != null && !(cur is Player.EmptyHandsController) && cur.gameObject.activeInHierarchy; }
                catch (Exception) { }

                Warn($"{Tag} saida={exitId} RESUMO travou depois de M{last} ({MarcoNomes[last]}); ausentes={Missing()}; "
                     + $"jogador={(player != null ? player.GetType().Name : "-")} proc={(player != null ? player.ProcessStatus.ToString() : "-")} "
                     + $"antigoDestruido={OldDestroyed()} op-antigo={(oldOpType == null ? "-" : oldOpType.Name)}/{oldOpState} "
                     + $"op-atual={(curOp == null ? "-" : curOp.Name)}/{curState} armaAtiva={armaAtiva} terceiros={terceiros}"
                     + (marco[4] ? " confirmacao=desconhecida" : ""));
            }
            catch (Exception ex)
            {
                Warn($"{Tag} saida={exitId} falha no resumo: {ex.Message}");
            }
        }

        private void Mark(int n, string extra)
        {
            marco[n] = true;
            marcoT[n] = Time.time;
            LineMarco(n, extra);
        }

        private void LineMarco(int n, string extra)
        {
            Line("M" + n + " " + MarcoNomes[n] + " +" + Ms(marcoT[n] - requestAt) + "ms" + (extra != null ? " " + extra : ""));
        }

        private void Line(string msg)
        {
            Info($"{Tag} saida={exitId} {msg}");
        }

        // Marcos não observados; se o callback já chegou, o jogo concluiu sem passar por eles ⇒ "pulado"
        private string Missing()
        {
            var sb = new StringBuilder(48);
            for (int n = 1; n <= 6; n++)
            {
                if (marco[n])
                    continue;
                if (sb.Length > 0) sb.Append(',');
                sb.Append('M').Append(n);
                if (marco[5]) sb.Append("(pulado)");
            }
            return sb.Length == 0 ? "nenhum" : sb.ToString();
        }

        private static string Ms(float seconds)
        {
            return ((int)(seconds * 1000f)).ToString(CultureInfo.InvariantCulture);
        }

        // Fila pendente (para os avisos de normalização): AbstractProcess_0 + eventos de inventário.
        public static string DescribeQueue(Player p)
        {
            try
            {
                var sb = new StringBuilder(128);
                sb.Append("pendente=").Append(DescribeProcess(p.AbstractProcess_0)); // ref: Assembly-CSharp/EFT/Player.cs:25465
                sb.Append(" eventos=").Append(DescribeEvents(p));
                return sb.ToString();
            }
            catch (Exception ex)
            {
                return "indisp(" + ex.GetType().Name + ")";
            }
        }

        private static void AppendState(StringBuilder sb, Player p)
        {
            F(sb, "maos", () => p.HandsController == null ? "null" : p.HandsController.GetType().Name + "/" + ItemName(p.HandsController.Item));
            F(sb, "vazia", () => p.HandsIsEmpty.ToString());                                        // ref: Player.cs:25040
            F(sb, "ultima", () => ItemName(p.LastEquippedWeaponOrKnifeItem));                       // ref: Player.cs:25471
            F(sb, "buffer", () => p.IsInBufferZone.ToString());                                     // ref: Player.cs:24878
            F(sb, "manipulaBuffer", () => p.CanManipulateWithHandsInBufferZone.ToString());         // ref: Player.cs:24341
            F(sb, "proc", () => p.ProcessStatus.ToString());                                        // ref: Player.cs:25452
            F(sb, "pendente", () => DescribeProcess(p.AbstractProcess_0));                          // ref: Player.cs:25465
            F(sb, "trocaArma", () => p.InventoryController is TraderControllerClass t ? t.IsChangingWeapon.ToString() : "?"); // ref: TraderControllerClass.cs:476
            F(sb, "eventos", () => DescribeEvents(p));
            F(sb, "leftInAction", () => LeftHandInAction(p));
            F(sb, "animInteracao", () => p.MovementContext.IsAnimatorInteractionOn.ToString());     // ref: MovementContext.cs:1404
            F(sb, "handsInteracao", () => p.HandsController != null ? p.HandsController.IsInInteraction().ToString() : "?");
            F(sb, "vaulting", () => p.MovementContext.PlayerAnimatorGetIsVaulting().ToString());
            F(sb, "estadoOkMao", () => p.StateIsSuitableForHandInput.ToString());                   // ref: Player.cs:25469
            F(sb, "estado", () => p.CurrentStateName.ToString());                                   // ref: Player.cs:25173
            F(sb, "ctrlEscada", () => (p.GetComponent<PlayerLadderController>() != null).ToString());
        }

        private static void F(StringBuilder sb, string name, Func<string> read)
        {
            string v;
            try { v = read(); }
            catch (Exception ex) { v = "indisp(" + ex.GetType().Name + ")"; }
            sb.Append(name).Append('=').Append(v ?? "null").Append(' ');
        }

        private static string ItemName(object item)
        {
            // ShortName é só uma chave de localização (Item.cs:394); Template._name (ItemTemplate.cs:210) é legível
            return item is EFT.InventoryLogic.Item i ? (i.Template?._name ?? i.ShortName) : "-";
        }

        private static string DescribeProcess(object process)
        {
            if (process == null)
                return "nenhum";

            // Process<,> guarda o item em Item_0 (ref: Player.cs:22457); reflection best-effort
            object item = process.GetType().GetField("Item_0", AllFlags)?.GetValue(process);
            return process.GetType().Name + "(" + ItemName(item) + ")";
        }

        private static string DescribeEvents(Player p)
        {
            if (!(p.InventoryController is TraderControllerClass t) || t.List_0 == null)
                return "?";
            if (t.List_0.Count == 0)
                return "[]";

            var sb = new StringBuilder("[");
            for (int i = 0; i < t.List_0.Count; i++) // ref: TraderControllerClass.cs:465
            {
                var e = t.List_0[i];
                if (i > 0) sb.Append(',');
                sb.Append(e.GetType().Name).Append(':').Append(ItemName(e.Item));
            }
            return sb.Append(']').ToString();
        }

        private static string LeftHandInAction(Player p)
        {
            try
            {
                var left = p.LeftHandController; // ref: Player.cs:24894
                return left == null ? "null" : left.InAction.ToString(); // ref: ILeftHandController.cs:9
            }
            catch (Exception)
            {
                // fallback por reflection (campo protected _leftHandController)
            }

            try
            {
                object left = LeftHandField?.GetValue(p);
                object v = left?.GetType().GetProperty("InAction", AllFlags)?.GetValue(left, null);
                return v?.ToString() ?? "indisp";
            }
            catch (Exception)
            {
                return "indisp";
            }
        }

        private static void Info(string msg)
        {
            try { Plugin.Logger?.LogInfo(msg); } catch (Exception) { }
        }

        private static void Warn(string msg)
        {
            try { Plugin.Logger?.LogWarning(msg); } catch (Exception) { }
        }
    }
}
