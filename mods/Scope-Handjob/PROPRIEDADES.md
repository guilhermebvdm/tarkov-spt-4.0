# Scope Handjob — Propriedades F12

**Plugin:** `Scope Handjob` (GUID `scopehandjob.spt416`) · **Versão:** 1.4.0
**Fonte:** [modded/source/src/Settings.cs](modded/source/src/Settings.cs) (`Settings.Bind`)

> Nenhuma entrada é **(Avançado)**: todas aparecem no F12 sem ligar "Advanced settings".
> Ordem dentro de cada seção: `Order` decrescente (maior aparece primeiro).
>
> **Multiplayer (FIKA, 1.4.0):** a mão que os outros jogadores veem não tem opção no F12 (decisão do item 002: todos usam, sem desligar). O mod precisa estar em **todos** os PCs da partida, inclusive no headless, na **mesma versão**. Ver [README](README.md#multiplayer-fika).

## 1. General

| Propriedade | Tradução | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| Enabled | Ligado | `bool` | `true` | — | Desligado = troca de ampliação instantânea do jogo original. |
| Wait For Hand | Esperar a mão | `bool` | `true` | — | Ligado = a ampliação só muda quando a mão chega à mira. Desligado = muda na hora; a mão é só visual. |
| Release Hand From Ring Key (Double Tap) | Tecla para soltar a mão do anel (toque duplo) | `KeyCode` | `LeftAlt` | — | Toque duas vezes nesta tecla para tirar a mão do anel de zoom agora, sem esperar "Let Go After No Zoom". Não faz nada se a mão não está num anel de zoom. None = desligado. |
| Ignore Mode Key When Nothing Changes | Ignorar a tecla de modo quando nada muda | `bool` | `true` | — | Ligado = em miras com um só modo, a tecla de modo não faz nada (sem animação de botão, sem balanço da arma). Desligado = jogo original: a animação toca mesmo assim. |
| Mouse Wheel Zoom Only While Aiming | Zoom pela roda do mouse só mirando | `bool` | `false` | — | Ligado = a roda do mouse muda a ampliação só enquanto você mira. Sem mirar, a roda não mexe na mira e a mão fica na empunhadura (útil quando outro mod, ex.: Alt + roda do Stance Overhaul, também usa a roda). Desligado = como antes. |
| Zoom / Mode Key Only While Aiming | Tecla de zoom / modo só mirando | `bool` | `false` | — | Ligado = a tecla de zoom / modo só funciona mirando. Sem mirar, apertar não faz nada (sem mão, sem animação). Desligado = como antes. |
| Lever Scope Picture: Darken | Imagem de mira de alavanca: escurecer | `float` | `0.85` | 0 – 1 | Miras cuja alavanca muda a ampliação (Specter DR, ELCAN 1.5/6, PS-320): por dentro, um grupo de lentes gira quando a alavanca é acionada, então a imagem escurece no meio do movimento. Quão escura no ponto mais escuro (metade do curso, onde a ampliação muda). 0 = desligado, 1 = preto. Só a imagem através da mira. |
| Lever Scope Picture: Blur | Imagem de mira de alavanca: desfocar | `float` | `0.8` | 0 – 1 | Mesmas miras: quão desfocada a imagem fica no meio do movimento. 0 = desligado, 1 = máximo. |
| Thermal / Night Vision Screen When Not Aiming | Tela térmica / visão noturna sem mirar | `bool` | `true` | — | Ligado = miras com tela eletrônica (térmicas: FLIR RS-32, Zeus-Pro, REAP-IR, ECHO1...; miras de visão noturna) continuam mostrando a imagem quando você não está mirando, dê ou não para ver a tela de onde você segura a arma. Uma mira por vez (a primeira da arma). Custa FPS como mirar por ela. Desligado = jogo original: a tela só liga mirando. |
| Thermal / Night Vision Screen FPS When Not Aiming | FPS da tela térmica / visão noturna sem mirar | `int` | `30` | 10 – 90 | Quantas vezes por segundo a imagem da tela é redesenhada quando você NÃO está mirando (menor = mais FPS poupado). Mirando pela mira nunca há limite. Maior que seu FPS = todo frame. |

## 2. Timing

| Propriedade | Tradução | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| Reach Time | Tempo de alcance | `float` | `0.5` | 0.05 – 1.5 | Segundos para a mão ir até a mira. |
| Return Time | Tempo de volta | `float` | `0.5` | 0.05 – 1.5 | Segundos para a mão voltar ao lugar normal. |
| Let Go After No Zoom | Soltar após ficar sem zoom | `float` | `3` | 0.2 – 10 | Miras variáveis: segundos sem zoom (sem roda, sem tecla de zoom) antes de a mão soltar o anel e voltar. Também solta quando você para de mirar (se mirou nesse meio-tempo), quando atira e com a tecla de soltar. Um giro só pela tecla de zoom, e o Short Stock do Stance Overhaul, soltam na hora. |
| Switch Time | Tempo de troca | `float` | `0.165` | 0.05 – 1.5 | Alavanca / magnificador basculante: segundos que a mão leva movendo a peça. A ampliação muda quando termina. |
| Regrip Time | Tempo de reempunhar | `float` | `0.4` | 0.05 – 1.5 | Botão giratório (poses salvas): segundos que a mão leva para soltar no limite do giro, voltar e pegar de novo. |
| Fast Twist Time | Tempo do giro rápido | `float` | `0.35` | 0.05 – 1.5 | Botão giratório (poses salvas): segundos do giro rápido único da tecla de modo de zoom, da menor para a maior ampliação (ou o contrário). |
| Lens Cover Speed | Velocidade da tampa da lente | `float` | `2.5` | 0.5 – 3 | Só tampas de lente basculantes (ex.: Aimpoint CS): quão rápido o dedo abre / fecha a tampa. 1 = Switch Time, 2 = duas vezes mais rápido, 0.5 = metade. A mão indo até lá e voltando (Reach / Return Time) e as outras miras não mudam. Padrão 2.5. |

## 3. Stance Overhaul

| Propriedade | Tradução | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| Short Stock: Lower To Change Zoom | Short Stock: baixar para trocar o zoom | `bool` | `true` | — | Precisa do Stance Overhaul. Em Short Stock sem mirar: Ligado = trocar a ampliação primeiro baixa a arma para a posição normal (zoom durante essa animação é ignorado e não guardado), depois troca, depois volta ao Short Stock. Desligado = não dá para trocar a ampliação em Short Stock sem mirar (magnificador HHS-1 incluído). |

## 4. Gun Shake

| Propriedade | Tradução | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| Shake When Hand Moves (Mouse Wheel) | Balançar quando a mão se move (roda do mouse) | `bool` | `true` | — | Zoom pela roda: a arma dá um pequeno tranco, como ao apertar um botão nela, em quatro momentos: a mão sai da empunhadura, toca a mira, sai da mira e volta à empunhadura. |
| Shake When Hand Presses (Mode Key) | Balançar quando a mão aperta (tecla de modo) | `bool` | `true` | — | Tecla de modo (botão / alavanca / magnificador / giro rápido): a arma dá um tranco quando a mão sai da empunhadura, a cada aperto (quando o modo troca) e quando a mão volta à empunhadura. |
| Shake Strength | Força do balanço | `float` | `1` | 0 – 3 | Força do tranco, igual para a roda e a tecla de modo. 0 = nenhum, 3 = mais forte. Padrão 1. |

## 5. Hardcore Immersion

| Propriedade | Tradução | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| Hardcore Mode | Modo Hardcore | `bool` | `false` | — | Desligado = a mão pega o anel de zoom e gira toda a faixa num só giro de pulso, pela roda e pela tecla de zoom. Ligado = o anel gira tanto quanto o real, então a mão solta no fim do giro de pulso e pega de novo (roda do mouse), e a tecla de zoom gira passo a passo. Na primeira execução herda o valor antigo de "1. General / Zoom Key On Knob: Turn In Strokes". |
