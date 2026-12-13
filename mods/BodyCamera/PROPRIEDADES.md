# BodyCamera — Propriedades (F12 / BepInEx ConfigurationManager)

> **Plugin:** `BodyCamera` — BodyCamera v2.1.0 (fork `modded-V2`)<br>
> **Fonte:** [modded-V2/Plugin.cs](modded-V2/Plugin.cs), [modded-V2/BodyCamLens.cs](modded-V2/BodyCamLens.cs), [modded-V2/BodyCamActionLook.cs](modded-V2/BodyCamActionLook.cs)<br>

As opções também aparecem no menu próprio do mod (tecla F8), montado a partir das listas de `modded-V2/BodyCamMenuText.cs`.

Este arquivo foi criado no item 002 (correção da auditoria 01) e, por enquanto, lista só as opções que os itens 002 e 003 acrescentaram. As demais opções do mod ainda não estão documentadas aqui.

## Arma — recarga e checagens (item 003)

Aba "Weapon" do F8, grupo "RELOAD & CHECKS", logo depois de "Handling Camera" e "Mag Check Look".

| Propriedade | Tradução (pt-BR) | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| Reload Look | Olhar na Recarga | `float` | `0.50` | 0 a 1 | Na recarga a câmera olha o encaixe do carregador (ou a janela de ejeção, se a arma não tem carregador destacável). Também vale ao carregar munição no carregador com o Load Ammo Anim. 0 = desligado, 1 = ponto no centro da tela. |
| Chamber Check Look | Olhar ao Checar Câmara | `float` | `0.50` | 0 a 1 | Ao checar a câmara a câmera olha a janela de ejeção (o centro da arma, se ela não tem janela). 0 = desligado, 1 = ponto no centro da tela. |
| Unload Chamber Look | Olhar ao Esvaziar Câmara | `float` | `0.50` | 0 a 1 | Ao esvaziar a câmara a câmera olha a janela de ejeção (o centro da arma, se ela não tem janela). 0 = desligado, 1 = ponto no centro da tela. |
| Malfunction Look | Olhar ao Desengasgar | `float` | `0.50` | 0 a 1 | Ao examinar e desengasgar a arma a câmera olha a janela de ejeção (o centro da arma, se ela não tem janela). 0 = desligado, 1 = ponto no centro da tela. |
| Inspect Look | Olhar na Inspeção | `float` | `0.50` | 0 a 1 | Na inspeção a câmera acompanha o centro da arma. 0 = desligado, 1 = centro da arma no centro da tela. |

## 99. Debug

| Propriedade | Tradução (pt-BR) | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| Force Camera Error | Forçar Erro da Câmera | `bool` | `false` | — | Só para teste. Força um erro no patch da câmera do BodyCam a cada quadro, depois de devolver a câmera ao jogo, para conferir que o log fica limitado a 1 linha por segundo. Desligue depois do teste. |
