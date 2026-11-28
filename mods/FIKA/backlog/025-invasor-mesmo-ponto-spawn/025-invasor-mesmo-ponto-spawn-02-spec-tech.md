# 025 — Invasor sempre spawna no mesmo ponto do host · Spec Técnica

**Mod:** FIKA
**Target:** `mods/FIKA/modded-V4/`
**Spec funcional:** [025-invasor-mesmo-ponto-spawn-01-spec.md](025-invasor-mesmo-ponto-spawn-01-spec.md)
**Criado:** 2026-10-14

> **Memória consultada:** `mods/FIKA/memory/sessions.md`, topo + Sessão 16 (2026-10-13/14), que registra a investigação preliminar que motivou este item. Nenhuma pendência 🔴.
>
> **Docs técnicos lidos (gatilho disparado):** `docs/technical/spt-antipatterns.md` (obrigatório) — AP-01, AP-02, AP-09 revisados quanto a aplicabilidade (ver §9).
>
> Fonte primária: **Assembly-CSharp** (mecanismo nativo de seleção de ponto de spawn, nunca antes documentado neste repo) + código do próprio FIKA (`mods/FIKA/modded-V4/`). Toda referência de linha foi conferida nesta sessão.

## 0. Nota de investigação — a causa raiz é mais precisa (e a correção mais simples) do que a spec funcional supunha

A spec funcional registrou a hipótese "o campo que controla isso está fixado em 'mesmo lugar'" sem confirmar o mecanismo exato. Esta investigação traçou o caminho completo e encontrou algo mais específico: **o FIKA já tem DOIS caminhos de seleção de spawn completamente diferentes, escolhidos por um único `if`, e o de invasão está preso no caminho errado.**

