# 010 — Handshake de compatibilidade Fika trava cedo demais pra invasão de raid em andamento · Review Técnica 01

**Mod:** VisceralCombat
**Spec técnica revisada:** [010-handshake-fika-invasao-raid-02-spec-tech.md](010-handshake-fika-invasao-raid-02-spec-tech.md)
**Data:** 2026-09-25

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

**Memória consultada:** snapshot desatualizado (`mods/VisceralCombat/memory/sessions.md`, Sessão 14, 2026-09-20 — não reflete os itens 006-010 da janela de trabalho atual). **Pendências que afetam esta revisão:** `[P-7.3]` (pacotes próprios do mod sem envelope de comprimento/`TryGet*`/flag `Valid`) — relevante pro achado PA-01-01 abaixo. **Docs técnicos conferidos:** `spt-antipatterns.md` (sempre) — nenhuma contradição direta; a lição do próprio item 008 desta sessão ("não assumir que um evento/gancho existe sem confirmar") foi aplicada corretamente na escolha de estratégia da spec (§1, alternativa descartada).

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 2 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | A — Gap | 🟡 Importante | Comparação por CONTAGEM de ACKs permite falso-positivo quando um jogador confirmado sai e outro entra no lugar | ✅ Resolvido em 2026-09-25 |
| PA-01-02 | A — Gap | 🟢 Menor | Citação de `[P-7.3]` no check AP-11 não cobre `VisceralHandshakePacket` — mas o pacote tem a mesma característica | ✅ Resolvido em 2026-09-25 |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## Pontos

### PA-01-01 · A — Gap · 🟡 Importante

**Comparação por CONTAGEM de ACKs permite falso-positivo quando um jogador confirmado sai e outro entra no lugar**

**Problema:** O stub de §5 avalia `bool allConfirmed = acks >= expectedHumanCount;`, onde `acks = _handshakeAcks.Count` (um `HashSet<int>` que **nunca remove** NetIds, só acumula) e `expectedHumanCount` é recalculado ao vivo a cada rodada a partir de `CoopHandler.AmountOfHumans`. Isso cria um cenário real: 2 jogadores humanos além do host, 1 já confirmou (`_handshakeAcks` tem 1 entrada), o outro ainda não. Se o jogador que AINDA NÃO confirmou **sair** da raid e um **jogador diferente e novo** entrar no lugar dele (mesma contagem total, `expectedHumanCount` inalterado), a próxima rodada do loop calcula `acks=1 >= expectedHumanCount=1` → **confirma como `true`**, mesmo que o jogador atualmente presente nunca tenha mandado ACK nenhum — o `HashSet` ainda contém o NetId de alguém que já nem está mais na raid. A spec funcional (`010-handshake-fika-invasao-raid-01-spec.md`, critério "**Fika/multiplayer**") exige que a decisão reflita corretamente quem está de fato presente; esse cenário não está coberto pelos corner cases já escritos (o corner case existente fala de reconectar RAPIDAMENTE antes de qualquer decisão, não de uma troca de jogador DEPOIS de uma confirmação parcial já ter ocorrido).

**Por que importa:** Esse é exatamente o cenário que o handshake existe pra evitar — habilitar a sincronização de `LivingDismembermentPacket` pra um jogador que nunca confirmou ter o mod instalado, arriscando o mesmo tipo de dessincronia que a feature inteira foi desenhada pra prevenir. Diferente do resto da lógica (que já lida bem com jogador saindo ANTES de confirmar — a contagem cai e o `HashSet` não tem entrada dele, então nada quebra), este caso específico (troca líquida neutra na contagem) escapa da checagem por CONTAGEM.

