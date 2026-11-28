# 031 — Áudio da concussão · Review Técnica 01

**Mod:** TRL-ImmersiveCombatMedicine
**Spec técnica revisada:** [031-audio-da-concussao-02-spec-tech.md](031-audio-da-concussao-02-spec-tech.md)
**Data:** 2026-11-11

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 6 · Total: 6

**Conferido e correto na spec (não vira ponto):** o zunido nativo como corrotina do `BetterAudio` e o clip `Player._tinnitus` (`BetterAudio.cs:1281-1335`, `Player.cs:24194,27261`); o grupo "World" do mixer separado das vozes e o `SetHearingDebuff` do jogo como precedente (`BetterAudio.cs:990-1010,914-922`, `EffectsController.cs:1098-1125`, `GClass1174.cs`); os escritores atuais do volume do desmaio (`Plugin.cs:664,706,773`, `BandAidController.cs:1344-1346`, `TraumaPurge.cs:57,104`); o nome do assembly do contrato (`<AssemblyName>TRLImmersiveCombatMedicine</AssemblyName>`, csproj linha 5, bate com o `Type.GetType` do SFT); a decisão de usar o mixer e não o `AudioListener.volume` para a concussão. Conformidade §9: evidências conferidas.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🔴 Bloqueador | A troca em `Plugin.cs:~706` por `ConcussionAudio.ResetAll()` destrói o áudio da concussão a cada quadro quando o desmaio está desligado | ✅ Resolvido |
| PA-01-02 | B — Edge Case | 🟡 Importante | O mixer é escrito com valor absoluto: trocar de headset (ou qualquer outro escritor) é sobrescrito e o fim restaura um valor velho | ✅ Resolvido |
| PA-01-03 | B — Edge Case | 🟡 Importante | Sem fase de liberação: ao cair a zero o `Tick` congela os valores por 1 s e o `Teardown` os corta de uma vez | ✅ Resolvido |
| PA-01-04 | A — Gap | 🟡 Importante | Os logs e o resumo que os critérios exigem não estão especificados (fps, fator mínimo, fim do visual × fim do zunido) | ✅ Resolvido |
| PA-01-05 | B — Edge Case | 🟡 Importante | Distorção e eco dependem de o filtro do ouvinte atingir fontes roteadas por mixer (não verificado), e o ouvinte pode não ser único | ✅ Resolvido |
| PA-01-06 | A — Gap | 🟢 Menor | Pontos soltos entre specs: `HeadsetReduction`, variável `acoustic` no `Adopt`, `Triggers Enabled` bloqueando a tecla de teste, nomes dos parâmetros | ✅ Resolvido |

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

### PA-01-01 · C — Erro de Lógica · 🔴 Bloqueador — ✅ Resolvido em 2026-11-11

**A troca em `Plugin.cs:~706` por `ConcussionAudio.ResetAll()` destrói o áudio da concussão a cada quadro quando o desmaio está desligado**

**Problema:** A §5 manda trocar `AudioListener.volume = 1f` (linhas ~664 **e** ~706) por `ConcussionAudio.ResetAll()`. A linha ~706 está no ramo `if (!ConfigMasterEnabled.Value || !ConfigBlackoutEnabled.Value)` do `Update`, que roda **todo quadro** enquanto o "Sistema de Desmaio" estiver desligado no F12 (`TRLImmersiveCombatMedicinePlugin.cs:702-706`). `ResetAll` faz `Teardown` (destrói a fonte do zunido e os filtros e restaura o mixer) e zera o contrato: com o desmaio desligado, **nenhuma concussão teria áudio** e o contrato do SFT ficaria sempre zero.

**Por que importa:** quebra a feature numa configuração comum (desmaio desligado) e gera custo/alocação por quadro.

**Sugestão:** separar os dois reinícios: em ~706 chamar só `ConcussionAudio.SetFaintFactor(1f)` (limpa o fator do desmaio, idempotente); `ConcussionAudio.ResetAll()` apenas em ~664 (início de raid) e em `TraumaState.ResetAll`. O `SetFaintFactor` não toca fonte, filtros nem mixer.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `SetFaintFactor(1f)` em ~706 (idempotente, não destrói nada); `ResetAll` só no início de raid (~664) e em `TraumaState.ResetAll`. Spec técnica §5 (bloco do Plugin) e §8.

---

### PA-01-02 · B — Edge Case · 🟡 Importante — ✅ Resolvido em 2026-11-11

