# 023 — Fix 03 · Desempate determinístico sem round-trip pra fechar a janela residual do Fix 01/02

**Mod:** FIKA
**Item raiz:** [023-item-travado-permanente-corpo-compartilhado-01-spec.md](023-item-travado-permanente-corpo-compartilhado-01-spec.md)
**Asbuild:** [023-item-travado-permanente-corpo-compartilhado-05-asbuild.md](023-item-travado-permanente-corpo-compartilhado-05-asbuild.md)
**Criado:** 2026-10-12
**Disparado por:** O próprio Fix 01 já documentava a limitação ("Opção 1", aviso otimista sem round-trip, janela residual de dois cliques no exato mesmo instante). Usuário propôs uma forma de fechar essa janela sem pagar o custo de latência de uma decisão autoritativa via host: "e se a gente simplificasse colocando um verificador? assim que iniciar a ação de load/unload do pente, verifica se outro jogador também iniciou, descarta quem for o considerado mais atrasado ou sorteia um dos 2 para assumir e o outro recusar."

## Contexto

Os Fixes 01 e 02 implementam um aviso otimista: ao começar a usar um carregador compartilhado, o jogador transmite "estou usando" pela rede, e quem receber esse aviso rejeita uma tentativa própria no mesmo item. Isso cobre a maioria dos casos reais, mas não cobre o caso em que os DOIS jogadores começam antes do aviso do outro chegar — nesse instante, os dois passam pelo gate (`RemoteItemLockRegistry` ainda vazio pros dois) e começam a operação localmente. A proposta do usuário era resolver esse empate residual sem round-trip a um host autoritativo.

## Causa raiz (da janela residual, não de um bug — é uma limitação já documentada do Fix 01)

Latência de rede: entre o jogador A clicar e o aviso de rede chegar no jogador B (e vice-versa), existe uma janela de alguns `ms`–`dezenas de ms` em que nenhum dos dois sabe da ação do outro. Fechar essa janela por completo exigiria uma decisão autoritativa (round-trip ao host) — a "Opção 2" descartada no Fix 01 por causa do delay perceptível.

## Mudanças aplicadas

Implementado um desempate determinístico que os dois clientes calculam de forma independente, sem se comunicar além do aviso que já existia:

1. Cada tentativa de load/unload gera um token aleatório de 32 bits (`LocalLockAttemptTracker.GenerateToken()`, `Guid.NewGuid().GetHashCode()`).
2. O token é incluído no mesmo aviso de rede que o Fix 01 já manda (`ItemLockNotifyPacket.TieBreakToken`).
3. Quando o aviso do OUTRO jogador chega pro MESMO item, e eu também tenho uma tentativa local pendente nesse item, comparo os dois tokens com a MESMA regra em ambos os lados ("menor token vence") — os dois clientes chegam à mesma conclusão de forma independente, sem round-trip.
4. Quem perde tem a própria operação cancelada reativamente (`CustomAmmoLoader.ForceLoss()`/`CustomAmmoUnloader.ForceLoss()`), recebendo uma mensagem de rejeição limpa ("in use by another player") em vez de um resultado de "sucesso" incorreto (o cancelamento nativo via token sempre resolve como sucesso — corrigido fazendo `Start()` sobrescrever o resultado quando a perda foi forçada).

Token aleatório por tentativa (em vez de comparar o Id do jogador) foi escolhido de propósito pra evitar que o mesmo jogador sempre perca contra o outro em desempates futuros — ver troca de mensagens com o usuário nesta sessão.

