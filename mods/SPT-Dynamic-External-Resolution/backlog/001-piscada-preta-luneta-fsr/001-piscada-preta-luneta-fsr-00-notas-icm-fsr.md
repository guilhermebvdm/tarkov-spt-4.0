# 001 — Notas técnicas: o que o ICM descobriu sobre FSR/DLSS

**Origem:** sessão de 2026-11-11/12 no TRL-ImmersiveCombatMedicine (ICM), efeito de concussão em shader. Tudo aqui é **observado em jogo ou lido do código/arquivos do jogo**; o que é hipótese está marcado.
**Uso:** insumo para o `/create-technical-spec` deste item. Não é spec.

## 1. Fatos medidos (log do jogo, tela 2560×1080, FSR ligado)

- Com FSR, a câmera passa a ter `pixelRect` reduzido: **1707×720** (`rect` = 0,67 × 0,67 da tela). Sem FSR: 2560×1080, rect 1×1. `targetTexture` é nula nos dois casos.
- A câmera lê isso a cada quadro, então o tamanho reduzido persiste durante toda a raid enquanto o FSR está ligado (não é só durante um instante).
- **Ordem dos efeitos de imagem da câmera** (ordem do `OnRenderImage`, lida no log): `... DeathFade (nº 32) ... SSAA (nº 64) ... SSAAImpl (nº 70)`. O upscaler (SSAA/SSAAImpl) é um dos **últimos** da cadeia; quase tudo roda antes dele, na resolução de renderização.
- O mod `SPT-Dynamic-External-Resolution` aparece no log como `ModulePatch` ("Overriding the usage of SuperSampling in the hideout"); a troca de modo do upscaler (`SetFSR2`, `SetFSR3`, `SetAntiAliasing`, `SSAAImpl.Switch`) é feita por este mod no `OnEnable`/`OnDisable` da óptica e no `ChangeAimingMode`.

## 2. O que NÃO funciona para desenhar sobre a imagem com FSR (testado no ICM)

| Técnica | Resultado |
|---|---|
| `CommandBuffer` em `AfterImageEffects`, lendo a imagem atual e desenhando na tela inteira | Zoom ampliado para o canto inferior esquerdo |
| O mesmo, desenhando só no `pixelRect` reduzido | Efeito só num retângulo 1707×720 no canto, o resto da tela sem efeito |
| O mesmo, lendo o alvo final (`CameraTarget`) e desenhando na tela inteira | Zoom para o canto inferior esquerdo (igual ao primeiro) |
| `CommandBuffer` em `BeforeImageEffects` | Efeito invisível |
| Componente próprio com `OnRenderImage` adicionado à câmera (cai no FIM da lista, depois do upscaler), usando o módulo de supersampling do jogo | **Imagem congelada** |

Conclusão: tudo que roda **depois** do upscaler (ou assume que a imagem lida e a área escrita coincidem) desalinha sob FSR.

## 3. O que funcionou

- Pendurar o desenho no **efeito de pálpebras do jogo (`DeathFade`)**, que roda antes do upscaler: um *postfix* no método que desenha a imagem dele (o de assinatura `(RenderTexture, RenderTexture)` que não é o `OnRenderImage`), copiando o destino e redesenhando com o shader. Resultado: sem congelar, sem zoom, tamanho certo, na mesma escala do resto da imagem.
- Cuidado aprendido: o `DeathFade` fica **desligado** em jogo normal; o gancho só roda com ele ligado (um contador de "quem precisa dele ligado" resolveu).
- O jogo entrega a efeitos pré-upscaler a origem/destino já na resolução certa do estágio (o próprio `DeathFade` usa o módulo de supersampling do jogo para isso).

## 4. Hipóteses sobre a piscada preta deste mod (NÃO confirmadas)

1. **Recriação de buffers na troca de modo.** Trocar o modo do FSR/DLSS (`SetFSR2/SetFSR3/SetAntiAliasing`) em plena raid recria o contexto do upscaler e os buffers de imagem; durante alguns quadros a saída é preta ou sem história temporal. É a hipótese principal.
2. **Troca disparada em mais de um ponto.** O mod troca no `OnEnable` da óptica, no `OnDisable` e no `ChangeAimingMode`; uma sequência de trocas em poucos quadros pode somar piscadas.
3. **Falta de proteção por quadro.** O mod não segura a última imagem nem espera a troca terminar antes de seguir.

## 5. A técnica do ICM resolve o problema deste mod?

- **Diretamente, não.** A técnica do ICM resolve *desenhar um efeito* no ponto certo da cadeia; o problema deste mod é *trocar o modo do upscaler* sem piscar. São camadas diferentes.
- **Indiretamente, pode ajudar de duas formas a investigar:**
  1. **Mascarar a piscada:** como existe um ponto de gancho **antes** do upscaler, dá para tentar *segurar a última imagem boa* durante os quadros da troca (copiar o quadro antes da troca e redesenhá-lo no gancho enquanto a imagem nova não está pronta). Se o preto vem do próprio upscaler (depois do gancho), esse truque **não** alcança; é preciso testar.
  2. **Diagnosticar:** medir, por log, em que quadro a imagem fica preta e se é antes ou depois do upscaler.
- **Alternativas a avaliar (fora da técnica do ICM):** evitar trocar o *modo* do FSR e variar só o fator de escala da renderização; agendar a troca para um ponto em que a tela já escurece (a transição da luneta); trocar uma única vez por entrada em vez de em três pontos; pré-aquecer o modo de destino.

## 6. Próximos passos sugeridos

1. `/review-spec` da spec funcional.
2. `/create-technical-spec`: ler o código do jogo que troca o modo do upscaler (câmera: `SetFSR2`, `SetFSR3`, `SetAntiAliasing`, `SSAAImpl.Switch`) e medir quantos quadros a troca leva.
3. Instrumentar o mod com log por quadro durante a troca (qual quadro é preto, o tamanho do retângulo da câmera, a ordem de eventos).
4. Só então escolher: variar escala sem trocar modo, mascarar, ou combinar.
