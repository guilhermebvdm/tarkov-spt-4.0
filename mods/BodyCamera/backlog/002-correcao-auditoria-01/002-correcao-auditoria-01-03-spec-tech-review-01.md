# 002 — correcao-auditoria-01 · Review Técnica 01

**Mod:** BodyCamera
**Spec técnica revisada:** [002-correcao-auditoria-01-02-spec-tech.md](002-correcao-auditoria-01-02-spec-tech.md)
**Data:** 2026-12-12

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

**Contexto consultado:**
- Memória do mod: o BodyCamera não tem `memory/sessions.md`, então não há memória prévia.
- Docs técnicos: `spt-antipatterns.md`, `spt4-vs-spt41-gclass-deobfuscation.md` e `spt41-to-spt4-mod-downgrade.md`.
- Grafo `graphify-eft`: indisponível nesta sessão (falha de conexão). A auditoria de overrides foi feita com busca de texto no decompile e no FIKA.

**Linhas conferidas e corretas:**
- Jogo: `GameWorld.cs:2111`, `ClientGameWorld.cs:219`, `ClientNetworkGameWorld.cs:61`, `BaseLocalGame-1.cs:1018`, `Player.cs:24681`, `Player.cs:28844`, `Player.cs:30404`, `Player.cs:30463`, `PhraseSpeakerClass.cs:229-232`, `FlyingBulletSoundPlayer.cs:96-111`.
- FIKA: `FikaPlayer.cs:1284`, `CoopGame.cs:718`, `CoopGame.cs:354`, `FreeCameraController.cs:478`.
- Mod: `Plugin.cs:22`, `:541`, `:455-465`, `:590`, `:1320`, `:1369-1393`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 13 · Total: 13
>
> Todos os 13 pontos aceitos pelo usuário em 2026-12-12 e aplicados na spec técnica. Pronto para `/code-mod`.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de lógica | 🔴 | Limpeza no `BaseLocalGame.Stop` reabre o vazamento que deveria fechar | ✅ Resolvido |
| PA-01-02 | C — Erro de lógica | 🟡 | `_endedWorld` guarda o `GameWorld` da raid anterior até a próxima | ✅ Resolvido |
| PA-01-03 | C — Erro de lógica | 🟡 | Filtro `details != null` não esconde o painel com carregador vazio | ✅ Resolvido |
| PA-01-04 | C — Erro de lógica | 🟡 | Rampa da vinheta de 0 a 3 perde a borda colorida | ✅ Resolvido |
| PA-01-05 | C — Erro de lógica | 🟡 | `Texture2D.blackTexture` pode escurecer a tela inteira | ✅ Resolvido |
| PA-01-06 | A — Gap | 🟡 | `Force Camera Error` não aparece no F8 sem entrada em `BodyCamMenuText.cs` | ✅ Resolvido |
| PA-01-07 | A — Gap | 🟡 | Falta o instrumento para medir o custo da lente | ✅ Resolvido |
| PA-01-08 | C — Erro de lógica | 🟢 | `is BodyPartCollider` difere do critério do jogo para placa de blindagem | ✅ Resolvido |
| PA-01-09 | A — Gap | 🟢 | O TODO do `PlayerCameraController` já tem resposta | ✅ Resolvido |
| PA-01-10 | B — Edge case | 🟢 | Respiração silenciada ainda ocupa a fala do personagem | ✅ Resolvido |
| PA-01-11 | C — Erro de lógica | 🟢 | Erro forçado antes da restauração faz a câmera derivar | ✅ Resolvido |
| PA-01-12 | C — Erro de lógica | 🟢 | Restauração final no Postfix devolve a posição do quadro anterior | ✅ Resolvido |
| PA-01-13 | A — Gap | 🟢 | Espaço de cor da rampa e da sujeira não definido | ✅ Resolvido |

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

### PA-01-01 · C — Erro de lógica · 🔴 Bloqueador

**Limpeza no `BaseLocalGame.Stop` reabre o vazamento que deveria fechar**

**Problema:** a spec chama `RaidTeardown` no Prefix de `BaseLocalGame.Stop` (§5.1). A rotina só roda uma vez por `GameWorld`. Mas `Stop` não encerra a raid na hora:
- ele inicia um escurecimento de tela de 1 s (`BaseLocalGame-1.cs:1038`, `StartBlackScreenShow(1f, 1f, …)`) e aceita um atraso em `delay` (`:1018`);
- durante esse tempo, `PlayerCameraController.LateUpdate` continua rodando;
- `Plugin.Running` continua verdadeiro, porque só olha `Enabled && InRaid` (`Plugin.cs:749`).

