# 001 — Fix 01 · Poses das lunetas originais não achadas no 4.0 (peças renomeadas no modelo)

**Mod:** Scope-Handjob
**Item raiz:** [001-port-spt-41-to-40-01-spec.md](001-port-spt-41-to-40-01-spec.md)
**Asbuild:** [001-port-spt-41-to-40-05-asbuild.md](001-port-spt-41-to-40-05-asbuild.md)
**Criado:** 2026-12-05
**Disparado por:** feedback in-raid do usuário (2026-12-05 01:25): "uma luneta funcionou, outra não"

## Contexto

Log do teste: a Leupold Mark 4 LR registrou `mode change on scope_30mm_leupold_mark4_lr_6,5_20x50(Clone): no pose for zoom_switch, vanilla`, e o HHS-1 registrou `no pose for scope_all_eotech_g33_pos_1_LOD0 -> scope_all_eotech_g33_pos_2_LOD0, vanilla`. A mão não foi e a troca ficou instantânea, como no jogo original.

## Causa raiz

As poses que vêm no mod (`poses.json`, embutido na DLL) são indexadas por `<id do item>|<nome da peça>|Left`. Os nomes das peças são os dos modelos 3D do jogo da época do SPT 4.1. Entre essa versão e a do SPT 4.0 a Battlestate renomeou ou reestruturou as peças de várias lunetas. Prova lida dos modelos do jogo instalado (`E:/Tarkov Red Line/.../items/mods/scopes/*.bundle`, com UnityPy):

- Leupold Mark 4 LR: o anel que o jogo gira (`ScopeZoomHandler.ScopeSwitcher`) é o nó `zoom_switch`. A pose foi salva para `scope_30mm_leupold_mark4_lr_6,5_20x50_switch_LOD0`, que não existe no modelo do 4.0.
- HHS-1: o modelo do 4.0 tem o magnificador como duas malhas inteiras, uma por posição (`g33_pos_1_LOD0` em `mode_000`, `g33_pos_2_LOD0` em `mode_001`). A pose foi salva para `scope_all_eotech_g33_glass_LOD0`, que não existe no 4.0.

Varredura das 80 poses contra os modelos do jogo instalado:

| Situação | Poses |
|---|---|
| Peça existe no modelo do 4.0 | 26 (nas de anel, conferi que a peça é a mesma que o `ScopeSwitcher` aponta) |
| Peça com outro nome no 4.0 | 14 lunetas originais do jogo |
| Modelo não existe no jogo instalado | 40 (lunetas de outros mods, ou itens que só existem no 4.1) |

Não é defeito do código convertido: o mod procura a peça certa. O que mudou foi o modelo.

## Mudanças aplicadas

`modded/source/poses.json` → 14 entradas novas em `Links` (mecanismo que já existia no mod: uma chave usa a pose salva para outra). Uma por luneta: chave com o nome da peça no 4.0 → pose original.

| Luneta | Peça no 4.0 |
|---|---|
| Leupold Mark 4 LR 6.5-20x50 | `zoom_switch` |
| March Tactical 3-24x42 | `zoom_switch` |
| EOTech Vudu 1-6x24 | `switch_000_LOD0` |
| Burris FullField TAC30 1-4x24 | `switch_000_LOD0` |
| S&B PM II 1-8x24 | `switch_000_LOD0` |
| Nightforce ATACR 7-35x56 | `switch_000_LOD0` |
| Razor HD Gen.2 1-6x24 | `switch` |
| Hensoldt ZF 4-16x56 | `switch` |
| S&B PM II 3-12x50 / 5-25x56 | `switch` |
| NcSTAR ADO 3-9x42 | `switch` |
| KMZ 1P59 / 1P69 | `switch` |
| EOTech HHS-1 (magnificador) | `scope_all_eotech_g33_pos_1_LOD0` |

DLL `ScopeHandjob.dll` 1.3.0, **392.704 bytes**, em `builds/1.3.0-spt40-fix01/`. Não instalada.

**Risco não verificado:** os valores da pose são relativos à peça. Se a peça do 4.0 tiver origem ou rotação diferente da do 4.1, a mão pode ficar deslocada ou torta. O HHS-1 é o caso de maior risco, porque a peça mudou de forma (de "vidro" para o magnificador inteiro). Só dá para conferir em jogo.

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila sem erros (`dotnet build`, 0 erros, 0 avisos)
- [~] **In-raid:** Leupold Mark 4 LR ✅ (log 01:38, `quick twist on zoom_switch`); HHS-1 ❌ (ver fix 02) — mão indo à peça certa, sem `no pose for` no log
- [ ] **In-raid:** mão encaixada no anel / magnificador (não deslocada nem torta)
- [ ] **Fika/multiplayer:** N/A: mudança só em dados de pose locais
- [ ] **raid1 → exit → raid2:** N/A: sem estado novo
- [ ] **alt-F4 / morte / MIA:** N/A: sem estado novo
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-12-05 | Fix criado a partir do log in-raid; 14 links adicionados; Leupold LR validada em jogo, HHS-1 não (ver fix 02) |
