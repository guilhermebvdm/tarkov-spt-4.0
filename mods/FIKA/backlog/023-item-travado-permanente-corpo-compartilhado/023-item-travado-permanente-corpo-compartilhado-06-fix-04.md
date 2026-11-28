# 023 — Fix 04 · Trava nativa compartilhada: bloqueia mover/pegar/carregar/descarregar via CheckItemAction

**Mod:** FIKA (+ ajuste cross-mod em UIFixes)
**Item raiz:** [023-item-travado-permanente-corpo-compartilhado-01-spec.md](023-item-travado-permanente-corpo-compartilhado-01-spec.md)
**Asbuild:** [023-item-travado-permanente-corpo-compartilhado-05-asbuild.md](023-item-travado-permanente-corpo-compartilhado-05-asbuild.md)
**Criado:** 2026-10-12
**Disparado por:** Pergunta do usuário: "sabe aquele 'bloqueio' que ficava permanente que eu reclamei antes? [...] tem como usarmos ele para bloquear o carregador quando outro jogador estiver interagindo nele? isso evitaria [...] mover de lugar no grid, [...] enxer enquanto outro esvazia, [...] esvaziar enquanto outro enxe, [...] pegar (lootar) enquanto descarregava [...] mas não pode ficar bloqueado para sempre como acontecia antes."

## Contexto

Os Fixes 01-03 cobrem concorrência especificamente dentro dos NOSSOS métodos (`LoadMagazine`/`UnloadMagazine`) — eles não protegem contra um jogador MOVER o carregador no grid, ou PEGAR/lootar ele, enquanto o outro está carregando/descarregando. O usuário perguntou se o mecanismo nativo de trava (`List_0`/`TraderControllerClass.method_19`, o mesmo cuja duplicação órfã o item 023 original corrigiu) poderia ser reaproveitado pra bloquear TODAS essas ações de uma vez, já que é esse mesmo mecanismo que o motor consulta antes de qualquer interação — não só load/unload.

## Investigação

Confirmado por leitura do Assembly que a ideia é viável, com uma ressalva real:

