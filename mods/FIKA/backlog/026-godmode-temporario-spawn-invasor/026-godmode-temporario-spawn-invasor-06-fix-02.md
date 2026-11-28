# 026 — Fix 02 · Proteção de spawn derruba o godmode de outros mods (MegaMod) — rastrear a intenção dos outros em vez de "restaurar"

**Mod:** FIKA
**Target / Fork:** `mods/FIKA/modded-V4/`
**Item raiz:** [026-godmode-temporario-spawn-invasor-01-spec.md](026-godmode-temporario-spawn-invasor-01-spec.md)
**Asbuild:** [026-godmode-temporario-spawn-invasor-05-asbuild.md](026-godmode-temporario-spawn-invasor-05-asbuild.md)
**Fix anterior:** [026-godmode-temporario-spawn-invasor-06-fix-01.md](026-godmode-temporario-spawn-invasor-06-fix-01.md)
**Versão alvo:** `2.8.1` (atual: `2.8.0`)
**Criado:** 2026-10-21
**Status:** CODADO e compilado (0 erros) — aguardando validação in-raid e `/compile-mod`.
**Disparado por:** feedback in-raid do usuário — entrando na raid com o GodMode do MegaMod já ligado, o personagem ainda morre/recebe dano; só volta a funcionar desligando e ligando o godmode do MegaMod de novo.

## Contexto

Mesmo com o Fix 01 (pular a proteção quando `DamageCoeff` já é 0 no `Init()`), o usuário continua perdendo o godmode do MegaMod ao entrar na raid. O Fix 01 cobria só uma das duas ordens de execução possíveis; a ordem real é a outra (ver abaixo).

## Causa raiz

Dois mecanismos independentes, ambos por escrever/ler a **mesma variável** (`ActiveHealthController.DamageCoeff`, [ActiveHealthController.cs:3673-3681](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L3673-L3681)) como se ela tivesse um único dono.

