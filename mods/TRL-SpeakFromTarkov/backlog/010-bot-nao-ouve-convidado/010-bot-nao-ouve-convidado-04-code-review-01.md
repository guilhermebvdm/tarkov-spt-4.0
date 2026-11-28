# 010 — Bot Não Ouve Convidado · Code Review 01

**Mod:** TRL-SpeakFromTarkov
**Spec funcional:** [010-bot-nao-ouve-convidado-01-spec.md](010-bot-nao-ouve-convidado-01-spec.md)
**Spec técnica:** [010-bot-nao-ouve-convidado-02-spec-tech.md](010-bot-nao-ouve-convidado-02-spec-tech.md)
**Asbuild:** [010-bot-nao-ouve-convidado-05-asbuild.md](010-bot-nao-ouve-convidado-05-asbuild.md)
**Data:** 2026-10-21

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 1 · 🟠 Fortes: 0 · 🟡 Médios: 1 · 🟢 Menores: 0 · ✅ Resolvidos: 0 · Total: 2

Memória consultada: `mods/TRL-SpeakFromTarkov/memory/sessions.md`, snapshot Sessão 17 (2026-09-09). Pendência `[P-17.1]` 🔴 ("validação em raid real do item 010 antes de prosseguir") afeta diretamente este item — superada nesta sessão por decisão explícita do usuário de prosseguir com base em prova estrutural de código (ver `05-asbuild.md`, seção "Decisão de processo"), não por omissão. A memória do mod ainda não reflete essa decisão nem a conclusão dos itens 011-015 — fica registrado aqui pra não ser perdido antes do próximo `/update-memory`.

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | C — Gap vs. spec | 🔴 Bloqueador | Guard `IBotGame` em `VoipController.cs` impede `ProcessVoiceFrame` de rodar no convidado — a correção nunca é alcançada | Pendente |
| CR-01-02 | D — Arquitetura | 🟡 Médio | `OnReceiveBotVoicePower` sem guard defensivo `IsServer`, inconsistente com o padrão irmão `RelayVoiceToNearbyPeers` no mesmo arquivo | Pendente |

## Categorias

- **A — Crítico** — bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente** — comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec** — código não implementa critério de aceite, corner case, ou AC da spec.
- **D — Arquitetura** — viola padrões do repo, duplica código, leak de estado, abuso de reflection.
- **E — Legibilidade/manutenção** — nomes ruins, comentário "porquê" ausente, código morto, complexidade desnecessária.
- **F — Melhoria opcional** — refactor de qualidade, micro-otimização, simplificação.

## Impacto

- 🔴 **Bloqueador** — fix obrigatório antes de fechar o item.
- 🟠 **Forte** — fix recomendado; pode ser deferido para `06-fix-NN.md` futuro.
- 🟡 **Médio** — anotar, decidir caso a caso.
- 🟢 **Menor** — opcional.

---

## Pontos

### CR-01-01 · C — Gap vs. spec · 🔴 Bloqueador

**Guard `Singleton<IBotGame>.Instantiated` em `VoipController.cs` impede o caminho novo (`SendVoicePowerToHost`) de sequer ser alcançado no convidado**