**Sugestão:** Trocar a comparação por contagem por comparação de **conjunto** — checar se TODOS os `NetId`s atualmente presentes em `CoopHandler.HumanPlayers` (exceto o próprio host, via `CoopHandler.MyPlayer.NetId`, [CoopHandler.cs:38](../../../../mods/FIKA/modded-V2/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L38)) estão contidos em `_handshakeAcks`. Exemplo de substituição no stub de §5:
```csharp
var serverCoopHandler = Singleton<FikaServer>.Instantiated ? Singleton<FikaServer>.Instance?.CoopHandler : null;
bool allConfirmed = false;
if (serverCoopHandler != null && serverCoopHandler.MyPlayer != null)
{
	int hostNetId = serverCoopHandler.MyPlayer.NetId;
	allConfirmed = true;
	foreach (var human in serverCoopHandler.HumanPlayers)
	{
		if (human == null || human.NetId == hostNetId) continue;
		if (!_handshakeAcks.Contains(human.NetId)) { allConfirmed = false; break; }
	}
}
```
Isso elimina o falso-positivo: um NetId de alguém que já saiu simplesmente não aparece mais em `HumanPlayers`, então não é mais exigido; um NetId novo que nunca confirmou bloqueia `allConfirmed` corretamente, mesmo que a contagem total bata.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada — comparação por conjunto de NetIds (`CoopHandler.HumanPlayers`/`MyPlayer`) substitui a comparação por contagem em `010-handshake-fika-invasao-raid-02-spec-tech.md` §1, §2, §5, §6 e novo item de validação em §8.

---

### PA-01-02 · A — Gap · 🟢 Menor

**Citação de `[P-7.3]` no check AP-11 não cobre `VisceralHandshakePacket` — mas o pacote tem a mesma característica**

**Problema:** §9, check 11, justifica `N/A` citando `[P-7.3]` como já cobrindo o débito técnico de serialização crua. Conferido `[P-7.3]` na memória do mod: ela enumera explicitamente só `DismembermentPacket`, `LivingDismembermentPacket` e `RagdollSyncPacket` — não menciona `VisceralHandshakePacket`. Lido `VisceralHandshakePacket.cs` diretamente ([VisceralHandshakePacket.cs:25-35](../../../../mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes.Packets/VisceralHandshakePacket.cs#L25-L35)): confirmado que ele **também** usa `Put`/`Get*` crus, sem envelope de comprimento, sem `TryGet*`, sem flag `Valid` — exatamente o mesmo padrão dos outros 3, só que a pendência nunca listou esse 4º pacote (provavelmente porque `VisceralHandshakePacket` não existia ainda quando `[P-7.3]` foi registrada, ou foi um esquecimento).

**Por que importa:** Não é um erro que bloqueia esta spec (o pacote não está sendo criado nem modificado em estrutura por este item, só enviado com frequência diferente) — mas a citação como está pode levar um leitor futuro a pensar que `[P-7.3]` já contempla esse pacote quando na verdade não o lista, subestimando o escopo real daquele débito técnico quando ele for endereçado.

**Sugestão:** Ajustar a frase do check 11 em §9 pra deixar claro que `VisceralHandshakePacket` **também** tem essa característica mas não está listado em `[P-7.3]` — e, se o usuário concordar, atualizar a pendência `[P-7.3]` na memória do mod (`mods/VisceralCombat/memory/sessions.md`) pra incluir esse 4º pacote na próxima atualização de memória, evitando que ele seja esquecido quando esse item de auditoria/fix for endereçado no futuro.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada — check 11 (§9) atualizado esclarecendo que `VisceralHandshakePacket` tem o mesmo padrão mas não está listado em `[P-7.3]`. Atualização da própria pendência `[P-7.3]` na memória fica pro próximo `/update-memory` (fora do escopo de edição direta desta spec técnica).

## Histórico

| Data | Evento |
|---|---|
| 2026-09-25 | Review 01 criada — 0 bloqueadores, 1 importante, 1 menor |
| 2026-09-25 | Aplicação dos 2 achados via decisão do usuário ("Sim concordo") — IDs: PA-01-01, PA-01-02. Spec técnica atualizada. |
