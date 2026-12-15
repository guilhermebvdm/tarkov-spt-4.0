# PROPRIEDADES — TRL-Mobility

Chaves do F12 (BepInEx Configuration Manager). Arquivo: `BepInEx/config/com.trl.mobility.cfg`. Toda chave vale só para o próprio personagem.

## 1. General

| Nome (EN) | Tipo | Padrão | Efeito |
|---|---|---|---|
| `Enable Mod (Global)` | bool | `true` | Chave geral. Desligada, nenhuma mecânica do TRL-Mobility age no seu personagem, mesmo as que estão ligadas uma a uma; você continua vendo os outros jogadores usarem as mecânicas. Vale na hora, também no meio da raid. Religada, volta ao que cada chave de mecânica indica naquele momento. |

## 3. Prone

| Nome (EN) | Tipo | Padrão | Efeito |
|---|---|---|---|
| `Block Movement While Hands Busy` | bool | `true` | Deitado (prone), o personagem não se move enquanto uma ação de mão acontece (checar carregador, checar câmara, examinar a arma). Em pé e agachado, nada muda. Vale só para o seu personagem. Precisa da resposta da parte de servidor, como toda mecânica. |

## 9. Debug

| Nome (EN) | Tipo | Padrão | Efeito |
|---|---|---|---|
| `Debug Overlay` | bool | `false` | Mostra na tela o custo de cada recurso do mod em ms por quadro (média e pico) e o total contra a meta de 0,05 ms. Só aparece na raid e no hideout; não depende da chave geral. Desligado, a tela não existe e nada é medido. No headless do FIKA nunca aparece. |
| `Speed Readout` | bool | `false` | Mostra no Debug Overlay a velocidade real (m/s) do seu personagem e do personagem mais próximo, e os limites de velocidade que o jogo informa para cada um. Grava uma linha no log a cada 2 segundos. Só mede. Precisa do Debug Overlay ligado. |
| `Dev Test Feature` | bool | `false` | Teste de desenvolvimento: recurso vazio que liga e desliga sem efeito no jogo, para conferir no log o ciclo de raid e hideout e a chave geral. |
| `Dev Test Feature Fails` | bool | `false` | Teste de desenvolvimento: faz o recurso de teste falhar ao ligar, para conferir que a falha fica isolada e gera um único aviso no log. |

`Debug Overlay` aparece sempre no F12; as duas chaves `Dev Test` só aparecem com "Advanced settings" marcado.
