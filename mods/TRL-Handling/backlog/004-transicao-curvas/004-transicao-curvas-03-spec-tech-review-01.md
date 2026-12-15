# 004 — Transição por curvas · Review Técnica 01

**Mod:** TRL-Handling
**Spec técnica revisada:** [004-transicao-curvas-02-spec-tech.md](004-transicao-curvas-02-spec-tech.md)
**Data:** 2026-12-15

Revisão feita por um subagente independente, que não escreveu o código. Ele compilou os arquivos reais do movimento, simulou a câmera em Python com a geometria da AK e testou a ordem dos patches com o Harmony. Nada foi testado em jogo. `PWA` = `EFT.Animations/ProceduralWeaponAnimation.cs`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 11 · Total: 11
>
> Código corrigido em 9 pontos; PA-01-07 e PA-01-10 são limites registrados.

## Pontos

| ID | Categoria · Impacto | Problema e evidência | Decisão aplicada |
|---|---|---|---|
| PA-01-01 | C · 🟡 | No ombro esquerdo, o jogo grava no osso uma posição própria depois do motor (`PlayerBones.cs:346-356`). Desfazer a postura nela desviava a câmera 56 mm na High Ready (1,9 mm sem a correção) | ✅ Com a troca de ombro completa, só o giro é desfeito (0,0 mm na simulação da revisão). Durante a troca, o deslocamento é desfeito na proporção que falta; esse trecho não foi simulado |
| PA-01-02 | C · 🟡 | Parada seca ao interromper perto do novo alvo: o cano ia de 364 para 136 °/s em um passo. 105 de 1739 instantes perdiam mais da metade da velocidade | ✅ O canal pode passar do alvo novo se já ia para um alvo antigo além dele, sem passar do antigo. Com o PA-01-03, 105 caem para 2 |
| PA-01-03 | B · 🟡 | Engasgo (freia e reacelera) ao mirar no meio de uma troca com arma média ou pesada: 18 de 34 instantes com 0,28 s, 32 de 34 com 0,45 s | ✅ O canal entra na curva no ponto em que ela tem a velocidade dele. 0 de 34 nos dois casos. Sobra em High → Low → mira (1 e 4 de 23) e Low → High → mira (0 e 3 de 19) |
| PA-01-04 | B · 🟢 | Perto de parede, o recolhimento da arma (`PWA:1824-1836`) era girado junto com a postura | ✅ Descontado da conta |
| PA-01-05 | C · 🟢 | No ombro esquerdo a câmera usa o tempo real (`EFT/Player.cs:26347`), e a duração da mira usava o relógio das mãos | ✅ O relógio não entra quando a arma está no ombro esquerdo |
| PA-01-06 | B · 🟢 | O finalizer roda depois dos postfixes dos outros mods e apagava o que eles escreviam no osso | ✅ O osso volta num postfix `Priority.First`; o finalizer só age em exceção |
| PA-01-07 | B · 🟢 | O balanço que o BodyCamera soma ao osso depois do motor é girado junto (HIPÓTESE: erro de centímetros no alvo da câmera, só durante a entrada na mira) | ✅ Limite registrado na spec técnica §9 e no guia de convivência |
| PA-01-08 | C · 🟢 | Mudar a compressão no F12 refaz a conta da arma, que zera o recuo das mãos; sair de 0 recalculava duas vezes | ✅ Recalcula uma vez por valor. O recuo zerado com o F12 aberto foi aceito |
| PA-01-09 | A · 🟢 | O bônus de skill entrava na compressão: em 100% não fazia efeito | ✅ O bônus fica fora da compressão. Conflito com a chave do StancesAndMobility já está no guia |
| PA-01-10 | A · 🟢 | FOVFix com velocidade de câmera diferente de 1: postura e câmera deixam de terminar juntas. Na configuração instalada, lado e altura estão em 1 | ✅ Limite registrado |
| PA-01-11 | C · 🟢 | `curve.aim` com fim diferente de 1 era aceita; a régua media contra a posição da câmera no fim da postura, não contra o ponto da mira | ✅ Curva recusada; a régua usa o alvo da câmera do jogo (`PWA:523`) |

A revisão também levantou, como hipótese, a correção da câmera usar valores de um quadro anterior: agora ela só age no quadro em que foi medida.
