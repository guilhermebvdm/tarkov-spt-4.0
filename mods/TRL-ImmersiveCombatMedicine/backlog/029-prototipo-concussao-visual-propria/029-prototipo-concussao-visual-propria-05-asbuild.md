# 029 — Protótipo de concussão visual própria · As-Built

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [029-prototipo-concussao-visual-propria-01-spec.md](029-prototipo-concussao-visual-propria-01-spec.md)
**Spec técnica:** [029-prototipo-concussao-visual-propria-02-spec-tech.md](029-prototipo-concussao-visual-propria-02-spec-tech.md)
**Última review técnica:** [029-prototipo-concussao-visual-propria-03-spec-tech-review-01.md](029-prototipo-concussao-visual-propria-03-spec-tech-review-01.md)
**Build inicial:** 2026-11-11

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

**Versão:** ICM **1.17.0** (`modded-V5`, `dotnet build -c Release`: 0 erros, 0 avisos). DLL em `mods/TRL-ImmersiveCombatMedicine/builds/V5-1.17.0/TRLImmersiveCombatMedicine.dll` (249856 bytes). **Protótipo: compilado, NÃO testado em jogo** — todas as decisões são provisórias até a validação (decisão do usuário, 2026-11-11). Nada foi instalado no jogo/BepInEx; o usuário copia a DLL manualmente.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/ConcussionPrototype.cs` | Máquina de estados (`Off/Running/Ending`), tecla de teste, envelope, balanço (`SwayAt`), guardas (vivo/consciente/não caído), `Init` (FieldRef + `SettingChanged`), resumo de log e `ResetAll` |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/ConcussionGhostView.cs` | Visão dupla: anel de `RenderTexture`, `CommandBuffer` de captura (anexado só no quadro da foto), Canvas overlay com `RawImage`s, alpha/âncora no mundo/dança, giro rápido, diagnóstico de Canvas; enum `ECapturePoint` |
| CRIADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/ConcussionLookPatch.cs` | Postfix `Priority.Last` em `Player.Look`: soma o balanço ao vetor da cabeça (escrita direta do campo; `Player.HeadRotation` intacto) |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/TRLImmersiveCombatMedicinePlugin.cs` | 21 `ConfigEntry` da seção `14. Concussão (Protótipo)`, `ConcussionPrototype.Init()` no Awake, `Tick` na 1ª linha do `Update`, versão 1.17.0 |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/TraumaState.cs` | `ResetAll()` chama `ConcussionPrototype.ResetAll()` (início e fim de raid) |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/TraumaPurge.cs` | Audit de resíduo inclui `concussion` (efeito ativo + imagens alocadas) |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/modded-V5/TRL-ImmersiveCombatMedicine.csproj` | `<Version>` 1.17.0 e referência a `UnityEngine.IMGUIModule` (foco em campo de texto) |
| MODIFICADO | `mods/TRL-ImmersiveCombatMedicine/PROPRIEDADES.md` | Seção 14 documentada (21 entradas) + histórico |

## PA-NN-MM resolvidos durante o build

> Todos os 10 pontos da review 01 (aceitos pelo usuário antes do build) foram aplicados na spec técnica e implementados assim.

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | B — Edge · 🔴 | `_ghostWanted` (espelho do F12 via `SettingChanged`, inscrito uma vez no `Init`) × `Ghost.IsActive`: o `Tick` só compara bools; `Begin`/`End` só quando o valor muda; `Begin` idempotente |
| PA-01-02 | C — Erro · 🟡 | Toque durante `Ending` religa a partir do envelope atual (`_inFrom`) |
| PA-01-03 | A — Gap · 🟡 | `Present`/`UpdateTurnSpeed` implementados com as fórmulas da spec §10 (sinais yaw/pitch/roll marcados TODO calibrar) |
| PA-01-04 | B — Edge · 🟡 | Opção avançada `Capture Point` (padrão `AfterImageEffects`), fonte `CurrentActive`, RT HDR quando `Before…` |
| PA-01-05 | C — Erro · 🟡 | `RawImage` esticada ao Canvas (âncoras 0–1); conversão com o `rect` real do Canvas |
| PA-01-06 | C — Erro · 🟢 | `sortingOrder` só ordena overlays (comentário corrigido); log único dos Canvas ativos no primeiro `Begin` da raid |
| PA-01-07 | A — Gap · 🟡 | `NoteCaptureFrame` no `Detach`, `quadro-max-outros`, rótulo `cpu-agendar`, `fps-antes=n/d` |
| PA-01-08 | A — Gap · 🟢 | `Tick` respeita `ConfigMasterEnabled` |
| PA-01-09 | B — Edge · 🟡 | `FieldRef` resolvido uma vez no `Init` com `try/catch`; Postfix retorna se `HeadVec == null` |
| PA-01-10 | A — Gap · 🟢 | `_rampIn`/`_rampOut` capturadas em `Start`/religar e `BeginOut` |

## Desvios da spec técnica (as-built)

- `ConcussionCfg` (helper de leitura agrupada) **não foi criado**: `ConcussionGhostView` lê os `ConfigEntry` estáticos direto (≈10 leituras por quadro, só durante o efeito).
- `PrevFrameWasCapture` (em vez do `CaptureFrameNow` do stub) mede o quadro que **acabou de terminar** — o `Detach` marca o quadro; o `Tick` do `ConcussionPrototype` usa isso para separar `quadro-max-na-captura` de `quadro-max-outros`.
- O Canvas fica filho do GameObject do plugin (padrão `BandAidUI`), não de um `DontDestroyOnLoad` próprio.

## Pendente de jogo (testes 1–5 da spec técnica §8)

Sinais de yaw/pitch/roll da âncora no mundo; foto preta/de cabeça para baixo (`Capture Point`, `Ghost Flip Vertical`); cor da cópia × imagem real; ordem do HUD (log `[Concussao] canvas ativos`); `Look` sem entrada (inventário/menu); ADS com ponto vermelho e luneta; escada e Q/E; FPS durante × antes (resumo do log); estado entre raids (`imagens-alocadas = 0`); host/client.

## Mudanças posteriores

> Atualizado por `/apply-code-review` a cada rodada. Cada entrada lista os achados aplicados/rejeitados/pulados naquela rodada e os arquivos tocados.

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-11 | Build concluído via `/code-mod` |
