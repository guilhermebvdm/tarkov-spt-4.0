"""N10 v2, parte 5 (nós GClass297..GClass308 e parâmetros GClass29/30/31). Cada frase foi lida no código; ver dados_catalogo_n10.py."""
P5 = {
    "GClass297": "Nó de depuração (debugLay): atualiza o temporizador `Gclass25_0`, para o movimento e, a cada 2–4 s sorteados, alterna entre deitar (`BotLay.TryLay`) e levantar (`GetUp`); com `Bool_0` ligado também atira pelo sub-nó `Gclass178_0` (`GClass297.cs:32-`).",
    "GClass298": "Nó de depuração (debugMeds): se há inimigo a mais de 10 m, a cada 5 s manda ir à própria posição (`GoToPoint(Position)`), senão para o movimento; agacha e, a cada 10 s, sorteia uma parte do corpo para curar (`FirstAid.SetRandomPartToHeal`) e aplica o remédio (`TryApplyToCurrentPart`). O `Awake` (`:19`) só chama a base; `Float_0` é só o temporizador de 10 s do `UpdateNodeByBrain` (`GClass298.cs:24-53`).",
    "GClass299": "Nó de depuração (debugMelee): enche a stamina, liga o combo de depuração do corpo a corpo (`Melee.SetDebugCombo(true)`), troca para a arma branca se possível e chama `method_0` (`GClass299.cs:63-`).",
    "GClass300": "Nó de depuração (debugRotateHead): só para o movimento (`StopMove`); a rotação da cabeça é da classe-mãe (`GClass300.cs:18-`).",
    "GClass301": "Nó de depuração (debugRotate): a cada 5 s alterna uma direção (direita/esquerda, com ±20° de ruído), desenha uma seta (`DebugArrow`) e olha para essa direção (`Steering.LookToDirection`) (`GClass301.cs:17-`).",
    "GClass302": "Nó de depuração (debugRotateLay): herda de `GClass301`; tenta deitar (`BotLay.TryLay()`) e chama a base (`GClass302.cs:11-15`).",
    "GClass304": "Nó de depuração (debugShoot): sem `Bool_0` roda `method_0` e sai; depois abre portas, agacha, velocidade 1 e, a cada 1 s, manda ir a `Vector3_1`; também mexe no lança-granadas sob o cano (`GClass304.cs:33-`).",
    "GClass305": "Nó de depuração (debugStationary): guarda a posição inicial; sem ligação à arma estacionária chama `method_0`; com a arma tomada, atira pelo sub-nó `Gclass178_0`; senão vai até ela (`GoToStationary`, virtual) (`GClass305.cs:39-`).",
    "GClass306": "Nó de depuração (debugStationaryInstantTake): herda de `GClass305` e sobrescreve só `GoToStationary` (`GClass306.cs:11`) (`GClass306.cs:6-`).",
    "GClass307": "Nó de depuração (debugWeaponChange): para o movimento e, a cada 8 s, troca de arma (`Selector.TryChangeWeapon()`) (`GClass307.cs:16-`).",
    "GClass308": "Nó de depuração (debugToggleLauncher): com dois marcadores na cena, avisa `Memory.ComeToPoint()`, agacha, para o movimento, teleporta o jogador ao primeiro marcador se estiver a mais de 1 m (`Teleport`) e mexe no lança-granadas sob o cano (`GClass308.cs:55-`).",
    "GClass29": "Parâmetro de decisão de flanco: guarda `FlankPoint` (`GClass29.cs:8`); herda de `GClass26`. Usado por `GClass208`/`209`/`210`.",
    "GClass30": "Parâmetro de decisão de ponto: guarda `Point` e o flag `Used` (`GClass30.cs:10`); herda de `GClass26`. Usado por `GClass219` (goToPoint).",
    "GClass31": "Parâmetro de decisão de cobertura: guarda `Point` (um `CustomNavigationPoint`, `GClass31.cs:6`); herda de `GClass26`. Criado pelas camadas (`GClass159.cs:179`, `GClass41.cs:72`) e lido por `GClass212` e `GClass228`.",
}
