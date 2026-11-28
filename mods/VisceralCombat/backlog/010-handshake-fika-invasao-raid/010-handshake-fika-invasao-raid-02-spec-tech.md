# 010 — Handshake de compatibilidade Fika trava cedo demais pra invasão de raid em andamento · Spec Técnica

**Mod:** VisceralCombat
**Spec funcional:** [010-handshake-fika-invasao-raid-01-spec.md](010-handshake-fika-invasao-raid-01-spec.md)
**Criado:** 2026-09-25

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT deve citar `arquivo.cs:linha`. Wiki SPT e fontes externas só como complemento.

## 1. Estratégia

**Nenhum ponto de patch Harmony novo.** Este item é uma reescrita de lógica interna do mod (`VisceralEntry.StartVisceralHandshake`/`EvaluateHandshakeAfterDelay`, [VisceralEntry.cs:391-430](../../../../mods/VisceralCombat/modded/VisceralCombat/VisceralCombat/VisceralEntry.cs#L391-L430)) — o mesmo mecanismo já existente, só trocando "avalia uma vez e trava" por "reavalia periodicamente até confirmar".

**Causa raiz confirmada:** `StartVisceralHandshake()` é chamado uma única vez por raid, a partir de `GameStartedPatch.Postfix` ([GameStartedPatch.cs:45-48](../../../../mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/GameStartedPatch.cs#L45-L48), gated por `!FikaBackendUtils.IsClient` — roda só no host). Ele lê `serverCoopHandler.AmountOfHumans` **uma vez**, nesse instante ([VisceralEntry.cs:408](../../../../mods/VisceralCombat/modded/VisceralCombat/VisceralCombat/VisceralEntry.cs#L408)), envia um ping (`VisceralHandshakePacket{IsRequest=true}`, broadcast pra todos os clientes conectados **naquele momento** via `Singleton<FikaServer>.Instance.SendData(...)`, [VisceralEntry.cs:410-411](../../../../mods/VisceralCombat/modded/VisceralCombat/VisceralCombat/VisceralEntry.cs#L410-L411)), espera 5 segundos fixos (`EvaluateHandshakeAfterDelay`, [VisceralEntry.cs:418-430](../../../../mods/VisceralCombat/modded/VisceralCombat/VisceralCombat/VisceralEntry.cs#L418-L430)) e trava o resultado em `AllPlayersHaveVisceralCombat` **pro resto da raid inteira**, sem nenhuma reavaliação posterior. Um jogador que se conecta depois desses 5 segundos (invasão de raid em andamento) nunca recebe esse ping específico (já foi enviado e não se repete) e nunca é contado.

**Confirmado do lado FIKA (`modded-V2`):** `CoopHandler.AmountOfHumans` ([CoopHandler.cs:54-60](../../../../mods/FIKA/modded-V2/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L54-L60)) é uma propriedade **viva** (`return HumanPlayers.Count;`, recalculada a cada leitura) — não é um valor congelado do lado do FIKA. `HumanPlayers.Add(otherPlayer)` ([CoopHandler.cs:496](../../../../mods/FIKA/modded-V2/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L496), dentro de `SpawnObservedPlayer`, [CoopHandler.cs:416](../../../../mods/FIKA/modded-V2/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L416)) roda tanto pra jogadores presentes desde o início quanto pra invasores — confirmando que a funcionalidade "Join In Progress" (item `010` do backlog do FIKA, 🟢 entregue) já suporta jogadores entrando a qualquer momento; o problema é inteiramente do lado do VisceralCombat, que só lê esse valor uma vez.

**Auditoria de escopo (pedido do usuário — "compatibilidade desse mod TODO"):** busca por `CoopHandler`/`AmountOfHumans` em todo `modded/` do VisceralCombat encontrou uso **exclusivamente** nesse mecanismo de handshake (`VisceralEntry.cs:87-88,368,406-429`) — nenhum outro ponto do mod depende de uma contagem de jogadores fixada no início da raid. O resto do mod reage a eventos ao vivo via Harmony (dispara pro método real sendo chamado, não importa quando o jogador/objeto foi criado), então não compartilha essa classe de bug. Escopo desta spec fica então restrito a este único mecanismo — não há necessidade de tocar em outros arquivos.

**Estratégia escolhida:** trocar a avaliação única (`EvaluateHandshakeAfterDelay`, dispara 1x e para) por um **loop periódico** (`HandshakeLoop`) que: (1) reenvia o ping, (2) espera, (3) relê `CoopHandler.HumanPlayers` **ao vivo** naquele instante, (4) checa se **cada** `NetId` humano atualmente presente (exceto o host) está contido nos ACKs já acumulados (`_handshakeAcks`, `HashSet<int>` — já deduplica por `NetId`, então reenviar o ping não conta ninguém em dobro), e (5) se confirmado, trava `AllPlayersHaveVisceralCombat = true` **de forma monotônica** (só pode ir de `false` pra `true` dentro da mesma raid, nunca o contrário) e para o loop; se não confirmado, tenta de novo depois de um intervalo. <!-- ref: PA-01-01 --> A comparação é por **conjunto de NetIds presentes**, não por contagem — uma comparação só por número permitiria um falso-positivo (jogador não-confirmado sai, outro jogador não-confirmado entra no lugar, contagem bate igual mesmo sem ninguém ter confirmado de fato); checar presença de cada NetId individualmente elimina esse caso. Isso satisfaz o corner case da spec funcional ("jogador que já tinha o mod confirmado não pode perder a mecânica retroativamente por causa de um invasor sem o mod") por construção — o invasor sem o mod nunca manda ACK, então seu `NetId` nunca aparece em `_handshakeAcks`, bloqueando `allConfirmed` enquanto ele estiver presente e não-confirmado; mas como a flag só é escrita quando `true` (nunca explicitamente voltada a `false` dentro do loop), um estado JÁ confirmado antes da chegada desse invasor nunca regride.

**Alternativa descartada:** patchear `CoopHandler.SpawnObservedPlayer` ([CoopHandler.cs:416](../../../../mods/FIKA/modded-V2/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L416)) pra detectar exatamente o instante de entrada de um novo jogador (abordagem "orientada a evento") — descartada porque é um método `private async ValueTask<ObservedPlayer>`; um Postfix Harmony num método `async` dispara quando o método retorna a `Task`/`ValueTask` (no primeiro `await`), não quando o trabalho realmente termina — well-known pitfall (mesma classe de erro desta sessão com `Player.OnControllerColliderHit`: não assumir que um gancho existe/dispara no momento certo sem confirmar). A checagem periódica não depende de nenhum detalhe interno do FIKA além de `AmountOfHumans` (propriedade pública, estável) — mais simples e mais robusta.

## 2. Pontos de patch

Nenhum ponto de patch Harmony novo ou modificado — reescrita de método interno do mod.

| Referência (mod/Fika) | Uso |
|---|---|
| [`VisceralEntry.cs:391-430`](../../../../mods/VisceralCombat/modded/VisceralCombat/VisceralCombat/VisceralEntry.cs#L391-L430) | Método a reescrever (`StartVisceralHandshake`/`EvaluateHandshakeAfterDelay`). |
| [`GameStartedPatch.cs:45-48`](../../../../mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Patches/GameStartedPatch.cs#L45-L48) | Ponto de chamada — 1x por raid, inalterado. |
| [`CoopHandler.cs:54-60`](../../../../mods/FIKA/modded-V2/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L54-L60) | `AmountOfHumans` — confirmado como propriedade viva do lado do FIKA, base da correção. |
| [`CoopHandler.cs:50`](../../../../mods/FIKA/modded-V2/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L50) | `HumanPlayers` (`List<FikaPlayer>`, getter público) — ref: PA-01-01, usado pra comparação por conjunto de NetIds em vez de contagem. |
| [`CoopHandler.cs:38`](../../../../mods/FIKA/modded-V2/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L38) | `MyPlayer` (`FikaPlayer`, getter público) — ref: PA-01-01, usado pra identificar e excluir o próprio host da checagem. |
| [`CoopHandler.cs:416,496`](../../../../mods/FIKA/modded-V2/Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs#L416) | `SpawnObservedPlayer`/`HumanPlayers.Add` — confirma que jogadores entrando depois (invasão) são adicionados à mesma lista que `AmountOfHumans`/`HumanPlayers` refletem. |

## 3. Novas propriedades F12 (BepInEx)

Nenhuma.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/VisceralCombat/VisceralCombat/VisceralEntry.cs` | MODIFICAR | `StartVisceralHandshake`/`EvaluateHandshakeAfterDelay` reescritos como loop periódico (`HandshakeLoop`); novo campo `_handshakeLoopCoroutine` pra permitir parar o loop anterior ao iniciar um novo (raid seguinte). |

## 5. Stubs de código

```csharp
// modded/VisceralCombat/VisceralCombat/VisceralEntry.cs — trecho substituído (linhas ~87-88, 391-430 atuais)

// ref: item 010 — intervalo entre a checagem inicial e a reavaliação, e entre tentativas
// subsequentes enquanto não confirmado. Loop pára assim que confirmar (ou fica rodando, barato,
// até o fim da raid se nunca confirmar — ver §7).
private const float HandshakeEvaluationDelay = 5f; // mesmo valor já usado hoje
private const float HandshakeRetryInterval = 10f; // ref: item 010 — novo, entre tentativas

private readonly HashSet<int> _handshakeAcks = new(); // inalterado — já dedupe por NetId
private Coroutine _handshakeLoopCoroutine; // ref: item 010 — permite parar o loop anterior

/// <summary>
/// Called by GameStartedPatch to begin the handshake.
/// In solo SPT (no FIKA server running) the flag is enabled immediately.
/// In FIKA, the host broadcasts a ping and re-evaluates periodically (ref: item 010 — antes
/// avaliava só uma vez aos 5s e travava o resultado; agora continua tentando até confirmar,
/// pra cobrir jogadores que entram depois da checagem inicial — invasão de raid em andamento).
/// </summary>
public void StartVisceralHandshake()
{
	_handshakeAcks.Clear();
	AllPlayersHaveVisceralCombat = false;

	// ref: item 010 — para o loop da raid anterior antes de iniciar um novo (mesmo padrão de
	// PlayerContactPushPatch.StartPeriodicCheck, item 008 fix 02 — evita 2 loops rodando juntos).
	if (_handshakeLoopCoroutine != null)
	{
		StopCoroutine(_handshakeLoopCoroutine);
		_handshakeLoopCoroutine = null;
	}

	bool fikaServerUp = Singleton<FikaServer>.Instantiated && Singleton<FikaServer>.Instance != null;
	if (!fikaServerUp)
	{
		// Solo SPT: always enable
		AllPlayersHaveVisceralCombat = true;
		QuickLogger.Log(ELogType.Log, "[VisceralCombat] Solo raid — LivingDismemberment enabled.");
		return;
	}

	_handshakeLoopCoroutine = StartCoroutine(HandshakeLoop());
}

private void BroadcastHandshakePing()
{
	VisceralHandshakePacket ping = new() { IsRequest = true, ResponderNetId = 0 };
	Singleton<FikaServer>.Instance.SendData<VisceralHandshakePacket>(ref ping, (DeliveryMethod)0, false);
}

private IEnumerator HandshakeLoop()
{
	while (!AllPlayersHaveVisceralCombat)
	{
		BroadcastHandshakePing();
		QuickLogger.Log(ELogType.Log, "[VisceralCombat] FIKA handshake (re)sent.");
		yield return new WaitForSeconds(HandshakeEvaluationDelay);

		// ref: item 010 — relê CoopHandler AO VIVO a cada rodada, em vez de usar um valor
		// capturado uma vez no início da raid (CoopHandler.cs:54-60 confirma que AmountOfHumans é
		// uma propriedade viva do lado do FIKA — o bug era só do nosso lado, não reler).
		var serverCoopHandler = Singleton<FikaServer>.Instantiated ? Singleton<FikaServer>.Instance?.CoopHandler : null;

		// ref: item 010, PA-01-01 — comparação por CONJUNTO (quem confirmou) em vez de CONTAGEM.
		// Contagem sozinha tem um falso-positivo: se um jogador que ainda não confirmou sai e OUTRO
		// jogador (sem confirmar nada) entra no lugar, a contagem total bate igual mesmo sem o
		// jogador atual ter confirmado nada. Checar presença de cada NetId atual em _handshakeAcks
		// elimina esse caso — HumanPlayers.cs:50 (CoopHandler) já reflete quem está presente AGORA.
		bool allConfirmed = false;
		int presentHumanCount = 0;
		if (serverCoopHandler != null && serverCoopHandler.MyPlayer != null)
		{
			int hostNetId = serverCoopHandler.MyPlayer.NetId; // ref: CoopHandler.cs:38 — quem sou eu (host)
			allConfirmed = true;
			foreach (var human in serverCoopHandler.HumanPlayers)
			{
				if (human == null || human.NetId == hostNetId) continue; // host conta como já confirmado
				presentHumanCount++;
				if (!_handshakeAcks.Contains(human.NetId))
				{
					allConfirmed = false;
					break;
				}
			}
		}

		if (allConfirmed)
		{
			// ref: item 010 — monotônico: só escrevemos true aqui, nunca de volta pra false
			// dentro do loop. Um invasor sem o mod que chegue DEPOIS disso nunca reabre esse
			// bloco (o `while` já saiu), então não desliga a mecânica retroativamente.
			AllPlayersHaveVisceralCombat = true;
			QuickLogger.Log(ELogType.Log, $"[VisceralCombat] All {presentHumanCount} present players confirmed mod — LivingDismemberment ENABLED.");
			break;
		}

		QuickLogger.Log(ELogType.Log, $"[VisceralCombat] Not all {presentHumanCount} present players confirmed mod yet ({_handshakeAcks.Count} ACKs total) — retrying in {HandshakeRetryInterval}s (invasão de raid em andamento?).");
		yield return new WaitForSeconds(HandshakeRetryInterval);
	}

	_handshakeLoopCoroutine = null;
}
```

## 6. Fluxo de dados

```
[A] Raid começa (host) → GameStartedPatch.Postfix (GameStartedPatch.cs:45-48) chama
    StartVisceralHandshake() — inalterado
  → [B] NOVO: em vez de 1 rodada só, inicia HandshakeLoop (Coroutine, guardada em
    _handshakeLoopCoroutine pra poder parar na raid seguinte)
  → [C] Cada rodada do loop: envia ping (broadcast, VisceralEntry.cs SendData inalterado) →
    espera 5s → relê CoopHandler.HumanPlayers AO VIVO (CoopHandler.cs:50,54-60) → checa se CADA
    NetId humano presente (exceto o host, CoopHandler.cs:38 MyPlayer) está em _handshakeAcks
    (HashSet, já acumula ACKs entre rodadas sem duplicar por NetId) — ref: PA-01-01, comparação
    por conjunto em vez de contagem, evita falso-positivo de troca de jogador
  → [D] Se confirmado: AllPlayersHaveVisceralCombat = true (escrita única, nunca desfeita depois
    dentro da mesma raid) → loop para
  → [E] Se não confirmado: espera HandshakeRetryInterval (10s) e volta pro passo [C] — cobre
    jogador que invade a raid depois da primeira rodada (CoopHandler.HumanPlayers.Add,
    CoopHandler.cs:496, roda pra qualquer entrada, inclusive invasão)
  → [F] LivingDismembermentController.cs:36 e LimbKillPatch.cs:72 continuam lendo
    AllPlayersHaveVisceralCombat exatamente como hoje — nenhuma mudança nesses 2 pontos de
    consumo, só em COMO/QUANDO a flag é decidida
```

## 7. Riscos e dependências

- **Custo do loop enquanto não confirmado:** no pior caso (headless, ninguém nunca tem o mod), o loop roda indefinidamente pelo resto da raid — cada rodada é 1 pacote pequeno (ping) + 15s de espera (5s avaliação + 10s retry). Ao longo de uma raid de 40 minutos, ~160 rodadas — custo de rede/CPU desprezível (mesma ordem de grandeza de um heartbeat), consistente com o corner case da spec funcional ("deve permanecer desligada de forma estável, sem erro, indefinidamente").
- **Monotonicidade da flag (resolve o corner case central da spec funcional):** `AllPlayersHaveVisceralCombat` só é escrita como `true` dentro do loop — nunca de volta a `false`. Um invasor sem o mod chegando depois de já confirmado não tem como reabrir essa decisão (o loop já saiu via `break`). Único jeito da flag voltar a `false` é uma raid NOVA (`StartVisceralHandshake()` reseta no início de cada raid, comportamento já existente e correto).
- **Vazamento de coroutine entre raids:** `VisceralEntry` é o singleton do plugin (não destruído entre raids), então uma coroutine iniciada nela sobrevive por padrão até ser explicitamente parada. Resolvido reaproveitando o mesmo padrão do item `008` fix 02 (`PlayerContactPushPatch.StartPeriodicCheck`/`StopPeriodicCheck`) — `StartVisceralHandshake()` para o `_handshakeLoopCoroutine` da raid anterior antes de iniciar um novo, garantindo no máximo 1 loop ativo por vez.
- **Sem patch novo em `CoopHandler`/FIKA:** a correção depende só da API pública já estável (`CoopHandler.AmountOfHumans`) — nenhuma dependência de método privado/assinatura interna do FIKA que poderia quebrar em atualização futura do `modded-V2`.
- **Compatibilidade com o resto do mod:** confirmado em §1 que nenhum outro ponto do VisceralCombat depende desse mecanismo de contagem — o único efeito colateral desta mudança é em `AllPlayersHaveVisceralCombat` e, por extensão, nos 2 pontos que já a consultam (`LivingDismembermentController.cs:36`, `LimbKillPatch.cs:72`), inalterados nesta spec.
- **Ordem de inicialização:** nenhuma nova — `StartVisceralHandshake()` continua sendo chamada do mesmo lugar, na mesma ordem relativa aos outros patches de `GameStartedPatch.Postfix`.

## 8. Checklist de implementação

- [x] Reconfirmar `VisceralEntry.cs:87-88,391-430`, `GameStartedPatch.cs:45-48`, `CoopHandler.cs:54-60,416,496` no momento do `/code-mod` (já lidos e confirmados nesta sessão via investigação direta — repetir antes de codar, AP-09).
- [x] Adicionar constantes `HandshakeEvaluationDelay`/`HandshakeRetryInterval` e campo `_handshakeLoopCoroutine`.
- [x] Reescrever `StartVisceralHandshake()` — parar loop anterior, resetar estado, iniciar `HandshakeLoop()` (ou habilitar imediatamente em solo SPT, inalterado).
- [x] Criar `HandshakeLoop()` e `BroadcastHandshakePing()` conforme §5.
- [x] Remover `EvaluateHandshakeAfterDelay` (substituído pelo loop) e o campo `_expectedHumanCount` (vira variável local dentro do loop).
- [x] Bump de versão (`VisceralEntry.cs` + `.csproj`).
- [x] Compilar, 0 erros.
- [ ] Validar em jogo (coop com 2+ jogadores humanos, todos com o mod): mecânica de agonia funciona normalmente, sem atraso perceptível maior que antes.
- [ ] Validar em jogo: jogador entra na raid alguns minutos depois dos outros (invasão) — mecânica de agonia funciona pra bots mortos perto desse jogador depois da entrada dele.
- [ ] Validar em jogo (ou por inspeção de log): host headless sem nenhum jogador humano no início, primeiro jogador entra depois — mecânica liga corretamente depois da entrada.
- [ ] Validar por log: jogador sem o mod invadindo uma raid onde a mecânica já está confirmada `true` pros demais — log não mostra `DISABLED` depois de já ter mostrado `ENABLED` na mesma raid.
- [ ] Validar raid solo (sem FIKA): comportamento idêntico ao atual (habilita imediatamente, sem loop).
- [ ] Validar cenário PA-01-01: jogador que ainda não confirmou sai da raid e outro jogador diferente entra logo em seguida (contagem líquida igual) — mecânica só liga depois desse jogador novo confirmar de verdade, não pela contagem bater sozinha.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | `_handshakeLoopCoroutine` parado explicitamente no início de `StartVisceralHandshake()` antes de iniciar um novo — no máximo 1 loop ativo por vez, mesmo padrão do item 008 fix 02 (§7). |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | N/A | Este item não é um patch que reage a uma ação específica de um player — é uma correção de timing num mecanismo de handshake do host, que já roda só no host (`!FikaBackendUtils.IsClient`, inalterado). |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | N/A | Nenhum ponto de patch Harmony novo ou modificado (§1, §2) — reescrita de método interno do mod. |
| 4 | Mudança de estado via API canônica; side-effects mapeados — AP-04 | ✅ | `CoopHandler.AmountOfHumans` é a mesma API pública já usada hoje (só relida periodicamente em vez de uma vez); `StartCoroutine`/`StopCoroutine` são API padrão da Unity, já usada no método atual. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `StartVisceralHandshake()` já reseta `_handshakeAcks`/`AllPlayersHaveVisceralCombat` no início de cada raid (comportamento existente, inalterado) — agora também para o loop da raid anterior antes de iniciar um novo (§7). |
| 6 | Semântica/defaults de ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhum `ConfigEntry` novo (§3). |
| 7 | Reentrância: sem recursão infinita — AP-07 | ✅ | `HandshakeLoop` não invoca `StartVisceralHandshake()` nem a si mesma recursivamente — é um loop `while` normal dentro de uma única coroutine. |
| 8 | Flags/caches validados contra o contexto atual após troca — AP-08 | N/A | `AllPlayersHaveVisceralCombat`/`_handshakeAcks` são resetados no início de cada raid nova (check 5) — sem risco de reuso de contexto de raid anterior. |
| 9 | Patch-point reconfirmado no `.cs` do dump, não só recon — AP-09 | ✅ | Todos os pontos citados (`VisceralEntry.cs`, `GameStartedPatch.cs`, `CoopHandler.cs` do `modded-V2`) foram lidos diretamente nesta sessão via ferramenta de leitura de arquivo/busca, não vieram de recon de subagente. |
| 10 | Skill EFT como lever confirmada não-inerte — AP-10 | N/A | Este item não usa nenhuma skill do EFT como alavanca. |
| 11 | Pacote FIKA próprio conforme guia de prevenção de dessincronia — AP-11 | N/A | `VisceralHandshakePacket` já existe (não criado por este item) e não é modificado — só a frequência/timing de quando é enviado/avaliado muda. Fora do escopo desta spec revisar o pacote em si. <!-- ref: PA-01-02 --> Confirmado por leitura direta ([VisceralHandshakePacket.cs:25-35](../../../../mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Ragdolls.Classes.Packets/VisceralHandshakePacket.cs#L25-L35)) que o pacote usa `Put`/`Get*` crus (mesmo padrão de débito técnico dos outros 3 pacotes do mod) — mas `[P-7.3]` na memória do mod **não lista** `VisceralHandshakePacket` explicitamente (só `DismembermentPacket`/`LivingDismembermentPacket`/`RagdollSyncPacket`); vale atualizar essa pendência num próximo `/update-memory` pra incluir este 4º pacote. |

## Histórico

| Data | Evento |
|---|---|
| 2026-09-25 | Spec técnica criada via `/create-technical-spec` |
| 2026-09-25 | Revisão `03-spec-tech-review-01.md` — 2 achados (PA-01-01/02), ambos aceitos e aplicados: comparação por conjunto de NetIds (não contagem) em §1, §5, §6, §2, §8; citação de `[P-7.3]` no check AP-11 corrigida (§9). |

**Status:** ✅ Pronta para `/code-mod`