| Arquivo | Mudança |
|---|---|
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/Main/Utils/LocalLockAttemptTracker.cs` | CRIADO — registro estático de tentativas locais pendentes (`itemId → (token, callback de cancelamento)`), com a lógica de comparação determinística. |
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ItemLockNotifyPacket.cs` | MODIFICADO — novo campo `TieBreakToken` (serializado com `writer.Put(uint)`/`reader.GetUInt()`); `Execute()` chama `LocalLockAttemptTracker.ResolveIncoming` quando `Locked == true`. |
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs` | MODIFICADO — `LoadMagazine`/`UnloadMagazine` geram o token e o passam pro broadcast; `QuickLoadMagazine`/`QuickUnloadMagazine` registram a tentativa local com o callback `ForceLoss`; `CustomAmmoLoader`/`CustomAmmoUnloader` ganharam `ForceLoss()` + override do resultado quando a perda foi forçada; `CustomAmmoUnloader` ganhou uma propriedade `IsCancelled` null-safe (mesmo padrão do `CustomAmmoLoader`) — **necessária** porque `ForceLoss()` pode zerar `_cts` externamente enquanto `DoUnloadLoopAsync` está em andamento, e a checagem anterior (`_cts.IsCancellationRequested` direto, sem `?.`) lançaria `NullReferenceException` na iteração seguinte. |

## Limitações conhecidas (aceitas conscientemente)

- **Colisão exata de token (astronomicamente rara, ~1 em 4 bilhões):** se os dois tokens forem idênticos, nenhum lado se considera perdedor — mesmo comportamento de hoje (ambos continuam), não é uma regressão.
- **`_instantLoad` e o caminho nativo (`base.LoadMagazine`/`base.UnloadMagazine`) não têm o cancelamento reativo:** só o caminho `_fastLoad` (`QuickLoadMagazine`/`QuickUnloadMagazine`, que usa `Interface19_0`/`CustomAmmoLoader`/`CustomAmmoUnloader`) tem um objeto cancelável pra registrar. `_instantLoad` é uma operação atômica (sem janela de tempo pra cancelar no meio) e o caminho nativo não expõe nenhum gancho nosso — mesma proteção de hoje (só o gate pré-checagem, sem desempate reativo) continua valendo nesses dois casos.

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila via `/compile-mod` sem erros (`Fika.Core.dll` v2.3.29, build local)
- [ ] **In-raid:** dois jogadores clicam pra carregar/descarregar o MESMO carregador o mais simultaneamente possível (ex.: contagem regressiva por voz) — confirmar que exatamente um prossegue e o outro recebe a rejeição, em vez de os dois continuarem ou os dois serem cancelados.
- [ ] **In-raid:** repetir o teste várias vezes com os mesmos dois jogadores — confirmar que o "perdedor" varia entre as tentativas (token aleatório, não sempre o mesmo jogador).
- [ ] **Fika/multiplayer:** jogador que vence o desempate não percebe nenhuma diferença (sem delay, sem travamento); jogador que perde vê a mensagem de rejeição imediatamente, não um erro genérico.
- [ ] **raid1 → exit → raid2:** sem estado vazado — `LocalLockAttemptTracker` só guarda tentativas ATIVAS (removidas no `finally` de `QuickLoadMagazine`/`QuickUnloadMagazine`); nada sobrevive ao fim da operação, muito menos ao fim da raid.
- [ ] **alt-F4 / morte / MIA:** se o jogador que está no meio de uma tentativa local desconectar, confirmar que isso não deixa uma entrada presa em `LocalLockAttemptTracker` capaz de nunca mais resolver um desempate futuro pro mesmo item (mitigado: a chave é `magazine.Id`, e cada NOVA tentativa simplesmente sobrescreve a entrada anterior via `Register`, então mesmo uma entrada "esquecida" não bloqueia tentativas futuras — só fica inerte).
- [ ] Memória do mod atualizada (`/update-memory`) com a lição deste fix.

## Conformidade com skills (auto-checklist, pontos relevantes)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 (AP-01) | Lifecycle de raid / estado entre raids | ✅ | `LocalLockAttemptTracker` só guarda tentativas ativas, removidas no `finally` de `QuickLoadMagazine`/`QuickUnloadMagazine` (mesmo ciclo de vida de `Interface19_0`) — nenhum estado sobrevive à própria operação, muito menos entre raids. |
| 2 (AP-02) | Filtro MainPlayer/Fika | ✅ | Mesma herança de `ResolveFikaPlayer()`/escopo do Fix 01 — `_instantLoad`/`_fastLoad` só existem pro jogador humano local. |
| 3 (AP-03) | Alvos virtuais/overrides auditados | ✅ | Nenhum patch Harmony neste fix — tudo em código próprio do mod. |
| 4 (AP-04) | Mutação de estado via API canônica | ✅ | `ForceLoss()` reusa o mesmo `Proceed(false)` que já existia pra qualquer outra rejeição — nenhum caminho de mutação novo introduzido. |
| 7 (AP-07) | Reentrância | ✅ | `ForceLoss()` não re-invoca nenhum método patcheado por Harmony; roda inteiramente dentro do próprio código do mod. |
| 8 (AP-08) | Estado stale em troca de contexto | ✅ | O próprio mecanismo deste fix é uma correção dessa classe (cancelamento reativo baseado no estado ATUAL recebido via rede, não num cache desatualizado). |
| 9 (AP-09) | Patch-point reconfirmado | ✅ | Nenhuma citação nova ao Assembly nativo neste fix — toda a mudança é em código do mod já existente (Fix 01/02). |
| 11 (AP-11) | Pacote FIKA próprio | ✅ | `ItemLockNotifyPacket` ganhou um campo novo (`TieBreakToken`, `uint`) — serializado com `Put`/`GetUInt` (não precisa de envelope de comprimento adicional, campo de tamanho fixo); reset explícito em `Dispose()`; sem mudança de registro/airbag/threading (reuso total do que o Fix 01 já fez certo). |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-12 | Fix criado e implementado a partir de proposta do usuário (desempate determinístico sem round-trip). Compilado `Fika.Core.dll` v2.3.29 (0 erros, build local). Durante a implementação, identificado e corrigido um risco de `NullReferenceException` em `CustomAmmoUnloader` que a própria mudança introduziria (checagem de `_cts` sem null-safety) — corrigido antes de compilar, não depois. Validação in-game pendente. |
