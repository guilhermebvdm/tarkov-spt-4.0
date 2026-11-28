# 003 — Fix 01 · Remoção definitiva da opção `Conservative Guest Magazine Swap` e de patches legados de diagnóstico

**Mod:** UIFixes
**Fork:** `modded-V2`
**Item raiz:** [003-recarga-arrastar-trava-convidado-fika-01-spec.md](003-recarga-arrastar-trava-convidado-fika-01-spec.md)
**Asbuild:** [003-recarga-arrastar-trava-convidado-fika-05-asbuild.md](003-recarga-arrastar-trava-convidado-fika-05-asbuild.md)
**Criado:** 2026-10-28
**Disparado por:** Relato in-raid de amigo do usuário cujo carregador continuava caindo no chão com o rig cheio por ter `Conservative Guest Magazine Swap = true` persistido no `.cfg` local (gerado na v5.3.31).

## Contexto

Com a causa raiz do travamento corrigida definitivamente no lado do FIKA (item `030` do backlog do FIKA) e confirmada em raid real, manter a `ConfigEntry` `ConservativeGuestMagSwap` revelou um efeito colateral grave de UX: jogadores que executaram a versão `5.3.31` (onde o default era `true`) ficaram com `Conservative Guest Magazine Swap = true` gravado permanentemente em `BepInEx/config/Tyfon.UIFixes.cfg` (o BepInEx nunca sobrescreve valores já salvos no `.cfg` quando o default muda numa versão seguinte, e a opção não era sincronizada pelo Host). Como consequência, convidados (e qualquer jogador em servidor Headless, onde `FikaIsClient() == true` para todos os humanos) continuavam tendo o Swap bloqueado e derrubando o carregador no chão.

Por decisão explícita do usuário, a opção e a guarda devem ser **totalmente removidas** para que o comportamento seja sempre fazer o Swap normalmente, sem opção de desligar. Junto a isso, removem-se também os dois patches legados em `SwapPatches.cs` (`ActiveWeaponMagDropPatch` — `C-01`, apenas log de diagnóstico; e `FikaActiveWeaponMagSwapPatch` — `C-02` / pendência `P-8.1`).

## Causa raiz

1. Persistência de `Conservative Guest Magazine Swap = true` no `.cfg` de clientes que rodaram a `v5.3.31`, acionando as guardas em [`ReloadInPlacePatches.cs:253-257`](../../modded-V2/src/Patches/ReloadInPlacePatches.cs#L253-L257) e [`SwapPatches.cs:847-857`](../../modded-V2/src/Patches/SwapPatches.cs#L847-L857).
2. Patches legados `ActiveWeaponMagDropPatch` ([`SwapPatches.cs:63, 865-903`](../../modded-V2/src/Patches/SwapPatches.cs#L865-L903)) e `FikaActiveWeaponMagSwapPatch` ([`SwapPatches.cs:64, 910-947`](../../modded-V2/src/Patches/SwapPatches.cs#L910-L947)) mantidos apenas durante a fase de diagnóstico de swap de carregador no FIKA.

## Mudanças planejadas / aplicadas

| Arquivo | Mudança |
|---|---|
| `modded-V2/src/Settings/Settings.cs` | Remover a `ConfigEntry<bool> ConservativeGuestMagSwap` |
| `modded-V2/src/Plugin.cs` | Remover o helper `FikaIsClient()` e campos `_fikaBackendUtilsType` / `_fikaIsServerProperty` |
| `modded-V2/src/Patches/ReloadInPlacePatches.cs` | Remover a guarda `Settings.ConservativeGuestMagSwap.Value && Plugin.FikaIsClient()` |
| `modded-V2/src/Patches/SwapPatches.cs` | Remover a guarda `Settings.ConservativeGuestMagSwap.Value && Plugin.FikaIsClient()` em `WeaponApplyPatch`, e remover `ActiveWeaponMagDropPatch` (`C-01`) e `FikaActiveWeaponMagSwapPatch` (`C-02` / `P-8.1`) |
| `PROPRIEDADES.md` | Remover a documentação da opção `Conservative Guest Magazine Swap` |

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [ ] Compila via `/compile-mod` sem erros
- [ ] **In-raid:** convidado no FIKA / Headless recarrega com `R` (rig cheio) ou arrasta carregador sobre a arma em mãos e executa o Swap sem derrubar no chão, independentemente do `.cfg` antigo
- [ ] **Fika/multiplayer:** sem regressão para host e convidado
- [ ] **raid1 → exit → raid2:** sem estado vazado entre raids
- [ ] **alt-F4 / morte / MIA:** teardown idempotente, sem exceção no `LogOutput.log`
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-10-28 | Fix 01 criado (aguardando execução de `/code-mod` no fork `modded-V2`) |
