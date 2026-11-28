# 033 — Gatilhos automáticos da concussão · As-Built

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [033-gatilhos-automaticos-concussao-01-spec.md](033-gatilhos-automaticos-concussao-01-spec.md)
**Spec técnica:** [033-gatilhos-automaticos-concussao-02-spec-tech.md](033-gatilhos-automaticos-concussao-02-spec-tech.md)
**Última review técnica:** [033-gatilhos-automaticos-concussao-03-spec-tech-review-01.md](033-gatilhos-automaticos-concussao-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-11

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha. **Parte 1 de 4 do build conjunto** (033 → 034 → 032 → 031): compilado sem erros em pasta temporária (`dotnet build -c Release`, nada instalado); a versão e o `builds/` saem no fim da parte 031 com `/compile-mod`. **Nenhum teste em jogo foi feito.**

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/ConcussionShockMeter.cs` | Medidor de choque único (fontes, tickets de tipo, 4 níveis, fade final, máscara/rebote, fonte de teste, fim suave) + `ConcussionNative` (ForceResidue/AddWorkTime) |
| CRIADO | `…/Trauma/ConcussionPresentation.cs` | `Visual`/`Audio` calculados na hora + registro de sanidade dos patches de supressão |
| CRIADO | `…/Trauma/ConcussionTriggerCfg.cs` | Seção 17 do F12 (21 entradas) + cache por `SettingChanged` |
| CRIADO | `…/Trauma/ConcussionAudioCfg.cs` | Seção 15 do F12 (11 entradas) + cache; o medidor lê `HeadsetReduction` daqui (a camada de áudio em si é a parte 031) |
| CRIADO | `…/Trauma/ConcussionAdoptPatches.cs` | Adoção/remoção (Postfix `OnHealthEffectAdded/Removed`), supressão do visual (3 consumidores, por nome de componente) e do zunido nativo, `DoContusion` (cancela a explosão nativa; ticket do estimulante) e `BluntContusion` |
| CRIADO | `…/Trauma/ConcussionExplosionPatch.cs` | `Explosion(IExplosiveItem, …)` por varredura: zonas forte/média/fraca, linha de visão, humano e bot |
| CRIADO | `…/Trauma/ConcussionMeds.cs` + `ConcussionMedPatches.cs` | Tabela por `TemplateId`, atenuação, máscara com rebote, proteção da sub-concussão; ganchos `MedEffect.Residue` e `Contusion.ForceResidue` |
| CRIADO | `…/Trauma/ConcussionTriggers.cs` | `ApplyNative` (ticket + `DoContusion`), regra de cabeça (capacete = `ArmorComponent` no slot), queda por `ApplyDamageEvent` |
| CRIADO | `…/Trauma/ConcussionHeadHitPatch.cs` | 2º Postfix de `ApplyDamageInfo` (não toca nos return's do desmaio) |
| CRIADO | `…/Trauma/ConcussionBotShock.cs`, `ConcussionAccumulation.cs`, `PlayerGate.cs` | Concussão de bot via 028; gancho do acúmulo (no-op até o 034); guarda comum do jogador local (vivo, não desmaiado, não caído) |
| MODIFICADO | `…/Trauma/ConcussionPrototype.cs` | O 030 passa a ler o nível do medidor; tecla de teste = fonte de teste; **sem** envelope próprio, ADS Multiplier e saída pós-duração |
| MODIFICADO | `…/Trauma/ConcussionLookPatch.cs`, `ConcussionVisualCfg.cs` | `SwayAt(t)` sem ADS; `AdsMul` removido |
| MODIFICADO | `…/Trauma/TraumaBotDaze.cs` | `Begin(bot, now, fator)`: o fator escala as durações e a gravidade |
| MODIFICADO | `…/Trauma/HealthPatches.cs`, `TraumaState.cs`, `TraumaPurge.cs` | Ramo do desmaio marca `LastFaintAt` e limpa o medidor; `ResetAll` desfaz o medidor/queda/bots; auditoria conta fontes e tickets |
| MODIFICADO | `…/TRLImmersiveCombatMedicinePlugin.cs` | Inits das seções 15 e 17; registro de sanidade por classe de patch; `Bind` + `ConcussionShockMeter.Tick` antes do `ConcussionPrototype.Tick`; removidas `Ramp Out Seconds` e `ADS Multiplier` |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/PROPRIEDADES.md` | Seções 15 e 17; seção 14 sem `Ramp Out`/`ADS Multiplier` |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🔴 | Tipo da fonte por **tickets** `{tipo, força, duração}` casados no `Adopt` (o evento de início chega ~0,1 s depois); nenhum contexto estático |
| PA-01-02 | C — Erro de Lógica · 🔴 | `Visual`/`Audio` são propriedades calculadas na hora; `Register(...)` só liga a supressão se TODOS os alvos foram patchados |
| PA-01-03 | C — Erro de Lógica · 🟡 | Concussão por tipo aninhado nomeado; consumidores por **nome** do componente; `AllAlivePlayersList` por instância |
| PA-01-04 | A — Gap · 🟡 | Gancho de uso em `MedEffect.Residue` (funciona sem concussão ativa); tabela por `TemplateId` (bálsamo/Grizzly sem proteção, eTG 120 s) |
| PA-01-05 | B — Edge Case · 🟡 | Fonte nativa sem ticket = acústica (padrão); efeito colateral de estimulante ganha ticket `Other` no Prefix do `DoContusion` |
| PA-01-06 | A — Gap · 🟡 | Escopo do `Explosion` documentado; `IsDummy` e `GRENADE_DAMAGE_IGNORE` respeitados |
| PA-01-07 | B — Edge Case · 🟡 | 2º Postfix com `Priority.VeryLow`; explosão/fragmento/mina excluídos da regra de cabeça |
| PA-01-08 | B — Edge Case · 🟡 | `Adopt` idempotente por referência; `Remove` tolera `null` e mantém a fonte se o efeito nativo termina antes |
| PA-01-09 | A — Gap · 🟡 | Todos os arquivos/stubs faltantes criados; `Tick` do medidor chamado em `Plugin.Update` antes do protótipo |
| PA-01-10 | A — Gap · 🟡 | Pontos de extensão do 034: `EShockKind` completo, `Counts`/`NoRing`, `BaseLevel`, `EpisodePeak`/`TakeEpisodePeak`, `LiveSourceCount`, `Extra`, `ConcussionAccumulation.OnNewSource` |
| PA-01-11 | A — Gap · 🟢 | Linha `:217` corrigida na spec |

## Desvios da spec técnica (decididos na implementação)

- `ConcussionShockMeter.Extra` é um **campo do próprio medidor** (escrito pelo esforço, parte 034); a spec dizia `ConcussionEffort.Extra`, que ainda não existe.
- O efeito colateral de estimulante ganha o ticket `Other` **dentro do Prefix de `DoContusion`** (com os parâmetros `applyTime`/`strength`), e não por uma flag `IsStimulatorCaller` (a flag chegaria velha no evento de início).
- `RingLevel` sai das fontes **sem cauda** nesta parte; a lista `_ring` com a cauda ×1,5 entra na parte 031.
- `ConcussionAudioCfg` (seção 15) foi criada **agora** porque o medidor lê `HeadsetReduction`; a opção aparece no F12 antes de existir a camada de áudio (um único build chega ao usuário).
- `PlayerGate` (034) foi criada agora e já é usada pelo protótipo, pelo medidor e pelos gatilhos.
- A spec técnica do 027 ainda **não** foi atualizada para `ApplyNative(..., Wake)`.

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)


