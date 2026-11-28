# 026 — Fix 04 · Jogador fica imortal com o MegaMod desligado (fallback da proteção antes do OnGameStarted)
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Forks:** aplicado no `modded-V4-teste-sync` (2.10.2) e no `modded-V4` (2.8.2, versão que o Sivan usa).
**Item raiz:** [026-godmode-temporario-spawn-invasor-01-spec.md](026-godmode-temporario-spawn-invasor-01-spec.md)
**Asbuild:** [026-godmode-temporario-spawn-invasor-05-asbuild.md](026-godmode-temporario-spawn-invasor-05-asbuild.md)
**Criado:** 2026-10-23
**Disparado por:** feedback in-raid — Sivan relata godmode do MegaMod **desligado** e personagem sem receber dano.

## Contexto

O convidado Sivan está com o godmode do MegaMod desligado e o personagem não recebe dano. O mesmo sintoma já estava no log dele da raid `7ACIPL` (2026-10-21):

```
[SpawnProtectionController] Activate() não foi chamado a tempo -- ativando pelo fallback.
[SpawnProtectionController] Proteção ativada (DamageCoeff anterior: 1, 17.4s após o Init).
...
[SpawnProtectionController] Proteção encerrada, DamageCoeff = 0.
```

No [Fix 03](026-godmode-temporario-spawn-invasor-06-fix-03.md) esse `DamageCoeff = 0` ficou registrado como observação em aberto. Este fix fecha a causa.

## Causa raiz

Sequência numa invasão, com o MegaMod instalado e o godmode **desligado**:

1. O carregamento do invasor passa do fallback por tempo (15 s no `modded-V4`, 90 s no fork após o Fix 03). A proteção ativa **antes** do `OnGameStarted` e escreve `DamageCoeff = 0` (`SpawnProtectionController.Activate`, intenção guardada = 1).
2. No `OnGameStarted`, o MegaMod cria o `GodModeScript`. O `Awake` dele guarda `_oldHealthCoef = DamageCoeff`, que é **o nosso 0** (`mods/MegaMod/modded/src/CWX-MegaMod/ChadMode/GodModeScript.cs` `Awake`).
3. O `RunFirstTime` do MegaMod chama `GodModeScript.StartTask()`; com o godmode desligado ele faz `SetDamageCoeff(_oldHealthCoef)`, ou seja, `SetDamageCoeff(0)` (`GodModeScript.cs` `StartTask`, ramo `else`; `MegaModScript.cs` `RunFirstTime`).
4. A proteção está ativa: o patch intercepta a escrita e grava a intenção **0** (`ActiveHealthController_SetDamageCoeff_Patch` → `TryInterceptExternalWrite`).
5. Ao fim da proteção, `EndProtection` aplica a intenção: `SetDamageCoeff(0)` → **imortal até o fim da raid**.
6. Ligar e desligar o godmode do MegaMod não resolve: desligar volta a aplicar o `_oldHealthCoef` guardado, que é 0. O comando `god` do Fika só existe em build DEBUG (`ConsoleCommands/FikaCommands.cs:22-504`).

A premissa do [Fix 02](026-godmode-temporario-spawn-invasor-06-fix-02.md) de que a janela `Init` → `OnGameStarted` é curta já tinha sido refutada no Fix 03. O Fix 03 só aumentou o fallback para 90 s, o que **reduz mas não elimina** o caso: a barreira do item 029 fica dentro dessa janela e não tem teto.

**Por que remover o fallback é seguro:** `Activate()` é chamado logo depois de `gameWorld.OnGameStarted()` (`Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:221-223`), que sempre roda no fluxo de criação do Fika. Se esse caminho falhar antes, a raid nem começa, e não há o que proteger. Sem o fallback, o MegaMod sempre lê o `DamageCoeff` real no `Awake`. Com o godmode ligado, o `RunFirstTime` escreve 0 antes do `Activate`, que então guarda 0 como intenção, o comportamento correto.

## Mudanças aplicadas

| Arquivo | Mudança |
|---|---|
| `modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/Components/SpawnProtectionController.cs` | Removidos a constante `ActivationFallbackSeconds` e o bloco de ativação por tempo no `Update`; o estado `PendingActivation` só sai via `Activate()` (comentários `ref: Fix 04`) |
| `.../Fika.Core/FikaPlugin.cs`, `Fika.Core.csproj` | Versão 2.10.1 → 2.10.2 |

**Build:** `Fika.Core.dll` 2.10.2 do fork, 0 erros (2026-10-23 19:55), cópia em `mods/FIKA/builds/fork-teste-sync-2.10.2/`; e `Fika.Core.dll` 2.8.2 do `modded-V4` (mesma mudança, 2.8.1 → 2.8.2), 0 erros (19:58), cópia em `mods/FIKA/builds/V4-2.8.2/`. Os dois compilam para a mesma `builds/client/`; as pastas separadas evitam confusão.

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila via `/compile-mod` sem erros
- [ ] **In-raid (convidado com MegaMod, godmode desligado):** invadir uma raid; o log mostra `Proteção ativada (DamageCoeff anterior: 1, ...)` e **não** mostra `ativando pelo fallback`; ao fim, `Proteção encerrada, DamageCoeff = 1`; o personagem volta a receber dano
- [ ] **In-raid (godmode ligado antes de entrar):** depois da proteção, o godmode continua funcionando (T1 do Fix 02)
- [ ] **In-raid:** ligar e desligar o godmode do MegaMod depois da proteção alterna de verdade entre imortal e mortal
- [ ] **Fika/multiplayer:** host e início normal de raid sem mudança (o fallback nunca era necessário neles)
- [ ] **raid1 → exit → raid2:** sem estado vazado entre raids
- [ ] **alt-F4 / morte / MIA:** teardown idempotente, sem exceção no LogOutput.log
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Fix criado e aplicado no fork `modded-V4-teste-sync` (2.10.2) a partir do relato do Sivan e do log da raid 7ACIPL |
| 2026-10-23 | Aplicado também no `modded-V4` (2.8.2), que é a versão em uso pelo Sivan |