Com isso, o Postfix da câmera chama `GetState` (`Plugin.cs:1400`), que cria de novo a entrada em `States`, já esvaziado pela limpeza, e reativa o BodyCam. Quando o `GameWorld.OnDestroy` chega, a idempotência pula a segunda limpeza. A entrada recriada fica presa até a raid seguinte, que é exatamente o defeito `AUD-01-03`.

Há um efeito extra: `BaseLocalGame<T>` é genérico e `HideoutGame : BaseLocalGame<HideoutPlayerOwner>` (`HideoutGame.cs:12`). O Harmony aplica o patch no código compartilhado entre os tipos genéricos de referência, então o Prefix também roda ao sair do hideout.

**Por que importa:** o critério "entre raids" da spec funcional (0 sons tocando, nenhuma referência presa) falha em toda raid solo encerrada por `Stop`, que cobre extração, morte e MIA.

**Sugestão:**
- Remover `BodyCamGameStopPatch` da spec (§2, §5.1, §6, checklist C1). Isso também elimina o TODO do tipo genérico.
- A limpeza fica em dois pontos:
  - Postfix de `GameWorld.OnDestroy`, depois do qual não há mais `LateUpdate` daquele jogador;
  - transição de `Plugin.InRaid` para falso (`Plugin.cs:646`).
- Os dois rodam a limpeza inteira sempre, porque ela é barata. A idempotência fica só para a linha de diagnóstico não sair duas vezes.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Status:** ✅ Resolvido em 2026-12-12.

**Resolução:** aplicado na spec técnica — §1 (C), §2, §5.1, §6, §8 (C1) e §9 (check 1): sem patch em `BaseLocalGame.Stop`; limpeza inteira em `GameWorld.OnDestroy` e na transição de `InRaid`.

---

### PA-01-02 · C — Erro de lógica · 🟡 Importante

**`_endedWorld` guarda o `GameWorld` da raid anterior até a próxima**

**Problema:** o stub guarda a referência ao `GameWorld` em `private static GameWorld _endedWorld` (§5.1) e só a solta em `OnRaidStart`. Um `GameWorld` destruído pela Unity continua existindo como objeto C# enquanto alguém o referencia, e ele aponta para jogadores, bots e o resto da raid.

**Por que importa:** o mod passa a segurar a raid inteira no menu entre uma raid e outra. É o tipo de retenção que a limpeza existe para remover, e a linha de diagnóstico não detecta isso.

**Sugestão:** guardar `world.GetInstanceID()` num `int` (com `0` para "nenhum") no lugar da referência. Com o PA-01-01 aceito, esse número só serve para não repetir a linha de diagnóstico.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Status:** ✅ Resolvido em 2026-12-12.

**Resolução:** aplicado na spec técnica — §5.1 e §9 (check 5): `_loggedWorldId` (número da instância) no lugar da referência ao `GameWorld`.

---

### PA-01-03 · C — Erro de lógica · 🟡 Importante

**Filtro `details != null` não esconde o painel com carregador vazio**

**Problema:** a spec (§2, linha do `AmmoCountPanel`) passa a esconder o painel do jogo só quando `details != null`. Mas a checagem de munição do jogo envia `details = null` quando o carregador está vazio:
- `Player.cs:5770` envia o nome da munição só se houver cartucho (`(ammoItemClass != null) ? … : null`);
- esse valor chega a `AmmoCountPanel.Show` por `GamePlayerOwner.method_8` (`GamePlayerOwner.cs:520-522`) e `BattleUIScreen.ShowAmmoDetails` (`BattleUIScreen-2.cs:335-344`).

**Por que importa:** ao checar um carregador vazio com o BodyCam ligado, o painel do jogo aparece por cima do contador do BodyCam. É o critério "contador de munição" da spec funcional.

**Sugestão:** marcar a origem com uma flag em vez de olhar o texto:
- Prefix em `EftBattleUIScreen.GClass3865.ShowAmmoDetails` (`EFT.UI/EftBattleUIScreen.cs:91`; classe não genérica, aberta em `:14`) liga `BodyCamMagCheck.FromAmmoCheck = true`.
- O Postfix desliga a flag, num `finally` lógico.
- O Prefix de `AmmoCountPanel.Show` esconde só com a flag ligada e `HideTarkovPanel` verdadeiro.
- `ShowFireMode` e `ShowAmmoCountZeroingPanel` (`BattleUIScreen-2.cs:317-332`) nunca passam pela flag.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Status:** ✅ Resolvido em 2026-12-12.

