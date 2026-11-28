# 030 — Concussão com shader próprio (AssetBundle) · Review Técnica 01

**Mod:** TRL-ImmersiveCombatMedicine
**Spec técnica revisada:** [030-concussao-shader-assetbundle-02-spec-tech.md](030-concussao-shader-assetbundle-02-spec-tech.md)
**Data:** 2026-11-11

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`. Lembrete: todas as decisões são **provisórias, para teste**; a régua é "o protótipo funciona como descrito e não deixa lixo", não "produto final". Pontos marcados `[fonte externa]` vêm do comportamento documentado do Unity (Built-in pipeline), não do dump do EFT.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 6 · Total: 6

**Conferido e OK (sem ponto):** o jogo roda **Direct3D 11.0 [level 11.1]** e **Unity 2022.3.43f1** (`Player.log:8,11-12` — a trava do bundle em D3D11 está correta; GPU do usuário: RX 6800 XT); o bundle gerado tem **UnityFS, versão 2022.3.43f1, 18 KB**, e o log do editor mostra o shader compilando para `d3d11` sem erro; o cálculo do zoom `1/(1−2D)` cobre toda amostra: deslocamento por eixo = `0,5·|o|max` (as cópias ficam em `±o/2`, cada componente de `o` ≤ `dist`) + amplitude da onda + `|c|·k ≤ 0,707·k` (canto), logo nenhuma amostra sai de `[0,1]`; a ordem "buffer do ICM antes dos `OnRenderImage` do jogo" mantém o HUD (overlay) fora do efeito; `Unload(false)` libera o arquivo e preserva o `Shader`; `EnsureLoaded` é idempotente; a pré-carga em `OnRaidStartCleanup` roda só no início de raid (o fim de raid usa `BandAidController.cs:1345`); o aviso único por sessão vem de `Status` estático.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🔴 Bloqueador | O write-back em `CurrentActive` aponta para a textura temporária, não para a câmera | ✅ Resolvido |
| PA-01-02 | B — Edge Case | 🟡 Importante | Oscilação por tempo absoluto "teletransporta" a imagem ao mudar a velocidade no F12 | ✅ Resolvido |
| PA-01-03 | B — Edge Case | 🟡 Importante | A pré-carga não elimina o engasgo da primeira ativação (compilação do programa de GPU é preguiçosa) | ✅ Resolvido |
| PA-01-04 | B — Edge Case | 🟡 Importante | O usuário joga com DLSS/FSR: tamanho do buffer temporário e upscaler temporal não estão cobertos | ✅ Resolvido |
| PA-01-05 | A — Gap | 🟢 Menor | O shader zera o canal alpha e lê a 2ª cópia mesmo sem visão dupla | ✅ Resolvido |
| PA-01-06 | A — Gap | 🟢 Menor | Evidência por número de linha de `LogOutput.log` (arquivo sobrescrito a cada abertura) | ✅ Resolvido |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## Pontos

### PA-01-01 · C — Erro de Lógica · 🔴 Bloqueador

**O write-back em `CurrentActive` aponta para a textura temporária, não para a câmera**

*✅ Resolvido em 2026-11-11.*

**Problema:** O buffer da §5 (`ConcussionShaderView.Begin`) faz:
```
_cb.Blit(BuiltinRenderTextureType.CurrentActive, TmpId);              // lê
_cb.Blit(TmpId, BuiltinRenderTextureType.CurrentActive, _mat);        // "escreve de volta"
```
`CurrentActive` é "o alvo de renderização ativo **no momento em que o comando executa**" `[fonte externa — Unity, BuiltinRenderTextureType]`. Depois do primeiro `Blit`, o alvo ativo passa a ser **a própria `TmpId`** (destino do blit anterior). O segundo comando vira `Blit(TmpId → TmpId, mat)`: lê e escreve na mesma textura e **nada volta para a imagem da câmera**. O que o 029 provou foi só a **leitura** (`LogOutput.log`/relato: fotos apareceram com `BeforeImageEffects`), que era o **primeiro** comando do buffer — por isso funcionou. A própria §7 já marca o write-back como "principal incerteza", mas o stub escolhe exatamente o destino que não resolve.

**Por que importa:** o efeito inteiro (visão dupla, onda, vinheta, cor) pode simplesmente **não aparecer** (ou aparecer corrompido) com o buffer como escrito, e o teste 2 "falharia" por um erro de escolha de destino, não por limitação do Unity.

**Sugestão:** usar o padrão convencional dos pós-processamentos por `CommandBuffer` no Built-in (é o que o Post Processing Stack faz `[fonte externa]`): **destino fixo `BuiltinRenderTextureType.CameraTarget`**, e manter `CurrentActive` só na **leitura** (comprovada no 029). Reescrever o bloco:
```csharp
_cb.GetTemporaryRT(TmpId, -1, -1, 0, FilterMode.Bilinear, RenderTextureFormat.DefaultHDR);
_cb.Blit(BuiltinRenderTextureType.CurrentActive, TmpId);                 // 1º comando: lê a imagem (provado no 029)
_cb.Blit(TmpId, BuiltinRenderTextureType.CameraTarget, _mat);            // escreve de volta no alvo da câmera (NÃO CurrentActive)
_cb.ReleaseTemporaryRT(TmpId);
```
E registrar na §7 a ordem de contingência já existente (`Apply Point = After…`, depois o plano B `OnRenderImage`), acrescentando: **se a imagem não mudar, o primeiro teste é trocar a leitura para `CameraTarget` também** (documentar o log `[Concussao] visual aplicado` como "rotina rodou", não como "efeito visível").

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Write-back por `CameraTarget` (leitura segue em `CurrentActive`); ordem de contingência na §7. §5/§10.

---

### PA-01-02 · B — Edge Case · 🟡 Importante

**Oscilação por tempo absoluto "teletransporta" a imagem ao mudar a velocidade no F12**

*✅ Resolvido em 2026-11-11.*

**Problema:** No `ConcussionShaderView.Tick` a oscilação é `sin(t·f)` com `t = now·2π` (`now = Time.time`, tempo da sessão, facilmente centenas ou milhares de segundos) e `f` lido ao vivo de `Oscillation Speed`. A fase é `2π·now·f`: mudar `f` em `Δf` desloca a fase em `2π·now·Δf` — com `now = 1000 s` e `Δf = 0,01`, são ~63 rad: a posição das cópias **salta de forma aleatória** a cada ajuste do controle. O mesmo ocorre com `_WavePhase = t·lerp(0,15; 1; speed)`. A spec funcional exige que mudar valores "aplique ao vivo" justamente para calibrar.

**Por que importa:** arrastar o slider no F12 (o uso planejado do protótipo) provoca saltos bruscos de imagem — parecem bug e atrapalham a avaliação visual.

**Sugestão:** integrar a fase em vez de usar o tempo absoluto: manter `_phaseA`, `_phaseB`, `_phaseW` no `ConcussionShaderView` e a cada `Tick` fazer `_phaseA += dt·2π·f`, `_phaseB += dt·2π·0,61·f`, etc. (com `dt = Time.deltaTime`), usando-as nos `Sin`. Zerar as fases em `Begin`. Mudar a velocidade muda só a **taxa**, sem salto.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Fases integradas (`_phX/_phY/_phW += dt·rate`); sem salto ao mudar a velocidade. §5/§10.

---

### PA-01-03 · B — Edge Case · 🟡 Importante

**A pré-carga não elimina o engasgo da primeira ativação (compilação do programa de GPU é preguiçosa)**

*✅ Resolvido em 2026-11-11.*

**Problema:** A §1 e o critério funcional ("o carregamento do bundle não causa quadro acima de 200 ms") assumem que carregar o bundle no início da raid tira o custo do momento do efeito. Mas `LoadAllAssets<Shader>()` só traz o **objeto** `Shader`; o programa de GPU (DXBC → driver) costuma ser criado **na primeira vez que o material é desenhado** `[fonte externa]`. O primeiro `Blit` com o material cai, então, **no meio do efeito** (primeira tecla), onde a spec dizia ter eliminado o engasgo. O `Tick` só trata o bundle (`EnsureLoaded`), não o aquecimento do material.

**Por que importa:** o critério "sem engasgo na ativação" pode falhar mesmo com tudo certo, e o log de carregamento (que mede só a leitura do arquivo) mostraria um número bom enganoso.

**Sugestão:** acrescentar ao final de `ConcussionShaderBundle.EnsureLoaded` (já no início da raid) um **aquecimento**: criar um `Material` temporário, duas `RenderTexture` 4×4 e um `Graphics.Blit(a, b, material)`, destruindo tudo em seguida; medir esse tempo e logar na mesma linha (`... carregado em X ms (aquecimento Y ms)`). Se o aquecimento falhar com exceção, tratar como "indisponível". Teste 4 passa a medir o maior quadro **na primeira ativação** e comparar com as seguintes.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `WarmUp` (Blit 4×4 com o material) no carregamento, no início da raid; tempo no log. §5/§10.

---

### PA-01-04 · B — Edge Case · 🟡 Importante

**O usuário joga com DLSS/FSR: tamanho do buffer temporário e upscaler temporal não estão cobertos**

*✅ Resolvido em 2026-11-11.*

**Problema:** O `Player.log:3274` mostra `DLSS or FSR is enabled, scale screen offsets by 1.499707` — o jogo do usuário renderiza a cena em ~67 % da resolução e a amplia por um upscaler. A spec técnica (§1, §7) não trata isso: (a) o buffer temporário usa `GetTemporaryRT(TmpId, -1, -1, …)` ("tamanho da câmera"); se a câmera renderiza num alvo de tamanho diferente do `pixelWidth/Height`, a leitura/escrita passa por reescala extra (blur e desalinhamento); (b) um upscaler **temporal** acumula quadros e reprojeta por movimento: aplicar **antes** dele uma oscilação da imagem inteira pode gerar rastro/ghosting adicional. O critério funcional de "resolução, escala de renderização e upscalers (FSR/DLSS)" ficou sem passo de verificação técnico.

**Por que importa:** é o cenário real de uso do usuário; um resultado estranho com upscaler seria difícil de atribuir (shader × upscaler × tamanho do buffer).

**Sugestão:** (1) no `Begin`, logar uma linha de diagnóstico: `cam.pixelWidth×pixelHeight`, `cam.targetTexture` (largura×altura ou "nulo"), `Screen.width×height` e o `Apply Point` — sem mudar comportamento; (2) acrescentar ao Teste 2 uma matriz: upscaler **ligado × desligado** (e render scale 1,0) com e sem o efeito, registrando aparência e o log acima; (3) registrar na §7 que, se o upscaler temporal causar rastro, a alternativa é aplicar o efeito **depois** dele (`Apply Point = After…`) ou reduzir `Double Vision Distance`; (4) manter o `-1,-1` por ora (mesmo tamanho da câmera) como primeira tentativa.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Diagnóstico `[Concussao] render`, **guarda de transição** (0,6 s na borda do ADS / mudança de renderização, fade-in 0,3 s), opções `Pause On Render Change` e `Disable With Upscaler`, matriz de teste com o SPT-Dynamic-External-Resolution. Ampliado por pedido do usuário. §1/§3/§5/§7/§10 e spec funcional.

---

### PA-01-05 · A — Gap · 🟢 Menor

**O shader zera o canal alpha e lê a 2ª cópia mesmo sem visão dupla**

*✅ Resolvido em 2026-11-11.*

**Problema:** O fragmento devolve `float4(col, 1.0)`; `sampleCopy` retorna `float3`, então o alpha original da imagem é **descartado**. Efeitos de imagem posteriores do jogo podem usar o alpha do alvo (não verificado no dump). Além disso, com `_DoubleMix = 0` (visão dupla desligada, mas onda/vinheta/cor ligadas) o shader ainda faz as leituras da 2ª cópia (`a2`) — 3 leituras desperdiçadas por pixel em `Quality: High`.

**Por que importa:** o alpha é barato de preservar e evita um efeito colateral imprevisível nos passes seguintes; as leituras extras são custo de GPU gratuito de cortar (o usuário pediu um efeito "otimizado").

**Sugestão:** no `frag`, guardar `float a = tex2D(_MainTex, b).a;` e devolver `float4(col, a)`; e ler `a2` só se `_DoubleMix > 0.0001` (ramo uniforme):
```hlsl
float3 col = a1;
if (_DoubleMix > 0.0001) col = lerp(a1, sampleCopy(b, -o, ca), _DoubleMix);
```
Atualizar a spec e o `.shader`; o usuário só precisa clicar de novo em **ICM → Build Shader Bundle**.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Shader preserva o alpha e só lê a 2ª cópia se `_DoubleMix > 0.0001`; `.shader` do projeto atualizado (refazer o bundle). §5/§10.

---

### PA-01-06 · A — Gap · 🟢 Menor

**Evidência por número de linha de `LogOutput.log` (arquivo sobrescrito a cada abertura)**

*✅ Resolvido em 2026-11-11.*

**Problema:** A §0 e o check 9 da §9 citam `LogOutput.log:19`, `:3074` e `:3182-3218`. O `LogOutput.log` do BepInEx é **recriado a cada abertura do jogo**: os números de linha não valem na próxima sessão e a evidência fica irreproduzível.

**Por que importa:** a spec perde rastreabilidade (AP-09 pede evidência reconferível).

**Sugestão:** na §0, substituir os números por **citações literais** dos trechos usados (ex.: `Running under Unity v2022.3.43.8735101`; `canvas ativos: … Canvas(ScreenSpaceOverlay,1) … Common UI(ScreenSpaceOverlay,0) … Game Scene(ScreenSpaceOverlay,1)`; `resumo (fim): … fps-durante=58.4 fps-antes=60 …`) e acrescentar `Player.log:8,11-12` (D3D11) e `Player.log:3274` (DLSS/FSR) como evidências novas, indicando "sessão de 2026-11-11".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Citações literais no lugar de números de linha; `Player.log` (D3D11, DLSS/FSR) e o mod de resolução como evidências. §0/§9/§10.
