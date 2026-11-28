# 026 — Fix 03 · Fallback de ativação da proteção de spawn curto demais para invasão
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Fork:** `modded-V4-teste-sync` (contém o Fix 02; o `modded-V4` continua com 15 s)
**Item raiz:** [026-godmode-temporario-spawn-invasor-01-spec.md](026-godmode-temporario-spawn-invasor-01-spec.md)
**Asbuild:** [026-godmode-temporario-spawn-invasor-05-asbuild.md](026-godmode-temporario-spawn-invasor-05-asbuild.md)
**Criado:** 2026-10-22
**Disparado por:** log de raid real (Customs, `7ACIPL`, 2026-10-21) + dependência do item [029](../029-passaporte-sincronizacao-invasor/029-passaporte-sincronizacao-invasor-02-spec-tech.md)

## Contexto

O Fix 02 passou a ativar a proteção logo depois de `gameWorld.OnGameStarted()`, com um fallback de **15 s** a partir do `Init()` caso a ativação nunca fosse chamada. Na invasão de 2026-10-21, o log do convidado (Sivan, `LogOutput (3)`) mostra:

```
[SpawnProtectionController] Activate() não foi chamado a tempo -- ativando pelo fallback.
[SpawnProtectionController] Proteção ativada (DamageCoeff anterior: 1, 17.4s após o Init).
[ClientGameController] Waiting for host init
...
[Visceral Combat] GameStartedPatch: ...      ← OnGameStarted só veio DEPOIS
```

Ou seja, o fallback disparou no meio do carregamento, antes do `OnGameStarted`.

## Causa raiz

- A premissa do Fix 02 ("a janela `Init` → `OnGameStarted` é curta", registrada como risco aceito no [06-fix-02](026-godmode-temporario-spawn-invasor-06-fix-02.md)) **é refutada por esse log**: numa invasão, `Init()` roda em `CoopGame.CreateLocalPlayer`, e o `OnGameStarted` só vem depois de todo o `InitPlayer` (espera pelo host, clima, handshake), `TarkovApplication_LocalGameCreator_Patch.cs:217-223`. Isso passou de 15 s.
- Quando o fallback ativa antes do `OnGameStarted`, o `GodModeScript.Awake` do MegaMod (que roda no `OnGameStarted`) volta a capturar o `DamageCoeff = 0` da proteção como valor "normal", que é o cenário que o Fix 02 corrigiu.
- O item 029 coloca uma barreira de registro (até a confirmação do host) exatamente nessa janela, o que tornaria o fallback de 15 s ainda mais frequente.

## Mudanças aplicadas

| Arquivo | Mudança |
|---|---|
| `modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/Components/SpawnProtectionController.cs` | `ActivationFallbackSeconds` 15 s → 90 s, com comentário `ref: Fix 03 / item 029` |

**Risco residual aceito** (item 029, PA-01-02): uma barreira de registro acima de 90 s (host que não registra o jogador, caso anormal com aviso de erro na tela) ainda dispara o fallback antes do `OnGameStarted`.

**Observação em aberto, não tratada neste fix:** no mesmo log a proteção terminou com `Proteção encerrada, DamageCoeff = 0`, sem nenhuma linha do MegaMod no log do convidado. Alguma escrita de `SetDamageCoeff(0)` de terceiro foi interceptada durante a proteção. Se o convidado não estava com godmode ligado, é vazamento de imunidade. Pergunta pendente ao usuário.

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [ ] Compila via `/compile-mod` sem erros
- [ ] **In-raid:** invasão sem `Activate() não foi chamado a tempo`; `Proteção ativada` aparece depois do início do jogo (teste T7 do item 029)
- [ ] **In-raid com MegaMod:** godmode ligado antes de invadir continua funcionando depois da proteção (T1 do Fix 02)
- [ ] **Fika/multiplayer:** host e início normal de raid sem mudança — a constante só afeta o caminho de fallback
- [ ] **raid1 → exit → raid2:** sem estado vazado entre raids
- [ ] **alt-F4 / morte / MIA:** teardown idempotente, sem exceção no LogOutput.log
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-10-22 | Fix criado e aplicado no fork `modded-V4-teste-sync`, junto com o item 029 |
| 2026-10-23 | **Superado pelo [Fix 04](026-godmode-temporario-spawn-invasor-06-fix-04.md)**: subir o fallback para 90 s não bastava. A observação em aberto (`DamageCoeff = 0` ao fim) foi explicada: era o MegaMod guardando o 0 da proteção ativada pelo fallback. O fallback foi removido. |
