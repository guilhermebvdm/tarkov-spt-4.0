# 017 — Voz Nativa Aciona Bots · As-Built

**Mod:** TRL-SpeakFromTarkov
**Spec funcional:** [017-voz-nativa-aciona-bots-01-spec.md](017-voz-nativa-aciona-bots-01-spec.md)
**Spec técnica:** [017-voz-nativa-aciona-bots-02-spec-tech.md](017-voz-nativa-aciona-bots-02-spec-tech.md)
**Última review técnica:** [017-voz-nativa-aciona-bots-03-spec-tech-review-01.md](017-voz-nativa-aciona-bots-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-21

> Documentação pós-implementação. Reflete o estado real do código entregue pelo `/code-mod` em `modded-V4/`.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/TRL-SpeakFromTarkov/modded-V4/GameSessionPatcher.cs` | Novo `QuickMumbleBotNotifyPatch : ModulePatch` — Postfix em `GesturesQuickPanel.ActivateCommand()`, filtra `__result == EPhraseTrigger.MumblePhrase`, chama `BotVoiceBridge.TriggerNativeShout`. |
| MODIFICADO | `mods/TRL-SpeakFromTarkov/modded-V4/VOIPPlugin.cs` | `.Enable()` do novo patch adicionado junto aos demais patches do mod (não em `GameSessionPatcher.Init()` — ver nota abaixo). |
| MODIFICADO | `mods/TRL-SpeakFromTarkov/modded-V4/Audio/BotVoiceBridge.cs` | Novo método público `TriggerNativeShout(Player)`, com debounce próprio (`lastNativeShoutTime`/`NATIVE_SHOUT_COOLDOWN = 1.5f`, separado do usado pelo microfone); reaproveita `SendVoicePowerToHost`/`NotifyBotsOfVoice` do item 010 sem modificação. |
| MODIFICADO | `mods/TRL-SpeakFromTarkov/modded-V4/TRL-SpeakFromTarkov.csproj` | Adicionada `<Reference Include="Sirenix.Serialization">` — necessária porque `GesturesQuickPanel` (alvo do patch) herda de `SerializedMonoBehaviour` (Odin Inspector), e o compilador exige a referência mesmo sem uso direto do tipo base. |

## PA-NN-MM resolvidos durante o build

Nenhum — a última review técnica (`review-01`) não levantou pontos (0 bloqueadores, 0 achados).

## Detalhe além da spec técnica

1. **Local do `.Enable()`:** a spec técnica dizia "registrar `.Enable()` em `GameSessionPatcher.Init()`", mas ao ler o arquivo real, a maioria dos patches do mod (`FikaClientInitializeVoipPatch`, `BoundSlotViewRefreshSelectViewPatch`, etc.) são habilitados individualmente em `VOIPPlugin.cs`, com `GameSessionPatcher.Init()` cuidando só de 2 patches legados. Segui o padrão predominante (`VOIPPlugin.cs`) em vez do texto literal da spec, para consistência com o resto do arquivo.
2. **Referência `Sirenix.Serialization` ausente do `.csproj`:** o `.dll` já existia em `References/` (resolvido automaticamente pelo `/compile-mod`/build manual), mas não estava listado como `<Reference>` no `.csproj` — build falhava com `CS0012` ao referenciar `GesturesQuickPanel` (que herda de `SerializedMonoBehaviour`). Adicionada a entrada, mesmo padrão das demais referências do projeto.

## Mudanças posteriores

### 2026-10-21 — `/apply-code-review` (rodada 01)

| ID | Resumo da aplicação |
| --- | --- |
| CR-01-01 | Comentário XML adicionado em `TRL-SpeakFromTarkov.csproj:91-93`, explicando por que a referência `Sirenix.Serialization` existe (herança de `SerializedMonoBehaviour` via `GesturesQuickPanel`, alvo do patch). |

Build local reconfirmado com 0 erros/0 avisos após a mudança.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-21 | Build concluído via `/code-mod` em `modded-V4/`. Build local (`dotnet build`) com 0 erros/0 avisos. Teste em jogo real (Double F1 perto de bot, convidado, oclusão, debounce, coexistência com microfone) ainda pendente. |
| 2026-10-21 | `/code-review` (rodada 01): 0 bloqueadores, 1 achado menor (CR-01-01). `/apply-code-review` aplicado no mesmo dia — ver "Mudanças posteriores" acima. |
