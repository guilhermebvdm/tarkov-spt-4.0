# 003 — Recarga por arrastar/R trava arma do convidado no FIKA · As-Built

**Mod:** UIFixes
**Spec funcional:** [003-recarga-arrastar-trava-convidado-fika-01-spec.md](003-recarga-arrastar-trava-convidado-fika-01-spec.md)
**Spec técnica:** [003-recarga-arrastar-trava-convidado-fika-02-spec-tech.md](003-recarga-arrastar-trava-convidado-fika-02-spec-tech.md)
**Última review técnica:** [003-recarga-arrastar-trava-convidado-fika-03-spec-tech-review-01.md](003-recarga-arrastar-trava-convidado-fika-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-23

> Documentação pós-implementação. Reflete o estado real do código entregue pelo `/code-mod`.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/UIFixes/modded/src/Plugin.cs` | Novo método estático `FikaIsClient()` — true só quando o Fika está presente e esta máquina não é o host/Headless (reflection sobre `FikaBackendUtils.IsServer`, sem referência direta ao `Fika.Core`) |
| MODIFICADO | `mods/UIFixes/modded/src/Settings/Settings.cs` | Nova `ConfigEntry<bool> ConservativeGuestMagSwap` (Seção `Item Swapping`, padrão `true`) |
| MODIFICADO | `mods/UIFixes/modded/src/Patches/ReloadInPlacePatches.cs` | `SwapIfNoSpacePatch.Prefix`: no ramo "mesmo slot" (rig 100% cheio), convidado com a ConfigEntry ligada cai no fallback nativo (derruba o carregador no chão) em vez de tentar a `Swap` atômica; comentário desatualizado ("já funciona com sucesso no Fika") corrigido |
| MODIFICADO | `mods/UIFixes/modded/src/Patches/SwapPatches.cs` | `WeaponApplyPatch.Postfix`: mesma guarda, restrita a quando a arma-alvo é a que o jogador local está segurando — convidado com a ConfigEntry ligada tem a ação de arrastar rejeitada (sem Swap) em vez de arriscar o travamento |
| MODIFICADO | `mods/UIFixes/PROPRIEDADES.md` | Documenta a nova `ConfigEntry` na seção "Item Swapping" |
| MODIFICADO | `mods/UIFixes/modded/Shared.props`, `mods/UIFixes/mod.json` | Bump de versão: `5.3.30` → `5.3.31` |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | A — Gap · 🟢 | Esclarecido em §7 da spec técnica: em sessão Headless, todo jogador humano é tratado como "convidado" pela guarda (comportamento correto e intencional) |
| PA-01-02 | A — Gap · 🟢 | Comentário adicionado ao stub explicando que `itemAddress` permanece no valor de entrada (na prática `null`) quando a guarda do convidado dispara |

## Decisão de design pós-review (2026-10-23)

A guarda que impede o convidado de tentar a troca de carregador na própria arma (quando o slot está ocupado) foi desenhada originalmente como uma restrição **incondicional**. Antes da validação in-game, a sessão dedicada ao backlog do FIKA encontrou e corrigiu uma causa raiz mais profunda no fork de teste (`mods/FIKA/modded-V4-teste-sync`, versão 2.10.4, item `030-resposta-definitiva-host-espera-passiva`, Fix 01): o host agora força a operação a concluir via `CurrentOperation.FastForward()` após 8s sem resposta de animação. A pedido do usuário, a restrição deste item virou uma `ConfigEntry` (`Conservative Guest Magazine Swap`, ligada por padrão) em vez de incondicional — permite desligar e validar se a correção do FIKA já resolve o travamento na raiz, sem precisar recompilar o UIFixes a cada rodada de teste.

## Mudanças posteriores

> **2026-10-24:** usuário testou com a `ConfigEntry` desligada, rodando o FIKA `modded-V4-teste-sync` 2.10.4 (com o fix do item 030 do FIKA) — confirmado: arrastar o carregador faz o swap de verdade (reload + troca no mesmo espaço do inventário), sem travar a arma do convidado. A pedido do usuário, o padrão da `ConfigEntry` foi trocado de `true` pra `false` (opção mantida no código como rede de segurança, não removida — útil pra forks do FIKA sem esse fix). `Settings.cs` modificado (só o valor padrão e o tooltip); `PROPRIEDADES.md` atualizado. Recompilado (`Tyfon.UIFixes.dll` v5.3.32, `mods/UIFixes/builds/`, 0 erros) — build local, não instalado.
>
> **[Fix 01](003-recarga-arrastar-trava-convidado-fika-06-fix-01.md) (2026-10-28, fork `modded-V2`):** a pedido do usuário (após relato de amigo cujo `.cfg` local reteve `Conservative Guest Magazine Swap = true` da v5.3.31, fazendo o carregador cair no chão ao recarregar com rig cheio), a `ConfigEntry` `ConservativeGuestMagSwap`, o helper `Plugin.FikaIsClient()` e as guardas em `ReloadInPlacePatches.cs` e `SwapPatches.cs` foram **totalmente removidos** (o Swap passa a ser sempre executado sem opção de desativar). Também foram removidos `ActiveWeaponMagDropPatch` (`C-01`) e `FikaActiveWeaponMagSwapPatch` (`C-02` / `P-8.1`) em `SwapPatches.cs`.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-23 | Build concluído via `/code-mod` — `FikaIsClient()` (`Plugin.cs`), `ConservativeGuestMagSwap` (`Settings.cs`), guardas em `ReloadInPlacePatches.cs` e `SwapPatches.cs`. Compilado sem erros (`Tyfon.UIFixes.dll` v5.3.31, `mods/UIFixes/builds/`). Build local apenas, não instalado no jogo. Pendente: validação in-game (convidado em raid FIKA, host, solo). |
| 2026-10-24 | Validação in-game do caso central confirmada pelo usuário (ver "Mudanças posteriores" acima) — padrão da `ConfigEntry` trocado pra desligado, recompilado v5.3.32. Pendente: validação formal dos demais critérios (R com rig cheio, tambor 2x2, host, solo, raid1→raid2) — listados no checklist da spec técnica. |
| 2026-10-28 | [Fix 01](003-recarga-arrastar-trava-convidado-fika-06-fix-01.md) (`modded-V2`): remoção definitiva de `ConservativeGuestMagSwap`, `FikaIsClient()`, `ActiveWeaponMagDropPatch` (`C-01`) e `FikaActiveWeaponMagSwapPatch` (`C-02`). |
