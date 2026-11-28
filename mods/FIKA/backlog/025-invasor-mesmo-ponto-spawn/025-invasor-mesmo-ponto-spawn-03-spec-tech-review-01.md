# 025 — Invasor sempre spawna no mesmo ponto do host · Review Técnica 01

**Mod:** FIKA
**Target:** `mods/FIKA/modded-V4/`
**Spec técnica:** [025-invasor-mesmo-ponto-spawn-02-spec-tech.md](025-invasor-mesmo-ponto-spawn-02-spec-tech.md)
**Criado:** 2026-10-14

> **Memória consultada:** `mods/FIKA/memory/sessions.md`, topo + Sessão 16. Nenhuma pendência 🔴.
>
> **Docs técnicos:** `docs/technical/spt-antipatterns.md` (AP-01/02/04/05/09 conferidos contra §9 da spec técnica).

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| [PA-01-01](#pa-01-01--c--erro-de-lógica--🟡-importante) | C | 🟡 | §7 afirma que reconexão nunca passa por `ReceiveSpawnPoint`/`SelectSpawnPoint` — incorreto | ✅ Resolvido 2026-10-14 |

---

## Pontos

### PA-01-01 · C — Erro de Lógica · 🟡 Importante

**§7 afirma que reconexão nunca passa por `ReceiveSpawnPoint`/`SelectSpawnPoint` — incorreto**

**Problema:** A spec técnica, §7 (Riscos e dependências), afirma: *"Reconexão (item 009) explicitamente fora de escopo... `ForceTeleport` não passa por `ReceiveSpawnPoint`/`SelectSpawnPoint` nenhuma vez."* Isso contradiz o próprio código lido nesta mesma sessão (pra escrever a spec técnica do item 026, §0 — `CoopGame.cs:343-489`):

```csharp
if (FikaBackendUtils.IsReconnect)
{
    await GetReconnectProfile(ProfileId);
}
...
var player = await CreateLocalPlayer()  // <- chama GameController.ReceiveSpawnPoint internamente (linha 479)
    ?? throw new NullReferenceException(...);
...
if (FikaBackendUtils.IsReconnect)
{
    await Reconnect();  // <- SÓ AQUI entra o reposicionamento real (ClearSnapshotterPacket)
    ...
}
```

`CreateLocalPlayer()` ([`CoopGame.cs:461-559`](../../modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs#L461-L559)) é chamado **sempre**, reconexão inclusa, e internamente chama `GameController.ReceiveSpawnPoint(Profile_0)` ([`CoopGame.cs:479`](../../modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs#L479)) — que é exatamente o método que decide `CheckSpawnTogether`/`SelectSpawnPoint` citado no restante desta spec técnica. A reconexão **passa**, sim, por esse caminho; só o reposicionamento final (`Reconnect()`, linha 376) roda **depois** e sobrescreve a posição escolhida.

**Por que importa:** A conclusão prática da spec (este item não precisa mexer em nada pra reconexão) continua correta, mas por um motivo **diferente** do que está escrito: não é que reconexão nunca toque `SelectSpawnPoint` — é que reconexão usa um objeto `RaidSettings` diferente do montado em `MainMenuUIScript.cs:362` (não afetado pelo patch desta spec), e mesmo que `SelectSpawnPoint` escolha um ponto qualquer pra ela, esse ponto é descartado segundos depois pelo `Reconnect()`. Deixar a afirmação errada como está pode levar um leitor futuro (ou o próprio `/code-mod`) a presumir, por exemplo, que não existe NENHUM uso de `SelectSpawnPoint` no caminho de reconexão — o que poderia levar a uma suposição errada numa manutenção futura do item 009 ou do item 026 (que já documentou corretamente esse mesmo trecho de código na sua própria spec técnica, §0, Descoberta 1 — as duas specs técnicas desta sessão ficam inconsistentes entre si sobre o mesmo fato).

**Sugestão:** Reescrever o bullet de §7 pra:

> **Reconexão (item 009) não é afetada por este patch, mas por um motivo mais preciso do que "nunca passa por `SelectSpawnPoint`":** reconexão TAMBÉM chama `CreateLocalPlayer()` → `ReceiveSpawnPoint` (`CoopGame.cs:343-489`, confirmado na spec técnica do item 026 §0), só que usa o `RaidSettings` já existente da sessão de raid em andamento — não o `RaidSettings` recém-montado em `MainMenuUIScript.cs:362` que esta spec modifica. Além disso, qualquer ponto escolhido por `SelectSpawnPoint` nesse momento é descartado logo depois pelo reposicionamento real de `Reconnect()` (`CoopGame.cs:425-453`, `ClearSnapshotterPacket` com a posição exata de onde o jogador caiu) — então mesmo que fosse afetado, não teria efeito visível.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Corrigido diretamente na spec técnica §7 (mesma sessão).

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-14 | Review técnica 01 criada via `/review-technical-spec` — 1 importante (PA-01-01, afirmação sobre reconexão contradiz código já lido na spec irmã do item 026) |
