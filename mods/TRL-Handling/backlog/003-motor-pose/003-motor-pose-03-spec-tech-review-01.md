# 003 — Motor de pose · Review Técnica 01

**Mod:** TRL-Handling
**Spec técnica revisada:** [003-motor-pose-02-spec-tech.md](003-motor-pose-02-spec-tech.md)
**Data:** 2026-12-14

Revisão feita por um subagente independente, que não escreveu o código. Ele testou a ordem dos patches com a `0Harmony.dll` do jogo, calculou as poses com os pontos de giro das 163 armas do `items.json` e simulou a câmera ao mirar. Nada foi testado em jogo. `PWA` = `EFT.Animations/ProceduralWeaponAnimation.cs`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 8 · Total: 8
>
> Código corrigido em 2 pontos (01 e 06); os outros são registro em spec, teste ou item seguinte.

## Pontos

| ID | Categoria · Impacto | Problema e evidência | Decisão aplicada |
|---|---|---|---|
| PA-01-01 | C · 🟡 | O ponto de giro da coronha ficava com o valor de arma com coronha ao sair da mira por corrida, pulo ou inventário, porque o jogo só refaz a conta ao soltar a tecla (`EFT/Player.cs:13732`; `PWA:1221-1250`), e não mudava ao dobrar a coronha em postura. Diferença calculada: 79 a 166 mm em AK-74M, MP7A1 e MPX | ✅ O motor chama `CheckShouldMoveWeaponCloser` (público, o mesmo que o jogo chama) uma vez por transição e refaz a transição quando a coronha muda. Efeito colateral: o recuo de 5 cm da arma compacta, que o jogo esquece nesse caso, também é refeito |
| PA-01-02 | B · 🟡 | Ao mirar saindo de uma postura, a câmera segue o osso da mira, ainda deslocado pela postura, e mergulha por um instante (`PWA:2002-2010`). Magnitude estimada em simulação: até 97 mm na High Ready. É o "super loop" do item 017 antigo | ✅ Aceito até o H-004, o próximo item: nada é instalado antes dele. Registrado como requisito na linha do H-004 e no T-003-04 |
| PA-01-03 | A · 🟢 | As poses de fábrica repetem as do StancesAndMobility só em parte das armas: mediana 17,5 mm de diferença, pistolas 64 mm, UMP 115 mm | ✅ Registrado na spec técnica §3 e no T-003-01; o Guilherme fecha os valores no H-005 |
| PA-01-04 | C · 🟢 | No ombro direito, o jogo confere a parede sem olhar a pose do osso da arma (`EFT/Player.cs:12970-12971`): a postura não entra na conta | ✅ Texto da D-4 corrigido; comportamento igual ao de hoje |
| PA-01-05 | B · 🟢 | O ponto "mão direita" é medido no início da transição; durante saque ou recarga pode sair errado (HIPÓTESE). Nenhuma pose de fábrica o usa | ✅ Registrado como limite para o H-005 |
| PA-01-06 | A · 🟢 | No tiro às cegas a postura continuava somada: High Ready deixava o cano 34° mais alto | ✅ Com o tiro às cegas ativo, a postura sai e vale a pose do jogo |
| PA-01-07 | C · 🟢 | O desvio dos cotovelos usa 65% da inclinação do olhar, não os eixos exatos da câmera (`EFT/Player.cs:27120-27122`) | ✅ Documentado no código e na spec funcional |
| PA-01-08 | C · 🟢 | Na arma fixa a diferença zera na troca de mãos, sem saída suave | ✅ Spec técnica §8 e T-003-10 corrigidos |