**Resolução:** aplicado na spec técnica — §1 (B), §2, §4, §5.5b, §6 e §8 (B5): `BodyCamAmmoCheckMarkPatch` em `EftBattleUIScreen.GClass3865.ShowAmmoDetails` liga `FromAmmoCheck`.

---

### PA-01-04 · C — Erro de lógica · 🟡 Importante

**Rampa da vinheta de 0 a 3 perde a borda colorida**

**Problema:** o §5.8 manda amostrar a rampa de 256 pixels de `rMin` até `rMax = 3,0`. A borda colorida da vinheta, porém, ocupa só de `R − 0,065·edge` até `R + 0,030·edge`, uma faixa de 0,095 (`BodyCamLens.cs:40-45`, `RimStart` e `RimOffset`). O código atual gasta 40 anéis nessa faixa (`FineRings`, `:849`) e um único trecho dela até 3,0 (`:959-960`). Numa rampa linear de 0 a 3, a faixa colorida ficaria com cerca de 12 pixels.

**Por que importa:** a borda colorida fica serrilhada ou com faixas visíveis, e a comparação visual lado a lado da spec funcional reprova.

**Sugestão:**
- A rampa cobre só de `x[0]` até `x[n−1]`, com 256 pixels nessa faixa.
- O shader faz à parte o trecho final: interpola linearmente da última cor da rampa até preto entre `x[n−1]` e 3,0, como o anel extra de hoje.
- Documentar os dois parâmetros (`_VigRange.xy` para a rampa, `_VigRange.z` = 3,0) no §5.7.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Status:** ✅ Resolvido em 2026-12-12.

**Resolução:** aplicado na spec técnica — §5.7 (`_VigRange`) e §5.8 (linha Vinheta): rampa só de `x[0]` a `x[n−1]`, trecho final até 3,0 no shader.

---

### PA-01-05 · C — Erro de lógica · 🟡 Importante

**`Texture2D.blackTexture` pode escurecer a tela inteira**

**Problema:** o §5.7 usa `Texture2D.blackTexture` quando não há sobreposição ou menu no quadro, e o shader mistura com `lerp(cor, o.rgb, o.a)`. Se o alfa dessa textura embutida da Unity for 1, a mistura pinta a tela de preto. Não conferi o alfa dela no Unity 2022.3, e nenhum mod do repositório a usa (busca vazia em `BodyCamera` e no ICM).

**Por que importa:** num quadro sem sobreposição, a imagem pode ficar preta, ou a correção depende de um detalhe da Unity que pode mudar.

**Sugestão:** passar um liga/desliga explícito, `_OverlayOn` e `_MenuOn` como `float` 0/1. O shader só amostra e mistura quando o valor é 1. A textura nula pode continuar `Texture2D.blackTexture`, porque nunca entra na conta.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Status:** ✅ Resolvido em 2026-12-12.

**Resolução:** aplicado na spec técnica — §5.7 e §5.8: `_OverlayOn` (em `_OverlayParams.z`) e `_MenuOn`.

---

### PA-01-06 · A — Gap · 🟡 Importante

**`Force Camera Error` não aparece no F8 sem entrada em `BodyCamMenuText.cs`**

**Problema:** o menu F8 do BodyCam monta cada seção a partir de uma lista escrita à mão de nomes de opção. A da seção Debug é `{ "", "", "Debug Logging", "Lens Flip Picture", "Lens Flip Overlay" }` (`BodyCamMenuText.cs:70-71`). A spec cria a opção só no BepInEx (§3) e não lista essa linha no §4.

**Por que importa:** a spec funcional pede a chave no F8, mas ela só apareceria no F12.

**Sugestão:**
- Acrescentar `"Force Camera Error"` ao fim da lista em `BodyCamMenuText.cs:71`.
- Incluir essa linha no §4 e no checklist D4.
- Registrar a opção com o mesmo `ConfigMigration.Bind` das vizinhas (`BodyCamLens.cs:166-168`: seção `Plugin.SecDebug`, legado `"9. Debug"`).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Status:** ✅ Resolvido em 2026-12-12.

**Resolução:** aplicado na spec técnica — §3, §4 e §8 (D4): `ConfigMigration.Bind` e entrada em `BodyCamMenuText.cs:71`.

---

### PA-01-07 · A — Gap · 🟡 Importante

**Falta o instrumento para medir o custo da lente**

