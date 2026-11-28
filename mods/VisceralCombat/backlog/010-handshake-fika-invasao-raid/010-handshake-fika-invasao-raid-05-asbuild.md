# 010 — Handshake de compatibilidade Fika trava cedo demais pra invasão de raid em andamento · As-Built

**Mod:** VisceralCombat
**Spec funcional:** [010-handshake-fika-invasao-raid-01-spec.md](010-handshake-fika-invasao-raid-01-spec.md)
**Spec técnica:** [010-handshake-fika-invasao-raid-02-spec-tech.md](010-handshake-fika-invasao-raid-02-spec-tech.md)
**Última review técnica:** [010-handshake-fika-invasao-raid-03-spec-tech-review-01.md](010-handshake-fika-invasao-raid-03-spec-tech-review-01.md)
**Build inicial:** 2026-09-25

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/VisceralCombat/modded/VisceralCombat/VisceralCombat/VisceralEntry.cs` | `StartVisceralHandshake()`/`EvaluateHandshakeAfterDelay` reescritos como `StartVisceralHandshake()`/`HandshakeLoop()`/`BroadcastHandshakePing()` — checagem periódica (5s inicial + retry a cada 10s) em vez de avaliação única travada aos 5s; comparação por conjunto de NetIds presentes (`CoopHandler.HumanPlayers`/`MyPlayer`) em vez de contagem; `AllPlayersHaveVisceralCombat` monotônica (só `false`→`true` dentro da mesma raid); campo `_handshakeLoopCoroutine` permite parar o loop da raid anterior. Versão `3.12.9` → `3.13.0`. |
| MODIFICADO | `mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.csproj` | `<Version>` `3.12.9` → `3.13.0`. |

## PA-NN-MM resolvidos durante o build

> Pontos da última review técnica que foram **aplicados como parte da implementação** (não como /apply-code-review posterior).

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | A — Gap · 🟡 Importante | Já resolvido na spec técnica antes do `/code-mod` — comparação por conjunto de NetIds (`CoopHandler.HumanPlayers`/`MyPlayer`) em vez de contagem; o código implementado segue exatamente esse stub. |
| PA-01-02 | A — Gap · 🟢 Menor | Documental — citação de `[P-7.3]` corrigida na spec técnica antes do build (check AP-11, §9); nenhuma mudança de código necessária. |

## Mudanças posteriores

> Atualizado por `/apply-code-review` a cada rodada. Cada entrada lista os achados aplicados/rejeitados/pulados naquela rodada e os arquivos tocados.

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-25 | Build concluído via `/code-mod` — 0 erros, mesmos 20 warnings pré-existentes do mod. Instalado automaticamente em `E:/Tarkov Red Line/BepInEx/plugins/VisceralCombat`; cópia para `E:\Tarkov Red Line - SERVER TEST` pendente de confirmação do usuário. |