**1. Ordem de execução (fato, lido no código).**
`TarkovApplication_LocalGameCreator_Patch` faz `await coopGame.InitPlayer(...)` e **só depois** `gameWorld.OnGameStarted()` ([TarkovApplication_LocalGameCreator_Patch.cs:216-220](../../modded-V4/Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs#L216-L220)). Nosso `SpawnProtectionController.Init()` roda dentro de `InitPlayer` → `CreateLocalPlayer` ([CoopGame.cs:560](../../modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs#L560)), ou seja, **antes**. O MegaMod entra num Postfix de `GameWorld.OnGameStarted` ([MegaModPatch.cs:11-26](../../../MegaMod/modded/src/CWX-MegaMod/MegaModPatch.cs#L11-L26)) e seu `Awake` roda na hora: por isso, quando o MegaMod acorda, o nosso 0 já está lá.

**2. Consequências dessa ordem (fato, lido no código do MegaMod).**
- O `Awake` do `GodModeScript` guarda `_oldHealthCoef = DamageCoeff` ([GodModeScript.cs:17](../../../MegaMod/modded/src/CWX-MegaMod/ChadMode/GodModeScript.cs#L17)) — captura **o nosso 0** como "valor normal".
- O MegaMod aplica o godmode **uma única vez** (`RunFirstTime`, [MegaModScript.cs:80](../../../MegaMod/modded/src/CWX-MegaMod/MegaModScript.cs#L80)) e depois só quando o toggle muda (`SettingChanged`, `:93`). Não reaplica a cada frame.
- Fim da nossa proteção: `EndProtection()` vê `DamageCoeff == 0`, assume "ainda é o meu 0" e restaura para o valor capturado no `Init()` (1) ([SpawnProtectionController.cs:136-139](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/SpawnProtectionController.cs#L136-L139)). Isso apaga o godmode do MegaMod, que nunca reaplica → **sintoma atual**. Ligar/desligar o toggle chama `StartTask` de novo e conserta.
- Variante já vista no Fix 01: com o MegaMod OFF no início, `StartTask` escreve `_oldHealthCoef` (= nosso 0) e depois, ao ligar e desligar, restaura "0" → imunidade presa.

**Por que checar o valor não resolve (premissa do Fix 01 refutada):** nosso 0 e o 0 do MegaMod são indistinguíveis; "ainda está em 0, logo é meu" erra sempre que alguém escreve 0 por cima do nosso. O Fix 01 cobriu só o caso "já era 0 no `Init()`", impossível de acontecer na ordem real acima (o MegaMod ainda nem acordou).

**Outros escritores de `DamageCoeff` dentro do próprio FIKA (precisam coexistir):** `FikaPlayer.cs:746/781` (caído `0` / reanimado `1f`), `ClientGameController.cs:469` e `HostGameController.cs:857` (extração `0`), `BaseGameController.ExtractRoutine` (`:636-638`, força 0 todo frame), `CoopGame.cs:625` (só `#if DEBUG`), `FikaCommands.cs:200` (comando `god`). O mecanismo novo trata todos como "intenção externa" — não precisa conhecer nenhum deles.

## Solução (3 peças)

### A. Rastrear a intenção dos outros (resolve "ligou/desligou durante a proteção")
Harmony **Prefix** em `ActiveHealthController.SetDamageCoeff(float)` (método público, **não virtual**, definição única no Assembly — conferido por grep — logo sem risco AP-03 de overrides):
- Instância não é a do jogador local protegido, ou proteção não está ativa, ou a escrita é nossa (`WritingOwn`) → `return true` (comportamento original, zero impacto).
- Proteção ativa e escrita de terceiro → grava `IntendedDamageCoeff = value` e `return false` (**adia** a escrita real: o coeficiente fica em 0 até o fim da nossa proteção, mas lembramos o que o outro mod queria).
- No `EndProtection()`: `WritingOwn = true; SetDamageCoeff(IntendedDamageCoeff); WritingOwn = false;`. Se ninguém mexeu, `IntendedDamageCoeff` é o valor lido na ativação (comportamento atual).

Resultado nos cenários do usuário:

| Cenário | `Intended` | No fim da proteção |
|---|---|---|
| MegaMod ON antes de entrar (já 0 na ativação) | 0 | fica 0 (godmode mantido); proteção nossa roda em paralelo |
| MegaMod ON antes, desliga **durante** nossa proteção | 1 (valor antigo escrito por ele) | nossa proteção segue até o fim, depois vai pra 1 (godmode **fica desligado**) |
| MegaMod OFF, liga **durante** nossa proteção | 0 | fica 0 (godmode **mantido**) |
| Ninguém mexe | valor lido na ativação (1) | volta pra 1 (comportamento atual) |

Com isso o guard do Fix 01 (`DamageCoeff == 0` → pula a proteção) deixa de ser necessário e é **removido**: a intenção 0 já representa "alguém quer invulnerável" e é preservada corretamente. Isso também implementa literalmente o pedido do usuário (proteção em paralelo; "antes" e "durante" decidem o "depois").

### B. Impedir que o MegaMod capture o nosso 0 (resolve "valor antigo" errado)
Não escrever 0 em `InitPlayer`. A ativação (ler o valor real, `SetDamageCoeff(0)`, ligar a máquina de estados) passa para **imediatamente depois** de `gameWorld.OnGameStarted()` na `TarkovApplication_LocalGameCreator_Patch` (código nosso, linha 220): `SpawnProtectionController.Current?.Activate();`. Como `AddComponent` dispara `Awake` de forma síncrona dentro do Postfix do MegaMod, quando a nossa linha roda o MegaMod **já capturou o valor real (1)** e já aplicou o toggle atual. Determinístico, sem depender de prioridade de Harmony nem de "esperar 1 frame".
- `Init()` passa a só guardar a referência (`Current`) e não toca em saúde.
- **Fallback:** se `Activate()` não for chamado em ~15 s após o `Init()` (caminho de início sem `OnGameStarted`, exceção etc.), o próprio `Update()` ativa. Evita perder a proteção em silêncio.
- **Risco aceito a validar:** durante a janela `Init()` → `OnGameStarted` a proteção não existe. Estimativa: janela curta e o jogador local ainda não recebe dano (o mundo local só inicia em `OnGameStarted`). Confirmar por log (timestamp de `Init` vs `Activate`) e em invasão real.

### C. Estado estático e teardown
- `Current` é estático (referência única), definido no `Init()` e **limpo no `OnDestroy()`** — raid-scoped, sem vazar para a raid seguinte (AP-01). O Prefix também checa `Current != null` e `ReferenceEquals(__instance, Current.HealthController)`.
- `OnDestroy()` → `EndProtection()` idempotente (já existe); se destruído antes de `Activate()`, não escreve nada.
- Thread: tudo na thread principal (Unity); sem sincronização extra.

## Arquivos (aplicados em 2026-10-21)

| Arquivo | Mudança |
|---|---|
| `modded-V4/Fika-Plugin/Fika.Core/Main/Components/SpawnProtectionController.cs` | `Current` estático; `Init()` só guarda referência; novo `Activate()`; `IntendedDamageCoeff` + `WritingOwn`; `EndProtection()` escreve a intenção; remove guard do Fix 01; fallback no `Update()`; `OnDestroy()` limpa `Current`. |
| `modded-V4/Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/` (novo `ActiveHealthController_SetDamageCoeff_Patch.cs`) | Prefix descrito em A, seguindo o padrão `_patchManager.EnablePatch(...)` de `FikaPlugin.cs`. |
| `modded-V4/Fika-Plugin/Fika.Core/FikaPlugin.cs` | `FikaVersion` `2.8.0` → `2.8.1`. O patch novo é top-level em `PlayerPatches/` e entra por auto-discovery de `_patchManager.EnablePatches()` (mesmo precedente de `Player_OnDead_Patch`), sem registro manual. |
| `modded-V4/Fika-Plugin/Fika.Core/Fika.Core.csproj` | `<Version>` acompanha. |
| `modded-V4/Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs` | 1 linha após `gameWorld.OnGameStarted();` chamando `Activate()`. |

API pública: nenhuma classe/método público existente é renomeado ou muda de assinatura (regra de compat com mods externos); `SpawnProtectionController` é interna ao item 026.

## Alternativas descartadas

- **Trava própria de dano (não mexer em `DamageCoeff`):** o motor usa `DamageCoeff > 0f` como porteiro de `ApplyDamage` e de ~12 métodos de efeito ([ActiveHealthController.cs:3698,3723,4048-4213](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L3723)); replicar exigiria interceptar todos (sangramento, fratura, dor...). Mais superfície e risco que a solução acima.
- **Ler/consertar o valor "antigo" que o MegaMod guarda:** exigiria interceptar o getter de `DamageCoeff` (propriedade em classe base genérica `GClass3009<T>`) — frágil. A peça B evita o problema na origem.
- **Aplicar a proteção com atraso fixo (1–2 frames):** dependeria de suposição de ordem; a chamada direta após `OnGameStarted()` é determinística.

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila (`dotnet build -c Release` de `Fika.Core`, 0 erros, `2.8.1`). Instalação no jogo via `/compile-mod FIKA` ainda pendente.
- [ ] **In-raid T1:** MegaMod GodMode **ON** antes de entrar → godmode continua ligado depois dos 5 s de movimento (sem precisar religar). Log mostra `Activate()` depois do MegaMod.
- [ ] **In-raid T2:** MegaMod ON → **desligar durante** a proteção → imune só até o fim da proteção; depois recebe dano normalmente.
- [ ] **In-raid T3:** MegaMod OFF → **ligar durante** a proteção → godmode permanece após o fim da proteção.
- [ ] **In-raid T4 (regressão):** sem nenhum mod de godmode → proteção de spawn funciona e desliga sozinha (`DamageCoeff` volta a 1).
- [ ] **In-raid T5:** ligar e desligar o MegaMod depois da proteção → comportamento correto (sem imunidade presa do Fix 01).
- [ ] **Invasão (item 010) e reconexão:** a janela `Init()` → `OnGameStarted` não causa dano indevido; comparar timestamps no log.
- [ ] **Fika/multiplayer:** estado caído/reanimado (`FikaPlayer.cs:746/781`) e extração (`ExtractRoutine`) durante a proteção não deixam `DamageCoeff` errado depois.
- [ ] **raid1 → exit → raid2:** `Current` nulo na raid seguinte; sem estado vazado.
- [ ] **alt-F4 / morte / MIA:** `OnDestroy` idempotente, sem exceção no `LogOutput.log`.
- [ ] Memória do mod atualizada (`/update-memory`) com a lição (escritor compartilhado de variável → rastrear intenção, não restaurar valor).

## Histórico

| Data | Evento |
|---|---|
| 2026-10-21 | Fix 02 especificado a partir de relato in-raid. Causa raiz confirmada por leitura de código (ordem `InitPlayer` → `OnGameStarted`, `GodModeScript` do MegaMod, escritores de `DamageCoeff` no FIKA). Solução desenhada com o usuário (rastrear intenção + ativação pós-`OnGameStarted`). Código ainda não escrito. |
| 2026-10-21 | Código aplicado: `SpawnProtectionController` reescrito (`Current`, `Activate()`, intenção adiada, fallback 15 s), novo `ActiveHealthController_SetDamageCoeff_Patch`, `Activate()` após `OnGameStarted()`, versão `2.8.1`. `dotnet build` Release: 0 erros. Validação in-raid pendente. |