**O mixer é escrito com valor absoluto: trocar de headset (ou qualquer outro escritor) é sobrescrito e o fim restaura um valor velho**

**Problema:** `ApplyMixer` lê um valor-base **uma vez** no início do efeito e depois escreve `base + delta` todo quadro. O jogo escreve `GunsVolume`/`MainVolume` conforme o **headset equipado** (`CurrentHeadphonesTemplate.DryVolume`, `BetterAudio.cs:1330`) e o debuff de infecção escreve o grupo World. Se o jogador trocar de headset durante o efeito, o novo valor do jogo é sobrescrito no quadro seguinte pelo `base` antigo e, no fim, o `Teardown` **restaura o `base` velho** (o critério "trocar de headset durante o efeito não gera estalo nem salto" falha). Além disso `GetFloat/SetFloat` devolvem `false` quando o parâmetro não está exposto; a spec não trata.

**Por que importa:** volume das armas preso no valor do headset anterior depois do efeito; o "Teardown" do reset também pode apagar o reverb de outro efeito (`ResetWorldMixerValues` zera o reverb).

**Sugestão:** escrita **relativa com detecção de escritor externo**: guardar `_lastWritten[param]`; a cada quadro `GetFloat(param)`; se `|atual − _lastWritten| > 0,01`, alguém escreveu (headset, tween do jogo): `base = atual` (re-baseline) e só então `SetFloat(base + delta)`. O fim restaura **o `base` mais recente** (nunca valores fixos) — `ResetWorldMixerValues()` só se o `base` não pôde ser lido. Se `GetFloat`/`SetFloat` falharem (parâmetro não exposto), registrar **um** aviso e desligar só essa camada (o resto segue).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `Drive()` com `Param{Base, LastWritten, Owned, Broken}`: re-baseline ao detectar escrita externa, restauração do base mais recente, `GetFloat/SetFloat` falho ⇒ aviso único e camada desligada. Spec técnica §1.4, §5, §8.

---

### PA-01-03 · B — Edge Case · 🟡 Importante — ✅ Resolvido em 2026-11-11

**Sem fase de liberação: ao cair a zero o `Tick` congela os valores por 1 s e o `Teardown` os corta de uma vez**

**Problema:** No stub, quando `hear ≤ 0,02 && ring ≤ 0,02` o `Tick` faz `return` (só marca ociosidade) **sem aplicar** os valores; as camadas ficam no último valor suavizado por 1 s e o `Teardown` as remove de uma vez. No desmaio (o medidor limpa as fontes e os níveis-alvo caem a zero **de repente**) o abafamento/distorção/zunido ficam travados no valor anterior por 1 s e depois "estalam". Também faltam as variáveis de estado da suavização (`_sm` não é usado).

**Por que importa:** viola "sem estalo", "encerra na hora no desmaio" e o corner case "liga/desliga em sequência".

**Sugestão:** manter o estado suavizado `_curHear`/`_curRing` e **sempre** aplicar `cur += (alvo − cur) × k` enquanto `max(_curHear, _curRing) > 0,005`; só então iniciar a contagem de 0,3 s ociosa e o `Teardown`. No desmaio o alvo cai a zero e a suavização (τ ≈ 0,15 s) leva as camadas a zero em < 0,5 s, sem corte seco.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** Estado suavizado `_curHear/_curRing` sempre aplicado; `Teardown` após 0,3 s com ambos ≤ 0,005. Spec técnica §1.4 e §5.

---

### PA-01-04 · A — Gap · 🟡 Importante — ✅ Resolvido em 2026-11-11

**Os logs e o resumo que os critérios exigem não estão especificados**

**Problema:** Os critérios pedem: fator aplicado de cada camada (e o instante em que passa de 50%), instante de fim do visual **e** do fim do zunido, fator mínimo do mundo, os dois fatores do desmaio/concussão e o produto, tentativas nativas suprimidas por efeito, valor publicado ao SFT e `fps-durante`/`fps-antes`. O stub só tem um comentário de `LogSecond` e não define o que é "um efeito de áudio" (não há início/fim explícitos: o áudio é dirigido por nível). O `fps` é medido hoje dentro do `ConcussionPrototype` (campos privados `_fpsPre`/`_lastWinFps`).

**Por que importa:** vários critérios (cauda 15 s, mínimo 65%, produto, supressão, fps) não são verificáveis sem essas linhas.

