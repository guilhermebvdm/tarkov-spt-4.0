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
    internal virtual bool NeedsServerValues => IsMechanic;        // H-034 (D-17): mecânica só liga com os valores do servidor
    internal virtual ItemLog Log => ItemLog.Base;                 // item do backlog que escreve as linhas deste recurso
    internal bool IsActive { get; private set; }
    internal readonly int CostSlot;                  // índice no CostMeter; -1 se não é medido
    private bool _brokenForGame;                     // alvo de patch inexistente nesta build: não tenta de novo
    private bool _brokenForSession;                  // OnEnable falhou: tenta de novo na próxima sessão
    private bool _transitioning;                     // ligando ou desligando agora
    protected readonly List<HandlingPatch> Patches = new List<HandlingPatch>();

    protected Feature() { CostSlot = Measured ? CostMeter.Register(this) : -1; }

    internal void ClearSessionFailure() => _brokenForSession = false;

    /// <summary>
    /// Ponto ÚNICO onde um recurso liga ou desliga (TurnOn/TurnOff). Requisito futuro H-035 (reanálise §5.1 item 10):
    /// o aviso ao servidor de cada liga/desliga de mecânica, com horário, entra aqui. Nada liga patch por fora disto.
    /// </summary>
    internal void SetActive(bool want, HandlingSession? session)
    {
        if (_transitioning || _brokenForGame || _brokenForSession || want == IsActive) return;
        _transitioning = true;   // H-002 R-07: um assinante que mexe no F12 dentro do evento não reentra aqui
        try { if (want) TurnOn(session!); else TurnOff(); }
        finally { _transitioning = false; }
    }

    private void TurnOn(HandlingSession session)
    {
        int attempted = 0;   // H-002 R-05: na falha, só desfaz os patches que chegaram a ser tentados
        try
        {
            for (int i = 0; i < Patches.Count; i++)   // H-002 R-04: alvo ausente = quebrado até reiniciar o jogo
                if (Patches[i].ResolveTarget() == null) throw new MissingMemberException(Patches[i].GetType().Name + ": alvo não encontrado");
            OnEnable(session);
            for (int i = 0; i < Patches.Count; i++)
            {
                attempted = i + 1;   // conta o que falhar no meio: Enable pode deixar metade aplicada
                if (!Patches[i].IsActive) Patches[i].Enable();
            }
            IsActive = true;
            Log.Info($"Ligou: {Id}.");
            OnEnabled(session);   // H-002 R-07: efeitos visíveis (eventos) só depois de ligado
        }
        catch (Exception ex)
        {
            // PA-01-10: Enable pode falhar no meio (prefix aplicado, postfix não); Disable() pelo próprio ID desfaz.
            for (int i = 0; i < attempted; i++) { try { Patches[i].Disable(); } catch { } }
            try { OnDisable(); } catch { }
            IsActive = false;
            bool missingTarget = ex is HarmonyException || ex is MissingMemberException
                                 || (ex.InnerException is HarmonyException);
            if (missingTarget) _brokenForGame = true; else _brokenForSession = true;
            Log.Warn($"Recurso {Id} falhou ao ligar ({(missingTarget ? "até reiniciar o jogo" : "nesta sessão")}): {ex.GetType().Name}: {ex.Message}");
        }
    }

    private void TurnOff()
    {
        try
        {
            // H-002 R-02: cada patch falha sozinho; OnDisable roda sempre.
            for (int i = 0; i < Patches.Count; i++)
            {
                if (!Patches[i].IsActive) continue;
                try { Patches[i].Disable(); }
                catch (Exception ex) { Log.Warn($"Recurso {Id}: patch {Patches[i].GetType().Name} falhou ao desligar: {ex.GetType().Name}: {ex.Message}"); }
            }
        }
        finally
        {
            try { OnDisable(); Log.Info($"Desligou: {Id}."); }
            catch (Exception ex) { Log.Warn($"Recurso {Id} falhou ao desligar: {ex.GetType().Name}: {ex.Message}"); }
            IsActive = false;   // desligado de qualquer jeito: nunca fica marcado como ligado sem sessão
        }
    }

    protected virtual void OnEnable(HandlingSession session) { }
    protected virtual void OnEnabled(HandlingSession session) { }   // depois de IsActive = true
    protected virtual void OnDisable() { }
}
