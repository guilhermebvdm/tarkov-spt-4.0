# 001 — Port do Scope Handjob do SPT 4.1.6 para o SPT 4.0.13 · Review Técnica 01

**Mod:** Scope-Handjob
**Spec técnica:** [001-port-spt-41-to-40-02-spec-tech.md](001-port-spt-41-to-40-02-spec-tech.md)
**Data:** 2026-12-05

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Os defeitos da conversão do Antigravity estão na code review ([04-code-review-01](001-port-spt-41-to-40-04-code-review-01.md)), não aqui.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 1 · 🟢 Menores: 1 · ✅ Resolvidos: 0 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Risco | 🟡 | Integrações com Stance Overhaul e PiP Disabler não conferidas no 4.0 | Aberto |
| PA-01-02 | E — Identidade | 🟢 | GUID e textos ainda dizem "spt416" / SPT 4.1.6 | Aberto |

## Pontos

### PA-01-01 · C — Risco · 🟡 Importante

**Integrações com Stance Overhaul e PiP Disabler não conferidas no 4.0**

O mod procura `StanceOverhaul.Plugin` e membros como `StanceControllerInstance`, `_inputHandler`, `SetChosen(IStance)` (`StanceSupport.cs:47-63`), e o plugin `com.fiodor.pipdisabler` com a entrada `General / Mod Enabled` (`Settings.cs:97-118`). Esses nomes são da versão 4.1 desses mods. No 4.0 a falha é silenciosa e segura (aviso no log, integração desligada), então não bloqueia.

**Sugestão:** se o usuário usa Stance Overhaul no 4.0, conferir no `LogOutput.log` a linha `Stance Overhaul found: Short Stock support on` ou o aviso `stance controls changed`. O `TRL-StancesAndMobility` usa outro namespace (`CameraRotationMod`) e nunca será detectado.

### PA-01-02 · E — Identidade · 🟢 Menor

**GUID e textos ainda dizem "spt416" / SPT 4.1.6**

`Plugin.Guid = "scopehandjob.spt416"` (`Plugin.cs:11`), `README.md` do `source/`. Trocar a GUID renomeia o `.cfg` do BepInEx e perde a configuração de quem já usa.

**Sugestão:** manter a GUID; só ajustar texto se for publicar.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-05 | Review 01 criada |
