# 002 — Bots atiram sem linha de visão e ficam travados como inimigos indefinidamente · As-Built

**Mod:** SAIN
**Spec funcional:** [002-bots-atiram-sem-linha-visao-01-spec.md](002-bots-atiram-sem-linha-visao-01-spec.md)
**Spec técnica:** [002-bots-atiram-sem-linha-visao-02-spec-tech.md](002-bots-atiram-sem-linha-visao-02-spec-tech.md)
**Última review técnica:** [002-bots-atiram-sem-linha-visao-03-spec-tech-review-02.md](002-bots-atiram-sem-linha-visao-03-spec-tech-review-02.md)
**Build inicial:** 2026-09-26

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.
>
> Todo o código foi escrito em `mods/SAIN/modded-multithread/` (fork ativo de desenvolvimento). Nenhum Harmony/patch envolvido — é 100% código-fonte do próprio mod.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `SAIN/Classes/BotManager/Squad.cs` | `ReportEnemyPosition` ganha parâmetro `fromBot` + gate por `isInCommunicationRange` (fail-closed) |
| MODIFICADO | `SAIN/Classes/Bot/EnemyClasses/Enemy.cs` | `UpdateLastSeenPosition`/`UpdateCurrentEnemyPos` passam `Bot` no novo parâmetro |
| MODIFICADO | `SAIN/Classes/Bot/EnemyClasses/Other/EnemyHearing.cs` | `UpdateHeardPosition` passa `Bot` no novo parâmetro (3º call site, achado PA-01-01) |
| MODIFICADO | `SAIN/Classes/Bot/EnemyClasses/Position/EnemyKnownPlaces.cs` | Novo campo `TimeLastSquadPositionUpdate`/`TimeSinceSquadPositionUpdated`; `UpdateSquadSeenPlace`/`UpdateSquadHeardPlace`/`clearAllPlaces` atualizados |
| MODIFICADO | `SAIN/Classes/Bot/WeaponFunction/SAINBotSuppressClass.cs` | `CanSuppressEnemy` novo branch de relato de esquadrão; `UpdateSuppressionVector` com jitter angular + throttle 1.5s + seleção de espalhamento (normal vs. desesperado); `ResetSuppressing` limpa cache novo |
| MODIFICADO | `SAIN/Classes/Bot/WeaponFunction/ManualShootClass.cs` | `CanShoot` reativa o early-return de fogo limpo (estava comentado) |
| MODIFICADO | `SAIN/Classes/Bot/Sense/SAINFriendlyFireClass.cs` | Raycast de terreno (`HighPolyWithTerrainMask`) nas 2 sobrecargas de `CheckFriendlyFireStatus`, antes do gate de esquadrão — cobre bot solo; `ClearShot`/`UpdateFriendlyFireStatus` tratam `ObstructedBlock` |
| MODIFICADO | `SAIN/SAINEnum.cs` | Novo valor `ObstructedBlock` em `FriendlyFireStatus` |
| MODIFICADO | `SAIN/Classes/Bot/EnemyClasses/Checkers/EnemyKnownChecker.cs` | `ShallKnowEnemy` novo branch de desengajamento por recência (20s sem contato pessoal recente + sem relato fresco do esquadrão) |
| MODIFICADO | `SAIN/Preset/Personalities/BasePersonality/Categories/PersonalityGeneralSettings.cs` | 5 novas propriedades: `TimeSinceSquadReportToSuppress`, `SuppressionSpreadAngle`, `BlindSuppressionSpreadAngle`, `DisengageWithoutContactTime`, `PersonalThreatFlyByDistance` |
| MODIFICADO | `SAIN/Classes/Bot/EnemyClasses/Status/SAINEnemyStatus.cs` | Novo sinal `PersonalThreat`/`TimeLastPersonalThreat`/`RegisterPersonalThreat()`, distinto de `ShotAtMe`/`ShotMe` |
| MODIFICADO | `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs` | `PersonalThreatFlyByDistance` cablado nos dois caminhos (som audível e trajetória de bala); dispersão 2.5x maior no caminho de trajetória |
| MODIFICADO | `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs` | `GetDecision` — checagem de roteamento de alta prioridade pra `SeekCover` quando há ameaça pessoal nova (`!Seen && PersonalThreat` recente) |
| MODIFICADO | `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs` | `shallSuppressEnemy` estendido de `Retreat`-only pra também aceitar `SeekCover` |
| MODIFICADO | `SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs` | `setLean`: timer 1-5s pra ameaça pessoal; `OnSteeringTicked`: para de atirar de vez ao chegar na cobertura nesse cenário |
| MODIFICADO | `mods/SAIN/PROPRIEDADES.md` | 5 novas propriedades documentadas em "06. Configurações de Personalidade" |
| MODIFICADO | `mods/SAIN/backlog/mod-backlog.md` | Status do item 002: 🟢 Entregue |

## Achado durante o build (não estava na spec)

**O repasse da estimativa de ameaça pro esquadrão (§10.5, item 2 da spec técnica) já acontecia sem nenhuma mudança.** A spec técnica presumia que seria necessário um código novo pra isso; na leitura do código real durante a implementação, ficou confirmado que `Squad.AddPointToSearch` → `AddPlaceForCheck` → `EnemyHearing.SetHeard` → `UpdateHeardPosition` **já chama** `ReportEnemyPosition` — o mesmo método já corrigido em §3.1. Como `ReactToHeardSound` e `ReactToBulletFlyBy` já chamam `AddPointToSearch`, o Caso C (pedido de apoio do esquadrão) já recebe a estimativa de ameaça de ponta a ponta sem nenhum código adicional além da extensão do gate em `shallSuppressEnemy`.