**O `if` que decide tudo** — `ClientGameController.CheckSpawnTogether()` ([`ClientGameController.cs:207-216`](../../modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs#L207-L216)):

```csharp
private bool CheckSpawnTogether()
{
    if (string.Equals(RaidSettings.SelectedLocation.Id, "labyrinth", StringComparison.OrdinalIgnoreCase)
        && FikaPlugin.Instance.Settings.RandomLabyrinthSpawns)
    {
        return false;
    }

    return RaidSettings.PlayersSpawnPlace == EPlayersSpawnPlace.SamePlace;
}
```

Chamado por `ReceiveSpawnPoint` ([`ClientGameController.cs:173-205`](../../modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs#L173-L205)):

```csharp
public override async Task ReceiveSpawnPoint(Profile profile)
{
    var spawnTogether = CheckSpawnTogether();
    if (!spawnTogether)
    {
        // Caminho A — cada cliente escolhe o PRÓPRIO ponto, localmente
        CreateSpawnSystem(profile);
        return;
    }

    // Caminho B — pede o ponto PRO HOST e espera a resposta
    RequestPacket packet = new() { Type = ERequestSubPacketType.SpawnPoint };
    var client = Singleton<FikaClient>.Instance;
    do
    {
        client.SendData(ref packet, DeliveryMethod.ReliableOrdered);
        await Task.Delay(1000);
        if (string.IsNullOrEmpty(InfiltrationPoint)) { await Task.Delay(2000); }
    } while (string.IsNullOrEmpty(InfiltrationPoint));
}
```

**`PlayersSpawnPlace == SamePlace` → Caminho B (pede ao host).** Esse é exatamente o comportamento correto pra um squad normal que quer nascer junto no início da raid — faz sentido o host decidir e responder com o MESMO ponto pra todo mundo, literalmente a definição de "mesmo lugar". **O problema: o fluxo de invasão (`MainMenuUIScript.cs:362`) seta `PlayersSpawnPlace = default`, que É `EPlayersSpawnPlace.SamePlace`** ([`EPlayersSpawnPlace.cs:3-8`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/EPlayersSpawnPlace.cs#L3-L8), primeiro valor do enum = `0` = `SamePlace`). Isso faz o invasor entrar no Caminho B — pedir ao host um ponto, e receber exatamente o mesmo que o host já está usando. **Não é um bug de aleatoriedade nem de distância — é o sistema de "squad spawna junto" funcionando exatamente como projetado, só que aplicado ao cenário errado (invasão, não squad no início da raid).**

**Confirmado por que o Caminho A (`DifferentPlaces`) resolve, traçando `CreateSpawnSystem` até o fim** ([`ClientGameController.cs:218-229`](../../modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs#L218-L229) → [`SpawnSystemClass.SelectSpawnPoint`](../../../../references/eft-decompiled/Assembly-CSharp/SpawnSystemClass.cs#L837-L896)):

- `SelectSpawnPoint(ESpawnCategory.Player, side, groupId: null, teamId: null, ..., profile.Id)` — com `groupId` nulo, [`GClass3585.GroupPlayers`](../../../../references/eft-decompiled/Assembly-CSharp/GClass3585.cs#L51-L68) retorna lista vazia de "jogadores do mesmo grupo" incondicionalmente (`!string.IsNullOrEmpty(groupId)` falha de cara — linha 53).
- Com o grupo vazio, [`GClass3586.smethod_6`](../../../../references/eft-decompiled/Assembly-CSharp/GClass3586.cs#L336-L355) (lógica de "nascer perto do grupo") retorna `null` de cara (linha 338-341: `if (groupPlayers.Count == 0) return null;`) — **o caminho de clustering nunca dispara**.
- Cai no caminho de "longe dos outros jogadores" — [`GClass3586.smethod_5`](../../../../references/eft-decompiled/Assembly-CSharp/GClass3586.cs#L304-L327): escolhe o ponto que **maximiza a distância mínima** até qualquer jogador conhecido (humano ou bot) — literalmente "o ponto mais longe de todo mundo".
- Se, no instante exato dessa chamada, o invasor ainda não tiver nenhum outro jogador registrado em `GameWorld` (plausível — `ReceiveSpawnPoint` roda cedo na sequência de conexão, antes do handshake de personagens do item 010/016 completar), a lista "sem grupo" também fica vazia, e cai no fallback final: [`GClass856.RandomElement`](../../../../references/eft-decompiled/Assembly-CSharp/GClass856.cs#L536-L544) — `Random_0.Next(0, list.Count)`, genuinamente aleatório (não determinístico), entre os pontos válidos pro lado/categoria/mapa.

**Conclusão:** em ambos os sub-casos do Caminho A (jogador já conhecido no instante da chamada, ou não), o invasor acaba longe do host ou, na pior hipótese, num ponto aleatório entre os válidos — nunca o MESMO ponto do host de propósito. A correção é trocar o valor setado em `MainMenuUIScript.cs:362`.

## 1. Estratégia

Modificação direta de uma linha (mais uma verificação no fluxo irmão) — sem patch Harmony, sem tocar Assembly-CSharp. Trocar `PlayersSpawnPlace = default` por `PlayersSpawnPlace = EPlayersSpawnPlace.DifferentPlaces` no `RaidSettings` montado pelo invasor em `MainMenuUIScript.cs`, fazendo-o entrar no Caminho A (seleção local) em vez do Caminho B (pede ao host, sempre o mesmo ponto).

**`DifferentPlaces` vs. `AtTheEndsOfTheMap`:** indiferente pra esta correção — `CheckSpawnTogether()` só compara `== SamePlace` (linha 215); qualquer outro valor do enum cai no mesmo Caminho A. `DifferentPlaces` é a escolha mais neutra semanticamente (não presume nada sobre geometria do mapa).

**Alternativas descartadas:**
- *Reimplementar a lógica de "longe dos outros jogadores" do zero no FIKA* — descartado: a lógica nativa (`SelectSpawnPoint`/`smethod_5`) já faz exatamente isso; reimplementar duplicaria código já correto e testado pelo próprio jogo, com risco de divergir do comportamento esperado em mapas com geometria incomum.
- *Fazer o host decidir o ponto do invasor explicitamente (nova mensagem de rede)* — descartado: mais invasivo (novo protocolo), e o Caminho A nativo já resolve o problema relatado sem precisar de nova comunicação; considerar só se a validação em raid real mostrar que o Caminho A não é suficiente (ex.: muitos invasores caindo próximos uns dos outros em sequência — ver corner case da spec funcional).

## 2. Pontos de patch

| Alvo (fork FIKA) | Tipo | Motivo |
|---|---|---|
| [`UI/Custom/MainMenuUIScript.cs:362`](../../modded-V4/Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs#L362) (`PlayersSpawnPlace = default`) | Modificar | Troca pra `EPlayersSpawnPlace.DifferentPlaces`, tirando o invasor do Caminho B (pede ponto ao host). |
| [`UI/Custom/MatchMakerUIScript.cs`](../../modded-V4/Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs) (fluxo de `JoinMatch`/invasão pelo MatchMaker) | Investigar durante `/code-mod` | Não ficou claro nesta spec se esse ponto de entrada monta um `RaidSettings` próprio pro invasor (com o mesmo bug) ou reaproveita o `RaidSettings` já existente do `TarkovApplication` (potencialmente já correto, herdado de configuração anterior do jogador) — `TODO confirmar` durante a implementação, lendo o fluxo completo de `JoinMatch` nesse arquivo antes de decidir se precisa do mesmo fix. |

Referências usadas pra confirmar o mecanismo (não são pontos de patch): `EFT/EPlayersSpawnPlace.cs:3-8`, `ClientGameController.cs:173-229`, `SpawnSystemClass.cs:837-896`, `GClass3585.cs:51-68`, `GClass3586.cs:274-355`, `GClass856.cs:536-544`, `RaidSettings.cs:133-135`.

## 3. Novas propriedades F12 (BepInEx)

N/A — correção de um valor já existente, sem trade-off de UX que justifique toggle novo.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs` | MODIFICAR | `PlayersSpawnPlace = default` → `PlayersSpawnPlace = EPlayersSpawnPlace.DifferentPlaces` no `RaidSettings` do invasor. |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs` | INVESTIGAR/MODIFICAR (condicional) | Aplicar o mesmo fix só se a leitura do fluxo em `/code-mod` confirmar que esse ponto de entrada tem o mesmo problema (ver §2). |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs` | MODIFICAR | Bump de versão (patch — fix de bug). |
| `Fika-Plugin/Fika.Core/Fika.Core.csproj` | MODIFICAR | `<Version>` acompanha o bump acima. |

## 5. Stubs de código

```csharp
// UI/Custom/MainMenuUIScript.cs — trecho de montagem do RaidSettings do invasor (dentro do
// callback de confirmação do JoinSessionModal, ver item 010)
RaidSettings raidSettings = new()
{
    Side = information.Side,
    // ref: item 025 — Assembly-CSharp/EFT/EPlayersSpawnPlace.cs:3-8 (enum) +
    // ClientGameController.cs:207-216 (CheckSpawnTogether). `default` == SamePlace fazia
    // o invasor entrar no caminho "pede o ponto ao host" (ClientGameController.cs:173-205),
    // que por definição devolve o MESMO ponto que o host já está usando — correto pra um
    // squad nascendo junto no início da raid, errado pra uma invasão tardia. DifferentPlaces
    // tira o invasor desse caminho, fazendo-o escolher o próprio ponto localmente via
    // SpawnSystemClass.SelectSpawnPoint (longe dos jogadores já conhecidos, ou aleatório
    // entre os pontos válidos se nenhum ainda for conhecido nesse instante).
    PlayersSpawnPlace = EPlayersSpawnPlace.DifferentPlaces,
    MetabolismDisabled = default,
    BotSettings = default,
    WavesSettings = default,
    TimeAndWeatherSettings = default,
    SelectedDateTime = information.Time,
    SelectedLocation = location,
    isInTransition = false,
    // ... demais campos inalterados
};
```

## 6. Fluxo de dados

```
Cenário A (antes da correção — bug reproduzido):
[Invasor] monta RaidSettings com PlayersSpawnPlace = default (SamePlace)
  -> ReceiveSpawnPoint -> CheckSpawnTogether() == true -> Caminho B
  -> RequestPacket{SpawnPoint} enviado ao host -> host responde com SEU PRÓPRIO ponto
  -> invasor usa o mesmo InfiltrationPoint/posição do host -> spawna em cima dele.

Cenário B (depois da correção):
[Invasor] monta RaidSettings com PlayersSpawnPlace = DifferentPlaces
  -> ReceiveSpawnPoint -> CheckSpawnTogether() == false -> Caminho A
  -> CreateSpawnSystem(profile) local -> SelectSpawnPoint(groupId: null, ...)
  -> GroupPlayers retorna vazio (groupId nulo) -> smethod_6 (clustering) retorna null de cara
  -> smethod_5 (farthest-from-players) se já existe algum jogador conhecido em GameWorld,
     OU RandomElement(list) se ainda não há nenhum conhecido nesse instante
  -> invasor spawna longe do host (ou num ponto aleatório válido), nunca no mesmo ponto
     de propósito.
```

## 7. Riscos e dependências

- **`MatchMakerUIScript.cs` ainda não confirmado** (§2) — se esse ponto de entrada tiver o mesmo bug, a correção fica incompleta sem ele. Checklist de implementação exige essa confirmação antes de fechar o item.
- **Mapas com poucos pontos de spawn válidos pro lado do invasor** (corner case já previsto na spec funcional) — mesmo no Caminho A corrigido, se `list` (após os filtros de categoria/lado/infiltração) tiver só 1 ponto, `RandomElement`/`smethod_5` vão sempre devolver esse único ponto — não há nada a "consertar" nesse caso, é a limitação natural do mapa, não um bug da correção.
- **Reconexão (item 009) não é afetada por este patch — mas por um motivo mais preciso do que "nunca passa por `SelectSpawnPoint`" (corrigido na review técnica 01, PA-01-01):** reconexão TAMBÉM chama `CreateLocalPlayer()` → `ReceiveSpawnPoint` ([`CoopGame.cs:343-489`](../../modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs#L343-L489), confirmado na spec técnica do item 026 §0), só que usa o `RaidSettings` já existente da sessão de raid em andamento — **não** o `RaidSettings` recém-montado em `MainMenuUIScript.cs:362` que esta spec modifica. Além disso, qualquer ponto escolhido por `SelectSpawnPoint` nesse momento é descartado logo depois pelo reposicionamento real de `Reconnect()` ([`CoopGame.cs:425-453`](../../modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs#L425-L453), `ClearSnapshotterPacket` com a posição exata de onde o jogador caiu) — então mesmo que fosse afetado, não teria efeito visível. Vale confirmar ausência de qualquer acoplamento durante o code-review.
- **Item 026 (proteção temporária)** — os dois itens mexem no momento de spawn do invasor, mas em camadas diferentes (025 decide ONDE; 026 decide SE toma dano logo depois) — sem dependência de ordem de execução entre eles, já que 026 opera sobre o jogador depois que ele já está posicionado, não importa onde.
- **Risco de regressão em squads normais que usam "mesmo lugar" de propósito** — esta correção só toca o `RaidSettings` construído especificamente pro FLUXO DE INVASÃO (`MainMenuUIScript.cs`, dentro do callback do item 010); não altera `CheckSpawnTogether`/`ReceiveSpawnPoint` em si, nem o comportamento de squads que escolhem "mesmo lugar" no início normal de uma raid — esses continuam usando o Caminho B exatamente como antes.

## 8. Checklist de implementação

- [x] Trocar `PlayersSpawnPlace = default` por `PlayersSpawnPlace = EPlayersSpawnPlace.DifferentPlaces` em `MainMenuUIScript.cs:362`.
- [x] Ler o fluxo completo de `JoinMatch`/montagem de `RaidSettings` em `MatchMakerUIScript.cs` e confirmar se esse ponto de entrada tem o mesmo problema; aplicar o mesmo fix se confirmado, ou documentar explicitamente por que não é necessário.
- [x] Bump de versão (patch) em `FikaPlugin.cs` e `Fika.Core.csproj`.
- [x] Build Release (0 erros) em `modded-V4`.
- [ ] Validar em raid real: invadir uma raid em andamento pela lista de jogadores online (`MainMenuUIScript`) e confirmar que o ponto de spawn não coincide com o do host.
- [ ] Validar em raid real: invadir pelo MatchMaker (se aplicável, após a investigação acima) com o mesmo critério.
- [ ] Validar em raid real: squad normal (não-invasão) com "mesmo lugar" configurado continua nascendo junto, sem regressão.
- [ ] Se possível, invadir um mapa com poucos pontos de spawn válidos pro lado escolhido e confirmar que não há erro/crash, mesmo que o ponto acabe sendo o único disponível.
- [ ] (CR-01-01, code review) Depois de invadir uma raid pelo MatchMaker, abrir a tela de criação de raid própria (hospedar) na MESMA sessão de jogo e confirmar que a opção "mesmo lugar"/"lugares diferentes" aparece do jeito que o jogador escolher, não herdada da invasão anterior.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | N/A | Não introduz estado novo nem hook de lifecycle — é uma troca de valor num objeto (`RaidSettings`) já construído do zero a cada tentativa de invasão, sem persistência. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | N/A | Não é um patch Harmony sobre ação de player; é a montagem de configuração de raid que já roda só no contexto do próprio invasor (fluxo 100% Fika por definição, dentro do callback do item 010). |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; overrides auditados — AP-03 | N/A | Não há patch sobre método virtual/ofuscado do EFT — a mudança é um valor de enum atribuído ao montar `RaidSettings`, usado depois por métodos nativos já lidos e confirmados (`CheckSpawnTogether`, `SelectSpawnPoint`), não um alvo de patch. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Usa exclusivamente a API pública já existente (`RaidSettings.PlayersSpawnPlace`, `EPlayersSpawnPlace`) consumida pelo próprio fluxo nativo (`CheckSpawnTogether`/`SelectSpawnPoint`), sem reflection nem mutação de campo privado. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `RaidSettings` é reconstruído do zero a cada tentativa de invasão (confirmado no código de `MainMenuUIScript.cs`, objeto `new()` local ao callback) — nenhum estado sobrevive entre raids ou tentativas. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | N/A | Nenhuma `ConfigEntry` nova (§3). |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | N/A | Não é patch Harmony; não há re-invocação de método patcheado. |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | N/A | Não há cache/flag revalidado após troca de contexto — é um valor lido uma única vez no momento da montagem do `RaidSettings`, consumido imediatamente depois pelo fluxo nativo. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump — AP-09 | ✅ | Todas as refs (`EPlayersSpawnPlace.cs:3-8`, `ClientGameController.cs:173-229`, `SpawnSystemClass.cs:837-896`, `GClass3585.cs:51-68`, `GClass3586.cs:274-355`, `GClass856.cs:536-544`, `RaidSettings.cs:133-135`, `MainMenuUIScript.cs:362`) foram lidas diretamente nesta sessão, com trechos citados literalmente em §0. |
| 10 | Skill EFT como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT como mecanismo. |
| 11 | Pacote FIKA próprio: envelope/TryGet*/Valid/etc. — AP-11 | N/A | Não introduz nem modifica protocolo/serialização de pacote nenhum — `RaidSettings` é um objeto local montado e usado no próprio cliente, não serializado pela rede nesta mudança. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-14 | Spec técnica criada via `/create-technical-spec` — mecanismo completo rastreado no Assembly (dois caminhos de seleção de spawn, decididos por `PlayersSpawnPlace == SamePlace`), causa raiz precisa confirmada (invasão usa o caminho "pede ao host", pensado pra squad nascer junto, não pra invasão tardia), correção reduzida a um valor de enum trocado |