**Local:** [`mods/TRL-SpeakFromTarkov/modded-V4/Core/VoipController.cs:290-302`](../../modded-V4/Core/VoipController.cs#L290)

**Problema:** O `/code-mod` deste item modificou `Audio/BotVoiceBridge.cs` e `Network/SftNetwork.cs` conforme a spec técnica, mas **não tocou em `Core/VoipController.cs`**, onde está o único ponto de chamada de `BotVoiceBridge.ProcessVoiceFrame`:

```csharp
if (processor != null && botVoiceBridge != null)
{
    if (Singleton<EFT.GameWorld>.Instantiated &&
        Singleton<EFT.GameWorld>.Instance.MainPlayer != null &&
        Singleton<IBotGame>.Instantiated)          // ← nunca true num convidado
    {
        botVoiceBridge.ProcessVoiceFrame(...);
    }
}
```

A própria seção 0 da spec técnica (e a sessão de investigação que motivou este `/code-mod`) confirmou, por leitura direta de `references/fika-plugin/Fika.Core/Main/GameMode/ClientGameController.cs` e `HostGameController.cs:39`, que `IBotGame` **só é implementado por `HostGameController`** — `Singleton<IBotGame>.Instantiated` é **sempre `false`** na máquina de um convidado. Isso significa que, pra um convidado, o bloco inteiro acima nunca executa: `ProcessVoiceFrame` → `TriggerBotVoiceEvent` → `SendVoicePowerToHost` (o caminho novo que este item implementou) **nunca é chamado**. O código novo está correto, mas é inalcançável — dead code na prática, para exatamente o cenário (convidado falando) que o item existe pra resolver.

**Por que importa:** Depois desta implementação, um convidado falando continua **não** notificando o host — o sintoma relatado pelo usuário ("bots não escutam convidados") persiste sem mudança nenhuma, porque o pacote de rede nunca chega a ser montado/enviado. O critério de aceite central da spec funcional ("um convidado falando deve produzir a mesma reação de bot que o host falando na mesma posição/distância") não é atingido por este build.

**Sugestão:** Remover a condição `Singleton<IBotGame>.Instantiated` do guard em `VoipController.cs:294`, mantendo só `Singleton<EFT.GameWorld>.Instantiated && Singleton<EFT.GameWorld>.Instance.MainPlayer != null` — a mesma condição já usada alguns frames acima (linhas 280-285) pra decidir quando iniciar a captura de voz, e que já é o sinal estabelecido no arquivo pra "estamos numa raid real com nosso jogador spawnado", válido tanto pra host quanto pra convidado. Nenhuma proteção se perde: `ForceBotResponsesInRadius` (`BotVoiceBridge.cs:195`) já tem seu próprio guard `if (!Singleton<IBotGame>.Instantiated || ...) return;` pra quando roda no host sem bots ativos, e `NotifyBotsOfVoice` já guarda `Singleton<BotEventHandler>.Instantiated` antes de chamar `PlaySound`. Essas checagens internas continuam cobrindo o host; a remoção do guard externo só libera o convidado a alcançar `SendVoicePowerToHost`.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

---

### CR-01-02 · D — Arquitetura · 🟡 Médio

**`OnReceiveBotVoicePower` sem o guard defensivo `IsServer` que o padrão irmão do mesmo arquivo usa**

**Local:** [`mods/TRL-SpeakFromTarkov/modded-V4/Network/SftNetwork.cs:382-404`](../../modded-V4/Network/SftNetwork.cs#L382)

**Problema:** O handler novo começa assim:

```csharp
private static void OnReceiveBotVoicePower(SftBotVoicePowerPacket packet)
{
    try
    {
        if (VoIPPlugin.EnableBotInteraction != null && !VoIPPlugin.EnableBotInteraction.Value) return;
        if (string.IsNullOrEmpty(packet.ProfileId)) return;
        if (!Singleton<GameWorld>.Instantiated) return;
        ...
```

Não há checagem de `Fika.Core.Main.Utils.FikaBackendUtils.IsServer` no topo. Isso é inconsistente com o padrão já estabelecido no mesmo arquivo: `RelayVoiceToNearbyPeers` (poucas linhas abaixo) tem exatamente essa checagem como primeira linha, com o comentário "Só tem efeito real no host — a checagem IsServer é defensiva, nunca deveria ser chamada num convidado." O doc-comment de `OnReceiveBotVoicePower` faz a mesma afirmação em prosa ("Só tem efeito real no HOST — um convidado nunca recebe este pacote"), mas não a reforça em código, ao contrário do vizinho.

**Por que importa:** Hoje o risco prático é baixo — o pacote é enviado com `broadcast:false`, então o FIKA não deveria relayá-lo a outros convidados, e mesmo que o handler rodasse num convidado, `NotifyBotsOfVoice` chamaria `ForceBotResponsesInRadius`, que já se protege sozinho via `Singleton<IBotGame>.Instantiated` (sempre false no convidado) e silenciosamente não faz nada. Mas é uma garantia que depende de três camadas diferentes de proteção implícita em vez de uma checagem explícita de uma linha, e quebra o padrão defensivo que o resto do arquivo segue consistentemente — o próximo ponto de patch que copiar este arquivo como referência (ex.: o padrão já citado pra outros itens) vai copiar a omissão.

**Sugestão:** Adicionar `if (!Fika.Core.Main.Utils.FikaBackendUtils.IsServer) return;` como primeira linha do `try`, igual a `RelayVoiceToNearbyPeers`.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-21 | Code review 01 criada via `/code-review` |
