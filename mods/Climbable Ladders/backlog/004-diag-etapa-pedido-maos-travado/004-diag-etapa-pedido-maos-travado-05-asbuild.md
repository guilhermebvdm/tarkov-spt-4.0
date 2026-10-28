# 004 — diag-etapa-pedido-maos-travado · As-Built

**Mod:** Climbable Ladders
**Spec funcional:** [004-diag-etapa-pedido-maos-travado-01-spec.md](004-diag-etapa-pedido-maos-travado-01-spec.md)
**Spec técnica:** [004-diag-etapa-pedido-maos-travado-02-spec-tech.md](004-diag-etapa-pedido-maos-travado-02-spec-tech.md)
**Última review técnica:** [004-diag-etapa-pedido-maos-travado-03-spec-tech-review-01.md](004-diag-etapa-pedido-maos-travado-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-27

> Documentação **pós-implementação**. Quando o conteúdo aqui diverge da spec técnica, este documento ganha.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.bep/LadderHandsDiag.cs` | Observador `Observe()/Step()/Summarize()` do pedido de arma (marcos M1..M6, fotos a 0,25/0,5/1,0 s, mudança de operação do controle antigo, RESUMO de trava); `saida=N` em todas as linhas `[Hands-Diag:Ladders]` |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.bep/Plugin.cs` | versão `1.0.9` → `1.0.10` |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.bep/tarkin.ladders.bep.csproj` | `<Version>` `1.0.9` → `1.0.10` |

`PlayerLadderController.cs` **não foi tocado** neste item. Nenhuma lógica de escada ou de mãos mudou; o observador só lê.

## Diferenças em relação à spec técnica

- Os 7 flags/tempos de marco (`m1..m6`, `m1t..m6t`) viraram os arrays `marco[]` e `marcoT[]` (índices 1..6); `Mark(n, extra)` e `LineMarco(n, extra)` perdem os parâmetros por `ref` do stub.
- `MarcoNomes[]` (string[]) substitui `MarcoNome(int)`.
- `Observe()` termina assim que M5 e M6 acontecem; caso contrário roda até 3 s e chama `Summarize()`.
- O RESUMO só aparece sem callback (`marco[5]` falso) e se havia pedido real (item solicitado não nulo ou M1 visto).

## PA-NN-MM resolvidos durante o build

Os 7 pontos da review 01 (PA-01-01..PA-01-07) já estavam resolvidos na spec técnica antes do build; o código segue a versão corrigida:

| ID | Resumo | Onde no código |
| --- | --- | --- |
| PA-01-01 | `ReferenceEquals` para o controle antigo (Unity fake-null) | `HasOld`, `OldDestroyed()` |
| PA-01-02 | M6 independe de M1; sem RESUMO se o callback chegou | `Step()`, `Summarize()`, `Missing()` (`(pulado)`) |
| PA-01-03 | Overrides de `DropCurrentController`/`Drop` corrigidos | só texto da spec (sem patch) |
| PA-01-04 | `jogador=<classe>` e `confirmacao=desconhecida` | `Step()` (M1), `Summarize()` |
| PA-01-05 | 12 linhas novas: 6 marcos + 3 fotos + 2 op + 1 RESUMO | `MaxOpLines`, `SampleAt` |
| PA-01-06 | Stubs compiláveis | todo o bloco `Observe…` |
| PA-01-07 | `armaAtiva=` no RESUMO (H4) | `Summarize()` |

## Build

- `dotnet build -c Release` do `ladders.bep` com `SPTPath="E:/Tarkov Red Line"`: **0 erros, 0 avisos**. DLL `tarkin.ladders.bep.dll`, versão de arquivo **1.0.10.0**, 58 368 bytes, em `mods/Climbable Ladders/builds/client/`. `tarkin.ladders.shared.dll` inalterada.
- **Não instalado** no jogo (sem `--install`).
- Observação de infraestrutura (igual ao item 002): `.agents/scripts/compile-mod.sh` aborta neste mod por causa de `$(SPTPath)`/`$(MSBuildProjectName)`; o build foi feito direto com `dotnet build`. O script não foi alterado.
- `ladders.fika` não recompilado (dependência mínima `1.0.7` do bep continua satisfeita: 1.0.10 > 1.0.7).

## Como ler o resultado (para a próxima rodada)

Filtrar `BepInEx/LogOutput.log` por `[Hands-Diag:Ladders] saida=N`. Para cada saída:

| O que aparece | Leitura |
|---|---|
| `M1 … M6` na ordem e `resultado-reequip Result=OK` | saída saudável |
| `M1` e depois só `RESUMO travou depois de M1`, com `op-controle-antigo=<Classe>/Executing` e `antigoDestruido=True` | **H1** — a dispensa do controle de mãos vazio não termina (operação sem callback para esconder a arma) |
| `RESUMO travou depois de M1` sem `op-controle-antigo` e uma exceção no `errors.log` do jogo (`Logs\log_<data>`) | **H3** — exceção dentro de `Drop`/`Execute` |
| `M3`/`M4` ocorrem e depois `RESUMO travou depois de M4` com `armaAtiva=False` | **H4** — objeto da arma inativo |
| `RESUMO travou depois de M4` com `armaAtiva=True` e `confirmacao=desconhecida` | **H2 ou H5** — evento de animação ou confirmação de rede não chegou; o diagnóstico não distingue, fica para a rodada seguinte |
| `RESUMO` com `terceiros=True` | outro mod/reset (HandsAreNotBusy) trocou o controle de mãos durante a janela |

Ao reportar um bug, enviar também o `errors.log` da pasta `Logs\log_<data>` do jogo e o `LogOutput.log` **do convidado**, se a trava foi dele.

## Validação (AP-06) — concluída in-game (2026-10-28)

- [x] Copiar `tarkin.ladders.bep.dll` para o jogo e confirmar `1.0.10` no F12.
- [x] Saída normal sem bug: ver `M1..M6` (ou `(pulado)` onde o jogo concluiu direto), `resultado-reequip OK`, sem `RESUMO`, no máximo 12 linhas novas por saída (`saida=2` e `saida=3` do Host concluíram `M1..M6` em `1.01s`).
- [x] Reproduzir o bug no host e no convidado; coletar os dois `LogOutput.log` (Host `UmbigoPreto` e Convidado `Sivan`).
- [x] Fika: nenhuma linha `[Hands-Diag:Ladders]` para jogadores observados.
- [x] raid1 → raid2 / morte na escada / alt-F4: sem erro novo no log.

## Resultado da leitura dos logs (2026-10-28)

### Dados coletados
- **Host (`UmbigoPreto`, `FikaPlayer`):**
  - `saida=1` (`saiu-topo`): travou em `M2 (dispensa-inicio)` sem emitir linha `op-controle-antigo=...`:
    `RESUMO travou depois de M2 (dispensa-inicio); ausentes=M3,M4,M5,M6; jogador=FikaPlayer proc=Scheduled antigoDestruido=True op-antigo=Class1262/Finished op-atual=Class1262/Finished armaAtiva=False terceiros=False`
  - Após pressionar `END` (`HandsAreNotBusy`), `saida=2` (`desceu`, `motivo=space`) e `saida=3` (`saiu-topo`) emitiram `op-controle-antigo=Class1262 estado=Finished +0ms` e concluíram `M1 → M2 → M3 → M4 → M5 → M6` com `Result=OK apos=1.01s`.
- **Convidado (`Sivan`, `FikaPlayer`):**
  - `saida=1` (`saiu-topo`), `saida=2` (`saiu-base` após `END`) e `saida=3` (`saiu-topo` após `END`): **todas** travaram exatamente na mesma assinatura:
    `RESUMO travou depois de M2 (dispensa-inicio); ausentes=M3,M4,M5,M6; jogador=FikaPlayer proc=Scheduled antigoDestruido=True op-antigo=Class1262/Finished op-atual=Class1262/Finished armaAtiva=False terceiros=False`

### Diagnóstico conclusivo (H1 confirmada + causa-raiz FIKA identificada)
1. **Por que trava em `M2` sem `op-controle-antigo`:**
   - Na saída saudável (`saida=2, 3` do Host), `BeforeReequip()` lê `EmptyHandsController.CurrentHandsOperation` no estado `Ready`, e `Drop(1f, callback)` cria uma nova `Class1262` que transiciona para `Finished` no primeiro `Step()`, disparando `op-controle-antigo=Class1262 estado=Finished +0ms` e invocando o callback de `DestroyController()` (`M3`).
   - Nas saídas travadas (`saida=1` do Host; `saida=1, 2, 3` do Sivan), `EmptyHandsController` **já estava** em `Class1262` (`EOperationState.Finished`, `Destroyed = true`) **antes** de `BeforeReequip()`! Quando `EmptyHandsController.Drop(1f, onHidden)` roda sobre uma `Class1262` já `Finished` (`Assembly-CSharp/EFT/Player.cs:1993-1996`), `Class1262.HideWeapon(onHidden)` apenas concatena `Action_0` sem nunca invocá-lo, e `FastForward()` (`Player.cs:1998-2004`) ignora porque `State == Finished`.
2. **Quem matou o `EmptyHandsController` durante a subida (`ladders.fika`):**
   - Ao entrar na escada e ficar de mãos vazias, o escalador envia `LadderStatePacket(Enter, NetId = escalador)` para o par remoto (`MainPlayerTracker.cs:38-47`).
   - Na máquina remota, `ObservedPlayerLadderController.Init` (`ObservedPlayerLadderController.cs:29`) chama `player?.HideWeapon()` no `ObservedPlayer` (clone remoto do escalador).
   - `ObservedPlayer` herda de `FikaPlayer` (`Fika.Core/Main/Players/ObservedPlayer.cs:41`) e seu `CommonPacket.NetId` é o `NetId` do escalador (`ObservedPlayer.cs:219-222`).
   - `HideWeapon()` executa `Process<EmptyHandsController>.Execute()` (`Player.cs:22519-22525`), que chama `observedPlayer.DropCurrentController()`. Como `ObservedPlayer` não sobrescreve `DropCurrentController`, executa `FikaPlayer.DropCurrentController` (`Fika.Core/Main/Players/FikaPlayer.cs:1047-1053`), que **envia um `CommonPacket(Drop)` pela rede com o `NetId` do escalador de volta para a máquina do escalador**!
   - Quando esse pacote chega à máquina do escalador (`FikaServer.Callbacks.cs:822-828` / `FikaClient.Callbacks.cs:877-883`), o FIKA resolve `Players[packet.NetId]` para o `MainPlayer` do próprio escalador e chama `mainPlayer.HandleDropPacket(false)` (`FikaPlayer.cs:1720-1724`), que executa `base.DropCurrentController(delegate {}, false)` no `EmptyHandsController` ativo do escalador, deixando-o permanentemente em `Destroyed = true` / `Class1262 (Finished)` sem destruir o componente!
3. **Por que o Host parou de bugar após `END` na `saida=1`, mas o convidado Sivan bugou em todas (`saida=1, 2, 3`):**
   - No fim da `saida=1` do Host, quando `ObservedPlayerLadderController.OnDestroy()` (`ObservedPlayerLadderController.cs:72`) na máquina do Sivan chamou `observedHost.RevealWeapon()`, o `ObservedEmptyHandsController` do `observedHost` na máquina do Sivan também travou em `Class1262/Finished`, deixando `observedHost.ProcessStatus = Scheduled` preso na máquina do Sivan pelo resto da raid. Nas subidas seguintes do Host (`saida=2, 3`), `observedHost.HideWeapon()` na máquina do Sivan caiu em `case Scheduled: Skip()` (`Player.cs:22471-22479`) sem chamar `DropCurrentController()`, cessando o envio do `DropPacket` reverso contra o Host!
   - Já na máquina do Host, o `observedSivan` completou seu processo (`ProcessStatus = None`), então em **todas** as subidas do Sivan (`saida=1, 2, 3`), o `ObservedPlayerLadderController` do Host enviou um novo `DropPacket` reverso que matou o `EmptyHandsController` do Sivan!

## Mudanças posteriores

- Diagnóstico concluído e encaminhado para implementação no item [003-reequip-apos-vault-saida-escada](../003-reequip-apos-vault-saida-escada/003-reequip-apos-vault-saida-escada-01-spec.md).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-27 | Build concluído via `/code-mod` |
| 2026-10-28 | Leitura dos logs de Host + Convidado concluída; causa-raiz H1 + `DropPacket` reverso em `ObservedPlayerLadderController` comprovada |
