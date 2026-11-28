# 023 — Fix 02 · Carregar munição no mesmo carregador ao mesmo tempo travava permanentemente TODAS as interações

**Mod:** FIKA
**Item raiz:** [023-item-travado-permanente-corpo-compartilhado-01-spec.md](023-item-travado-permanente-corpo-compartilhado-01-spec.md)
**Asbuild:** [023-item-travado-permanente-corpo-compartilhado-05-asbuild.md](023-item-travado-permanente-corpo-compartilhado-05-asbuild.md)
**Criado:** 2026-10-12
**Disparado por:** Feedback in-raid do usuário, validando o Fix 01 (descarregar/`UnloadMagazine`): descarregar funcionou como esperado (segundo jogador viu a trava e ela liberou corretamente ao terminar). Mas carregar munição bala a bala (`LoadMagazine`) nunca recebeu a mesma proteção — os dois jogadores conseguiram carregar o mesmo carregador ao mesmo tempo, e no final o usuário ficou **permanentemente** incapaz de descarregar QUALQUER carregador, "como se o comando de encher nunca terminasse".

## Contexto

Usuário reportou: "para descarregar munição deu certo... no entanto não aplicamos a mesma lógica para load do pente... ao tentar enxer o pente munição por munição, ficou disponível pro meu amigo fazer o mesmo ao mesmo tempo e no final causou bug onde eu não conseguia mais descarregar nenhum pente, como se meu comando de enxer nunca terminasse, ficou preso nesse estado bloqueando novas interações." O log do próprio usuário foi perdido (reiniciou o jogo sem querer antes de copiar), mas o log do amigo capturou o sintoma colateral.

## Causa raiz

Duas causas distintas, confirmadas por evidência real (log) e por leitura direta do código (nativo + mod):

### 1. `LoadMagazine` nunca teve a proteção de concorrência entre jogadores (mesmo gap do Fix 01)

Confirmado em log real do amigo (`LogOutput (24).log`, linhas ~45507-45555): dois jogadores carregando o mesmo carregador (`mag_stanag_hk_416_steel_maritime_556x45_30`, id `6acc634e636f600634b1a158`) quase ao mesmo tempo — o host rejeitou a segunda operação:

```
[Error : Fika.Core] [ReceiveStatusFromServer]: ... Client operation rejected by server: 33 - OperationType: GClass3513, ...
InternalOperation: OperationType: TransferOperationClass, ...
Item: patron_556x45_M856A1 ... ID: 6acc62cf0825ec5b1000000c, Stack: 15
TargetItem: ... ID: 6acc62cf0825ec5b1000000d, Stack: 15
Reason: Could not find item with id: 6acc62cf0825ec5b1000000c
```

A munição já tinha sido consumida pela operação do outro jogador quando o host processou a segunda — exatamente a mesma classe de corrida que o Fix 01 resolveu pro `UnloadMagazine`, nunca replicada pro `LoadMagazine`.

### 2. `Interface19_0` nunca-resetado em caso de exceção — explica o travamento PERMANENTE e GLOBAL (não só do carregador em questão)

Esta é a causa do sintoma mais grave relatado ("não conseguia mais descarregar NENHUM pente" — qualquer carregador, não só o que estava sendo carregado):

- `Player.cs:1293-1297` (nativo, `method_30()`): `await TasksExtensions.WaitUntil(() => Interface19_0 == null);` — **toda** chamada de `LoadMagazine`/`UnloadMagazine` (nossa ou nativa) espera `Interface19_0` voltar a `null` antes de prosseguir. `Interface19_0` ([`Player.cs:853`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L853)) é um campo **por controller** (não por item) — se ele ficar presto não-nulo, **nenhuma** interação de load/unload nesse controller (qualquer carregador) libera nunca mais.
- `QuickLoadMagazine` (`BaseInventoryController.cs`, antes deste fix): `Interface19_0 = new CustomAmmoLoader(...); var executionResult = await Interface19_0.Start(); Interface19_0 = null;` — **sem try/finally**. Se `Interface19_0.Start()` lançar uma exceção (ex.: `CustomAmmoLoader.DoLoadLoopAsync` opera sobre `_sourceAmmo`/`_magazine` que o OUTRO jogador acabou de invalidar/mover — exatamente o cenário confirmado na causa raiz 1), a linha `Interface19_0 = null;` nunca executa. `Interface19_0` fica preso não-nulo pra sempre → `method_30()` nunca mais libera NADA nesse controller.
- **O mesmo bug existe no código nativo** (`Player.cs:1270-1273` e `:1287-1290`, dentro de `LoadMagazine`/`UnloadMagazine` nativos — `Interface19_0 = ...; ... = await Interface19_0.Start(); Interface19_0 = null;`, também sem try/finally). Não é uma regressão introduzida pelo FIKA — é uma fragilidade **latente** do jogo original, que nunca se manifesta em singleplayer (não existe um segundo ator pra invalidar o item no meio da operação) e só fica exposta pelo cenário multiplayer do FIKA. **Fora de escopo deste fix:** patchear esse caminho nativo via Harmony não é trivial (método `async Task<IResult>` — um Postfix não veria o estado final de forma confiável, mesma limitação documentada na spec técnica do item 024 §1.4) e o caminho nativo só é exercido quando nem `InstantLoad` nem `FastLoad` estão habilitados nas configs do mod — minoria dos casos práticos. Registrado como risco residual conhecido, não endereçado aqui.
- `CustomAmmoLoader.Start()` (antes deste fix) também não tinha nenhuma proteção contra exceção: se `DoLoadLoopAsync()` lançasse, o `Begin` já levantado via `RaiseEvents` nunca ganhava o `Succeed`/`Failed` correspondente — a MESMA classe de trava órfã que o item 023 original corrigiu pro `method_19`/`List_0`, agora pelo lado do Load, mas por uma via diferente (exceção não tratada, não duplicação de `Begin`).

