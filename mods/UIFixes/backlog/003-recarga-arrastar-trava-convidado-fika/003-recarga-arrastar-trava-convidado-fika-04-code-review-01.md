# 003 — Recarga por arrastar/R trava arma do convidado no FIKA — Code Review 01 (Fix 01)

**Mod:** UIFixes  
**Target:** `modded-V2` (v5.3.34, instalado no jogo em 2026-10-28 20:35)  
**Revisor:** Claude  
**Status:** 🟡 Aprovado com dependência explícita e teste obrigatório  
**Data:** 2026-10-29  

## Revisado (Fix 01)
- Removidos `ConservativeGuestMagSwap` (`Settings.cs`), `Plugin.FikaIsClient()` (`Plugin.cs`) e as guardas de convidado em `SwapIfNoSpacePatch.Prefix` (`ReloadInPlacePatches.cs`) e `WeaponApplyPatch` (`SwapPatches.cs:781`). Código limpo e coerente com a decisão registrada no `06-fix-01.md`.
- Removidos `ActiveWeaponMagDropPatch` (só log) e `FikaActiveWeaponMagSwapPatch` (supressão de `GClass1561` em `TraderControllerClass.CheckItemAction`).

## RV-01-01 🟡 — Dependência do Fika
Sem a guarda, a troca atômica na arma em mãos volta a ser feita sempre, inclusive pelo convidado. A trava do convidado só não acontece com o Fika que tem o item 030 (`mods/FIKA/backlog/030-resposta-definitiva-host-espera-passiva/`), que vive no fork de teste `modded-V4-teste-sync`:
- Fix 01 do 030: confirmado em raid ("a arma não trava mais", contexto do `06-fix-02.md`).
- Fix 02 do 030: checklist de validação em raid **todo pendente**.
- O comentário removido de `Settings.cs` pedia exatamente para manter a opção por isso. A remoção foi decisão do usuário (`06-fix-01.md`); fica o alerta: **todo o grupo precisa usar o Fika com o 030**.

## RV-01-02 🟡 — Remoção da supressão de `GClass1561`
A memória do mod (Sessão 10, nota sobre P-8.1) já registrava que o patch não alcançava o headless (`ObservedInventoryController.CheckItemAction` sobrescreve o método, AP-03), e o Fika de teste trata o erro (`ObservedInventoryController.cs`, `HandsBookkeepingTimestampPatch.cs`, `RemotelyLockedError.cs`). Mas ele ainda podia agir no `CheckItemAction` local. **Teste obrigatório:** arrastar carregador sobre a arma em mãos (no slot da arma e na janela de inspeção), solo e como host, sem a mensagem "is currently being modified".
