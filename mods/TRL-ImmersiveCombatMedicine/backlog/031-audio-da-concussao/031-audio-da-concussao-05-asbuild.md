# 031 — Áudio da concussão · As-Built

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [031-audio-da-concussao-01-spec.md](031-audio-da-concussao-01-spec.md)
**Spec técnica:** [031-audio-da-concussao-02-spec-tech.md](031-audio-da-concussao-02-spec-tech.md)
**Última review técnica:** [031-audio-da-concussao-03-spec-tech-review-01.md](031-audio-da-concussao-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-11

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha. **Parte 4 de 4 do build conjunto** (033 → 034 → 032 → 031): compilado com **0 erros e 0 avisos** em pasta temporária (`dotnet build -c Release`, nada instalado). A versão e o `builds/` saem com `/compile-mod`. **Nenhum teste em jogo foi feito.**

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/ConcussionAudio.cs` | Dono único do áudio: zunido (fonte própria com `Player._tinnitus`, laço, `bypassListenerEffects`, saída no `MasterMixerGroup`), abafamento e volume do mundo pelo mixer (World/Guns) com escrita relativa e re-baseline, distorção e eco no ouvinte habilitado, suavização sempre ligada, `Teardown` por ociosidade, fator do desmaio, contrato, logs `inicio`/por segundo/`resumo` |
| CRIADO | `…/modded-V5/Contract/IcmAudioContract.cs` | Contrato público e estável para o SFT (`Version = 1`, `HearingLevel`, `IsFaintedOrDowned`) |
| MODIFICADO | `…/Trauma/ConcussionShockMeter.cs` | Lista `_ring` com a **cauda do zunido** (×`Ring Tail Multiplier`, sobrevive à fonte), `RingLevel` dela, `Tick` vivo enquanto houver cauda, fim suave do zunido de teste |
| MODIFICADO | `…/TRLImmersiveCombatMedicinePlugin.cs` | Desmaio passa por `SetFaintFactor` (início de raid, desmaio desligado — todo quadro, sem destruir nada — e desmaio ativo); `ConcussionAudio.Tick` entre o movimento e o protótipo |
| MODIFICADO | `…/Trauma/TraumaState.cs`, `TraumaPurge.cs` | `ResetAll` chama `ConcussionAudio.ResetAll`; auditoria conta filtros, fonte e parâmetros do mixer possuídos |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/PROPRIEDADES.md` | Texto da seção 15 atualizado (as 11 opções já existiam desde a parte 033) |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🔴 | `SetFaintFactor(1f)` no ramo "desmaio desligado" (roda todo quadro) — não destrói nada; o `ResetAll` do áudio só roda em `TraumaState.ResetAll` (início e fim de raid) |
| PA-01-02 | B — Edge Case · 🟡 | `Drive()` com `Param{Base, LastWritten, Owned, Broken}`: re-baseline ao detectar escrita externa (headset, tween), restauração do base mais recente, parâmetro não exposto ⇒ aviso único e só essa camada desliga |
| PA-01-03 | B — Edge Case · 🟡 | Estado suavizado `_curHear/_curRing` sempre aplicado; `Teardown` só depois de 0,3 s com ambos ≤ 0,005 |
| PA-01-04 | A — Gap · 🟡 | Logs `inicio`, "camadas a 50% do alvo em N ms", por segundo e `resumo` (duração, fim do visual, fim do zunido, mundo mínimo, suprimidos, `fps-antes`/`fps-durante`); `ConcussionPrototype.WindowFps` |
| PA-01-05 | B — Edge Case · 🟡 | Ouvinte = o **habilitado e ativo** (`FindObjectsOfType`), re-resolvido por efeito; filtros ficam `enabled=false` com a opção em 0. **Falta confirmar ouvindo** que distorção/eco atingem as fontes do jogo (fallback aprovado na spec) |
| PA-01-06 | A — Gap · 🟢 | `HeadsetReduction` vem de `ConcussionAudioCfg`; `acoustic` local; o áudio depende só da opção e do mestre (a tecla de teste funciona com os gatilhos desligados); nomes dos parâmetros lidos de `BetterAudio.AudioMixerData` por nome de campo |

## Desvios da spec técnica (decididos na implementação)

- O contador de zunido suprimido ficou em `ConcussionPresentation.SuppressedTinnitus` (já existia desde a parte 033), e não em `ConcussionAudio.SuppressedCount`.
- `ResetAll` do áudio roda dentro de `TraumaState.ResetAll` (que o Plugin chama no início de raid e o `BandAidController` no fim); no Plugin ficou só o `SetFaintFactor(1f)`.
- Os filtros de distorção e eco nascem só quando a camada vale mais que 0,001 e ficam desligados (`enabled=false`) com a opção em 0.
- **A confirmar em jogo:** a topologia do mixer (World × Guns), a voz limpa do SFT (a spec 019 do SFT está em outra sessão), distorção/eco audíveis, o mínimo de 65% do volume do mundo e a cauda de 15 s do zunido para um efeito de 10 s.

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-11 | Build concluído via `/code-mod` (parte 4 de 4 do build conjunto; compilado em pasta temporária, 0 erros e 0 avisos; **sem teste em jogo**) |
