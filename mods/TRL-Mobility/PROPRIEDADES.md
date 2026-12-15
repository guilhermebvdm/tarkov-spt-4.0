# PROPRIEDADES — TRL-Mobility

Chaves do F12 (BepInEx Configuration Manager). Arquivo: `BepInEx/config/com.trl.mobility.cfg`. Toda chave vale só para o próprio personagem.

## 1. General

| Nome (EN) | Tipo | Padrão | Efeito |
|---|---|---|---|
| `Enable Mod (Global)` | bool | `true` | Chave geral. Desligada, nenhuma mecânica do TRL-Mobility age no seu personagem, mesmo as que estão ligadas uma a uma; você continua vendo os outros jogadores usarem as mecânicas. Vale na hora, também no meio da raid. Religada, volta ao que cada chave de mecânica indica naquele momento. |

## 2. Crouch & Lean

| Nome (EN) | Tipo | Padrão | Efeito |
|---|---|---|---|
| `Faster Crouch & Prone` | bool | `true` | Muda a velocidade de agachar, levantar e deitar do seu personagem (base do servidor ×1,5, a mesma do mod antigo). Os outros veem a troca na velocidade normal do jogo deles. |
| `Crouch & Prone Speed Adjust` | float | `1` | Multiplica a base; o servidor limita o resultado a ×1 a ×5. |
| `Faster Lean (Q/E)` | bool | `true` | Muda a velocidade de inclinar com Q/E do seu personagem (base do servidor ×1,0, igual ao jogo de hoje). |
| `Lean Speed Adjust` | float | `1` | Multiplica a base; o servidor limita o resultado a ×1 a ×5. |
| `Bots Too (Host/Headless)` | bool | `true` | Só na máquina que simula os bots: os bots dela usam as mesmas velocidades. No convidado, não faz nada. |

## 3. Prone

| Nome (EN) | Tipo | Padrão | Efeito |
|---|---|---|---|
| `Block Movement While Hands Busy` | bool | `true` | Deitado (prone), o personagem não se move enquanto uma ação de mão acontece (checar carregador, checar câmara, examinar a arma). Em pé e agachado, nada muda. Vale só para o seu personagem. Precisa da resposta da parte de servidor, como toda mecânica. |

## 4. Walk & Sprint

| Nome (EN) | Tipo | Padrão | Efeito |
|---|---|---|---|
| `Walk & Sprint Speed` | bool | `true` | Reduz a velocidade de andar e de correr do seu personagem para 80% da do jogo. O peso e o colete continuam reduzindo como no jogo, por cima. |
| `Walk Speed Adjust` | float | `1` | Multiplica a base de andar; o servidor limita o resultado a ×0,1 a ×1,4 (1,25 = a do jogo). |
| `Sprint Speed Adjust` | float | `1` | Multiplica a base de correr; o servidor limita o resultado a ×0,1 a ×2,0. |
| `Bots Too (Host/Headless)` | bool | `true` | Só na máquina que simula os bots: os bots dela andam e correm com as mesmas velocidades. No convidado, não faz nada. |
| `Crouch Run` | bool | `true` | Segurar correr agachado mantém a postura e acelera (base ×1,25), em vez de levantar. Só o seu personagem. |
| `Crouch Run Speed Adjust` | float | `1` | Multiplica a base; final ×1 a ×2. |
| `Crouch Run Pose Threshold Adjust` | float | `0` | Soma ao nível de postura base 0,5; final 0,1 a 1. |
| `Crouch Run Stamina Surcharge` | float | `0` | Gasto extra de stamina por segundo; final 0 a 30. |
| `Prone Run` | bool | `true` | Segurar correr deitado rasteja mais rápido (base ×1,25), gastando stamina (base 8/s). A rodinha do mouse passa a deixar o rastejo mais lento. Só o seu personagem. |
| `Prone Run Speed Adjust` | float | `1` | Multiplica a base; final ×1 a ×2. |
| `Prone Run Stamina Adjust` | float | `0` | Soma ao gasto base; final 0 a 30 por segundo. |
| `Prone Slow Crawl Floor Adjust` | float | `0` | Soma ao limite mínimo do rastejo lento pela rodinha (base 0,4); final 0,1 a 1. |

## 5. Inertia

| Nome (EN) | Tipo | Padrão | Efeito |
|---|---|---|---|
| `Body Inertia` | bool | `true` | Deixa o corpo um pouco mais pesado (arrancada, freada, direção, inclinar, pular); a arma fica a do jogo. O acréscimo diminui com a carga e some perto de 60 kg. |
| `Inertia Strength Adjust` | float | `0` | Soma à força base 0,3; final 0 (jogo) a 1 (direto no teto). |
| `Inertia Cap Adjust` | float | `0` | Soma ao teto base 0,7; final 0,1 a 0,9. Acima do teto, vale a inércia do jogo. |
| `Bots Too (Host/Headless)` | bool | `false` | Só na máquina que simula os bots. |

## 6. Hold Breath

| Nome (EN) | Tipo | Padrão | Efeito |
|---|---|---|---|
| `Oxygen Drain` | bool | `true` | Prender a respiração gasta 5 de oxigênio a mais por segundo. |
| `Oxygen Drain Adjust` | float | `0` | Soma à base; final 0 a 50 por segundo. |
| `Breath Audio` | bool | `true` | Som de inspirar, expirar e batimento. |
| `Breath In Volume` / `Breath Out Volume` / `Heartbeat Volume` | float | `0.05` | Volumes, 0 a 1. |
| `Oxygen Bar` | bool | `false` | Barra de oxigênio no HUD do jogo, abaixo da stamina de corrida, com a respiração presa. |

## 9. Debug

| Nome (EN) | Tipo | Padrão | Efeito |
|---|---|---|---|
| `Debug Overlay` | bool | `false` | Mostra na tela o custo de cada recurso do mod em ms por quadro (média e pico) e o total contra a meta de 0,05 ms. Só aparece na raid e no hideout; não depende da chave geral. Desligado, a tela não existe e nada é medido. No headless do FIKA nunca aparece. |
| `Debug Log (All)` | bool | `false` | Avançada. Liga as linhas de depuração de todos os itens no log. Erros e avisos saem sempre. |
| `Debug Log M-NNN (...)` | bool | `false` | Avançada, uma por item (M-001 Base, M-002, M-008, M-009, M-010 Server Values). Liga as linhas de depuração daquele item; cada linha começa com `[TRL-Mobility][M-NNN]`. |
| `Speed Readout` | bool | `false` | Mostra no Debug Overlay a velocidade real (m/s) do seu personagem e do personagem mais próximo, e os limites de velocidade que o jogo informa para cada um. Grava uma linha no log a cada 2 segundos. Só mede. Precisa do Debug Overlay ligado. |
| `Dev Test Feature` | bool | `false` | Teste de desenvolvimento: recurso vazio que liga e desliga sem efeito no jogo, para conferir no log o ciclo de raid e hideout e a chave geral. |
| `Dev Test Feature Fails` | bool | `false` | Teste de desenvolvimento: faz o recurso de teste falhar ao ligar, para conferir que a falha fica isolada e gera um único aviso no log. |

`Debug Overlay` aparece sempre no F12; as duas chaves `Dev Test` só aparecem com "Advanced settings" marcado.