## PA-NN-MM resolvidos durante o build

> Pontos das reviews técnicas 01 e 02 que foram aplicados como parte da implementação.

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 a PA-01-07 | ver review 01 | Todos os 7 pontos (§1-9) já haviam sido aplicados na própria spec técnica antes do `/code-mod`; implementados no código exatamente como descrito lá (ver stubs de §5 da spec técnica) |
| PA-02-01 | A · 🟡 | Checagem de roteamento pra `SeekCover` (`EnemyDecisionClass.GetDecision`) exclui explicitamente `Enemy.Seen == true` |
| PA-02-02 | C · 🟡 | Nova propriedade `PersonalThreatFlyByDistance`, isolada do `MindSettings.MaxUnderFireDistance` global — sem efeito colateral nos outros 6 consumidores |
| PA-02-03 | A · 🟢 | Citação de linha corrigida na própria spec técnica antes do build |
| PA-02-04 | B · 🟢 | **Não resolvido nesta build** — `SAINCoverClass.CheckStartRun`/`_startRunCoverTimer` não foi lido em detalhe; fica como item pendente |

## Itens deliberadamente não implementados (pendentes, não inventados)

- **"Raio de checagem crescente de 50m por tentativa" (§10.3.2 da spec técnica).** Esse conceito não tem um encaixe direto no mecanismo de inclinação real (`LeanClass`/`SeekCoverAction`), que opera a curta distância (~12m) sobre o `VisiblePathPoint` já calculado por um job de raycast existente — não sobre um raio de busca literal. Implementado apenas o que tinha base concreta no código (timer 1-5s, parar de atirar ao chegar na cobertura). O "raio crescente" propriamente dito precisa de uma decisão de design antes de ganhar código — ver nota inline em `SeekCoverAction.cs` e reabrir como `06-fix` se for pra valer.
- **PA-02-04** (timer de transição pro sprint) — não investigado nesta build.

## Mudanças posteriores

### Rodada 1 — `/apply-code-review` (code review 01, 2026-09-26)

4 achados aplicados (0 rejeitados, 0 pulados):

| ID | Resumo | Arquivo(s) |
| --- | --- | --- |
| CR-01-01 (🔴) | Desengajamento por recência agora considera `Enemy.Heard`/`TimeSinceHeard` — sem isso, um inimigo conhecido só por som era esquecido mesmo com atualização recentíssima | `EnemyKnownChecker.cs` |
| CR-01-02 (🟠) | Multiplicador de dispersão do caminho de trajetória revertido — não era consumido pela reação pessoal, só degradava `SetUnderFire`/`AddPointToSearch` fora do escopo | `SAINHearingSensorClass.cs` |
| CR-01-03 (🟡) | `UpdateFriendlyFireStatus` movido para antes de `CanShoot` em `TryShoot`, pra ler o status fresco do alvo atual | `ManualShootClass.cs` |
| CR-01-04 (🟢) | Branch duplicado unificado | `SeekCoverAction.cs` |

**Achado novo descoberto durante a aplicação (não corrigido, registrado pra próxima `/code-review`):** `SAINFriendlyFireClass.ManualUpdate` só chama `EndShoot()` pra `FriendlyBlock`, nunca pra `ObstructedBlock` (inconsistência do `/code-mod` original ao adicionar o novo valor do enum). Impacto real baixo — `TryShoot.Reset()` já chama `EndShoot()` de qualquer forma. **Resolvido na Rodada 2 (CR-02-01).**

### Rodada 2 — `/apply-code-review` (code review 02, 2026-09-26)

2 achados aplicados (0 rejeitados, 0 pulados):

| ID | Resumo | Arquivo(s) |
| --- | --- | --- |
| CR-02-01 (🟢) | `ManualUpdate` passa a encerrar o tiro também pra `FriendlyFireStatus.ObstructedBlock`, não só `FriendlyBlock` | `SAINFriendlyFireClass.cs` |
| CR-02-02 (🟠) | Janela de "ameaça pessoal fresca" trocada de `TimeSinceShotAtToSuppress` (2-30s por personalidade) pra `DisengageWithoutContactTime` (20s fixo) — mesma constante usada pelo desengajamento real, evita que a doutrina expire antes do previsto (pior caso encontrado: personalidade Coward, só 2s) | `EnemyDecisionClass.cs`, `SAINBotSuppressClass.cs`, `SeekCoverAction.cs` |

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-26 | Build concluído via `/code-mod`. Correção principal (§1-9, cadeia causal completa do bug de tiro sem linha de visão) e adendo (§10, reação pessoal/de esquadrão a tiro sem confirmação visual) implementados juntos. 1 item deliberadamente deixado pendente (raio crescente de inclinação) por falta de base concreta no código — documentado, não inventado. |
| 2026-09-26 | Aplicação de 4 achados da code review 01 via `/apply-code-review` — IDs: CR-01-01, CR-01-02, CR-01-03, CR-01-04. 0 bloqueadores restantes. |
| 2026-09-26 | Aplicação de 2 achados da code review 02 via `/apply-code-review` — IDs: CR-02-01, CR-02-02. 0 bloqueadores restantes. |
