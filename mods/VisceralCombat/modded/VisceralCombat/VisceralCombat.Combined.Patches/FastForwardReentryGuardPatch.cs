using System;
using System.Collections.Generic;
using System.Reflection;
using EFT;
using Fika.Core.Main.Utils;
using SPT.Reflection.Patching;

namespace VisceralCombat.Combined.Patches;

/// <summary>
/// ref: 002-drop-arma-capacete-oculos-cabeca-06-fix-05 — investigação de 2 crashes nativos reais
/// (Factory/Reserve, 2026-10-20, morte de bot por granada). DeathInventoryDropPatch chama
/// Player.FastForwardCurrentOperations() mais cedo que o vanilla (em ActiveHealthController.
/// method_35, dentro de Kill(), antes do DiedEvent disparar Player.OnDead) só pra destravar o
/// HandsController a tempo do ThrowItem da arma em mãos — não tem como adiar isso pro ponto
/// vanilla sem reintroduzir a duplicação de item que esse patch existe pra evitar (ver comentário
/// no topo de DeathInventoryDropPatch.cs).
///
/// O problema: Player.OnDead (Player.cs:30607) chama o MESMO FastForwardCurrentOperations() de
/// novo, incondicionalmente, poucas linhas antes de HandPosers[0].Lerp2Target (Player.cs:30622) —
/// exatamente o frame nativo de origem do crash em Reserve. Com o mod ativo, FastForwardCurrentState()
/// (por-operação, ex. Player.cs:21759 -> Interface11_0.FastForward()) roda 2x pra uma única morte
/// em vez de 1x como o vanilla foi testado/espera. Esta é a ÚNICA chamada duplicada identificada
/// na investigação.
///
/// Correção: em vez de adiar/remover a chamada antecipada (quebraria o drop de arma), suprimimos
/// a SEGUNDA chamada — que é sempre a do vanilla OnDead, já que a nossa sempre roda primeiro,
/// ainda dentro de Kill(), de forma síncrona (sem yield no meio: method_35 -> DiedEvent.Invoke ->
/// OnDead é uma cadeia de chamada direta, mesmo stack, mesmo frame). O guard só entra em ação
/// quando HealthController.IsAlive já é false (ou seja, só na janela de morte que o nosso patch
/// antecipou) — fora da morte, FastForwardCurrentOperations() continua intocado (troca de arma,
/// recarregar, etc., tudo com IsAlive true).
///
/// "Crédito" é consumido (removido do set) na primeira vez que aparece de novo, então só a
/// chamada IMEDIATAMENTE seguinte à nossa é pulada — qualquer chamada legítima adicional mais
/// tarde na mesma morte (ex.: Player.DestroyController, Player.cs:31679, que roda num frame
/// seguinte via coroutine) não é afetada.
///
/// Target não é virtual (Player.cs:31662 — método concreto, sem overrides) — sem risco de
/// AP-03 (bypass de patch em virtual dispatch).
/// </summary>
public class FastForwardReentryGuardPatch : ModulePatch
{
	private static readonly HashSet<int> _fastForwardCreditByPlayerId = new HashSet<int>();

	protected override MethodBase GetTargetMethod()
	{
		return typeof(Player).GetMethod("FastForwardCurrentOperations", BindingFlags.Instance | BindingFlags.Public);
	}

	[PatchPrefix]
	private static bool Prefix(Player __instance)
	{
		// ref: falha aberta (fail-open) de propósito — qualquer exceção aqui tem que deixar o
		// FastForwardCurrentOperations() original rodar (return true). Suprimir a chamada por
		// engano quebraria o destravamento do HandsController e, com ele, o drop de arma na morte
		// (a mecânica que este guard existe pra proteger, não pra quebrar).
		try
		{
			if (__instance?.HealthController == null || __instance.HealthController.IsAlive) return true;

			if (_fastForwardCreditByPlayerId.Add(__instance.Id))
			{
				// Primeira chamada desta morte (a nossa, antecipada em DeathInventoryDropPatch) — deixa rodar normal.
				return true;
			}

			// Segunda chamada desta morte (sempre o Player.OnDead vanilla) — já fizemos o trabalho, consome o crédito e pula.
			_fastForwardCreditByPlayerId.Remove(__instance.Id);
			return false;
		}
		catch (Exception ex)
		{
			QuickLogger.Log(ELogType.Error, $"[FastForwardReentryGuardPatch] {ex}");
			return true;
		}
	}

	internal static void ClearFastForwardCredits()
	{
		_fastForwardCreditByPlayerId.Clear();
	}
}
