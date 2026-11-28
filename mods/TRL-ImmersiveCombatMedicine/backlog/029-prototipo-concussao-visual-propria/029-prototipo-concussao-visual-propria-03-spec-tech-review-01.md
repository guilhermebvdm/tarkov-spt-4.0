# 029 — Protótipo de concussão visual própria · Review Técnica 01

**Mod:** TRL-ImmersiveCombatMedicine
**Spec técnica revisada:** [029-prototipo-concussao-visual-propria-02-spec-tech.md](029-prototipo-concussao-visual-propria-02-spec-tech.md)
**Data:** 2026-11-11

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`. Lembrete: todas as decisões são **provisórias, para teste** (decisão do usuário, 2026-11-11); por isso a régua aqui é "o protótipo mede o que promete e não deixa lixo", não "produto final".

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 10 · Total: 10

**Conferido e OK (sem ponto):** as linhas do Assembly citadas na §0/§2 batem (`Player.cs:25877-25952`, `ProceduralWeaponAnimation.cs:488/1859-1866/1893`, `Class1728.cs:39-41` com o rótulo `EFT.MoveInputTranslator` conferido em `consolidated-mappings.txt:3072`, `DeathFade.cs:115-143`, `CameraClass.cs:197/322`); `Look` não tem override da assinatura `(float,float,bool)` (AP-03 ok); `Look` reaplica o vetor limpo a cada chamada, então somar depois não acumula (`Player.cs:25950-25951`); o Postfix só custa uma leitura de bool fora do efeito (`_state != Off` vem antes do `ConfigEntry.Value` no `&&`); o registro dos patches é por classe (`Plugin.cs:325-336`), a classe nova entra sem mexer no Awake; `End(immediate)` só subtrai o balanço se foi somado **neste** quadro (`_lastSwayFrame`), o que é correto porque o `Look` seguinte reaplica o vetor limpo; `Ghost.End()` chamado depois do estado `Off` faz o `imagens-alocadas` do resumo valer 0 de verdade; `GetComponent`/`FieldRef` e usings dos stubs compilam em tese (a spec já marca `Present`/`UpdateTurnSpeed`/`ConcussionCfg` como a escrever).

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | B — Edge Case | 🔴 Bloqueador | Ligar/desligar a visão dupla durante o efeito deixa o buffer de captura anexado ou nunca inicia | ✅ Resolvido |
| PA-01-02 | C — Erro de Lógica | 🟡 Importante | Tecla durante a saída é ignorada — contradiz o "N toques" da spec funcional | ✅ Resolvido |
| PA-01-03 | A — Gap | 🟡 Importante | `Present` e `UpdateTurnSpeed` sem fórmulas — o núcleo visual não é revisável | ✅ Resolvido |
| PA-01-04 | B — Edge Case | 🟡 Importante | Foto antes dos efeitos de imagem pode sair escura/estourada (HDR/tonemapping) | ✅ Resolvido |
| PA-01-05 | C — Erro de Lógica | 🟡 Importante | Imagens fixas em 1920×1080 distorcem em tela que não é 16:9 | ✅ Resolvido |
| PA-01-06 | C — Erro de Lógica | 🟢 Menor | "`sortingOrder` negativo fica abaixo do HUD" só vale se o HUD também for overlay | ✅ Resolvido |
| PA-01-07 | A — Gap | 🟡 Importante | A medição prometida não é calculável como escrita (`frameMs = 0`, `fps-antes = 0`) | ✅ Resolvido |
| PA-01-08 | A — Gap | 🟢 Menor | `Tick` ignora a chave mestra do mod (`Ativar Mod`) | ✅ Resolvido |
| PA-01-09 | B — Edge Case | 🟡 Importante | `FieldRefAccess` em inicializador estático pode quebrar o `Look` a cada quadro | ✅ Resolvido |
| PA-01-10 | A — Gap | 🟢 Menor | Rampas lidas ao vivo no código, mas "na entrada/saída" na §3 (AP-05) | ✅ Resolvido |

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

### PA-01-01 · B — Edge Case · 🔴 Bloqueador

**Ligar/desligar a visão dupla durante o efeito deixa o buffer de captura anexado ou nunca inicia**

*✅ Resolvido em 2026-11-11.*

**Problema:** No stub de `ConcussionPrototype.Tick` (§5) a visão dupla só roda dentro de `if (ConfigConcussionGhostEnabled.Value) Ghost.Tick(now, env);`, e `Ghost.Begin()` só é chamado em `Start`. Dois caminhos quebram:
1. **Desligar no F12 durante o efeito:** `Ghost.Tick` deixa de ser chamado; se o último quadro tinha capturado, `_attached == true` e o `Detach` (que é a primeira linha de `Ghost.Tick`) nunca roda. Um `CommandBuffer` anexado à câmera **executa a cada quadro** até ser removido: a cópia continua custando GPU, escrevendo sempre no mesmo slot do anel, até o `End`.
2. **Ligar no F12 durante o efeito** (efeito iniciado com a camada desligada): `Begin()` nunca foi chamado, `_ring == null` e `Ghost.Tick` sai na primeira linha — a opção "vale ao vivo" da §3 e da spec funcional não funciona.

**Por que importa:** calibrar ao vivo no F12 é exatamente o uso planejado do protótipo (spec funcional: "valer ao vivo, para permitir calibrar vendo o resultado"). O caminho 1 contamina a medição de desempenho (custo contínuo mesmo com a camada "desligada") e deixa recurso preso na câmera.

**Sugestão:** trocar o `if` do `Tick` por uma única regra de reconciliação, executada a cada quadro enquanto `_state != Off`:
```csharp
bool wantGhost = TRLImmersiveCombatMedicinePlugin.ConfigConcussionGhostEnabled.Value;
if (wantGhost) { if (!Ghost.IsActive) Ghost.Begin(); Ghost.Tick(now, env); }
else if (Ghost.IsActive) Ghost.End();      // desanexa o buffer, libera as RTs, esconde o Canvas
```
com `Ghost.IsActive => _ring != null`. `Ghost.End()` já é idempotente e remove o buffer; `Begin()` passa a ser idempotente (retorna se `IsActive`). Remover a chamada de `Ghost.Begin()` de `Start` (a reconciliação cuida) e acrescentar ao Teste 2: "desligar e religar a visão dupla durante o efeito: imagens alocadas vão a 0 e voltam, sem erro".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Reconciliação por quadro via `_ghostWanted` (evento `SettingChanged`, inscrição única no `Init`) × `Ghost.IsActive`; `Begin` idempotente; sem custo por leitura de `ConfigEntry` no quadro. Spec §5/§10 atualizadas.

---

### PA-01-02 · C — Erro de Lógica · 🟡 Importante

**Tecla durante a saída é ignorada — contradiz o "N toques" da spec funcional**

*✅ Resolvido em 2026-11-11.*

**Problema:** O stub `OnKey` faz `Running → BeginOut`, `Ending → return` (ignora) e `Off → Start`. A spec funcional (critério 2) exige: "apertada N vezes em sequência rápida, o estado final é o do N-ésimo toque (ligado se N é ímpar, desligado se par)". Com a rampa de saída padrão de 1 s: toque 1 liga, toque 2 inicia a saída, **toque 3 (durante a saída) é ignorado** → estado final "saindo/desligado" com N = 3 (ímpar), contra o critério.

**Por que importa:** o teste manual do critério 2 falha no caso mais provável (três toques seguidos), e o protótipo é testado por tecla.

**Sugestão:** durante `Ending`, o toque **religa a partir do valor atual**: `_state = Running; _inFrom = EnvelopeAt(now); _startAt = now; _endAt = now + duração;` e `EnvelopeAt` em `Running` passa a ser `lerp(_inFrom, 1, Smooth((now - _startAt)/rampIn))` (com `_inFrom = 0` no `Start` normal). Assim a rampa nunca salta e a paridade dos toques vale em qualquer ritmo. Acrescentar o caso ao Teste 1.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Toque durante `Ending` religa a partir de `_inFrom`; paridade de N toques garantida. §5/§10.

---

### PA-01-03 · A — Gap · 🟡 Importante

**`Present` e `UpdateTurnSpeed` sem fórmulas — o núcleo visual não é revisável**

*✅ Resolvido em 2026-11-11.*

**Problema:** No stub de `ConcussionGhostView` os dois métodos que fazem o efeito visual são só comentários (`/* ... */`). Faltam, para o `/code-mod` não "adivinhar": (a) alpha por idade `Aα · fadeIn(idade/T) · fadeOut((K·T − idade)/T)` com `K` lido ao vivo e `K ≤ 3`; (b) conversão de rotação em pixels (FOV horizontal derivado do vertical da câmera e do aspecto, sinais de yaw/pitch/roll, descarte quando a foto sai do campo de visão); (c) limiares do "giro rápido" (velocidade angular em graus/s, suavização de `_fastFactor`); (d) a dança por cópia (amplitude em pixels e fases); (e) reatribuir `img.texture` a cada `Begin` (as RTs são recriadas; o `RawImage` ficaria apontando para textura destruída); (f) esconder (`enabled = false`) a `RawImage` com alpha ≈ 0 para não pagar overdraw.

**Por que importa:** é a peça que decide a aparência e o custo; sem fórmulas, a review não consegue conferi-la e o primeiro build sai com sinais/escala errados (cópia deslizando para o lado oposto ao giro).

**Sugestão:** acrescentar à §5 estas fórmulas (todas "TODO calibrar em jogo", com o sinal do yaw/pitch como o primeiro ajuste):
```
vFov = cam.fieldOfView; hFov = 2·atan(tan(vFov/2 · deg2rad)·cam.aspect)·rad2deg
d = Quaternion.Inverse(photo.Rot) * cam.transform.rotation → (yaw, pitch, roll) em [-180,180] (Euler normalizado)
canvasW/H = rect do Canvas (PA-01-05); offsetX = -yaw/hFov·canvasW; offsetY = +pitch/vFov·canvasH; rot.z = roll
visível se |yaw| < hFov/2·1.1 e |pitch| < vFov/2·1.1; senão alpha = 0 (RawImage.enabled = false)
alpha_i = Aα · env · intensidade · fadeIn(a/T) · fadeOut((K·T − a)/T) · (1 − fastFactor·fadeOnFastTurn)
dança_i = (sin(2π·f_i·t + φ_i)·0.5·amp, sin(2π·g_i·t + ψ_i)·0.5·amp) com f_i,g_i ≤ 1,3 Hz (mesmo limite de conforto)
ω = Quaternion.Angle(prevRot, cur)/dt; fastTarget = clamp01((ω − 90)/(360 − 90)); fastFactor = lerp(fastFactor, fastTarget, 1 − exp(−dt/0.15))
```
Ao `Begin`: `foreach img: img.texture = ring[i].Rt; img.uvRect = flip ? (0,1,1,-1) : (0,0,1,1)`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Fórmulas de alpha, conversão grau→pixel, descarte fora do FOV, dança, giro rápido e reatribuição de textura adicionadas na §10.

---

### PA-01-04 · B — Edge Case · 🟡 Importante

**Foto antes dos efeitos de imagem pode sair escura/estourada (HDR/tonemapping)**

*✅ Resolvido em 2026-11-11.*

**Problema:** A captura usa `CameraEvent.BeforeImageEffects` e `BuiltinRenderTextureType.CameraTarget` para uma `RenderTexture` de formato `Default` (8 bits). Se o EFT renderiza a cena em HDR/espaço linear e aplica tonemapping, correção de cor e gama **depois** (como image effects — o `DeathFade`/`FastBlur` são desse tipo, [DeathFade.cs:115-143](../../../../references/eft-decompiled/Assembly-CSharp/DeathFade.cs#L115)), a foto fica com valores brutos: cópias **mais escuras, com contraste diferente ou estouradas** em relação à imagem final, e o fantasma não "casa" com o que o jogador vê. Em Unity, o exemplo oficial de buffer de captura usa `BuiltinRenderTextureType.CurrentActive` como fonte `[fonte externa — Unity manual, CommandBuffer]`, não `CameraTarget`.

**Por que importa:** o aspecto do efeito é o objetivo do protótipo; uma foto com cor errada seria lida como "defeito do efeito" e levaria a um descarte indevido da abordagem.

**Sugestão:** tornar o ponto de captura uma **opção avançada de teste** (`Capture Point`: `BeforeImageEffects` | `AfterImageEffects`, padrão `AfterImageEffects` — a foto inclui o que o jogador vê, inclusive blur de dano, e como o overlay do ICM é um Canvas fora da câmera não há realimentação) e a fonte do `Blit` como `CurrentActive`, com `CameraTarget` como alternativa documentada. Formato da RT: `RenderTextureFormat.Default` para `After…`, `DefaultHDR` para `Before…` (memória ainda desprezível: 4 × 480×270 × 8 B ≈ 4 MB). Se nenhum dos dois funcionar (foto preta), acionar o plano B (`OnRenderImage` por um quadro) já descrito na §7. Atualizar o Teste 2 para comparar lado a lado a cor da cópia com a imagem real.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Nova opção avançada `Capture Point` (padrão `AfterImageEffects`), fonte `CurrentActive`, formato de RT conforme o ponto. §3/§5/§10.

---

### PA-01-05 · C — Erro de Lógica · 🟡 Importante

**Imagens fixas em 1920×1080 distorcem em tela que não é 16:9**

*✅ Resolvido em 2026-11-11.*

**Problema:** No stub, `rt.sizeDelta = new Vector2(RefW, RefH)` com âncoras no centro e `CanvasScaler` `ScaleWithScreenSize` de referência 1920×1080 (cópia do padrão de `BandAidUI.cs:324-326`, que só configura `referenceResolution`). O `CanvasScaler` usa por padrão `MatchWidthOrHeight` com peso 0 (casa pela largura): em 21:9 ou 16:10 a altura do Canvas deixa de ser 1080; a `RawImage` de 1920×1080 então **sai do tamanho da tela e a foto (que tem a proporção da tela) é esticada** — cópia distorcida e desalinhada do mundo real.

**Por que importa:** o mesmo erro aparece na conversão grau→pixel (`canvasW/H` fixos), então a "âncora no mundo" também desliza na proporção errada. Em 16:9 nada aparece, o que esconde o defeito até o teste em outra tela.

**Sugestão:** esticar as imagens ao Canvas em vez de usar tamanho fixo: `anchorMin = (0,0); anchorMax = (1,1); offsetMin = offsetMax = 0`, mover por `anchoredPosition`, e converter grau→unidade do Canvas com `canvasRect = ((RectTransform)_root.transform).rect` (`canvasRect.width/height`) no `Present` (PA-01-03). Remover `RefW/RefH` constantes. Acrescentar ao Teste 2: conferir em 16:9 e em uma proporção diferente (ex.: janela 21:9).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `RawImage` esticada ao Canvas (âncoras 0–1) e conversão com o `rect` real do Canvas. §5/§10.

---

### PA-01-06 · C — Erro de Lógica · 🟢 Menor

**"`sortingOrder` negativo fica abaixo do HUD" só vale se o HUD também for overlay**

*✅ Resolvido em 2026-11-11.*

**Problema:** A §1 e a constante `SortingOrder = -100` afirmam que o Canvas "fica abaixo do HUD". Em Unity, `sortingOrder` ordena apenas entre Canvas `ScreenSpaceOverlay`; **todo overlay é desenhado depois de qualquer câmera**, então se o HUD do EFT for `ScreenSpaceCamera`/`WorldSpace` (o jogo usa os três modos — ver o tratamento dos três em [CameraViewporter.cs:37-55](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/CameraViewporter.cs#L37)), as cópias ficam **por cima** do HUD independente do número. O dump não mostra o modo do Canvas do HUD (está no prefab).

**Por que importa:** a limitação já foi aceita pelo usuário, mas a spec afirma uma garantia que o mecanismo não dá; o teste poderia ser lido como falha do protótipo.

**Sugestão:** reescrever a §1/§7 como "o `sortingOrder` negativo só ordena entre overlays; o HUD pode ficar por baixo ou por cima conforme o modo do Canvas dele" e, **uma vez no `Begin`** do primeiro efeito da raid, logar (`LogInfo`) a lista de Canvas ativos com `renderMode` e `sortingOrder` (`Object.FindObjectsOfType<Canvas>()` — custo único, só no protótipo) para decidir com dado real. Sem mudança de comportamento.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Texto da §1/§7 corrigido (sortingOrder só ordena entre overlays) e log de Canvas ativos no primeiro `Begin`. §10.

---

### PA-01-07 · A — Gap · 🟡 Importante

**A medição prometida não é calculável como escrita (`frameMs = 0`, `fps-antes = 0`)**

*✅ Resolvido em 2026-11-11.*

**Problema:** O critério de desempenho da spec funcional depende de três números do log. No stub: (1) `Capture` chama `ConcussionPrototype.NoteCapture(sw.Elapsed.TotalMilliseconds, 0)` — o segundo argumento (`frameMs`) é sempre 0, então `quadro-max-na-captura` sai 0 e "nenhum quadro > 30 ms causado pela captura" é inverificável; (2) o "tempo de captura" medido é só o `Stopwatch` em volta de `Clear/Blit/AddCommandBuffer` (CPU, ~microssegundos) — o custo real é de GPU e **não** aparece nele; (3) `_fpsPre = _lastWinFps` vale 0 se a tecla for apertada nos primeiros 2 s depois de `ResetAll` (ou antes de fechar a 1ª janela), e o resumo imprimiria `fps-antes=0`.

**Por que importa:** a decisão do protótipo ("o custo fica abaixo do teto de 5 %?") vem desses números; sem eles a meta não é checável.

**Sugestão:** (a) o tempo do quadro que **executou** o buffer é o `Time.unscaledDeltaTime` visto no `Tick` do quadro **seguinte**: chamar `NoteCaptureFrame(Time.unscaledDeltaTime * 1000)` dentro do `Detach` e manter também `_frameMsMaxOther` (máx. dos quadros sem captura durante o efeito) para comparar; (b) renomear o log para `cpu-agendar(ms)` e documentar que o custo de GPU é lido pela diferença de `fps-durante × fps-antes` e por `quadro-max-na-captura × quadro-max-outros`; (c) se `_lastWinFps <= 0` no `Start`, imprimir `fps-antes=n/d` (e nunca 0) e orientar o teste a esperar 2 s após entrar na raid; (d) o teste 4 passa a exigir os três números no relatório.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `NoteCaptureFrame` no `Detach`, `quadro-max-outros`, rótulo `cpu-agendar`, `fps-antes=n/d`; Teste 4 exige os três números. §5/§10.

---

### PA-01-08 · A — Gap · 🟢 Menor

**`Tick` ignora a chave mestra do mod (`Ativar Mod`)**

*✅ Resolvido em 2026-11-11.*

**Problema:** O `Plugin.Update` real só trata a chave mestra depois do ponto onde a spec coloca o `Tick` ([Plugin.cs:597-612](../../modded-V5/TRLImmersiveCombatMedicinePlugin.cs#L597), `ConfigMasterEnabled`). Como o `Tick` roda antes, com `Ativar Mod` desligado a tecla de teste continua funcionando e o efeito continua ativo.

**Por que importa:** quem desliga o mod espera nenhum efeito do ICM; é o oposto do que aconteceria com todo o resto do mod.

**Sugestão:** no início do `Tick`: `if (!TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value) { if (_state != State.Off) End("mod desligado", immediate: true); return; }` — mantém a limpeza garantida (lição PA-01-04 da 027) e respeita o desligamento.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `Tick` respeita `ConfigMasterEnabled` (encerra o efeito se desligado). §5/§10.

---

### PA-01-09 · B — Edge Case · 🟡 Importante

**`FieldRefAccess` em inicializador estático pode quebrar o `Look` a cada quadro**

*✅ Resolvido em 2026-11-11.*

**Problema:** `ConcussionLookPatch` declara `private static readonly ... HeadVec = AccessTools.FieldRefAccess<ProceduralWeaponAnimation, Vector3>("_headRotationVec");`. Se o campo não existir (versão futura do EFT) o inicializador lança `TypeInitializationException` **na primeira chamada do Postfix** — dentro do método patcheado, fora do `try/catch` — e o `Player.Look` do jogador local passa a falhar **todo quadro**, mesmo com o efeito desligado e a tecla nunca apertada. O próprio plugin já evita isso para o mesmo tipo de acesso (`Plugin.cs:~322`: `try { PlayerRef = AccessTools.FieldRefAccess<...>("_player"); } catch { PlayerRef = null; ... }`).

**Por que importa:** um patch em caminho quente do jogador (`Look`) não pode ter modo de falha que derrube o input; o campo existe hoje (`ProceduralWeaponAnimation.cs:488`, usado por TarkovIRL/ActionPOV), mas a spec deve proteger contra o amanhã.

**Sugestão:** resolver o `FieldRef` **uma vez** em `Plugin.Awake`/`TraumaState` com `try/catch` (padrão do `PlayerRef`), guardar em `ConcussionPrototype.HeadVec` (null = indisponível) e: no Postfix `if (HeadVec == null) return;`; no `Start` do efeito, se `HeadVec == null` desativar só a camada de balanço e logar **um** `LogWarning`. O Postfix mantém o `try/catch` com `Fail`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `FieldRef` resolvido uma vez em `ConcussionPrototype.Init()` com `try/catch`; Postfix retorna se `HeadVec == null`. §5/§10.

---

### PA-01-10 · A — Gap · 🟢 Menor

**Rampas lidas ao vivo no código, mas "na entrada/saída" na §3 (AP-05)**

*✅ Resolvido em 2026-11-11.*

**Problema:** A §3 diz que `Ramp In/Out` e `Duration` são lidos "na entrada/saída", mas `EnvelopeAt` lê `ConfigConcussionRampIn.Value`/`RampOut.Value` a **cada chamada**, e `Tick` usa `RampOut.Value` na condição de término. Mudar a rampa durante a saída muda o denominador de `Smooth` e o envelope **salta**.

**Por que importa:** salto visual/de câmera durante a calibração ao vivo, justamente quando o usuário mexe nos valores.

**Sugestão:** guardar `_rampIn` em `Start`/religar e `_rampOut` em `BeginOut`, e usá-los em `EnvelopeAt` e na condição de fim; a §3 fica correta como está.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Rampas capturadas em `Start`/religar e `BeginOut`. §5/§10.