**Sugestão:** definir "efeito de áudio" = do primeiro quadro com nível > 0,02 até o `Teardown`; log `[ConcussaoAudio]` por segundo (`zunido`, `abafamento`, `distorcao`, `eco`, `mundo`, `faint`, `produto`, `publicado`) e **dois eventos únicos**: `inicio` (fatores a 50%/100% em ms) e `resumo` (duração, fim do visual, fim do zunido, fator mínimo do mundo, suprimidos, `fps-antes`/`fps-durante`). Expor `ConcussionPrototype.WindowFps` (somente leitura) para reaproveitar a medida do 030.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `inicio`, log por segundo e `resumo` definidos; "efeito de áudio" = nível > 0,02 até o `Teardown`; `ConcussionPrototype.WindowFps`. Spec técnica §1.5 e §5.

---

### PA-01-05 · B — Edge Case · 🟡 Importante — ✅ Resolvido em 2026-11-11

**Distorção e eco dependem de o filtro do ouvinte atingir fontes roteadas por mixer (não verificado), e o ouvinte pode não ser único**

**Problema:** A spec assume que `AudioDistortionFilter`/`AudioEchoFilter` no objeto do `AudioListener` processam as fontes do jogo, que saem por grupos do `AudioMixer`. Não há evidência no dump disso (o SFT assume por usar `bypassListenerEffects`, mas não prova). `FindObjectOfType<AudioListener>()` devolve **um** ouvinte; o EFT pode ter mais de um (menu/raid, câmera de modo espectador).

**Por que importa:** se o filtro não atingir as fontes do jogo, as camadas 3 e 4 ficam mudas sem erro; ou o filtro vai para um ouvinte inativo.

**Sugestão:** (a) escolher o **ouvinte habilitado** (`FindObjectsOfType<AudioListener>()` → o `enabled` e ativo) e re-resolvê-lo a cada efeito; (b) registrar no início do efeito `ouvinte=<nome> filtros=<ok>`; (c) o teste 1 verifica **ouvindo** a distorção e o eco; se não forem audíveis, o fallback aprovado é **deixar essas duas camadas desligadas por padrão** (`Distortion Intensity`/`Echo Intensity` = 0, com aviso único no log) em vez de mover os filtros para outro ponto, e o abafamento/volume/zunido (mixer e fonte própria) continuam valendo.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** Ouvinte habilitado (`FindObjectsOfType`), log `ouvinte/filtros`, fallback aprovado (distorção/eco em 0 com aviso único se não audíveis). Spec técnica §5 e §7.

---

### PA-01-06 · A — Gap · 🟢 Menor — ✅ Resolvido em 2026-11-11

**Pontos soltos entre specs: `HeadsetReduction`, variável `acoustic` no `Adopt`, `Triggers Enabled` bloqueando a tecla de teste, nomes dos parâmetros**

**Problema:** (a) A spec do 033 ainda lê `ConcussionTriggerCfg.HeadsetReduction`, enquanto o 031 move a opção para `ConcussionAudioCfg`. (b) O snippet do `_ring` no `Adopt` usa `acoustic`, variável que só existe no `Tick` do 033. (c) `on` exige `ConcussionTriggerCfg.Enabled`: com os gatilhos desligados a **tecla de teste** (que entra no medidor como fonte `Test`) ficaria muda, contra a spec funcional. (d) Os nomes dos parâmetros do mixer vêm de literais no stub; a §3 diz que vêm de `AudioMixerData` por nome de campo.

**Por que importa:** compilação/coerência entre specs e a tecla de teste.

**Sugestão:** (a) editar a spec do 033 para `ConcussionAudioCfg.HeadsetReduction`; (b) `bool acoustic = kind == EShockKind.Acoustic;` no `Adopt`; (c) `on` depende só de `ConcussionAudioCfg.Enabled` e do mestre (o `Triggers Enabled` continua mandando só na **supressão** do 033); (d) `ResolveParamNames()` lê os campos `WorldMixerVolume`, `WorldMixerLowpassFreq`, `GunsMixerVolume` de `BetterAudio.AudioMixerData` por reflexão, com os literais como fallback.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `ConcussionAudioCfg.HeadsetReduction` (033 ajustada), `acoustic` local no `Adopt`, `on` sem `Triggers Enabled`, `ResolveParamNames`. Spec técnica §3, §5; spec do 033.