## Mudanças aplicadas

| Arquivo | Mudança |
|---|---|
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs` | `LoadMagazine` convertido pra `async` e envolvido com o MESMO gate `RemoteItemLockRegistry`/`BroadcastItemLock` do `UnloadMagazine` (Fix 01) — rejeita com `FailedResult` se outro jogador já estiver carregando o mesmo carregador, e sempre libera o aviso de rede no `finally`. `QuickLoadMagazine` e `QuickUnloadMagazine` ganharam `try/finally` garantindo `Interface19_0 = null` mesmo se `Start()` lançar — a correção que resolve o travamento permanente/global. `CustomAmmoLoader.Start()` ganhou `try/catch` chamando `Proceed(false)` antes de relançar a exceção, garantindo que a trava nativa (`List_0`/`method_19`) também seja liberada no caminho de exceção. |

Nenhum arquivo novo foi criado — reuso total da infraestrutura do Fix 01 (`RemoteItemLockRegistry`, `ItemLockNotifyPacket`, `ResolveFikaPlayer`, `BroadcastItemLock`), sem nenhuma mudança nela.

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila via `/compile-mod` sem erros (`Fika.Core.dll` v2.3.28, build local)
- [ ] **In-raid:** dois jogadores tentam carregar o mesmo carregador ao mesmo tempo — confirmar que o segundo recebe a mensagem de rejeição (igual já acontece no Unload) em vez de conseguir carregar simultaneamente. **Pendente — in-game.**
- [ ] **In-raid (regressão específica):** reproduzir o cenário exato que travou antes (dois jogadores carregando o mesmo carregador quase ao mesmo tempo) e confirmar que, mesmo se uma operação falhar, NENHUM dos dois jogadores perde a capacidade de interagir com outros carregadores depois. **Este é o teste mais importante — valida a causa raiz 2.**
- [ ] **Fika/multiplayer:** jogador que começou primeiro não é afetado (sem delay perceptível, sem rejeição da própria ação); aviso de liberação chega corretamente quando ele termina.
- [ ] **raid1 → exit → raid2:** sem estado vazado — mesma análise do Fix 01 (chave é `magazine.Id`, globalmente único).
- [ ] **alt-F4 / morte / MIA:** se o jogador que travou o carregador desconectar/morrer/ficar MIA no meio do load, confirmar que o outro consegue usar o item depois de, no máximo, ~20s (expiração automática do `RemoteItemLockRegistry`).
- [ ] Memória do mod atualizada (`/update-memory`) com a lição deste fix.

## Conformidade com skills (auto-checklist, pontos relevantes)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 (AP-01) | Lifecycle de raid / estado entre raids | N/A, risco aceito | Reuso do `RemoteItemLockRegistry` do Fix 01 (mesma justificativa — chave globalmente única, expiração automática). Nenhum estado novo introduzido por este fix. |
| 2 (AP-02) | Filtro MainPlayer/Fika | ✅ | Reuso de `ResolveFikaPlayer()` já existente (Fix 01) — mesma exclusão de `BotInventoryController`. |
| 3 (AP-03) | Alvos virtuais/overrides auditados | ✅ | Nenhum patch Harmony novo neste fix — mudanças são 100% em código próprio do mod (`LoadMagazine`/`QuickLoadMagazine`/`QuickUnloadMagazine`/`CustomAmmoLoader.Start`, todos já overrides/métodos existentes editados diretamente). |
| 7 (AP-07) | Reentrância | N/A | Sem patch Harmony; `throw;` dentro do `catch` do `CustomAmmoLoader.Start()` repropaga pro chamador normalmente, sem re-invocar nenhum método patcheado. |
| 9 (AP-09) | Patch-point reconfirmado no `.cs` do dump | ✅ | `Player.cs:853` (`Interface19_0`), `:1270-1273`/`:1287-1290` (native Load/UnloadMagazine sem try/finally), `:1293-1297` (`method_30`, `WaitUntil(() => Interface19_0 == null)`) confirmados por leitura direta nesta sessão. |
| 11 (AP-11) | Pacote FIKA próprio | ✅ | Reuso total de `ItemLockNotifyPacket`/`RemoteItemLockRegistry` do Fix 01 — nenhuma mudança no pacote ou no registro. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-12 | Fix criado e implementado — causa raiz confirmada via log real (amigo do usuário) + leitura direta do código nativo e do mod (sem precisar do log do próprio usuário, perdido no reinício acidental). Compilado `Fika.Core.dll` v2.3.28 (0 erros, build local). Validação in-game pendente. |
