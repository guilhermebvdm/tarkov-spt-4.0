# 034 — Esforço, agravante e sub-concussão · As-Built

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [034-esforco-agravante-subconcussao-01-spec.md](034-esforco-agravante-subconcussao-01-spec.md)
**Spec técnica:** [034-esforco-agravante-subconcussao-02-spec-tech.md](034-esforco-agravante-subconcussao-02-spec-tech.md)
**Última review técnica:** [034-esforco-agravante-subconcussao-03-spec-tech-review-01.md](034-esforco-agravante-subconcussao-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-11

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha. **Parte 2 de 4 do build conjunto** (033 → 034 → 032 → 031): compilado sem erros em pasta temporária (`dotnet build -c Release`, nada instalado; 1 aviso esperado `AudioLayerAvailable`, que some com a parte 031). A versão e o `builds/` saem no fim da parte 031 com `/compile-mod`. **Nenhum teste em jogo foi feito.**

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/ConcussionEffort.cs` | Máquina de estados local: barra de esforço (EMA de 0,5 s do giro comandado, sprint, pulo, repouso), agravante (`Extra` suavizado + aviso), desmaio por esforço, sub-concussão (pulsos sorteados, proteção por remédio, recaída), apagão deferido, logs por segundo e teclas de teste |
| CRIADO | `…/Trauma/ConcussionEffortCfg.cs` | Seção 18 do F12 (45 entradas, 3 avançadas) + cache por `SettingChanged` |
| CRIADO | `…/Trauma/EffortRotatePatch.cs` | Postfix de `Player.Rotate` (mede o giro comandado; nunca altera; ignora `ignoreClamp`, bots e inventário aberto) |
| CRIADO | `…/Trauma/TraumaFaint.cs` | O bloco do desmaio que vivia inline em `DamageTriggerPatch`, **extraído sem mudar o comportamento** (reusado pelo desmaio por esforço e pelo apagão) |
| MODIFICADO | `…/Trauma/ConcussionAccumulation.cs` | No-op do 033 vira o acúmulo real: contador 1..3, janela de 15 s, multiplicadores, apagão da 3ª (sorteio único, deferido ao `Tick`), timer de recuperação próprio |
| MODIFICADO | `…/Trauma/HealthPatches.cs` | O bloco inline do desmaio foi trocado por `TraumaFaint.Start(__instance, "dano")` (o `return` do ramo foi mantido) |
| MODIFICADO | `…/Trauma/ConcussionShockMeter.cs` | `OnFaintStarted` avisa o esforço **antes** de limpar as fontes; `HasKind`/`HasPendingTicket` (usados pela spec do 027) |
| MODIFICADO | `…/Trauma/ConcussionPrototype.cs`, `ConcussionShaderView.cs` | `View.Tick(now, k, pulseK, warn, opticAds)`: o pulso soma só à visão dupla (sem a entrada de 0,3 s) e o aviso só à vinheta; pré-anexa o view 0,6 s antes do pulso e solta 1 s depois |
| MODIFICADO | `…/Trauma/TraumaState.cs`, `TraumaPurge.cs` | `ResetAll` chama `ConcussionEffort.ResetAll`; auditoria conta o resíduo do esforço |
| MODIFICADO | `…/TRLImmersiveCombatMedicinePlugin.cs` | `ConcussionEffortCfg.Init`; `ConcussionEffort.Tick` entre o `Tick` do medidor e o do protótipo |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/PROPRIEDADES.md` | Seção 18 (45 entradas, gerada a partir do código) |
| MODIFICADO | `backlog/027-…-02-spec-tech.md` | Spec técnica do 027 atualizada: concussão do despertar = uma fonte `Wake` via `ApplyNative`, sem o laço por quadro e sem o `FastBlur` do despertar |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🔴 | `BaseLevel` zerado em todo caminho do medidor (033) e o fim do episódio vem de `LiveSourceCount == 0` |
| PA-01-02 | C — Erro de Lógica · 🟡 | `TraumaFaint.Start` → `Meter.OnFaintStarted` → `ConcussionEffort.OnFaintStarted()` antes de limpar as fontes; proteção limitada a 1 h enquanto desmaiado e armada em 60 s no acordar |
| PA-01-03 | A — Gap · 🟡 | `EpisodePeak` = maior `Source.Peak` antes de máscara/atenuação/multiplicadores (`TakeEpisodePeak`) |
| PA-01-04 | A — Gap · 🟡 | Timer de recuperação do acúmulo (`ArmRecovery`/`CancelRecovery`/`Tick`) independe da sub-concussão |
| PA-01-05 | B — Edge Case · 🟡 | O protótipo pré-anexa/solta o view em volta do pulso (`NextPulseAt`/`PulseEndAt`); o pulso não passa pela entrada de 0,3 s |
| PA-01-06 | B — Edge Case · 🟡 | `PlayerGate.IsActive` (criada na parte 033) decide; caído = desmaiado |
| PA-01-07 | A — Gap · 🟡 | Log por segundo (barra, giro, `Rotation` real para calibrar a unidade, taxa, extra, aviso, estado, contador, próximo pulso), log do aviso, teclas de teste e guarda de inventário |
| PA-01-08 | B — Edge Case · 🟡 | `Remove` do medidor mantém a fonte se o efeito nativo terminar antes (parte 033) |
| PA-01-09 | A — Gap · 🟢 | `ConcussionMeds.IsProtected` existe (033); `TryFaint` limpa `PendingBlackout` em qualquer bloqueio |
| PA-01-10 | A — Gap · 🟢 | `newlyCounted` local no apagão |

## Desvios da spec técnica (decididos na implementação)

- `ConcussionShockMeter.Extra` é um campo do medidor escrito por `ConcussionEffort` (a spec dizia que o medidor lia `ConcussionEffort.Extra`).
- No fim de um episódio com `_clearedByFaint`, a sub-concussão **pausada** (se existia) é **retomada** (a spec só dizia "não começa sub nova").
- `Harmony003` (aviso do analisador sobre structs por valor): os Postfix de `Rotate` e do 2º `ApplyDamageInfo` recebem os structs `ref`, como o patch de dano já fazia.
- A unidade do delta de `Player.Rotate` continua **a confirmar em jogo**: o log traz `giro` (do `Rotate`) e `Rotation` (variação real do jogador) por segundo para calibrar.

## Mudanças posteriores

### 2026-11-11 — ajuste pedido pelo usuário após o 1º teste (v1.19.1)
- **Flashbang nunca desmaia.** Teste real: uma granada de luz e som perto causou desmaio (provável apagão da 3ª concussão). Novo tipo de fonte `Flash` (granada sem fragmentos, sem raio de explosão e com cegueira — `Zarya`, `M7290`, munição `PS-12`): continua gerando concussão e cegueira, **conta** no acúmulo e recebe os multiplicadores, mas **não** rola o apagão e, enquanto estiver viva, bloqueia o desmaio por esforço. O headset reduz o som dela como em qualquer fonte acústica.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-11 | Build concluído via `/code-mod` (parte 2 de 4 do build conjunto; compilado em pasta temporária, sem erros; **sem teste em jogo**) |

### 2026-11-12 — barra cheia segura a concussão (v1.20.12)
- `ConcussionEffort.BarFull` (barra ≥ 0,95 durante o episódio) e, em `ConcussionShockMeter.Tick`, o reinício do `Start` das fontes e da cauda do zunido enquanto for verdadeiro; o ícone nativo recebe o tempo segurado (`AddWorkTime`, em blocos de 1 s). Opção `Hold Concussion While Bar Full`.
