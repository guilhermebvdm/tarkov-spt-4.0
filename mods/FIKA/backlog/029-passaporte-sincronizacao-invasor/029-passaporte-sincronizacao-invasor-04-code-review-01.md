# 029 — Barreira de registro do invasor no handshake de entrada · Code Review 01
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Fork:** `modded-V4-teste-sync`
**Spec funcional:** [029-passaporte-sincronizacao-invasor-01-spec.md](029-passaporte-sincronizacao-invasor-01-spec.md)
**Spec técnica:** [029-passaporte-sincronizacao-invasor-02-spec-tech.md](029-passaporte-sincronizacao-invasor-02-spec-tech.md)
**Asbuild:** [029-passaporte-sincronizacao-invasor-05-asbuild.md](029-passaporte-sincronizacao-invasor-05-asbuild.md)
**Data:** 2026-10-23

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

Memória consultada: snapshot de 2026-10-21 (Sessão 18) · pendências que afetam: P-16.1 (016 sem validação in-game), P-17.1 (026 sem validação in-game). Nenhuma 🔴.

**Método:** diff só dos fontes entre `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core` (commit `ee748934`) e o fork. Tocou exatamente os 11 arquivos listados nos asbuilds do 029 e do 030, nada fora do escopo. Os achados do 030 estão na code review dele.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 1 · ✅ Resolvidos: 1 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B — Bug latente | 🟢 | Barreira pula sem log quando `_localPlayer` é nulo | ✅ Aplicado |
| CR-01-02 | E — Legibilidade/manutenção | 🟢 | Texto de aviso fixo em pt-BR, fora do sistema de locale | Pendente |

Verificado e **não** levantado:
- **Conexão cai durante a barreira:** `FikaClient.SendData` não faz nada sem `ServerConnection` (`Networking/FikaClient.cs:399-410`), então o loop só repete o aviso, sem exceção. É o mesmo comportamento das outras esperas de carga do cliente.
- **Join com o 2.10.0:** `VerifyServerVersion` só exige um **mínimo** de versão do servidor SPT (`FikaPlugin.cs`, `serverVersion >= _requiredServerVersion`); a versão do cliente não entra. O lockstep cliente×host é o CRC do DLL (`FikaBackendUtils.cs:227`).
- **Pacote:** `TryGet*` + `Valid` checado nos dois handlers; envio só na main thread; `try/catch` nos dois callbacks; hash 47853 sem colisão.
- **Normal start / reconexão:** sem deadlock e com resposta imediata esperada (review técnica 01).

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

### CR-01-01 · B — Bug latente · 🟢 Menor · ✅ Aplicado em 2026-10-23

**Barreira pula sem log quando `_localPlayer` é nulo**

**Local:** [`Main/GameMode/ClientGameController.cs:147-152`](../../modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs#L147)

**Problema:**
```csharp
if (FikaBackendUtils.IsSpectator || _localPlayer == null)
{
    return;
}
```
O caso do espectador é intencional. O de `_localPlayer == null` libera a barreira em silêncio.

**Por que importa:** `_localPlayer` é definido em `CoopGame.cs:555`, antes da barreira, então isso não deveria acontecer. Se acontecer (bug em outro ponto), o invasor entra sem confirmação e o log não diz por quê, que é exatamente o tipo de falha silenciosa que este item quer eliminar.

**Sugestão:** separar os dois casos e logar o segundo: `if (_localPlayer == null) { Logger.LogError("[Item029] _localPlayer nulo — barreira de registro pulada."); return; }`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `Main/GameMode/ClientGameController.cs` (`WaitForHostRegistration`): checagem do espectador separada da de `_localPlayer`; a segunda agora registra `LogError` antes de retornar (`// ref: CR-01-01`). Versão 2.10.0 → 2.10.1, compilado com 0 erros.

### CR-01-02 · E — Legibilidade/manutenção · 🟢 Menor

**Texto de aviso fixo em pt-BR, fora do sistema de locale**

**Local:** [`Main/GameMode/ClientGameController.cs:169`](../../modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs#L169)

**Problema:** `DisplayWarningNotification("O host ainda não confirmou a sua entrada na partida. ...")` usa texto literal. O resto do fluxo usa `LocaleUtils.X.Localized()`, com as chaves em `Fika-Server-CSharp/FikaServer/Assets/database/locales/global/*.json`.

**Por que importa:** jogador com o jogo em outro idioma vê o aviso em português. O fork já tem precedente de texto literal (itens 010 e 028, ex.: `FikaBackendUtils.cs` "Falha de comunicação com o servidor..."), e criar chave nova exigiria também rebuild e deploy do `FikaServer.dll`, só por isso.

**Sugestão:** aceitar como dívida e registrar no backlog um item de localização das mensagens do fork (029, 030, 010, 028) para quando o `FikaServer` for atualizado.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-23 | Code review 01 criada via `/code-review`: 0 🔴, 0 🟠, 0 🟡, 2 🟢. |
| 2026-10-23 | Aplicação de 1 achado via `/apply-code-review` — IDs aplicados: CR-01-01; pendente: CR-01-02 |