- `Item.CheckAction(ItemAddress location)` ([Item.cs:638-665](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Item.cs#L638)) é o gate universal: sempre chama `GClass3113.GetOwner(Parent).CheckItemAction(this, location)` — e, se o destino for um dono diferente, TAMBÉM checa o dono de destino. Esse é o ponto de validação usado genericamente antes de qualquer ação (mover, pegar, mesclar), não algo específico de load/unload.
- `TraderControllerClass.method_19` ([TraderControllerClass.cs:1822](../../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L1822)) é **público** e pode ser chamado diretamente (sem passar pelos wrappers `RaiseLoadMagazineEvent`/`RaiseUnloadMagazineEvent`, que também notificam assinantes de UI via `SafeOnLoadMagazineInvoke`/`SafeOnUnloadMagazineInvoke` — efeitos colaterais que não queremos aqui). Chamar `method_19` puro só faz a contabilidade de `List_0`, sem nenhum efeito visual.
- `GEventArgs7`/`GEventArgs8` (eventos de load/unload) têm `.Item` = a MUNIÇÃO (não o carregador) — `List_0` hoje só protege o carregador de forma TRANSITIVA (via a iteração de item composto do `CheckItemAction`, já documentada no item 023 original), e só durante a janela curtíssima de cada bala. Pra proteger o carregador inteiro pela sessão inteira, construímos um `GEventArgs7` com `.Item = magazine` diretamente.
- **Risco real encontrado:** [`UIFixes/modded/src/Patches/SwapPatches.cs:891-924`](../../../UIFixes/modded/src/Patches/SwapPatches.cs#L891) (`FikaActiveWeaponMagSwapPatch`, confirmado como a versão ATIVA/modificada deste repositório, não uma versão upstream) faz Postfix em `CheckItemAction` e apagava **qualquer** `GClass1561` ("is currently being modified") sempre que `item is MagazineItemClass` — sem exigir nenhuma arma envolvida. Isso faria nossa trava nova ser **silenciosamente ignorada** especificamente pra carregadores (o exato cenário que queríamos proteger). O patch foi criado pra um problema diferente (troca de carregador numa arma na mão, confirmado pelo comentário original e pelas outras duas condições que JÁ exigiam uma `Weapon` envolvida).

## Mudanças aplicadas

### FIKA (`mods/FIKA/modded/`)

| Arquivo | Mudança |
|---|---|
| `Main/Utils/NativeItemLockBridge.cs` | CRIADO — acende/apaga a trava nativa (`method_19` chamado diretamente) pro carregador INTEIRO, na cópia local do dono. Expiração preguiçosa reusando `RemoteItemLockRegistry.ExpirySeconds` (20s) — necessária porque, diferente da trava por bala (que nasce/morre com uma operação real replicada), esta não tem nenhuma garantia nativa de liberação se o outro lado desconectar/crashar sem avisar. |
| `Main/Utils/RemoteItemLockRegistry.cs` | MODIFICADO — `ExpirySeconds` de `private` pra `public const`, pra `NativeItemLockBridge` reusar a mesma janela sem duplicar o número mágico. |
| `Networking/Packets/Generic/SubPackets/ItemLockNotifyPacket.cs` | MODIFICADO — `Execute()` agora também chama `NativeItemLockBridge.Lock`/`Unlock` ao receber `Locked == true`/`false`, acendendo a trava na cópia LOCAL de quem recebe o aviso (não só guardando o nickname no registro próprio, como já fazia desde o Fix 01). |
| `Main/BaseClasses/BaseInventoryController.cs` | MODIFICADO — `QuickLoadMagazine`/`QuickUnloadMagazine` chamam `NativeItemLockBridge.Lock` ao criar o `Interface19_0` e `NativeItemLockBridge.Unlock` no mesmo `finally` que já faz o reset do Fix 02 — garante liberação em QUALQUER caminho de saída (sucesso, falha, exceção, perda de desempate do Fix 03). |

### UIFixes (`mods/UIFixes/modded/`) — ajuste cross-mod

| Arquivo | Mudança |
|---|---|
| `src/Patches/SwapPatches.cs` | MODIFICADO — `FikaActiveWeaponMagSwapPatch.Postfix`: removida a cláusula isolada `item is MagazineItemClass` da condição de supressão. Mantidas as duas cláusulas que já exigiam uma `Weapon` envolvida (cenário original do patch — troca de carregador numa arma). Carregadores fora desse cenário (ex.: dentro de um corpo/contêiner) deixam de ter o `GClass1561` apagado incondicionalmente. |

## Limitações conhecidas (aceitas conscientemente)

- **Expiração preguiçosa, não um timer ativo:** `NativeItemLockBridge` só varre travas expiradas quando outra trava é acendida/apagada em QUALQUER item — mesmo padrão do `RemoteItemLockRegistry` desde o Fix 01 (risco já aceito, PA-01-05 do item 003). Numa raid onde ninguém mais interage com NENHUM carregador compartilhado depois de um desconexão no meio de uma ação, a trava nativa (e o registro) ficam inertes até a varredura seguinte — não há ação prática disso ser perceptível (ninguém está tentando usar aquele item mesmo).
- **UIFixes narrowing é uma mudança cross-mod:** não é um mod "nosso" originalmente, mas está no repositório e foi identificado como ativo/modificado por este projeto. A mudança é mínima e cirúrgica (remove uma cláusula isolada, preserva as outras duas inalteradas) — risco de reintroduzir o bug original do patch (troca de carregador numa arma) é baixo, já que essa lógica continua intocada.
- **Mesma trava, não round-trip:** a trava nativa é sincronizada via o MESMO aviso otimista do Fix 01 (sem round-trip ao host) — herda a mesma janela residual que o Fix 03 já reduz (mas não zera) via desempate.

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila via `/compile-mod` sem erros (`Fika.Core.dll` v2.3.30 + `Tyfon.UIFixes.dll` v5.3.30, build local)
- [ ] **In-raid:** enquanto A carrega/descarrega um carregador compartilhado, B tenta MOVER esse carregador de posição no grid — confirmar que é rejeitado (mensagem nativa de "em uso") e volta a funcionar normalmente quando A termina.
- [ ] **In-raid:** enquanto A carrega/descarrega, B tenta PEGAR (lootar pro próprio inventário) o mesmo carregador — confirmar rejeição e liberação normal depois.
- [ ] **In-raid:** A carrega enquanto B tenta descarregar o MESMO carregador (e vice-versa) — confirmar que só um prossegue.
- [ ] **In-raid (regressão do UIFixes):** trocar um carregador numa arma segurada na mão (cenário original do `FikaActiveWeaponMagSwapPatch`) continua funcionando sem travar/rejeitar incorretamente.
- [ ] **alt-F4 / morte / MIA:** jogador que travou o carregador desconecta no meio — confirmar que o outro consegue usar o item depois de, no máximo, ~20s.
- [ ] Memória do mod atualizada (`/update-memory`) com a lição deste fix (incluindo o achado cross-mod do UIFixes).

## Conformidade com skills (auto-checklist, pontos relevantes)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 (AP-01) | Lifecycle de raid / estado entre raids | N/A, risco aceito | Mesmo padrão de risco já aceito pelo `RemoteItemLockRegistry` (Fix 01) — expiração preguiçosa de 20s, chave globalmente única (`magazine.Id`), nunca colide entre raids. |
| 2 (AP-02) | Filtro MainPlayer/Fika | ✅ | `NativeItemLockBridge` não distingue "meu player" de "outro player" por design — ele é chamado tanto localmente (minha própria ação) quanto reativamente (ao receber o aviso do outro), e ambos os casos devem acender a trava igualmente na cópia local de quem está chamando. |
| 3 (AP-03) | Alvos virtuais/overrides auditados | ✅ | `method_19` é um método concreto não-virtual em `TraderControllerClass` (mesmo alvo do fix original do item 023, já auditado — sem overrides). Nenhum patch Harmony novo neste fix (nem em FIKA nem no ajuste do UIFixes — a mudança no UIFixes é edição direta de um Postfix já existente, não um patch novo). |
| 4 (AP-04) | Mutação de estado via API canônica | ✅ | `method_19` É a API nativa de lock bookkeeping — não é um bypass, é o mesmo caminho que o próprio jogo usa, só acionado manualmente em vez de como efeito colateral de uma operação real. |
| 9 (AP-09) | Patch-point reconfirmado | ✅ | `Item.cs:638-665`, `TraderControllerClass.cs:1822` (method_19, já citado no item 023 original), `GEventArgs7`/`GEventArgs1` (construtores) confirmados por leitura direta nesta sessão. `UIFixes/SwapPatches.cs:891-924` confirmado como a versão ativa deste repositório (não suposição). |
| 11 (AP-11) | Pacote FIKA próprio | ✅ | Nenhum campo novo no pacote — reusa o `ItemLockNotifyPacket` do Fix 01/03 sem alterar o formato de serialização. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-12 | Fix criado e implementado a partir de proposta do usuário. Identificado e confirmado (antes de implementar, não depois) um conflito real com `UIFixes/FikaActiveWeaponMagSwapPatch` — usuário confirmou ser a versão ativa/modificada do repositório e aprovou o ajuste cross-mod. Compilado `Fika.Core.dll` v2.3.30 e `Tyfon.UIFixes.dll` v5.3.30 (0 erros, build local). Validação in-game pendente. |
