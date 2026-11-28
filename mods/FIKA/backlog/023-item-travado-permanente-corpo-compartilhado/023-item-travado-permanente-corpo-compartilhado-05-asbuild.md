# 023 — Item travado permanentemente num corpo compartilhado entre jogadores · As-Built

**Mod:** FIKA
**Spec funcional:** [023-item-travado-permanente-corpo-compartilhado-01-spec.md](023-item-travado-permanente-corpo-compartilhado-01-spec.md)
**Spec técnica:** [023-item-travado-permanente-corpo-compartilhado-02-spec-tech.md](023-item-travado-permanente-corpo-compartilhado-02-spec-tech.md)
**Última review técnica:** [023-item-travado-permanente-corpo-compartilhado-03-spec-tech-review-01.md](023-item-travado-permanente-corpo-compartilhado-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-11

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/FIKA/modded/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/InventoryLockLifecyclePatch.cs` | Instrumentação de diagnóstico desta mesma sessão vira a correção real: `Prefix` em `TraderControllerClass.method_19` agora retorna `bool` e suprime um `Begin` duplicado (mesmo tipo de evento + mesma instância de item já pendente em `List_0`, com guarda contra `args.Item == null`), tornando o registro idempotente por (tipo, item). Logs `[INVESTIGAÇÃO-UNLOAD]` mantidos. |
| MODIFICADO | `mods/FIKA/modded/Fika-Plugin/Fika.Core/FikaPlugin.cs` | Bump `FikaVersion`: `2.3.24` → `2.3.25`. |
| MODIFICADO | `mods/FIKA/modded/Fika-Plugin/Fika.Core/Fika.Core.csproj` | `<Version>` sincronizada: `2.3.24` → `2.3.25`. |

## PA-NN-MM resolvidos durante o build

N/A — os 8 achados da review técnica (`PA-01-01` a `PA-01-08`) foram todos resolvidos diretamente na spec técnica (citações de linha corrigidas + guarda `args.Item != null` adicionada ao stub) **antes** deste `/code-mod` rodar, não durante a implementação em si. O código escrito já nasceu refletindo o stub pós-review. Ver [03-spec-tech-review-01.md](023-item-travado-permanente-corpo-compartilhado-03-spec-tech-review-01.md).

## Mudanças posteriores

### Fix 01 (2026-10-11) — ver [023-item-travado-permanente-corpo-compartilhado-06-fix-01.md](023-item-travado-permanente-corpo-compartilhado-06-fix-01.md)

Validação in-game do fix original revelou um problema novo: dois jogadores conseguiam descarregar o mesmo carregador simultaneamente (a trava corrigida só cobre a duplicação de `Begin`, não concorrência real entre jogadores — nunca existiu, nem no jogo nem no FIKA). Implementado aviso otimista via rede (novo subpacote `ItemLockNotifyPacket`), registro local `RemoteItemLockRegistry` com expiração automática (20s), e gate em `BaseInventoryController.UnloadMagazine` antes de iniciar qualquer descarregamento. `Fika.Core.dll` v2.3.26.

### Fix 02 (2026-10-12) — ver [023-item-travado-permanente-corpo-compartilhado-06-fix-02.md](023-item-travado-permanente-corpo-compartilhado-06-fix-02.md)

Validação do Fix 01 (Unload) confirmou sucesso, mas revelou que `LoadMagazine` nunca recebeu a mesma proteção — dois jogadores carregando o mesmo carregador ao mesmo tempo causaram rejeição do host (confirmado em log real) e, mais grave, um travamento PERMANENTE e GLOBAL (nenhuma interação de load/unload em nenhum carregador) por `Interface19_0` (`Player.cs:853`) nunca voltar a `null` quando `Interface19_0.Start()` lançava exceção. Corrigido: `LoadMagazine` ganhou o mesmo gate de rede do Fix 01; `QuickLoadMagazine`/`QuickUnloadMagazine` ganharam `try/finally` garantindo reset de `Interface19_0`; `CustomAmmoLoader.Start()` ganhou `try/catch` liberando a trava nativa antes de relançar. `Fika.Core.dll` v2.3.28.

### Fix 03 (2026-10-12) — ver [023-item-travado-permanente-corpo-compartilhado-06-fix-03.md](023-item-travado-permanente-corpo-compartilhado-06-fix-03.md)

Proposta do usuário: fechar a janela residual do Fix 01/02 ("Opção 1", dois jogadores clicando no exato mesmo instante antes do aviso de rede chegar) sem pagar o custo de latência de uma decisão autoritativa via host. Implementado desempate determinístico: cada tentativa carrega um token aleatório (`ItemLockNotifyPacket.TieBreakToken`); quando os avisos se cruzam, os dois clientes comparam os tokens com a mesma regra ("menor vence") e chegam à mesma conclusão de forma independente, sem round-trip. Quem perde é cancelado reativamente (`CustomAmmoLoader`/`CustomAmmoUnloader.ForceLoss()`). Durante a implementação, identificado e corrigido um risco de `NullReferenceException` que a própria mudança introduziria em `CustomAmmoUnloader` (checagem de `_cts` sem null-safety). `Fika.Core.dll` v2.3.29.

### Fix 04 (2026-10-12) — ver [023-item-travado-permanente-corpo-compartilhado-06-fix-04.md](023-item-travado-permanente-corpo-compartilhado-06-fix-04.md)

Proposta do usuário: reaproveitar o mecanismo nativo de trava (`List_0`/`method_19`) pra bloquear automaticamente QUALQUER interação com o carregador compartilhado (mover no grid, pegar/lootar, carregar enquanto outro descarrega e vice-versa) enquanto outro jogador estiver usando — não só dentro dos nossos próprios métodos de Load/Unload. Implementado `NativeItemLockBridge` (acende/apaga a trava diretamente via `method_19`, sem efeitos colaterais de UI, com expiração própria de 20s pra nunca ficar presa pra sempre). Conectado tanto localmente (ao começar) quanto ao receber o aviso de rede do Fix 01. **Achado cross-mod:** `UIFixes/FikaActiveWeaponMagSwapPatch` suprimia incondicionalmente qualquer rejeição nativa pra carregadores, o que apagaria essa trava nova silenciosamente — usuário confirmou ser a versão ativa do repositório e aprovou estreitar a condição desse patch pra só cobrir seu cenário original (troca de carregador numa arma). `Fika.Core.dll` v2.3.30 + `Tyfon.UIFixes.dll` v5.3.30.

### Fix 05 (2026-10-12) — ver [023-item-travado-permanente-corpo-compartilhado-06-fix-05.md](023-item-travado-permanente-corpo-compartilhado-06-fix-05.md)

Validação in-game do Fix 04 (mover/pegar/carregar×descarregar cruzado, + regressão do UIFixes) confirmada funcionando pelo usuário. Durante o mesmo teste, reportado um caso novo: enquanto A carrega um carregador vazio com munição solta de um corpo compartilhado, B conseguia pegar essa MESMA munição pro próprio inventário no meio da operação — sem crash, mas o load continuava descontando do inventário de B. A trava do Fix 04 só protegia o carregador, nunca a munição-fonte sendo consumida. Estendidas as mesmas três camadas (gate `RemoteItemLockRegistry`, desempate `LocalLockAttemptTracker`, trava nativa `NativeItemLockBridge`) pra também cobrir `sourceAmmo.Id`, usando o MESMO token de desempate do carregador. Escopo limitado ao Load (Unload não precisa — o destino da munição descarregada é sempre o inventário pessoal de quem descarrega). `Fika.Core.dll` v2.3.31.

### Fix 06 (2026-10-18) — ver [023-item-travado-permanente-corpo-compartilhado-06-fix-06.md](023-item-travado-permanente-corpo-compartilhado-06-fix-06.md)

Análise de log pós-raid real (fork `modded-V4`, já com os Fixes 01-05 incorporados) revelou que os logs `[INVESTIGAÇÃO-UNLOAD]`, deixados sem gate "de propósito" desde o build inicial, dispararam 8.603 vezes numa única sessão — causa confirmada de stuttering perceptível em raid. Convertidos para um `ConfigEntry<bool> LogInventoryLockLifecycle` (F12, default `false`) em vez de removidos — o aviso `SEM CORRESPONDÊNCIA` (sintoma original deste item) ainda aparece ocasionalmente em raids reais, então a visibilidade foi preservada, só desligada por padrão. `Fika.Core.dll` v2.6.0 (fork `modded-V4`).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-11 | Build concluído via `/code-mod`. Arquivo de instrumentação `CheckItemActionDiagnosticsPatch.cs` (diagnóstico separado, não relacionado à correção em si) permanece intocado — decisão de manter/remover adiada para depois da validação in-game, conforme checklist §8 da spec técnica. Pendente: `/compile-mod`, `/code-review`, validação in-game (ver checklist §8 da spec técnica). |
| 2026-10-18 | Fix 06 aplicado no fork `modded-V4` — logs `[INVESTIGAÇÃO-UNLOAD]` convertidos de incondicionais para gated por `ConfigEntry` (default off). `Fika.Core` v2.6.0. Validação in-game pendente. |