**Problema:** o critério da spec funcional (`01-spec.md:102`) pede o tempo médio de quadro por 30 s em três situações: lente antes, lente depois e lente desligada. A spec técnica não diz com que instrumento medir. A versão "antes" é o 1.1.0, que não tem medição própria.

**Por que importa:** sem o mesmo método nas três medidas, o ganho não pode ser comparado, e o critério fica sem como passar.

**Sugestão:**
- Com "Debug Logging" ligado, o `BodyCamLens` grava uma linha a cada 30 s com:
  - a média de `Time.unscaledDeltaTime` em ms;
  - o tempo de CPU de `OnEndOfFrame` em ms, medido com `Stopwatch`.
- Para a medida "antes", usar o mesmo contador num overlay externo, por exemplo o do próprio EFT ou o do driver, e registrar qual foi usado no `05-asbuild`.
- Acrescentar a linha como item novo no bloco G do checklist.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Status:** ✅ Resolvido em 2026-12-12.

**Resolução:** aplicado na spec técnica — §4, §5.7 e §8 (G4): linha a cada 30 s com Debug Logging; contador externo para a medida "antes".

---

### PA-01-08 · C — Erro de lógica · 🟢 Menor

**`is BodyPartCollider` difere do critério do jogo para placa de blindagem**

**Problema:** o stub do §5.4 usa `__0.HittedBallisticCollider is BodyPartCollider`. O jogo compara o tipo exato: `hittedBallisticCollider.GetType() == typeof(BodyPartCollider)` (`FlyingBulletSoundPlayer.cs:103`). `ArmorPlateCollider` herda de `BodyPartCollider` (`ArmorPlateCollider.cs:1`).

**Por que importa:** quando a bala acerta uma placa de blindagem perto do jogador, o jogo toca o som de bala passando e o BodyCam não reage. É uma diferença pequena, mas foge do objetivo "mesmo critério do som".

**Sugestão:** copiar a comparação exata do jogo no stub.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Status:** ✅ Resolvido em 2026-12-12.

**Resolução:** aplicado na spec técnica — §5.4 e §8 (B2): `GetType() == typeof(BodyPartCollider)`.

---

### PA-01-09 · A — Gap · 🟢 Menor

**O TODO do `PlayerCameraController` já tem resposta**

**Problema:** o §5.2 deixa "TODO confirmar o membro que aponta para o `Player`". O jogo tem a propriedade pública `PlayerCameraController.Player`, que retorna `player_0` (`EFT.CameraControl/PlayerCameraController.cs:73-78`).

**Por que importa:** um TODO aberto sem necessidade empurra uma busca para o `/code-mod`.

**Sugestão:** trocar o TODO por `__instance.Player` com `// ref: EFT.CameraControl/PlayerCameraController.cs:73`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Status:** ✅ Resolvido em 2026-12-12.

**Resolução:** aplicado na spec técnica — §5.2: `__instance.Player` com `// ref: EFT.CameraControl/PlayerCameraController.cs:73`; TODO removido.

---

### PA-01-10 · B — Edge case · 🟢 Menor

**Respiração silenciada ainda ocupa a fala do personagem**

**Problema:** no 1.1.0, o `Play` da respiração era pulado. Com a troca para `Player.OnPhraseTold` (§5.4), `Play` roda inteiro:
- marca `Speaking = true` e `ReleaseTime` pela duração do clipe (`PhraseSpeakerClass.cs:229-230`);
- enquanto isso, frases de importância igual ou menor são descartadas (`:207`, `Busy && importance <= Int_0`).

Esse é o comportamento do jogo sem mod, mas muda em relação ao 1.1.0 com o BodyCam ligado.

**Por que importa:** uma fala de voz de importância baixa (tecla de comando de voz, por exemplo) pode ser descartada durante a respiração silenciada. Não verifiquei a importância do `OnBreath` contra a das outras falas.

**Sugestão:** registrar no §7 como mudança esperada, igual ao jogo sem mod, e incluir no teste em jogo: usar o comando de voz logo após correr até ofegar, com o BodyCam ligado.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Status:** ✅ Resolvido em 2026-12-12.

**Resolução:** aplicado na spec técnica — §5.4 (nota), §7 e §8 (B4): mudança registrada e teste do comando de voz.

---

### PA-01-11 · C — Erro de lógica · 🟢 Menor

**Erro forçado antes da restauração faz a câmera derivar**

