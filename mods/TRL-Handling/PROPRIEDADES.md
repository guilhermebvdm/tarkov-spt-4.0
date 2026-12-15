# TRL-Handling — Propriedades do F12

Chaves do painel F12 (BepInEx ConfigurationManager). Arquivo de config: `BepInEx/config/com.trl.handling.cfg`.

| Seção | Chave | Tipo | Padrão | Faixa | Avançada | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `1. General` | `Enable Mod (Global)` | bool | `true` | — | — | Chave geral. Desligada, nenhuma mecânica do TRL-Handling age no seu personagem; você continua vendo os outros jogadores usarem as mecânicas. Vale na hora, também no meio da raid. |
| `2. Stances` | `Enable Stances` | bool | `true` | — | — | Liga as posturas da arma (Stance 0 a 3) no seu personagem: teclas, roda do mouse e travas. Desligada, a arma fica na Stance 0 do jogo base e as teclas não fazem nada; você continua vendo os outros jogadores trocarem de postura. |
| `2. Stances` | `Stance 0 - Vanilla In Cycle` | bool | `false` | — | — | A Stance 0 entra no ciclo da tecla de ciclo e da roda no modo Cycle. |
| `2. Stances` | `Stance 1 - High Ready In Cycle` | bool | `true` | — | — | A Stance 1 (High Ready) entra no ciclo da tecla de ciclo e da roda no modo Cycle. |
| `2. Stances` | `Stance 2 - Low Ready In Cycle` | bool | `true` | — | — | A Stance 2 (Low Ready) entra no ciclo da tecla de ciclo e da roda no modo Cycle. |
| `2. Stances` | `Stance 3 - Custom In Cycle` | bool | `true` | — | — | A Stance 3 (Custom) entra no ciclo da tecla de ciclo e da roda no modo Cycle. |
| `2. Stances` | `Stance Cycle Hotkey` | KeyCode | `None` | — | — | Tecla que passa para a próxima postura do ciclo, pulando as que estão fora dele. |
| `2. Stances` | `Stance 0 - Vanilla Hotkey` | KeyCode | `None` | — | — | Tecla que volta à Stance 0. Ignorada mirando, deitado ou sem arma de fogo nas mãos. |
| `2. Stances` | `Stance 1 - High Ready Hotkey` | KeyCode | `None` | — | — | Tecla da Stance 1 (High Ready). Apertar já nela volta à Stance 0. Ignorada mirando, deitado ou sem arma de fogo nas mãos. |
| `2. Stances` | `Stance 2 - Low Ready Hotkey` | KeyCode | `None` | — | — | Tecla da Stance 2 (Low Ready). Apertar já nela volta à Stance 0. Ignorada mirando, deitado ou sem arma de fogo nas mãos. |
| `2. Stances` | `Stance 3 - Custom Hotkey` | KeyCode | `None` | — | — | Tecla da Stance 3 (Custom). Apertar já nela volta à Stance 0. Ignorada mirando, deitado ou sem arma de fogo nas mãos. |
| `2. Stances` | `Mouse Wheel Stance Change` | bool | `true` | — | — | Segurar a tecla modificadora e girar a roda do mouse troca a postura. Enquanto a modificadora está segurada, a roda não muda a velocidade de andar. |
| `2. Stances` | `Mouse Wheel Modifier Key` | KeyCode | `LeftAlt` | — | — | Tecla a segurar enquanto gira a roda do mouse para trocar a postura. |
| `2. Stances` | `Mouse Wheel Scroll Mode` | `Linear` / `Cycle` | `Linear` | — | — | Linear: eixo fixo Stance 1 (topo), Stance 0 (centro), Stance 2 (fundo); da Stance 3, para cima vai à 1 e para baixo à 2. Cycle: próxima ou anterior do ciclo. |
| `2. Stances` | `Start In Low Ready` | bool | `true` | — | — | Começa cada raid na Stance 2 (Low Ready), na primeira vez que as posturas ligam na raid. Não vale no hideout. |
| `2. Stances` | `Block Active Mount In Stance` | bool | `true` | — | — | Nas Stances 1 a 3, sem mirar e fora do deitado, a tecla de apoiar a arma numa superfície não apoia. Na Stance 0, mirando ou deitado, apoia normalmente. O bipé não é afetado. |
| `2. Stances` | `Straighten Weapon On Canted Sights` | bool | `false` | — | — | Ligada, ao mirar por uma mira lateral a arma fica reta, sem o tombamento do jogo. Desligada, a arma tomba como no jogo. Só age com Enable Stances ligada. |
| `3. Camera` | `Enable Camera Position` | bool | `true` | — | — | Usa a posição da câmera em primeira pessoa do TRL-Handling. Desligada, a câmera fica na posição do jogo. Não age enquanto você mira. |
| `3. Camera` | `Camera Sideways Offset` | float | `0` | -0,1 a 0,1 | — | Ajuste fino da câmera para o lado, em metros, somado à posição do mod. Positivo: direita. |
| `3. Camera` | `Camera Up/Down Offset` | float | `0` | -0,1 a 0,1 | — | Ajuste fino da altura da câmera, em metros, somado à posição do mod. Positivo: cima. |
| `3. Camera` | `Camera Forward/Backward Offset` | float | `0` | -0,1 a 0,1 | — | Ajuste fino da câmera para frente ou para trás, em metros, somado à posição do mod. Positivo: frente. |
| `4. Aiming` | `ADS Speed Compression (%)` | int | `0` | 0 a 100 | não | Aproxima a velocidade de mira de armas leves e pesadas: a leve mira mais devagar e a pesada mais rápido. 0 mantém a velocidade do jogo; 100 deixa todas iguais. Só no seu personagem. |
| `9. Debug` | `Cost Overlay` | bool | `false` | — | sim | Mostra na tela o custo de cada recurso do mod em ms por quadro (média e pico) e o total contra a meta de 0,05 ms. Só aparece na raid e no hideout. |
| `9. Debug` | `Debug Log (All)` | bool | `false` | — | sim | Liga as linhas de depuração de todos os itens no log (BepInEx/LogOutput.log). Erros e avisos saem sempre, mesmo desligada. |
| `9. Debug` | `Debug Log H-001 (Base)` | bool | `false` | — | sim | Liga as linhas de depuração do item H-001 (Base) no log. Cada linha começa com [TRL-Handling][H-001]. Erros e avisos do item saem sempre. |
| `9. Debug` | `Debug Log H-002 (Stance Owner)` | bool | `false` | — | sim | Liga as linhas de depuração do item H-002 (Stance Owner) no log. Cada linha começa com [TRL-Handling][H-002]. Erros e avisos do item saem sempre. |
| `9. Debug` | `Debug Log H-003 (Pose Engine)` | bool | `false` | — | sim | Liga as linhas de depuração do item H-003 (Pose Engine) no log. Cada linha começa com [TRL-Handling][H-003]. Erros e avisos do item saem sempre. |
| `9. Debug` | `Debug Log H-004 (Transition Curves)` | bool | `false` | — | sim | Liga as linhas de depuração do item H-004 (Transition Curves) no log, com uma linha de medidas por transição de postura ou mira. Cada linha começa com [TRL-Handling][H-004]. Erros e avisos do item saem sempre. |
| `9. Debug` | `Debug Log H-034 (Server Values)` | bool | `false` | — | sim | Liga as linhas de depuração do item H-034 (Server Values) no log. Cada linha começa com [TRL-Handling][H-034]. Erros e avisos do item saem sempre. |
| `9. Debug` | `Dev Test Resource` | bool | `true` | — | — | Só na build de desenvolvimento (Debug): recurso de teste que liga e desliga sem efeito no jogo. Não existe na build Release. |
| `9. Debug` | `Dev Test Resource Fails` | bool | `false` | — | — | Só na build de desenvolvimento (Debug): faz o recurso de teste falhar ao ligar. Não existe na build Release. |
| `9. Debug` | `Dev Probe Offset` | float | `0` | -2 a 2 | — | Só na build de desenvolvimento (Debug): deslocamento aplicado ao valor de prova do servidor, para conferir o limite do ajuste fino. Depois de mudar, desligue e religue Dev Test Resource. Não existe na build Release. |

Cada item novo acrescenta a sua chave `Debug Log H-NNN (<nome>)` (reanálise §5.1 item 9).
