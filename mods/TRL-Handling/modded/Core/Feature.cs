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
    protected readonly List<HandlingPatch> Patches = new List<HandlingPatch>();

    protected Feature() { CostSlot = Measured ? CostMeter.Register(this) : -1; }

    internal void ClearSessionFailure() => _brokenForSession = false;

    /// <summary>
    /// Ponto ÚNICO onde um recurso liga ou desliga (TurnOn/TurnOff). Requisito futuro H-035 (reanálise §5.1 item 10):
    /// o aviso ao servidor de cada liga/desliga de mecânica, com horário, entra aqui. Nada liga patch por fora disto.
    /// </summary>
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
            Log.Info($"Ligou: {Id}.");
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
            Log.Warn($"Recurso {Id} falhou ao ligar ({(missingTarget ? "até reiniciar o jogo" : "nesta sessão")}): {ex.GetType().Name}: {ex.Message}");
        }
    }

    private void TurnOff()
    {
        try
        {
            for (int i = 0; i < Patches.Count; i++) if (Patches[i].IsActive) Patches[i].Disable();
            OnDisable();
            Log.Info($"Desligou: {Id}.");
        }
        catch (Exception ex)
        {
            Log.Warn($"Recurso {Id} falhou ao desligar: {ex.GetType().Name}: {ex.Message}");
        }
        IsActive = false;   // desligado de qualquer jeito: nunca fica marcado como ligado sem sessão
    }

    protected virtual void OnEnable(HandlingSession session) { }
    protected virtual void OnDisable() { }
}