**Problema:** no §5.2, o `throw` do `Force Camera Error` fica antes da restauração do Prefix (`Plugin.cs:1385-1386`). Sem a restauração, o Postfix grava como "posição do jogo" uma posição que já tem o deslocamento do BodyCam (`Plugin.cs:1537`). O deslocamento passa a somar a cada quadro.

**Por que importa:** o teste do limitador de log fica misturado com uma câmera que vai embora. O usuário pode achar que a correção quebrou a câmera.

**Sugestão:** pôr o `throw` depois da restauração, no fim do `try` do Prefix. O teste continua passando pelo `catch` e pelo limitador, e a câmera fica estável.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Status:** ✅ Resolvido em 2026-12-12.

**Resolução:** aplicado na spec técnica — §5.2 e §8 (B1): `throw` depois da restauração.

---

### PA-01-12 · C — Erro de lógica · 🟢 Menor

**Restauração final no Postfix devolve a posição do quadro anterior**

**Problema:** o §5.2 manda restaurar `LastTarkovPosition`/`LastTarkovRotation` no Postfix, na transição de ativo para inativo. O Postfix roda depois de o jogo gravar a posição deste quadro na câmera, e `LastTarkovPosition` é a do quadro anterior (gravada em `Plugin.cs:1537`).

**Por que importa:** a restauração substitui a posição correta deste quadro pela do quadro anterior, um quadro de atraso. Em movimento rápido, isso dá um pequeno salto ao desligar.

**Sugestão:** na transição para inativo, o Postfix não mexe na câmera, porque o jogo já gravou a posição certa. A restauração final vai para o Prefix do mesmo quadro: se `state.Active` e o gate agora reprova, restaurar e só então sair. Ajustar o texto do §5.2 e do F3.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Status:** ✅ Resolvido em 2026-12-12.

**Resolução:** aplicado na spec técnica — §5.2, §6 e §8 (B1, F3): restauração final no Prefix; Postfix não mexe na câmera na transição.

---

### PA-01-13 · A — Gap · 🟢 Menor

**Espaço de cor da rampa e da sujeira não definido**

**Problema:** hoje, a cor da vinheta entra como cor de vértice (`GL.Color`, `BodyCamLens.cs:1003`), e a sujeira como textura `Alpha8` (`:784`). Nenhuma das duas passa por conversão de cor. Na lente nova, as duas viram texturas RGBA (§5.7). Se forem criadas como sRGB, a placa de vídeo converte os valores na leitura, e a cor muda. Não verifiquei se o EFT usa espaço de cor linear.

**Por que importa:** a vinheta e a sujeira podem ficar mais claras ou mais escuras que hoje, e a comparação visual reprova.

**Sugestão:** criar `_vigRamp` e `_dirtRgb` com `new Texture2D(w, h, TextureFormat.RGBA32, false, linear: true)`, para ler o valor cru como hoje. Incluir a comparação visual da vinheta e da sujeira como passo do checklist A4.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Status:** ✅ Resolvido em 2026-12-12.

**Resolução:** aplicado na spec técnica — §5.7, §7 e §8 (A4): texturas com `linear: true`; comparação visual da vinheta e da sujeira no A4.

---

## Conformidade (§9 da spec)

| # | Check | Veredito da review |
|---|---|---|
| 1 | Lifecycle de raid (AP-01) | ❌ evidência contestada: o `Stop` sem saída imediata reabre o vazamento (PA-01-01) |
| 2 | MainPlayer/FIKA (AP-02) | ✅ conferido: `CoopGame.cs:354` cria `PlayerCameraController` só para o jogador local |
| 3 | Overrides (AP-03) | ✅ conferido por busca de texto; grafo indisponível |
| 4 | API canônica (AP-04) | ✅ `Player.OnPhraseTold` só chama `method_33`, que é `PlaySpeechFromTime` (`Player.cs:27507-27510`) |
| 5 | Estado entre raids | ⚠️ depende de PA-01-01 e PA-01-02 |
| 6 | ConfigEntry (AP-05) | ⚠️ falta a entrada no F8 (PA-01-06) |
| 7 | Reentrada (AP-07) | ✅ |
| 8 | Caches (AP-08) | ✅ |
| 9 | Alvo no dump (AP-09) | ✅ todas as linhas do §2 batem |
| 10 | Skill EFT (AP-10) | N/A aceito |
| 11 | Pacote FIKA (AP-11) | N/A aceito: usa o `PhrasePacket` do FIKA |

> **2026-12-12, após aplicar os 13 pontos:** os checks 1, 5 e 6 passam a ✅ na spec técnica (PA-01-01, PA-01-02 e PA-01-06 resolvidos).
