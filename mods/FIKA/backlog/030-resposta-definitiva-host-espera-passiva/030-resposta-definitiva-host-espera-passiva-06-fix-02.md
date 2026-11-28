# 030 — Fix 02 · Troca de carregador no observado termina na hora (carregador piscava 8 s e travava outras ações do dono)
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Fork:** `modded-V4-teste-sync` (2.10.5)
**Item raiz:** [030-resposta-definitiva-host-espera-passiva-01-spec.md](030-resposta-definitiva-host-espera-passiva-01-spec.md)
**Asbuild:** [030-resposta-definitiva-host-espera-passiva-05-asbuild.md](030-resposta-definitiva-host-espera-passiva-05-asbuild.md)
**Criado:** 2026-10-23
**Disparado por:** feedback in-raid do [Fix 01](030-resposta-definitiva-host-espera-passiva-06-fix-01.md) — a arma não trava mais, mas o carregador pisca 8 s numa recarga de ~3 s; e no meio da raid a arma travou sem ter sido recarga por arrastar.

## Contexto

Raid `9YNL7Q` (host com 2.10.4, `E:\Tarkov Red Line\BepInEx\LogOutput.log`; convidado `LogOutput (27).log`, sessão a partir de L13327):
- **Host:** 18 de 18 ocorrências de `[Item030-Fix01] Troca de carregador presa em Sivan há 8.0s`, todas em `GClass2039 (Executing)` (`InsertMagOperation`), operação `GClass3398`. Distância da câmera entre 2 m e 19 m; `inventário aberto` True e também False.
- **Convidado:** todas as operações de carregador `concluída pelo host (Succeeded) após 8.1–8.3s`.
- **Trava no meio da raid (convidado):**
  - L19050–19051: R com rig cheio, o UIFixes faz uma troca de inventário (`same-slot case detected — using atomic Swap`);
  - L19052/L19071: o host recusa duas vezes o equipar da M4A1 com `Default Inventory ... is currently being modified`;
  - em seguida, HANB e a sequência de `IsAiming`.
  
  A troca pendurada 8 s no host deixou o inventário do dono travado e quebrou a troca de arma feita nesse intervalo.
- **Erro do Fix 01:** `FastForward falhou: System.InvalidOperationException` em `TaskCompletionSource.SetResult`. O `FastForward` da `InsertMagOperation` chama `method_5` duas vezes (`OnMagInsertedToWeapon` e `OnAddAmmoInChamber`), e a segunda completava de novo a tarefa já concluída. A troca em si concluía.

## Causa raiz

- No personagem observado, a animação "inserir carregador com o inventário aberto" (`InsertMagInInventoryMode`, `InsertMagOperation.Start`, `Assembly-CSharp/EFT/Player.cs:6209`) **nunca** dispara os eventos de fim. O comportamento é 100% consistente e independe de distância e de inventário aberto, o que descarta a hipótese (a) do Fix 01 (competição com a animação de mexer no inventário) e o culling por distância.
- Hipótese que sobra, **não comprovada** porque o animator não pode ser inspecionado pelo código decompilado: o animator de terceira pessoa (o mesmo dos bots) não tem os eventos desse modo, já que no jogo original só bots aparecem em terceira pessoa e bot nunca recarrega pelo inventário. A recarga por R (`ReloadMag`) usa outro estado e termina normalmente.
- Esperar 8 s não traz nenhum ganho e mantém o inventário do dono "sendo modificado" durante esse tempo.

## Mudanças aplicadas

| Arquivo | Mudança |
|---|---|
| `modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs` | Logo depois de iniciar uma operação de **carregador** num `FirearmController` observado, `FinishObservedMagazineOperationNow` chama `CurrentOperation.FastForward()` **na hora**, com os mesmos passos que a animação faria. O host responde em seguida e o inventário do dono não fica travado. O vigia de 8 s do Fix 01 continua, só como rede de segurança se o término imediato não concluir. O callback embrulhado ignora a segunda chamada (corrige o `InvalidOperationException`). |
| `.../Fika.Core/FikaPlugin.cs`, `Fika.Core.csproj` | 2.10.4 → 2.10.5 |

**Build:** `Fika.Core.dll` 2.10.5, 0 erros (2026-10-23 23:37), cópia em `mods/FIKA/builds/fork-teste-sync-2.10.5/` (com `Fika.Headless.dll` 1.5.0).

**Efeito visível:** no host e nos outros clientes, a troca de carregador do convidado aparece instantânea (sem a animação). Para o dono, nada muda.

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila via `/compile-mod` sem erros
- [ ] **In-raid:** convidado recarrega por arrastar e por R com rig cheio: o carregador para de piscar no tempo normal da recarga; no convidado, `concluída pelo host` some, ou aparece com < 3 s; no host **não** aparecem linhas `[Item030-Fix01]` (rede de segurança não acionada) nem `[Item030-Fix02] Término imediato ... falhou`
- [ ] **In-raid:** recarregar e logo em seguida trocar de arma: sem `is currently being modified` no convidado e sem arma travada
- [ ] **In-raid:** recarga por R com rig com espaço e encher carregador bala a bala sem mudança
- [ ] **Fika/multiplayer:** host jogador e headless; um terceiro cliente vê o inventário do convidado igual
- [ ] **raid1 → exit → raid2:** sem estado vazado
- [ ] **alt-F4 / morte / MIA** no meio de uma recarga: sem exceção
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Fix criado e aplicado no fork `modded-V4-teste-sync` (2.10.5) |
