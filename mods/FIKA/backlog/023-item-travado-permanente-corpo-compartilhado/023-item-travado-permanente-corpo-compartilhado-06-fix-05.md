# 023 — Fix 05 · Trava compartilhada estendida à munição-fonte durante o carregamento

**Mod:** FIKA
**Item raiz:** [023-item-travado-permanente-corpo-compartilhado-01-spec.md](023-item-travado-permanente-corpo-compartilhado-01-spec.md)
**Asbuild:** [023-item-travado-permanente-corpo-compartilhado-05-asbuild.md](023-item-travado-permanente-corpo-compartilhado-05-asbuild.md)
**Criado:** 2026-10-12
**Disparado por:** Validação in-game do Fix 04 pelo usuário (mover/pegar/carregar×descarregar cruzado no carregador, + regressão do UIFixes — todos confirmados funcionando). Durante o mesmo teste, usuário reportou um caso não coberto: "Bot morto e no rig dele tem um carregador vazio e munição a disposição [...] Quando eu estava enchendo um carregador vazio com a munição que estava junto no inventário do corpo [...] meu amigo coletou a munição para o próprio inventário dele [...] o load continuou acontecendo e as munições foram descontando do inventário do meu amigo. [...] não causou bug mas foi estranho."

## Contexto

O Fix 04 trava o CARREGADOR inteiro durante a sessão de carregar/descarregar, mas nunca travava a MUNIÇÃO-FONTE sendo consumida durante um Load. Como a munição, nesse cenário, vem de um corpo COMPARTILHADO (não do inventário pessoal de quem carrega), outro jogador podia pegá-la livremente no meio da operação — o `CustomAmmoLoader` mantém uma referência direta ao objeto `Item` da munição e continua chamando `ApplyWithoutRestrictions` nele a cada tick, **de onde quer que o item esteja agora** (o `Item` não perde identidade ao ser movido — mesma conclusão já confirmada na investigação do item 024). Resultado: sem crash, mas o carregamento passa a descontar silenciosamente do inventário de quem pegou a munição.

## Causa raiz

Nenhuma camada de trava (Fix 01-04) olhava para `sourceAmmo` — só para `magazine`. `AmmoItemClass.LocalizedShortName()`/`Id` já são usados normalmente no restante do arquivo; a munição é tratada como um recurso de segunda classe na lógica de trava, apesar de ser tão "em uso" quanto o carregador durante o Load.

## Mudanças aplicadas

Reaproveitado 100% da infraestrutura já existente (Fix 01/03/04), sem nenhum arquivo novo — a munição-fonte passa pelas MESMAS três camadas que o carregador, usando o MESMO token de desempate (perder em qualquer um dos dois recursos cancela a sessão inteira, já que são a mesma operação de Load):

| Arquivo | Mudança |
|---|---|
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs` | `LoadMagazine`: pré-checagem `RemoteItemLockRegistry.TryGetLocker(sourceAmmo.Id, ...)` adicionada (rejeita se outro jogador já estiver usando essa munição); `BroadcastItemLock` chamado também pra `sourceAmmo.Id` (lock/unlock), usando o mesmo `myToken`. `QuickLoadMagazine`: `LocalLockAttemptTracker.Register`/`Unregister` e `NativeItemLockBridge.Lock`/`Unlock` chamados também pra `sourceAmmo.Id`, no mesmo `finally` que já protege o carregador. |

**Escopo deliberadamente limitado ao Load.** O `UnloadMagazine` não precisa do equivalente: o "destino" da munição desencaixada é sempre o inventário PESSOAL de quem descarrega (`QuickFindAppropriatePlace` busca em `_inventoryController.Inventory.Equipment`) — nunca um recurso compartilhado que outro jogador possa alcançar. O "carregador sendo descarregado" já está protegido desde o Fix 04.

## Limitações conhecidas (não endereçadas, TODO confirmar)

- **Dois jogadores carregando magazines DIFERENTES a partir da MESMA pilha de munição, ao mesmo tempo:** teoricamente similar ao cenário original do Fix 01 (dois Unloads simultâneos), mas não confirmado nem reproduzido — `MagazineItemClass.ApplyWithoutRestrictions` é chamado diretamente pelo loop do `CustomAmmoLoader`, e não está confirmado se esse caminho de baixo nível passa por `CheckItemAction` (que agora veria a trava) ou se opera sem essa validação. Se confirmado como um problema real num teste futuro, a mesma infraestrutura deste fix já cobre o cenário (a trava na munição já existe) — só precisaria confirmar que o caminho de aplicação realmente a consulta.
- **Carregador E munição-fonte no MESMO corpo, mas o jogador pega o CARREGADOR em vez da munição:** já coberto pelo Fix 04 (trava no carregador), não é um gap novo.

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila via `/compile-mod` sem erros (`Fika.Core.dll` v2.3.31, build local)
- [ ] **In-raid (cenário exato reportado):** A carrega um carregador vazio com munição solta de um corpo compartilhado; B tenta pegar essa munição no meio da operação — confirmar que B é rejeitado (mensagem de "em uso") em vez de conseguir mover a munição.
- [ ] **In-raid:** confirmar que A não é afetado (carrega normalmente, sem delay) e que a munição libera corretamente pra B assim que A termina.
- [ ] **alt-F4 / morte / MIA:** A desconecta no meio do carregamento — confirmar que a munição libera pra B em no máximo ~20s (mesma expiração do Fix 04).
- [ ] Memória do mod atualizada (`/update-memory`).

## Conformidade com skills (auto-checklist, pontos relevantes)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 (AP-01) | Lifecycle de raid / estado entre raids | N/A, risco aceito | Mesma infraestrutura e mesmo risco já aceitos nos Fixes 01/04 — nenhum mecanismo novo, só uma segunda chave (`sourceAmmo.Id`) passando pelas mesmas três camadas existentes. |
| 2 (AP-02) | Filtro MainPlayer/Fika | ✅ | Mesmo escopo dos fixes anteriores — sem mudança de filtro. |
| 3 (AP-03) | Alvos virtuais/overrides auditados | ✅ | Nenhum patch novo — só chamadas adicionais aos mesmos métodos já auditados nos Fixes 01/03/04. |
| 9 (AP-09) | Patch-point reconfirmado | ✅ | Nenhuma citação nova ao Assembly — reuso direto da infraestrutura já confirmada. |
| 11 (AP-11) | Pacote FIKA próprio | ✅ | Nenhuma mudança no formato do pacote — só mais chamadas de `BroadcastItemLock` com o mesmo `ItemLockNotifyPacket` já existente. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-12 | Fix criado e implementado a partir de relato do usuário durante a validação do Fix 04. Compilado `Fika.Core.dll` v2.3.31 (0 erros, build local). Validação in-game pendente. |
