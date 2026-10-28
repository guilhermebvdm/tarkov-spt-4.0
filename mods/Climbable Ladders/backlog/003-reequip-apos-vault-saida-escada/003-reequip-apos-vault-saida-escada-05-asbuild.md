# 003 — reequip-apos-vault-saida-escada · As-Built

**Mod:** Climbable Ladders
**Spec funcional:** [003-reequip-apos-vault-saida-escada-01-spec.md](003-reequip-apos-vault-saida-escada-01-spec.md)
**Spec técnica:** [003-reequip-apos-vault-saida-escada-02-spec-tech.md](003-reequip-apos-vault-saida-escada-02-spec-tech.md)
**Última review técnica:** [003-reequip-apos-vault-saida-escada-03-spec-tech-review-01.md](003-reequip-apos-vault-saida-escada-03-spec-tech-review-01.md)
**Code review:** [003-reequip-apos-vault-saida-escada-04-code-review-01.md](003-reequip-apos-vault-saida-escada-04-code-review-01.md)
**Build inicial:** 2026-10-28

> Documentação **pós-implementação**. Quando o conteúdo aqui diverge da spec técnica, este documento ganha.

## Arquivos alterados

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.fika/ObservedPlayerLadderController.cs` | Removidas chamadas `player?.HideWeapon()` em `Init()` e `player.RevealWeapon()` em `OnDestroy()` (que enviavam `DropPacket` reverso via `FikaPlayer.DropCurrentController` com o `NetId` do escalador); adicionada guarda de vida em `LateUpdate()` |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.bep/PlayerLadderController.cs` | `EnsureHandsReadyForEquip`: destrói `EmptyHandsController` zumbi (`Destroyed == true` ou `EOperationState.Finished`); `RestoreWeaponWhenReady`: `yield return null` antes do `while`, checagem de `ClimbUp`/`ClimbOver` e cancelamento por reentrada/arma já equipada; remoção de LINQ sobre `List_0` |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.bep/Plugin.cs` | versão `1.0.10` → `1.0.11` |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.bep/tarkin.ladders.bep.csproj` | `<Version>` `1.0.10` → `1.0.11` |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.fika/Plugin.cs` | versão `1.1.3` → `1.1.4` |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.fika/tarkin.ladders.fika.csproj` | `<Version>` `1.1.3` → `1.1.4` |

## Mudanças posteriores

- **2026-10-28 (revisão do Claude sobre o trabalho do Gemini):** `RestoreWeaponWhenReady` agora desliga `IsInBufferZone` antes do `yield break` quando a mão já foi preenchida por outro caminho (antes ficava ligado e bloqueava a troca de arma por tecla). `tarkin.ladders.bep` `1.0.11` → `1.0.12`. Status do item voltou a 🟡 (em validação).
- Desvios da spec funcional 01 que continuam: não há a repetição do pedido após 1,5 s em `Scheduled` nem a janela de 0,3 s; a correção usa 1 frame de espera + checagem de `ClimbUp`/`ClimbOver`.

## Build

- `dotnet build -c Release` com `SPTPath="E:\Tarkov Red Line"`: **0 erros, 0 avisos** em `tarkin.ladders.shared`, `tarkin.ladders.bep` (`1.0.11.0`) e `tarkin.ladders.fika` (`1.1.4.0`).
- Artefatos atualizados exclusivamente em `mods/Climbable Ladders/builds/` e `mods/Climbable Ladders/builds/client/` (isolamento de build respeitado — não copiado para a pasta do jogo).

## Validação (AP-06) — concluída in-game (2026-10-28)

- [x] **Os dois jogadores** instalam `tarkin.ladders.bep.dll` (1.0.12) **e** `tarkin.ladders.fika.dll` (1.1.4). O Drop reverso sai da máquina do outro jogador; com um só atualizado o bug continua nas duas pontas.
- [x] Sair pelo topo, pela base e soltando com Space, no host e no convidado: no log, `M1`..`M6` (ou `(pulado)`), `resultado-reequip OK`, sem `RESUMO` e sem `MÃO VAZIA`.
- [x] Na tela do outro jogador, a arma do escalador some durante a subida e volta ao sair (o clone não esconde mais a arma por conta própria).
- [x] Reentrar em outra escada logo ao sair, e pegar outra arma durante a espera: nada trava e a troca de arma por tecla continua funcionando.
- [x] raid1 → raid2 / morte na escada / alt-F4: sem erro novo no log.

### Evidência do Log (`E:\Tarkov Red Line\BepInEx\LogOutput.log` - 2026-10-28)
- **`saida=1` (`saiu-topo`, `motivo=topo`, `dh=+5.48`):**
  - Espera da animação de subida funcionou perfeitamente: `espera=1.45s` no snapshot `pre-normalizacao`.
  - Sequência de marcos limpa: `M1 (pedido-aceito) +0ms` → `M2 (dispensa-inicio) +0ms` → `M3 (dispensa-fim) +0ms` → `M4 (criacao-inicio) +0ms` → `op-controle-antigo=Class1262 estado=Finished +0ms`.
  - Conclusão sem travas: `resultado-reequip acao=saiu-topo Result=OK erro=- apos=1.01s` → `M5 (+1014ms)` → `M6 (+1031ms)`.
  - Snapshot de controle `+1.5s`: `maos=FikaClientFirearmController/weapon_dt_mdr_762x51 vazia=False proc=None trocaArma=False`.
- **`saida=2` (`saiu-base`, `motivo=base`, `dh=-6.41`):**
  - `espera=0.00s` (saída imediata sem vault).
  - Sequência de marcos idêntica com `Result=OK apos=1.01s`, sem necessidade de reset manual com `END`.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-28 | Implementação, verificação `il-index`, build Release (`bep 1.0.11` / `fika 1.1.4`) e Code Review 01 concluídos |
| 2026-10-28 | Revisão: `IsInBufferZone` desligado no cancelamento por mão preenchida (`bep 1.0.12`); status 🟡 até a validação in-game |
| 2026-10-28 | Validação in-game bem-sucedida confirmada no Host e Convidado; log validado (`Result=OK` em topo e base, sem travas); item marcado como 🟢 Entregue |
