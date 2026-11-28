# 017 — Voz Nativa Aciona Bots · Code Review 01

**Mod:** TRL-SpeakFromTarkov
**Spec funcional:** [017-voz-nativa-aciona-bots-01-spec.md](017-voz-nativa-aciona-bots-01-spec.md)
**Spec técnica:** [017-voz-nativa-aciona-bots-02-spec-tech.md](017-voz-nativa-aciona-bots-02-spec-tech.md)
**Asbuild:** [017-voz-nativa-aciona-bots-05-asbuild.md](017-voz-nativa-aciona-bots-05-asbuild.md)
**Data:** 2026-10-21

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

Memória consultada: `mods/TRL-SpeakFromTarkov/memory/sessions.md`, snapshot Sessão 17 (2026-09-09) — sem pendência que afete este item (não existia nesse snapshot). Nenhuma lição registrada na memória do mod reaparece como achado aqui.

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | E — Legibilidade | 🟢 Menor | Referência `Sirenix.Serialization` nova no `.csproj` sem comentário explicando o porquê | Pendente |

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

## Verificação geral (sem achados)

- **Patch point reconfirmado:** `GameSessionPatcher.cs` implementa `QuickMumbleBotNotifyPatch` exatamente como o stub da spec técnica — `AccessTools.Method(typeof(EFT.UI.Gestures.GesturesQuickPanel), nameof(...ActivateCommand))`, Postfix filtrando `__result == EPhraseTrigger.MumblePhrase`, guard de `GameWorld.Instantiated`/`MainPlayer`. Bate com `GesturesQuickPanel.cs:381-391` do Assembly, sem divergência.
- **`.Enable()` registrado** em `VOIPPlugin.cs:342`, junto aos demais patches do mod — mesmo padrão dos vizinhos (`BoundSlotViewRefreshSelectViewPatch` etc.), não condicionado a `EnableMod` (consistente com o resto do arquivo, onde o gate fica dentro do corpo do patch quando necessário).
- **`TriggerNativeShout`** em `BotVoiceBridge.cs` reaproveita `SendVoicePowerToHost`/`NotifyBotsOfVoice` do item 010 sem tocar nelas — confirmado lendo o arquivo inteiro, nenhuma duplicação de lógica.
- **Debounce separado do microfone confirmado:** `lastNativeShoutTime`/`NATIVE_SHOUT_COOLDOWN` são campos próprios, distintos de `lastTriggerTime`/`COOLDOWN_INTERVAL` (microfone) — os dois estímulos não se bloqueiam, conforme corner case da spec funcional.
- **Independência do `CR-01-01` (item 010) reconfirmada sob leitura do código real:** `TriggerNativeShout` não passa por `VoipController.Update()`/`ProcessVoiceFrame` em nenhum ponto — chamada direta do Postfix. A alegação da spec técnica se sustenta no código entregue.
- **Sem conflito de patch:** revalidado que nenhum outro mod em `mods/` (incluindo `SAIN/modded-multithread/`) patcheia `GesturesQuickPanel.ActivateCommand`.
- **Build:** `dotnet build` local confirmado com 0 erros/0 avisos pela sessão (não re-executado nesta revisão, aceito pelo histórico do asbuild).

## Pontos

### CR-01-01 · E — Legibilidade · 🟢 Menor · ✅ Aplicado em 2026-10-21

**Referência `Sirenix.Serialization` nova no `.csproj` sem comentário explicando o porquê**

**Local:** [`mods/TRL-SpeakFromTarkov/modded-V4/TRL-SpeakFromTarkov.csproj:91-94`](../../modded-V4/TRL-SpeakFromTarkov.csproj#L91)

**Problema:** A entrada nova é:
```xml
<Reference Include="Sirenix.Serialization">
  <HintPath>References/Sirenix.Serialization.dll</HintPath>
  <Private>false</Private>
</Reference>
```
Sem nenhum comentário XML explicando por que ela existe. O motivo real (descoberto só na hora de compilar, registrado no asbuild mas não no `.csproj` em si) é que `GesturesQuickPanel` — o alvo do patch do item 017 — herda de `SerializedMonoBehaviour` (Odin Inspector), e o compilador exige a referência mesmo sem nenhum tipo de `Sirenix.*` sendo usado diretamente em código nosso.

**Por que importa:** Um mantenedor futuro olhando o `.csproj` vê uma referência a uma biblioteca de serialização de terceiros que **nenhum** `using`/tipo do mod usa diretamente, sem nenhuma pista do porquê. Pode concluir (errado) que é lixo/resíduo de copy-paste e removê-la — o que quebraria o build de novo com o mesmo erro `CS0012` que apareceu durante a implementação deste item, exigindo re-descobrir a mesma causa.

**Sugestão:** Adicionar um comentário XML (`<!-- ... -->`) imediatamente antes da entrada, citando o motivo e o item, por exemplo: `<!-- Exigida pelo compilador porque GesturesQuickPanel (alvo do patch do item 017) herda de SerializedMonoBehaviour (Odin Inspector) — nenhum tipo Sirenix.* é usado diretamente pelo mod. -->`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** Comentário XML adicionado em `TRL-SpeakFromTarkov.csproj:91-93`, imediatamente antes da entrada `<Reference Include="Sirenix.Serialization">`, citando `CR-01-01` e explicando a herança de `SerializedMonoBehaviour` via `GesturesQuickPanel`. Build local reconfirmado com 0 erros/0 avisos após a mudança.

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-21 | Code review 01 criada via `/code-review`. 0 bloqueadores. |
| 2026-10-21 | Aplicação automática de 1 achado via `/apply-code-review` — ID aplicado: CR-01-01. |
