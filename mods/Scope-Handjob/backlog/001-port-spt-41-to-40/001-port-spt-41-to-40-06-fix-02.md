# 001 — Fix 02 · HHS-1 preto e SIG Tango6T sem pose; conferência de todas as miras com pose

**Mod:** Scope-Handjob
**Item raiz:** [001-port-spt-41-to-40-01-spec.md](001-port-spt-41-to-40-01-spec.md)
**Asbuild:** [001-port-spt-41-to-40-05-asbuild.md](001-port-spt-41-to-40-05-asbuild.md)
**Criado:** 2026-12-05
**Disparado por:** feedback in-raid do usuário (2026-12-05 01:38): "HHS-1 ainda não funciona"

## Contexto

Com a DLL do [fix 01](001-port-spt-41-to-40-06-fix-01.md), a Leupold Mark 4 LR passou a funcionar (`LogOutput.log`: `quick twist on zoom_switch`). O HHS-1 continuou com `no pose for scope_all_eotech_g33_pos_1_LOD0 -> scope_all_eotech_g33_pos_2_LOD0, vanilla`.

## Causa raiz

- A pose do HHS-1 foi salva para o **HHS-1 tan** (`5c0a2cec0db834001b7ce47d`). O usuário usa o **preto** (`5c07dd120db834001c39092d`, banco de itens do SPT 4.0, `references/spt-source/.../templates/items.json`).
- No 4.1 o preto achava a pose do tan por `Poses.FindColourVariant`, que aceita qualquer pose do mesmo modelo (nome sem a cor) e **da mesma peça**. Essa busca compara a peça gravada nas poses e não consulta `Links`. O link do fix 01 foi criado só com o id do tan, então o preto não chegava a ele.
- O mesmo vale para a SIG Tango6T (`6567e7681265c8a131069b0f`): anel `switch_001_LOD0` no 4.0, pose salva para `scope_30mm_sig_tango6t_1_6x24_switch_LOD0`. A varredura do fix 01 não pegou essa luneta porque outra pose (de um item de mod) já usava `switch_001_LOD0`.

## Conferência de todas as miras que o mod oferece

Escrevi um simulador ([scripts/simulate.py](../../scripts/simulate.py)) que repete, sobre os modelos reais do jogo instalado, a escolha de peça do mod (`ScopeTargets.ForModePart` e `Tag`) e a busca de pose (`PoseStore.Find`: chave direta com `Links`, outras alavancas, variante de cor). Para o anel de zoom ele lê o `ScopeSwitcher` real do componente `ScopeZoomHandler` no modelo. Ele foi conferido contra o log do usuário: acha a Leupold LR pelo `zoom_switch`, como no log, e não acha o HHS-1 preto, como no log.

Resultado completo em [pose-coverage-4.0.txt](pose-coverage-4.0.txt):

| Grupo | Miras | Resultado |
|---|---|---|
| Itens do jogo 4.0 cujo modelo tem pose (todas as cores) | 37 | 37 acham pose depois deste fix (antes: 35). A VOMZ Pilad foi conferida lendo a árvore do modelo, porque o simulador não lê a malha dela (fica em outro arquivo do jogo). |
| Lunetas de mod no cache do servidor (`SPT/user/cache/bundles`) com pose | 1 | Leupold Mark 4 MR: acha (variante de cor) |
| Poses de itens que não existem no jogo 4.0 nem no cache | 46 chaves | Sem efeito: lunetas de outros mods que o servidor não envia, ou itens novos do 4.1 |

Limites do simulador: na "parte móvel" ele não confere se a peça muda de posição entre os modos; não lê malha guardada em outro arquivo do jogo. Nenhuma das 37 miras caiu nesses casos, exceto a VOMZ, conferida à mão.

## Mudanças aplicadas

`modded/source/poses.json` → 2 entradas novas em `Links`:

| Chave nova | Pose usada |
|---|---|
| `5c07dd120db834001c39092d\|scope_all_eotech_g33_pos_1_LOD0\|Left` (HHS-1 preto) | `5c0a2cec0db834001b7ce47d\|scope_all_eotech_g33_glass_LOD0\|Left` |
| `6567e7681265c8a131069b0f\|switch_001_LOD0\|Left` (SIG Tango6T) | `6567e7681265c8a131069b0f\|scope_30mm_sig_tango6t_1_6x24_switch_LOD0\|Left` |

DLL `ScopeHandjob.dll` 1.3.0, **392.704 bytes** (MD5 `db3d38f1…`, diferente da do fix 01; o link do HHS-1 preto está no arquivo), em `builds/1.3.0-spt40-fix02/`. Não instalada.

**Risco não verificado:** a pose do HHS-1 foi feita para a peça `g33_glass` do modelo 4.1; no 4.0 ela vai para o magnificador inteiro (`g33_pos_1`). A mão pode encostar um pouco fora do lugar.

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila sem erros (`dotnet build`, 0 erros, 0 avisos)
- [x] **In-raid:** HHS-1 preto: mão vai ao magnificador, sem `no pose for` no log (usuário, 2026-12-06: "funcionou")
- [ ] **In-raid:** mão encaixada no magnificador (não deslocada)
- [ ] **Fika/multiplayer:** N/A: mudança só em dados de pose locais
- [ ] **raid1 → exit → raid2:** N/A: sem estado novo
- [ ] **alt-F4 / morte / MIA:** N/A: sem estado novo
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-12-05 | Fix criado; simulador de cobertura; 2 links adicionados |
| 2026-12-06 | HHS-1 preto validado em jogo pelo usuário |