### 2026-11-11 — code-review 01 aplicado (v1.19.1)
- **CR-01-01** mergulho: conferência 0,3 s no log (`TraumaPose.TickDive`/`VerifyDive`, ligada no `Plugin.Update`).
- **CR-01-03** queda: uma concussão por queda (`ConcussionTriggers.OnDamage`, janela de 0,25 s).
- **CR-01-05** flashbang reconhecida por `Blindness.y` ou `.z`; log da explosão traz `tipo=`.
- **CR-01-06** esforço: com flashbang viva o cronômetro de barra cheia não corre (`ConcussionEffort.UpdateBar`).
- **CR-01-07** golpe na cabeça usa o mesmo critério de "desmaiado" da explosão e da queda.
- **CR-01-08** áudio: `ConcussionAudio.Drive` sem delegate (sem alocação por quadro).
- **CR-01-02** rejeitado pelo usuário (a concussão do despertar inicia a sub-concussão); **CR-01-04** e **CR-01-09** pendentes.


### 2026-11-11 — CR-01-04 aplicado
- `TraumaPose.PumpPronePending`: o prone que deita depois do fallback agachado do 004 também mergulha (jogador local).
- `TraumaPose.BotStumbleDown`/`BotProneDip`: `PlayDive` também no caminho `BotLay` (sem efeito se o bot ainda não estiver deitado no quadro).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-11 | Build concluído via `/code-mod` (parte 1 de 4 do build conjunto; compilado em pasta temporária, sem erros; **sem teste em jogo**) |
| 2026-11-11 | Aplicação de 6 achados de code-review 01 via /apply-code-review — IDs: CR-01-01, CR-01-03, CR-01-05, CR-01-06, CR-01-07, CR-01-08 |
| 2026-11-11 | Aplicação do CR-01-04 de code-review 01 via /apply-code-review |
