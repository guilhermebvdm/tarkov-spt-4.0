# BodyCamera — Propriedades (F12 / BepInEx ConfigurationManager)

> **Plugin:** `BodyCamera` — BodyCamera v2.0.0 (fork `modded-V2`)<br>
> **Fonte:** [modded-V2/Plugin.cs](modded-V2/Plugin.cs), [modded-V2/BodyCamLens.cs](modded-V2/BodyCamLens.cs)<br>

As opções também aparecem no menu próprio do mod (tecla F8), montado a partir das listas de `modded-V2/BodyCamMenuText.cs`.

Este arquivo foi criado no item 002 (correção da auditoria 01) e, por enquanto, lista só a opção que esse item acrescentou. As demais opções do mod ainda não estão documentadas aqui.

## 99. Debug

| Propriedade | Tradução (pt-BR) | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| Force Camera Error | Forçar Erro da Câmera | `bool` | `false` | — | Só para teste. Força um erro no patch da câmera do BodyCam a cada quadro, depois de devolver a câmera ao jogo, para conferir que o log fica limitado a 1 linha por segundo. Desligue depois do teste. |
