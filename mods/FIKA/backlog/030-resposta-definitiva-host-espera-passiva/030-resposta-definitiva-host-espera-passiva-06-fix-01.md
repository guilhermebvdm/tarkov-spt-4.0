# 030 — Fix 01 · Troca de carregador presa no personagem observado: o host nunca responde e a arma do dono trava
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Fork:** `modded-V4-teste-sync` (2.10.4)
**Item raiz:** [030-resposta-definitiva-host-espera-passiva-01-spec.md](030-resposta-definitiva-host-espera-passiva-01-spec.md)
**Asbuild:** [030-resposta-definitiva-host-espera-passiva-05-asbuild.md](030-resposta-definitiva-host-espera-passiva-05-asbuild.md)
**Criado:** 2026-10-23
**Disparado por:** feedback in-raid (convidado Sivan) — recarregar arrastando o carregador para a arma trava a arma; mensagem repetida "O host não responde a uma ação há mais de 1 minuto".

## Contexto

- Convidado, raid `FCGA3I` (`LogOutput (26).log`, sessão a partir de L5474, fork 2.10.2):
  - **primeira** ação: arrastar carregador para a M4A1 na mão (L8885 `DROP DETECTADO`);
  - depois `[Fika-Inv] Operação #0 aguardando o host há 16.7s` (L8921) e alarmes aos 73/127/159/199/231 s;
  - nenhuma linha `concluída pelo host`.
- Host da mesma raid: `[HANB-Fika] Host limpou com sucesso 1 operações travadas no inventário de Sivan` — o HANB removeu a operação presa no host sem que nenhuma resposta fosse enviada.
- Histórico do mesmo convidado (`LogOutput (3)`): as 8 ocorrências de `status mismatch: server Failed / client Succeeded` são **todas** carregador entrando no slot `mod_magazine` da arma (7 Swap, 1 Move). Antes da espera passiva, o cliente desistia aos 5 s e o problema ficava escondido como divergência de inventário.
- Isso refuta a conclusão da [code review 01 do 030](030-resposta-definitiva-host-espera-passiva-04-code-review-01.md) ("todo caminho do host responde"): o handler do servidor responde sempre **quando a operação termina**, mas esta operação nunca termina.

## Causa raiz

1. Uma operação de inventário que mexe na arma em mãos de um personagem observado é entregue ao controlador de mãos dele: `ObservedInventoryController.HandleInProcess` → `HandsController.Execute(operation, handler.method_1)` (`Main/ObservedClasses/ObservedInventoryController.cs`, mesmo código do Fika original). A resposta ao dono só sai quando esse callback é chamado.
2. `ObservedFirearmController` não sobrescreve `Execute`; o nativo é `Player.FirearmController.Execute` → `CurrentOperation.Execute` (`Assembly-CSharp/EFT/Player.cs:13297-13300`).
3. Na etapa ociosa da arma (`Class1229.Execute`, `Player.cs:5985-6013`), um carregador **entrando** na arma inicia `InsertMagOperation` (`GClass2039`, `Player.cs:6209`, nome da tabela de deofuscação); um carregador **saindo**, `PullOutMagOperation` (`GClass2050`). Não há aplicação direta.
4. A `InsertMagOperation` liga o animator no modo "inserir carregador com inventário aberto" (`InsertMagInInventoryMode`) e só termina em `method_5()` → `Callback_0.Succeed()`, chamado por eventos de animação (`OnMagInsertedToWeapon`, `OnAddAmmoInChamber`) ou por `FastForward()`.
5. No personagem observado, no host, esses eventos não chegam. **Motivo exato ainda não confirmado**; duas hipóteses:
   - (a) a animação de corpo "mexendo no inventário" e a de inserir o carregador competem;
   - (b) o animator de terceira pessoa (o mesmo dos bots, que nunca recarregam com o inventário aberto) não tem os eventos desse modo.
   
   A recarga por R usa outro caminho (`ReloadMag`, que o observado sabe reproduzir) e não trava.
6. No observado, `FastForward()` só era chamado na morte (`ObservedFirearmController.OnPlayerDead`, `:285-288`). Nada mais destravava a operação.

## Mudanças aplicadas

| Arquivo | Mudança |
|---|---|
| `modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs` | `HandleInProcess` passa a embrulhar o callback da operação de mãos para saber quando ela termina. Se for operação de **carregador** (`GInterface443.Item1` ou `GInterface444.Item2` é `MagazineItemClass`) num `FirearmController` e não terminar em **8 s**, `ForceFinishStuckMagazineOperation` chama `CurrentOperation.FastForward()`, que executa os passos da animação e termina com `Succeed()`. O host então responde "Succeeded" ao dono, que já tinha aplicado a troca ao receber o "Started": os dois lados ficam iguais. Antes de forçar, loga o diagnóstico `[Item030-Fix01]` (etapa e estado, tipo da operação, inventário aberto, distância da câmera, ativo, vivo) e, depois, se concluiu. Não mexe em operações que terminam sozinhas nem em operações bala a bala. |
| `.../Fika.Core/FikaPlugin.cs`, `Fika.Core.csproj` | 2.10.3 → 2.10.4 (junto com o [Fix 01 do item 025](../025-invasor-mesmo-ponto-spawn/025-invasor-mesmo-ponto-spawn-06-fix-01.md)) |

**Build:** `Fika.Core.dll` 2.10.4, `FikaServer.dll` e `Fika.Headless.dll` 1.5.0, 0 erros (2026-10-23 22:13), cópia em `mods/FIKA/builds/fork-teste-sync-2.10.4/`. O `FikaServer` e o `Fika.Headless` não mudaram; o gate de versão foi liberado com `--allow-same-version` só por isso.

**Efeito visível:** no host (e nos outros clientes, que também têm a cópia observada), a recarga do convidado pode "pular" para o fim depois de 8 s. Para o dono, nada muda.

**Fora deste fix:**
- operação de mãos presa que não seja de carregador;
- operação removida por outro mod (ex.: HANB) **antes** dos 8 s.

Os dois continuam sem resposta garantida e ficam para um fix seguinte se aparecerem nos logs. A causa raiz da animação (hipóteses a/b) também fica pendente: o log de diagnóstico deste fix é o que vai decidir.

**Relacionado:** a sessão do UIFixes tinha contornado o problema (convidado não trocava o carregador na própria arma; o carregador antigo caía no chão) e vai **reverter** esse contorno para testar junto com este fix.

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila via `/compile-mod` sem erros
- [ ] **In-raid:** convidado recarrega arrastando o carregador para a arma em mãos (com o UIFixes revertido), várias vezes seguidas: a arma volta a atirar; no host aparece `[Item030-Fix01] Troca de carregador presa ...` seguida de `concluída após o FastForward`; no convidado, `[Fika-Inv] ... concluída pelo host (Succeeded)` e nenhum alarme de 60 s
- [ ] **In-raid:** recarga por R continua normal, sem nenhum log `[Item030-Fix01]`
- [ ] **In-raid:** encher carregador bala a bala não é cortado
- [ ] **Diagnóstico:** guardar as linhas `[Item030-Fix01]` (etapa, inventário aberto, distância) para decidir entre as hipóteses (a) e (b)
- [ ] **Fika/multiplayer:** host jogador e host headless; um terceiro cliente vê o mesmo inventário do convidado
- [ ] **raid1 → exit → raid2:** sem estado vazado (a rotina morre com o personagem)
- [ ] **alt-F4 / morte / MIA** no meio de uma recarga: sem exceção no LogOutput.log
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Fix criado e aplicado no fork `modded-V4-teste-sync` (2.10.4) |
