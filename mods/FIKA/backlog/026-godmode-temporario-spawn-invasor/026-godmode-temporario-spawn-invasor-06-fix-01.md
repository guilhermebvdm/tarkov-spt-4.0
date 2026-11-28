# 026 — Fix 01 · Captura de `DamageCoeff` já zerado por outro mod deixa o godmode preso pra sempre

**Mod:** FIKA
**Target / Fork:** `mods/FIKA/modded-V4/`
**Item raiz:** [026-godmode-temporario-spawn-invasor-01-spec.md](026-godmode-temporario-spawn-invasor-01-spec.md)
**Asbuild:** [026-godmode-temporario-spawn-invasor-05-asbuild.md](026-godmode-temporario-spawn-invasor-05-asbuild.md)
**Versão:** `2.5.3`
**Criado:** 2026-10-18
**Disparado por:** feedback in-raid do usuário — teste real de invasão (item 010/025/026) numa raid de >1h já em andamento num Headless.

## Contexto

Usuário invadiu a raid de um amigo no Headless (validação dos itens 010/025/026). Os bots já reagiam corretamente ao invasor (item 014/025 confirmados funcionando — diferente do bug que o fork V2 tinha de bots nem registrarem o invasor como inimigo). Levou tiros, sobreviveu, e percebeu que a proteção temporária de spawn (item 026) **nunca desligou** — ficou com `DamageCoeff` em `0` (imunidade total) indefinidamente, mesmo bem depois do tempo de carência (5s pós-movimento) ter passado.

O usuário relatou um detalhe crucial: **o GodMode do mod MegaMod já estava ativado no momento da invasão.** Ele desativou o GodMode do MegaMod manualmente depois, e mesmo assim a imunidade persistiu.

## Causa raiz

A spec técnica original do item 026 (§0/§7) já tinha documentado esse exato risco como "mitigado, não eliminado" — este fix confirma que o risco se materializou, e identifica o mecanismo exato.

`SpawnProtectionController.Init()` ([`SpawnProtectionController.cs:36-53`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/SpawnProtectionController.cs#L36-L53), código anterior ao fix) capturava `healthController.DamageCoeff` no instante da ativação, assumindo que esse era "o valor normal de gameplay" a ser restaurado depois:

```csharp
_preProtectionDamageCoeff = healthController.DamageCoeff;  // capturado aqui
healthController.SetDamageCoeff(0f);
_protectionApplied = true;
```

Conferido em `GodModeScript.cs` do MegaMod ([`GodModeScript.cs:22,36`](../../../MegaMod/modded/src/CWX-MegaMod/ChadMode/GodModeScript.cs#L22)): quando o GodMode do MegaMod está ligado, `DamageCoeff` já está em `0` — e esse `0` é exatamente o que nosso `Init()` capturava como "`_preProtectionDamageCoeff`" se a invasão acontecesse enquanto o GodMode do MegaMod já estava ativo.

Na hora de desligar ([`:106-125`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/SpawnProtectionController.cs#L106-L125), código anterior ao fix), a lógica só verifica se `DamageCoeff` ainda é `0` antes de restaurar — e restaura pro valor **capturado**, que já era `0`:

```csharp
if (healthController.DamageCoeff == 0f)
    healthController.SetDamageCoeff(_preProtectionDamageCoeff);  // restaura pra 0, porque foi isso que foi capturado
```

Resultado: nossa própria "restauração" reescreve `0` em `0` — não é um bug de detecção (o código percebe corretamente que ainda está em `0` e tenta agir), é um bug de **qual valor foi guardado pra restaurar**. Confirmado por leitura do `ActiveHealthController.cs` (Assembly) que `DamageCoeff == 0f` nunca é um valor de gameplay legítimo — todas as checagens de dano/efeito no motor usam `> 0f` como gate, ou seja, `0f` só existe como marcador de "algum sistema de invulnerabilidade está ativo", nunca como estado normal.

**Parte não confirmada (documentada, não investigada a fundo):** o relato do usuário é de que a imunidade persistiu mesmo *depois* de ele desligar o GodMode do MegaMod manualmente. O mecanismo acima explica por que nossa proteção nunca desliga sozinha nesse cenário, mas não explica por si só por que o próprio `GodModeScript.StartTask()` do MegaMod (que restaura `DamageCoeff` pro valor certo ao desligar, `GodModeScript.cs:43`) não teria revertido a imunidade. Não há log da raid disponível pra confirmar a sequência exata — ver checklist de validação abaixo.

## Mudanças aplicadas

| Arquivo | Mudança |
|---|---|
| `modded-V4/Fika-Plugin/Fika.Core/Main/Components/SpawnProtectionController.cs` | `Init()`: se `DamageCoeff` já estiver em `0` no instante da ativação, a proteção de spawn **não é aplicada** (sem capturar, sem chamar `SetDamageCoeff`) — loga aviso e destrói o componente. Evita capturar `0` como "valor normal" e evita que nossa proteção interfira com um sistema de invulnerabilidade de outro mod já em andamento. |
| `modded-V4/Fika-Plugin/Fika.Core/FikaPlugin.cs` | Bump de versão SemVer patch `2.5.2` → `2.5.3`. |
| `modded-V4/Fika-Plugin/Fika.Core/Fika.Core.csproj` | `<Version>` acompanha o bump acima. |

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila via `dotnet build -c Release` sem erros (`Fika.Core` e `Fika.Headless`, ambos 0 erros).
- [ ] **In-raid:** invadir uma raid com o GodMode do MegaMod **já ativado** antes da invasão — confirmar que a proteção de spawn do item 026 não é aplicada (sem imunidade extra nossa) e que o GodMode do MegaMod continua controlável normalmente (ligar/desligar funciona, sem ficar preso). **Pendente.**
- [ ] **In-raid (cenário normal, regressão):** invadir/spawnar/reconectar **sem** nenhum outro mod de invulnerabilidade ativo — confirmar que a proteção de spawn continua funcionando normalmente (ativa, desliga sozinha após 5s de movimento real). **Pendente.**
- [ ] **Capturar o `BepInEx/LogOutput.log` dessa vez** — procurar a linha `[SpawnProtectionController] DamageCoeff já estava em 0 ao spawnar` (confirma que o novo caminho de proteção foi disparado) e, se a imunidade AINDA persistir depois do GodMode do MegaMod ser desligado, isso prova uma SEGUNDA causa não coberta por este fix — abrir investigação nova nesse caso, não assumir que este fix sozinho resolve. **Pendente.**
- [ ] **Fika/multiplayer:** sem regressão com outros jogadores — N/A nesta validação específica (cenário é sobre o próprio invasor, não interação com outros humanos).
- [ ] **raid1 → exit → raid2:** sem estado vazado entre raids — N/A, componente é recriado por spawn (`CoopGame.CreateLocalPlayer`), sem estado estático.
- [ ] **alt-F4 / morte / MIA:** teardown idempotente, sem exceção no LogOutput.log — já coberto pelo `OnDestroy()` existente (não alterado por este fix).
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-18 | Fix criado a partir de feedback in-raid real. Causa raiz confirmada por leitura de código (`SpawnProtectionController.cs` + `GodModeScript.cs` do MegaMod); correção aplicada e compilada (0 erros). Validação in-game e confirmação da causa secundária (imunidade persistente após desligar o MegaMod) ainda pendentes. |
