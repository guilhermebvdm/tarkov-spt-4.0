# Conferência da Auditoria Técnica 04 — `TRL-SpeakFromTarkov` (`modded-V4/`, v1.12.4)

> **Data:** 2026-12-08<br>
> **Status:** 🟡 Em revisão<br>
> **Responsáveis:** Claude (conferência), Antigravity (auditoria original), Guilherme (decisão)<br>
> **Referências:** [relatorio-auditoria-codigo-04.md](./relatorio-auditoria-codigo-04.md)<br>

---

## 0. Para quem é este documento e como ler

- **Antigravity** escreveu o [relatório da Auditoria 04](./relatorio-auditoria-codigo-04.md) (achados `AUD-04-01` a `AUD-04-15`) e as specs `023` a `029` em [`backlog/`](../backlog/mod-backlog.md).
- **Claude** conferiu cada achado no código atual do `modded-V4/` (v1.12.4) e registra aqui o que confirmou, o que corrigiu e o que descarta.
- **Guilherme** decide os pontos marcados como **Decisão D1 a D3** (seção 3). Nenhuma spec deve ser reescrita nem código alterado nesses pontos antes da decisão.

**Limite desta conferência:** foi só leitura de código. Nada foi compilado, executado nem testado em raid. Onde uma afirmação depende de comportamento em execução, está marcada como **não verificado** ou **inferido**, com o motivo.

**Como cada achado está escrito (seção 5):**

| Campo | Conteúdo |
|---|---|
| **O relatório 04 diz** | Resumo fiel do que o Antigravity escreveu |
| **O que foi conferido** | Arquivo, linha e o que o código faz de fato |
| **Veredito** | Uma das categorias da seção 2 |
| **Correção recomendada** | O que fazer, em nível de código, quando muda em relação à spec |
| **Teste / critério de aceite** | Como provar a correção em jogo |
| **Impacto na spec** | Qual spec muda e como |

Os subitens de um mesmo achado recebem sufixo numérico na ordem em que aparecem no relatório 04 (ex.: `AUD-04-11.1` é a proposta (1) da linha `AUD-04-11` da tabela da seção 5 do relatório 04). Achados que **não estavam** no relatório 04 recebem o prefixo `CONF-04-`.

---

## 1. Resumo

| ID | Tema | Veredito | Ação |
|---|---|---|---|
| `AUD-04-01` | Rádio (Canal 3) e mortos (Canal 2) calculam distância até `(0,0,0)` | ✅ Confirmado (grave) | Fazer já, junto com `AUD-04-11.1` |
| `AUD-04-02` | Volume do Mixer só é salvo ao fechar o jogo | 🟡 Rebaixado | Fazer já (1 linha + 1 chamada) |
| `AUD-04-15` | Trocar latência do RNNoise reabre o mic com nome cortado | ✅ Confirmado, solução melhor | Fazer já, com solução diferente da spec |
| `CONF-04-01` | Trocar mic ou latência no F12 abre o mic no menu sem canal | 🆕 Novo achado | Fazer já, junto com `AUD-04-15` |
| `AUD-04-04` | Microfone continua aberto no menu depois da raid | ✅ Confirmado | Fazer já |
| `AUD-04-05.1` | Fechar `Alt + P` no fim da raid | ✅ Confirmado | Fazer já |
| `AUD-04-05.2` | Contador `_activeObservedCount` preso | 🟡 Rebaixado (🔶 hipótese) | Fazer já, versão de 1 linha |
| `AUD-04-05.3` | `BotVoiceBridge.Reset()` no fim da raid | ❌ Falso positivo prático | Descartar |
| `AUD-04-03.1` | `micClip = null` em `StopCapture()` | 🟡 Rebaixado | Só junto com `AUD-04-07` |
| `AUD-04-03.2` | `MenuVoipHUD` sem `OnDestroy` para 7 texturas | ❌ Falso positivo prático | Descartar (higiene opcional) |
| `AUD-04-03.3` | `LoadPNG` não destrói textura se falhar | ❌ Falso positivo prático | Descartar (higiene opcional) |
| `AUD-04-03.4` | `new HttpClient()` a cada anúncio de canal | ✅ Confirmado, solução melhor | Usar o cliente HTTP do SPT |
| `AUD-04-06` | `VoiceCalibrationHUD` e camada IMGUI do Mixer mortas | ✅ Confirmado (ganho de manutenção) | Limpeza, coordenada com `AUD-04-02` |
| `AUD-04-07` | `_audioSource` inativo e laço de `ClipCount` | ✅ Confirmado (ganho mínimo) | Limpeza |
| `AUD-04-08` | Campos sem consumidor | ✅ Confirmado, com reclassificação | Limpeza, exceto o que vai para `D1` |
| `AUD-04-09` | Campos e corrotina sem efeito | ✅ Confirmado, com reclassificação | Limpeza, exceto o que vai para `D1` |
| `CONF-04-02` | 4 configurações do F12 sem efeito nenhum | 🆕 Reclassificação de `AUD-04-08/09` | **Decisão D1** |
| `AUD-04-10.1` | Leitura de 48.000 floats por frame no microfone | ✅ Confirmado | Otimização, com teste |
| `AUD-04-10.2` | `new NoiseGateConfig` por frame | 🟡 Rebaixado (ganho desprezível) | Opcional |
| `AUD-04-11.1` | `transform.position` lido na thread de áudio | ✅ Confirmado | Fazer já, junto com `AUD-04-01` |
| `AUD-04-11.2` | Constantes do DSP de rádio dentro do laço | 🟡 Rebaixado (ganho pequeno) | Opcional |
| `AUD-04-11.3` | RMS de saída calculado em todos os alto-falantes | 🟡 Rebaixado (ganho pequeno) | Opcional |
| `AUD-04-11.4` | `Camera.main` 2x e `RefreshRadioDspConfig()` por frame | ❌ Descartar | Descartar |
| `AUD-04-12.1` | Busca dupla do `senderPlayer` no Canal 0 | 🟡 Rebaixado (ganho pequeno) | Opcional |
| `AUD-04-12.2` | String `"{id}_radio"` alocada por pacote | ✅ Confirmado | Otimização, com 2 cuidados |
| `AUD-04-12.3` | Configurar speaker só na criação | ❌ **Errado** | Descartar: quebra o volume do rádio |
| `AUD-04-12.4` | LINQ em `OnReceiveRadioState` | 🟡 Rebaixado (pacote raro) | Opcional |
| `AUD-04-13.1` | Dicionário estático de `ObservedRadioHandController` | ❌ Descartar | Descartar: risco de vazamento |
| `AUD-04-13.2` | Retorno cedo no `WalkieTalkieHandController.Update` | ❌ Descartar como escrito | Só se retornar após chegar ao alvo |
| `AUD-04-13.3` | `FindObjectsOfType<MonoBehaviour>()` no `InRaidVoipHUD` | ✅ Confirmado, solução melhor | Otimização |
| `AUD-04-14.1` | Passar RMS do `AudioFilter` ao `VoipProcessor` | ❌ Descartar | Descartar: ganho zero |
| `AUD-04-14.2` | `GetType().Name.IndexOf("Hideout")` por frame | ✅ Confirmado, solução melhor | Otimização |
| `CONF-04-03` | Mixer "só quem está na raid" deixa gente de fora | 🆕 Lacuna na spec 024 | **Decisão D2** |

---

## 2. Termos criados nesta conferência

**Confirmado**: o código faz o que o relatório 04 diz e a correção vale a pena.<br>
**Rebaixado**: o achado é real, mas a gravidade ou o ganho é menor do que o relatório 04 atribuiu.<br>
**Falso positivo prático**: o código é como o relatório 04 descreve, mas o efeito não acontece no jogo ou é desprezível.<br>
**Errado**: a correção proposta quebraria um comportamento que hoje funciona.<br>
**Descartar**: não implementar; o custo ou o risco supera o ganho.<br>
**Não verificado**: depende de comportamento em execução que esta conferência não observou.<br>
**Inferido**: concluído pela leitura de código de terceiros (EFT, Unity), sem execução.<br>
**Grupos A a E**: a reorganização das specs proposta na seção 7.

---

## 3. Decisões pendentes do Guilherme

### D1 — Configurações do F12 que não fazem nada (`CONF-04-02`)

Quatro entradas aparecem no F12 e o mod não usa o valor delas em lugar nenhum:

| Entrada no F12 | Onde é declarada | Por que não tem efeito |
|---|---|---|
| `RNNoise VAD Threshold` (padrão `0.35`) | [VOIPPlugin.cs:318](../modded-V4/VOIPPlugin.cs#L318) | Vai para `NoiseGateConfig.RNNoiseVADThreshold` ([MicrophoneCapturer.cs:244](../modded-V4/Audio/MicrophoneCapturer.cs#L244)), campo que o `AudioFilter` nunca lê. O corte de voz usa `0.20f` fixo no código ([AudioFilter.cs:248](../modded-V4/Audio/AudioFilter.cs#L248)). |
| `RNNoise Hold Time (ms)` | [VOIPPlugin.cs:321](../modded-V4/VOIPPlugin.cs#L321) | Vai para `NoiseGateConfig.RNNoiseGateHold`, nunca lido. |
| `Debug Logs` | [VOIPPlugin.cs:498](../modded-V4/VOIPPlugin.cs#L498) | Nenhuma leitura de `EnableDebugLogs.Value` no projeto. |
| `Max Audio Level Ceiling` | [VOIPPlugin.cs:329](../modded-V4/VOIPPlugin.cs#L329) | Nenhuma leitura de `MaxAudioLevel.Value` no projeto. |

O relatório 04 lista essas quatro como "código morto" (`AUD-04-08`, `AUD-04-09`) e a spec 026 manda removê-las com o critério "nenhuma alteração de comportamento visível". Esse critério é falso para elas: remover tira as entradas do F12.

**Opções:**
- **(a) Remover do F12** — recomendado. O comportamento de áudio atual, que funciona, não muda. As linhas antigas ficam no `.cfg` dos jogadores sem efeito (o BepInEx ignora entradas órfãs).
- **(b) Ligar as configurações ao código.** Risco: o valor salvo no `.cfg` é `0.35`, e o código usa `0.20` hoje; ligar muda quanto o microfone corta a voz para quem já tem o mod instalado.

### D2 — Quem aparece no Mixer (`CONF-04-03`, spec 024 item 2)

A spec 024 pede "apenas os jogadores remotos que estão na raid atual". O código atual monta a lista com `AllAlivePlayersList` ([SftSettingsModalView.cs:542-553](../modded-V4/UI/SftSettingsModalView.cs#L542-L553)) e acrescenta o histórico salvo ([SftSettingsModalView.cs:557](../modded-V4/UI/SftSettingsModalView.cs#L557)). Tirar o histórico, como a spec pede, deixa duas lacunas:

1. **No menu não existe raid.** A lista fica vazia e não dá para ajustar o volume de quem está no canal de voz do menu.
2. **`AllAlivePlayersList` só tem vivos.** Um amigo morto que fala no Canal 2 (chat de mortos) some da lista e não pode ser ajustado nem silenciado.

**Recomendado:** na raid, jogadores humanos registrados (`GameWorld.RegisteredPlayers` sem `IsAI`, que inclui mortos); no menu, os membros do canal conectado (`MenuVoipHUD`). O histórico continua salvo no JSON, como a spec já diz.

### D3 — Reorganizar as specs 023 a 029

Proposta na seção 7: reagrupar por natureza (bugs, UX, limpeza, otimizações, descartados) em vez do agrupamento atual, que mistura correção de bug com micro-otimização (ex.: a spec 029 tem o bug `AUD-04-15` junto com caches).

---

## 4. Pré-requisito antes de qualquer código

O código v1.12.4 do `modded-V4/` **não está commitado**. O último commit do mod é o v1.7.0 (`dfedbff0`). O relatório 04 e esta conferência leem o estado não commitado. Antes de implementar qualquer spec, commitar o estado atual, para que cada correção tenha um ponto de retorno.

---

## 5. Detalhe por achado

### 5.1 Bugs

#### `AUD-04-01` — Rádio e chat de mortos calculam distância até `(0,0,0)` ✅ Confirmado (grave)

**O relatório 04 diz:** `SetEmergency2DMode(true)` põe o `AudioSource` em 2D, mas `OnAudioFilterRead` continua aplicando atenuação por distância e panning porque testa só `currentSpatialBlend > 0f`. Os alto-falantes de rádio e de mortos ficam em `Vector3.zero`, então longe do centro do mapa o som some.

**O que foi conferido:**
- `RemoteSpeaker` é o componente que toca a voz de cada jogador remoto. Todos são criados por `SftNetwork.CreateRemoteSpeaker` com `speaker.Initialize(sampleRate, frameSize)`, **sem** o terceiro parâmetro ([SftNetwork.cs:785](../modded-V4/Network/SftNetwork.cs#L785)). O padrão é `spatialBlend = 1f` ([RemoteSpeaker.cs:155](../modded-V4/Audio/RemoteSpeaker.cs#L155)), então `currentSpatialBlend` fica `1f` em todos.
- `SetEmergency2DMode(true)` muda só o `AudioSource` (`spatialBlend = 0`, `spatialize = false`) e não muda `currentSpatialBlend` ([RemoteSpeaker.cs:293-303](../modded-V4/Audio/RemoteSpeaker.cs#L293-L303)).
- `OnAudioFilterRead`, a rotina que monta cada bloco de som que sai do alto-falante, decide atenuação, abafamento do ar e panning com `currentSpatialBlend > 0f` ([RemoteSpeaker.cs:479](../modded-V4/Audio/RemoteSpeaker.cs#L479), [481](../modded-V4/Audio/RemoteSpeaker.cs#L481), [530](../modded-V4/Audio/RemoteSpeaker.cs#L530)). Não consulta `isEmergency2DMode`.
- A posição do alto-falante de rádio (Canal 3) e de mortos (Canal 2) é `(0,0,0)`: o `GameObject` novo nasce na origem e, se tiver pai, é desancorado e posto em `Vector3.zero` ([SftNetwork.cs:706-710](../modded-V4/Network/SftNetwork.cs#L706-L710), [724-728](../modded-V4/Network/SftNetwork.cs#L724-L728)).
- Resultado: com o ouvinte a uma distância maior que `currentDistanceTarget` da origem, `distanceAttenuation = 0` ([RemoteSpeaker.cs:494-498](../modded-V4/Audio/RemoteSpeaker.cs#L494-L498)) e o som fica mudo. Abaixo disso, o volume varia com a distância até a origem e o som puxa para o lado em que a origem está.
- **Por que os testes não pegaram:** o teste solo usa o eco local (`echoSpeaker`), criado com `Initialize(sampleRate, frameSize, 0f)` ([VoipController.cs:92](../modded-V4/Core/VoipController.cs#L92)). Ele tem `currentSpatialBlend = 0` e não tem o defeito. Só um segundo jogador real revela o problema.
- **Também afeta o menu (não verificado em execução):** os alto-falantes do canal de voz do menu são criados pelo mesmo caminho e recebem `SetEmergency2DMode(true)` ([SftNetwork.cs:766](../modded-V4/Network/SftNetwork.cs#L766)). Se a câmera do menu estiver longe da origem, o canal do menu também fica mudo ou atenuado. Depende da posição da câmera do menu, que não foi conferida.

**Correção recomendada:** a da spec 023 está certa, com três detalhes.
1. Em `OnAudioFilterRead`, calcular uma vez `bool is3D = !isEmergency2DMode && currentSpatialBlend > 0f;` e usar `is3D` nas três decisões (linhas 479, 481 e 530).
2. Declarar `isEmergency2DMode` como `volatile` ([RemoteSpeaker.cs:291](../modded-V4/Audio/RemoteSpeaker.cs#L291)), porque é escrito na thread principal e lido na thread de áudio.
3. Fazer na mesma alteração o `AUD-04-11.1` (seção 5.4): é a mesma função e o mesmo teste em jogo.

**Teste / critério de aceite:**
- Com **dois jogadores reais** (o eco local não serve), ouvinte a mais de 100 m do centro do mapa (ex.: Woods, Shoreline): o rádio R-12 chega em volume constante, sem puxar para um lado.
- Jogador morto ouve o Canal 2 de outro morto em qualquer ponto do mapa.
- Canal de voz do menu com dois jogadores: volume normal.
- Canal 0 (proximidade) continua atenuando com a distância e com panning esquerda/direita.

**Impacto na spec:** spec 023 ganha o critério do canal de menu, a exigência de teste com dois jogadores e o `AUD-04-11.1`.

---

#### `AUD-04-02` — Volume do Mixer só é salvo ao fechar o jogo 🟡 Rebaixado

**O relatório 04 diz (🔴):** `SetPlayerVolume` marca `_saveDirty`, mas o salvamento periódico só roda com `IsOpen == true`, e a janela antiga nunca abre; o JSON só é salvo no `OnDestroy` / `OnApplicationQuit`.

**O que foi conferido:**
- O painel `Alt + P` (`SftSettingsModalView`) chama `PlayerVolumeMixerHUD.SetPlayerVolume` ([SftSettingsModalView.cs:619](../modded-V4/UI/SftSettingsModalView.cs#L619)). `PlayerVolumeMixerHUD` guarda e salva os volumes por jogador.
- O salvamento periódico está dentro de `if (IsOpen)` ([PlayerVolumeMixerHUD.cs:319](../modded-V4/UI/PlayerVolumeMixerHUD.cs#L319), [334-337](../modded-V4/UI/PlayerVolumeMixerHUD.cs#L334-L337)). Nenhum código chama `Open()`/`Toggle()` dessa janela: as teclas abrem o `SftSettingsModalView` ([VoipController.cs:425](../modded-V4/Core/VoipController.cs#L425), [430](../modded-V4/Core/VoipController.cs#L430)).
- **Por que rebaixado:** o salvamento acontece ao fechar o jogo normalmente (`OnDestroy` e `OnApplicationQuit`, [PlayerVolumeMixerHUD.cs:100](../modded-V4/UI/PlayerVolumeMixerHUD.cs#L100), [113](../modded-V4/UI/PlayerVolumeMixerHUD.cs#L113)). O volume só se perde se o jogo cair ou for fechado à força. O mute já salva na hora (`SetPlayerMuted`, [PlayerVolumeMixerHUD.cs:160](../modded-V4/UI/PlayerVolumeMixerHUD.cs#L160)).

**Correção recomendada:**
1. Mover o bloco de [PlayerVolumeMixerHUD.cs:334-337](../modded-V4/UI/PlayerVolumeMixerHUD.cs#L334-L337) para fora do `if (IsOpen)`.
2. Tornar `FlushPendingSave()` acessível (`internal static`) e chamá-lo no `OnDestroy` do `SftSettingsModalView` ([SftSettingsModalView.cs:188](../modded-V4/UI/SftSettingsModalView.cs#L188)).

**Coordenação com `AUD-04-06`:** se a spec 026 (extrair `PlayerVolumeStore`) for feita na mesma rodada, as duas mexem no mesmo arquivo; fazer juntas. Se a 026 ficar para depois, fazer agora só as duas linhas acima.

**Teste:** abrir `Alt + P`, mover um slider, esperar 2 s, matar o processo do jogo pelo Gerenciador de Tarefas, reabrir: o volume continua salvo.

**Impacto na spec:** spec 024 item 1 fica como está; muda só a gravidade (🔴 → 🟡).

---

#### `AUD-04-15` — Trocar a latência do RNNoise reabre o microfone com nome cortado ✅ Confirmado, solução melhor

**O relatório 04 diz:** `RNNoiseLatency.SettingChanged` passa `MicrophoneDevice.Value` (nome de exibição cortado em 40 caracteres) em vez de `GetSelectedMicrophone()`.

**O que foi conferido:**
- [VOIPPlugin.cs:503-509](../modded-V4/VOIPPlugin.cs#L503-L509) passa `MicrophoneDevice.Value`. O nome de exibição é cortado em 40 caracteres ([VOIPPlugin.cs:212-215](../modded-V4/VOIPPlugin.cs#L212-L215)) e `GetSelectedMicrophone()` traduz para o nome real ([VOIPPlugin.cs:568-574](../modded-V4/VOIPPlugin.cs#L568-L574)). Confirmado.
- **Por que a correção da spec 029 não basta:** na raid, o mod abre o microfone escolhido nas configurações de som do Tarkov (`GetEftMicrophone`, [VoipController.cs:271-286](../modded-V4/Core/VoipController.cs#L271-L286)), não o do F12. Trocar a latência e passar `GetSelectedMicrophone()` **troca de microfone** no meio da raid, do microfone do Tarkov para o do F12.

**Correção recomendada:** mudar a latência deve reabrir **o mesmo microfone que já está em uso**.
1. Expor em `MicrophoneCapturer` o dispositivo atual (`public string? CurrentDevice => deviceName;`).
2. Criar em `VoipController` um método que, **só se `capturer.IsRecording` for `true`**, para e reabre a captura com `capturer.CurrentDevice`.
3. `RNNoiseLatency.SettingChanged` chama esse método, e não `OnMicrophoneChanged`.

**Teste:** na raid, com microfone de nome longo (> 40 caracteres), trocar `RNNoise Queue Latency` no F12: a voz continua saindo pelo mesmo microfone (conferir no log `[SFT] Captura DSP iniciada`).

**Impacto na spec:** spec 029 item 4 troca de solução; sugerido mover para o grupo A (seção 7).

---

#### `CONF-04-01` — Trocar microfone ou latência no F12 abre o microfone no menu sem canal 🆕 Novo achado

**O que foi conferido:** `VoipController.OnMicrophoneChanged` para e **sempre** reabre a captura ([VoipController.cs:288-298](../modded-V4/Core/VoipController.cs#L288-L298)), mesmo no menu sem canal conectado, situação em que o mod promete manter o microfone desligado ([VoipController.cs:236-237](../modded-V4/Core/VoipController.cs#L236-L237)). É chamado ao trocar `Microphone Device` ([VOIPPlugin.cs:244](../modded-V4/VOIPPlugin.cs#L244)) e, hoje, também ao trocar `RNNoise Queue Latency`.

**Correção recomendada:** em `OnMicrophoneChanged`, guardar `bool wasRecording = capturer.IsRecording;`, parar, e só reabrir se `wasRecording` for `true`. O dispositivo novo fica guardado para a próxima abertura.

**Teste:** no menu, sem canal, trocar o microfone no F12: o indicador de "microfone em uso" do Windows não acende.

**Impacto na spec:** incluir na spec que tratar `AUD-04-15`.

---

#### `AUD-04-04` — Microfone continua aberto no menu depois da raid ✅ Confirmado

**O relatório 04 diz:** `SetGameStateChannel(false)` não chama `capturer.StopCapture()`; sem canal de menu, a thread de captura e a leitura do microfone continuam rodando.

**O que foi conferido:**
- O fim da raid chama `SetGameStateChannel(false)` pelo `GameWorldDisposePatch` ([GameSessionPatcher.cs:209-217](../modded-V4/GameSessionPatcher.cs#L209-L217)). O método não para a captura ([VoipController.cs:590-610](../modded-V4/Core/VoipController.cs#L590-L610)).
- **Efeito visível para o jogador:** o aviso de "microfone em uso" do Windows continua aceso no menu. Além disso, a thread de captura, o filtro RNNoise e a codificação Opus seguem rodando. Nada é transmitido, porque a sessão de rede foi encerrada (`Broadcast` retorna com `IsSessionActive == false`, [SftNetwork.cs:242](../modded-V4/Network/SftNetwork.cs#L242)).
- O mesmo vale ao sair do **hideout**, que também cria um `GameWorld`.

**Correção recomendada:**
1. Em `SetGameStateChannel(false)`, chamar `capturer?.StopCapture()` quando `MenuVoipHUD.Instance == null || !MenuVoipHUD.Instance.ConnectedChannelId.HasValue`.
2. **Não** usar `EnableMenuCapture(false)`: ele retorna sem fazer nada enquanto `Singleton<GameWorld>.Instantiated` for `true` ([VoipController.cs:243](../modded-V4/Core/VoipController.cs#L243)), e o patch roda **antes** do descarte do `GameWorld` (é `Prefix` de `GameWorld.Dispose`).
3. A reabertura já existe e não precisa de código novo: na próxima raid, o `Update` chama `StartVoipCapture()` porque o patch zera `_voipCaptureStarted` ([VoipController.cs:358-363](../modded-V4/Core/VoipController.cs#L358-L363)); ao entrar num canal de menu, `EnableMenuCapture(true)` abre o microfone.

**Risco a conferir no teste:** o `Update` tenta reabrir o microfone a cada 5 s se ele estiver fechado **e** `Singleton<GameWorld>.Instantiated` for `true` ([VoipController.cs:386-396](../modded-V4/Core/VoipController.cs#L386-L396)). Pelo código do EFT, o `Singleton<GameWorld>` é liberado na mesma sequência de descarte que chama `GameWorld.Dispose` ([TarkovApplication.cs:2731-2740](../../../references/eft-decompiled/Assembly-CSharp/EFT/TarkovApplication.cs#L2731-L2740)), então a nova tentativa não deve disparar (**inferido**).

**Teste / critério de aceite:**
- Sair da raid para o menu sem canal: em até 1 s o indicador de microfone do Windows apaga e **continua apagado após 10 s**.
- Sair do hideout: idem.
- Entrar na raid seguinte: o microfone reabre e a voz transmite.
- Entrar num canal de menu: o microfone reabre.

**Impacto na spec:** spec 025 item 1 ganha os passos 2 e 3 e o teste de 10 s.

---

#### `AUD-04-05.1` — Fechar o painel `Alt + P` no fim da raid ✅ Confirmado

**O que foi conferido:** o painel é criado com `DontDestroyOnLoad` ([SftSettingsModalView.cs:105](../modded-V4/UI/SftSettingsModalView.cs#L105)), então sobrevive ao fim da raid se estiver aberto. `ForceCloseImmediate()` destrói o painel ([SftSettingsModalView.cs:116-124](../modded-V4/UI/SftSettingsModalView.cs#L116-L124)), e o `OnDestroy` dele devolve o controle e o cursor ao jogo ([SftSettingsModalView.cs:188](../modded-V4/UI/SftSettingsModalView.cs#L188)).

**Correção recomendada:** a da spec 025: chamar `SftSettingsModalView.ForceCloseImmediate()` em `SetGameStateChannel(false)`.

**Teste:** abrir `Alt + P` e extrair (ou morrer) com ele aberto: a tela pós-raid aparece sem o painel por cima e o cursor funciona.

---

#### `AUD-04-05.2` — Contador `_activeObservedCount` preso 🟡 Rebaixado (🔶 hipótese)

**O relatório 04 diz:** se `ReturnToPool` lançar exceção no descarte, `UpdateActiveCounter()` não roda e `HasAnyActiveObservedRadio` fica `true` para sempre.

**O que foi conferido:**
- Em `ObservedRadioHandController.Cleanup()`, `UpdateActiveCounter()` vem depois de `ReleaseProp()` ([ObservedRadioHandController.cs:405-419](../modded-V4/Radio/ObservedRadioHandController.cs#L405-L419)). Se `ReleaseProp()` lançar exceção, o contador não é atualizado. O caminho existe; não há evidência de que a exceção aconteça.
- **Efeito se acontecer:** só custo. O `ObservedRadioHandPosePatch` (que ajusta a pose da mão dos outros jogadores com rádio) deixa de pular e roda `GetComponent` por jogador observado a cada frame ([GameSessionPatcher.cs:104-112](../modded-V4/GameSessionPatcher.cs#L104-L112)). Nada visível muda.

**Correção recomendada:** criar `internal static void ResetStaticCounters() => _activeObservedCount = 0;` e chamar no `GameWorldDisposePatch`. Não há conflito com controladores destruídos depois do zeramento: o decremento já é protegido por `if (_activeObservedCount > 0)` ([ObservedRadioHandController.cs:369](../modded-V4/Radio/ObservedRadioHandController.cs#L369)). Envolver `ReleaseProp()` em `try/finally` é opcional.

---

#### `AUD-04-05.3` — `BotVoiceBridge.Reset()` ❌ Falso positivo prático

**O que foi conferido:** `ProcessVoiceFrame`, que mede a fala do jogador para avisar os bots, já zera `isSampling`, `samplingTimer` e `accumulatedPeakLevel` no primeiro frame sem fala ([BotVoiceBridge.cs:25-31](../modded-V4/Audio/BotVoiceBridge.cs#L25-L31)). O pior caso é herdar uma janela de 0,5 s de medição se o jogador estiver falando exatamente no primeiro frame da raid seguinte.

**Decisão:** descartar. Retirar da spec 025.

---

### 5.2 Recursos e memória (`AUD-04-03`)

#### `AUD-04-03.1` — `micClip = null` em `StopCapture()` 🟡 Rebaixado

**O que foi conferido:** o clipe também fica referenciado por `_audioSource.clip` ([MicrophoneCapturer.cs:126](../modded-V4/Audio/MicrophoneCapturer.cs#L126)), então zerar só `micClip` não solta nada. O clipe tem 1 s ([MicrophoneCapturer.cs:87](../modded-V4/Audio/MicrophoneCapturer.cs#L87), [100](../modded-V4/Audio/MicrophoneCapturer.cs#L100)), cerca de 190 KB, e é substituído na captura seguinte.

**Decisão:** fazer só junto com `AUD-04-07` (remoção do `_audioSource`).

#### `AUD-04-03.2` — `MenuVoipHUD` sem `OnDestroy` ❌ Falso positivo prático

**O que foi conferido:** as 7 texturas de 1×1 são criadas uma vez ([MenuVoipHUD.cs:98-104](../modded-V4/UI/MenuVoipHUD.cs#L98-L104)). O `MenuVoipHUD` (o painel de canais do menu) fica no mesmo objeto do `VoipController`, que é adicionado ao objeto do plugin ([VOIPPlugin.cs:511](../modded-V4/VOIPPlugin.cs#L511)) e vive o jogo inteiro. Não há acúmulo.

**Decisão:** descartar como vazamento. Se a limpeza for feita, é higiene, sem prioridade.

#### `AUD-04-03.3` — `LoadPNG` não destrói a textura se falhar ❌ Falso positivo prático

**O que foi conferido:** `LoadPNG` é chamado 4 vezes, só na inicialização do `InRaidVoipHUD` ([InRaidVoipHUD.cs:64-67](../modded-V4/UI/InRaidVoipHUD.cs#L64-L67)). No pior caso sobram 4 texturas vazias para a sessão inteira.

**Decisão:** igual a `AUD-04-03.2`.

#### `AUD-04-03.4` — `new HttpClient()` a cada anúncio de canal ✅ Confirmado, solução melhor

**O que foi conferido:** `BroadcastChannelAnnouncement` cria `new HttpClient()` e `new StringContent()` e bloqueia com `.Result` dentro de `Task.Run` ([SftNetwork.cs:549-576](../modded-V4/Network/SftNetwork.cs#L549-L576)). O bloqueio é numa thread do pool, não na thread do jogo. A frequência de "a cada 10 s" citada pelo relatório 04 não foi conferida; não muda a recomendação.

**Correção recomendada (diferente da spec 025):** em vez de um `static readonly HttpClient` próprio, usar o cliente HTTP do SPT, `SPT.Common.Http.RequestHandler.PostJsonAsync(rota, json)`. Ele já monta o endereço do servidor e os cabeçalhos de sessão e reaproveita a conexão. Outros mods do repositório já o usam, com timeout por `Task.WhenAny` ([TrainingProgressClient.cs:83-84](../../TRL-Academy/client/Training/TrainingProgressClient.cs#L83-L84)). A rota passa a ser `"/sft/channels/announce"`, sem montar `serverUrl` à mão.

**Teste:** criar e fechar canal no menu com dois jogadores: o canal aparece e some na lista do outro jogador; nenhum erro `sft/channels/announce` no log.

---

### 5.3 Código morto (`AUD-04-06` a `AUD-04-09`)

#### `AUD-04-06` — `VoiceCalibrationHUD` e camada IMGUI do Mixer ✅ Confirmado (ganho de manutenção)

**O que foi conferido:** a única referência a `VoiceCalibrationHUD` é a criação em [VoipController.cs:103-105](../modded-V4/Core/VoipController.cs#L103-L105). Nada chama `OpenWizard`/`ToggleWizard`. A tecla F8 (`Open Calibration Wizard Shortcut`) abre a aba 1 do `SftSettingsModalView` ([VoipController.cs:423-426](../modded-V4/Core/VoipController.cs#L423-L426)). Igualmente, nada abre a janela IMGUI do `PlayerVolumeMixerHUD`.

**Ressalva de ganho:** os dois componentes retornam na primeira linha de `Update` e `OnGUI` quando fechados, e as texturas são 18 de 1×1. O ganho de desempenho é pequeno; o valor está em tirar 470+ linhas que confundem quem lê o código.

**Correção recomendada:** a da spec 026, coordenada com `AUD-04-02` (mesmo arquivo). A tecla F8 continua abrindo o calibrador do `Alt + P`.

#### `AUD-04-07` — `_audioSource` inativo e laço de `ClipCount` ✅ Confirmado (ganho mínimo)

**O que foi conferido:** `_audioSource.Play()` nunca é chamado; o áudio é lido por `micClip.GetData`. O `[RequireComponent(typeof(AudioSource))]` ([MicrophoneCapturer.cs:7](../modded-V4/Audio/MicrophoneCapturer.cs#L7)) e o `OnAudioFilterRead` ([MicrophoneCapturer.cs:370](../modded-V4/Audio/MicrophoneCapturer.cs#L370)) ficam sem função. `ClipCount` é escrito ([MicrophoneCapturer.cs:338](../modded-V4/Audio/MicrophoneCapturer.cs#L338)) e não é lido em nenhum lugar.

**Correção recomendada:** a da spec 026, mais o `micClip = null` de `AUD-04-03.1` na mesma alteração.

#### `AUD-04-08` e `AUD-04-09` — Campos sem consumidor ✅ Confirmado, com reclassificação

Contagem de uso feita campo a campo. Todos estão sem leitura, com estas ressalvas:

| Item | Ressalva |
|---|---|
| `RadioSquelchPlayer._remoteCarrierActive` | **É lido** em [RadioSquelchPlayer.cs:294](../modded-V4/Radio/RadioSquelchPlayer.cs#L294) (`_carrierActive \|\| _remoteCarrierActive`), mas só recebe `false`. Ao remover, a expressão vira `bool carrier = _carrierActive;`. |
| `RemoteSpeaker.SetRadioCarrierMixEnabled` | Só recebe `true` ([VoipController.cs:93](../modded-V4/Core/VoipController.cs#L93)) e o campo já nasce `true`. Remover o método e a chamada não muda nada. |
| `NoiseGateConfig.CloseThreshold` | Sem leitura: o portão de ruído não tem histerese. Remover é seguro (não aparece no F12). |
| `RNNoiseVADThreshold`, `RNNoiseGateHold`, `EnableDebugLogs`, `MaxAudioLevel` | **Não são só campos: são entradas do F12.** Saem desta limpeza e vão para a **Decisão D1** (`CONF-04-02`). |
| `InRaidVoipHUD.CurrentChannel` | O `VoipController` escreve a cada frame ([VoipController.cs:353](../modded-V4/Core/VoipController.cs#L353)); remover a escrita também. O `VoipHUD.CurrentChannel` **é lido** ([VoipHUD.cs:130](../modded-V4/UI/VoipHUD.cs#L130)) e fica. |

**Impacto na spec:** spec 026 retira os 4 itens de D1 e troca o critério "nenhuma alteração visível" por "nenhuma alteração visível, exceto o que D1 decidir".

---

### 5.4 Otimizações

#### `AUD-04-10.1` — Leitura de 48.000 floats por frame no microfone ✅ Confirmado (menos arriscado do que o alerta da spec diz)

**O que foi conferido:**
- O microfone grava num clipe de **1 s em loop** ([MicrophoneCapturer.cs:87](../modded-V4/Audio/MicrophoneCapturer.cs#L87)). `GetData(micPollBuffer, offset)` lê `micPollBuffer.Length` amostras, e o buffer tem 48.000 ([MicrophoneCapturer.cs:43](../modded-V4/Audio/MicrophoneCapturer.cs#L43)): a cada frame o mod lê o clipe inteiro para usar algumas centenas de amostras, e lê duas vezes quando a gravação volta ao começo do clipe ([MicrophoneCapturer.cs:253-318](../modded-V4/Audio/MicrophoneCapturer.cs#L253-L318)).
- **Sobre o alerta da spec 027** ("o buffer grande protege contra queda de FPS"): a proteção só vale até 1 s de travamento, que é o tamanho do clipe. Acima disso o áudio se perde de qualquer forma. Uma leitura em blocos de 4.096 em laço dá exatamente a mesma proteção.

**Correção recomendada:** a da spec 027, com o laço obrigatório. O código atual corta `count` no tamanho do buffer; com buffer menor e sem laço, o áudio seria perdido em silêncio.

**Não verificado (incluir no teste):**
- Microfone a 44,1 kHz: o clipe tem 44.100 amostras, menos que o buffer atual de 48.000. Não foi conferido como o Unity trata `GetData` com buffer maior que o clipe.
- Se `GetData` volta ao começo do clipe sozinho quando a leitura passa do fim. Se voltar, o ramo de virada do clipe pode ser simplificado; se não, manter os dois ramos.

**Teste:** o da spec 027, com um microfone a 48 kHz e outro a 44,1 kHz, e com travamento forçado (ex.: abrir o inventário cheio durante a fala).

#### `AUD-04-10.2` — `new NoiseGateConfig` por frame 🟡 Rebaixado

**O que foi conferido:** um objeto pequeno por frame ([MicrophoneCapturer.cs:232](../modded-V4/Audio/MicrophoneCapturer.cs#L232)). Ganho desprezível.

**Decisão:** opcional. Se fizer, recriar só quando `Config.SettingChanged` disparar ou o canal mudar; não comparar os 10 valores a cada frame.

#### `AUD-04-11.1` — `transform.position` lido na thread de áudio ✅ Confirmado

**O que foi conferido:** a AUD-03-02 tirou `Camera.main` da thread de áudio, mas `OnAudioFilterRead` ainda lê `transform.position` ([RemoteSpeaker.cs:485](../modded-V4/Audio/RemoteSpeaker.cs#L485), [535](../modded-V4/Audio/RemoteSpeaker.cs#L535)) e `audioSource.minDistance` ([RemoteSpeaker.cs:486](../modded-V4/Audio/RemoteSpeaker.cs#L486)). **Inferido:** hoje não lança erro, porque o Canal 0 funciona; é leitura sem sincronização entre threads.

**Correção recomendada:** guardar `_cachedSpeakerPos = transform.position` no `Update` (thread principal, que já existe) e ler só o campo em `OnAudioFilterRead`. `minDistance` é fixo em `2f` ([RemoteSpeaker.cs:188](../modded-V4/Audio/RemoteSpeaker.cs#L188)): usar uma constante. **Fazer junto com `AUD-04-01`.**

#### `AUD-04-11.2` e `AUD-04-11.3` 🟡 Rebaixados

- **11.2:** tirar do laço de amostras as contas que dependem só de `_radioDistortion` (`decimStep`, `drive`, `clipCeil`) e pular `targetSample` no ramo de rádio. Correto e seguro; ganho pequeno.
- **11.3:** calcular `CurrentOutputLevel` só no eco local. Correto e seguro; ganho pequeno. Precisa de uma propriedade nova (ex.: `MeasureOutputLevel`) ligada só no `echoSpeaker`, e confirmar que o eco é o único leitor de `CurrentOutputLevel`.

#### `AUD-04-11.4` — `Camera.main` 2x e `RefreshRadioDspConfig()` por frame ❌ Descartar

**O que foi conferido:** `RefreshRadioDspConfig()` a cada frame ([RemoteSpeaker.cs:324-327](../modded-V4/Audio/RemoteSpeaker.cs#L324-L327)) é o que faz as mudanças de rádio no F12 (distorção, estática, corte de frequência) valerem na hora. Trocar por detecção de mudança exige ligar eventos de todas essas entradas, para um custo atual de poucas leituras e contas por frame.

**Decisão:** descartar.

#### `AUD-04-12.1` — Busca dupla do `senderPlayer` 🟡 Rebaixado

**O que foi conferido:** confirmado ([SftNetwork.cs:628-641](../modded-V4/Network/SftNetwork.cs#L628-L641) e [735-748](../modded-V4/Network/SftNetwork.cs#L735-L748)). A primeira busca é uma consulta de dicionário. O reaproveitamento exige subir a declaração de `senderPlayer` para fora do `if` em que ela está hoje.

**Decisão:** opcional.

#### `AUD-04-12.2` — String `"{id}_radio"` por pacote ✅ Confirmado, com 2 cuidados

**O que foi conferido:** confirmado ([SftNetwork.cs:685](../modded-V4/Network/SftNetwork.cs#L685), [181](../modded-V4/Network/SftNetwork.cs#L181)).

**Correção recomendada:** a da spec 029 (dicionário `_radioSpeakers` separado), com dois cuidados:
1. `StopSession()`, a limpeza do fim da raid, precisa destruir os alto-falantes do dicionário novo e limpá-lo ([SftNetwork.cs:810-815](../modded-V4/Network/SftNetwork.cs#L810-L815)). Sem isso, os alto-falantes de rádio vazam entre raids.
2. `UpdateRemoteRadioSquelchTimeouts` ([SftNetwork.cs:181](../modded-V4/Network/SftNetwork.cs#L181)) passa a buscar no dicionário novo.

#### `AUD-04-12.3` — Configurar o alto-falante só na criação ❌ Errado

**O relatório 04 diz:** aplicar `SetEmergency2DMode` / `SetRadioProfile` / `SetVolume` só na criação ou na mudança de volume.

**O que foi conferido:** o `SetVolume(playerVol * radioVol)` a cada pacote ([SftNetwork.cs:702-704](../modded-V4/Network/SftNetwork.cs#L702-L704)) é **o único caminho** que leva o volume do Mixer e o `Radio Volume` do F12 ao alto-falante de rádio. O `ApplyToSpeaker`, que aplica o volume do Mixer quando o slider muda, busca só a chave sem `"_radio"` ([PlayerVolumeMixerHUD.cs:205-216](../modded-V4/UI/PlayerVolumeMixerHUD.cs#L205-L216)), ou seja, só o alto-falante do Canal 0. E não existe evento ligado a `RadioVolume.SettingChanged`.

**Consequência se implementado:** mover o slider de um jogador no Mixer, ou o `Radio Volume` no F12, deixaria de mudar o volume do rádio dele até a próxima raid.

**Decisão:** descartar. O custo atual é uma multiplicação e um `Clamp` por pacote; `SetEmergency2DMode` já retorna cedo quando não há mudança ([RemoteSpeaker.cs:295](../modded-V4/Audio/RemoteSpeaker.cs#L295)).

#### `AUD-04-12.4` — LINQ em `OnReceiveRadioState` 🟡 Rebaixado

**O que foi conferido:** confirmado ([SftNetwork.cs:484-485](../modded-V4/Network/SftNetwork.cs#L484-L485)), mas o pacote só chega quando alguém levanta, abaixa ou transmite pelo rádio. Opcional.

#### `AUD-04-13.1` — Dicionário estático de controladores ❌ Descartar

**O que foi conferido:** o `GetComponent` em `ObservedRadioHandPosePatch` só roda enquanto algum jogador observado está com o rádio levantado ([GameSessionPatcher.cs:104-112](../modded-V4/GameSessionPatcher.cs#L104-L112)). Um `Dictionary<ObservedPlayer, ...>` estático precisa ser limpo em todo caminho de saída de jogador e de fim de raid; se falhar, retém jogadores de raids anteriores, que é o tipo de vazamento que a própria auditoria procura.

**Decisão:** descartar.

#### `AUD-04-13.2` — Retorno cedo no `WalkieTalkieHandController.Update` ❌ Descartar como escrito

**O que foi conferido:** o `Update` faz 3 `SmoothDamp` ([WalkieTalkieHandController.cs:125](../modded-V4/Radio/WalkieTalkieHandController.cs#L125), [142](../modded-V4/Radio/WalkieTalkieHandController.cs#L142), [149](../modded-V4/Radio/WalkieTalkieHandController.cs#L149)) para um único jogador (o local). "Retornar quando ocioso" pode parar a transição antes de o braço chegar à posição de descanso.

**Decisão:** descartar, ou retornar cedo só quando os três valores já tiverem chegado ao alvo e as velocidades forem zero. Ganho mínimo nos dois casos.

#### `AUD-04-13.3` — `FindObjectsOfType<MonoBehaviour>()` no `InRaidVoipHUD` ✅ Confirmado, solução melhor

**O que foi conferido:** enquanto o painel de postura do jogo não é encontrado, o HUD varre **todos** os componentes da cena a cada 2 s e compara o nome do tipo ([InRaidVoipHUD.cs:145-166](../modded-V4/UI/InRaidVoipHUD.cs#L145-L166)). Depois de encontrar, para. Se o painel nunca aparecer, a varredura roda a raid inteira.

**Correção recomendada:** `FindObjectOfType<EFT.UI.BattleStancePanel>()`. O tipo existe no EFT ([BattleStancePanel.cs](../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/BattleStancePanel.cs)). Guardar o `RectTransform` uma vez ao encontrar o painel, em vez de chamar `GetComponent<RectTransform>()` em [InRaidVoipHUD.cs:175](../modded-V4/UI/InRaidVoipHUD.cs#L175) e [277](../modded-V4/UI/InRaidVoipHUD.cs#L277).

#### `AUD-04-14.1` — Passar o RMS do `AudioFilter` ao `VoipProcessor` ❌ Descartar

**O que foi conferido:** as medições de RMS rodam na **thread de captura**, não no frame do jogo. A do ganho automático mede o sinal **antes** do ganho ([AudioFilter.cs:286](../modded-V4/Audio/AudioFilter.cs#L286)); as outras medem o sinal final ([AudioFilter.cs:248](../modded-V4/Audio/AudioFilter.cs#L248), [VoipProcessor.cs:85](../modded-V4/Audio/VoipProcessor.cs#L85)). Reaproveitar economiza um laço de 960 amostras a cada 20 ms e cria dependência entre as duas classes.

**Decisão:** descartar.

#### `AUD-04-14.2` — `GetType().Name.IndexOf("Hideout")` por frame ✅ Confirmado, solução melhor

**O que foi conferido:** confirmado ([VoipController.cs:374](../modded-V4/Core/VoipController.cs#L374)).

**Correção recomendada:** `!(Singleton<EFT.GameWorld>.Instance is HideoutGameWorld)`. O tipo existe no EFT ([HideoutGameWorld.cs](../../../references/eft-decompiled/Assembly-CSharp/HideoutGameWorld.cs)). O tipo está no namespace global (sem `EFT.`). Não precisa de cache nem de reset entre raids.

---

### 5.5 Itens de UX da spec 024 (não vêm do relatório 04)

| Item da spec 024 | Veredito | Observação |
|---|---|---|
| 1. Salvamento automático do Mixer | ✅ | Ver `AUD-04-02`. |
| 2. Mixer só com jogadores da raid | ⏸ **Decisão D2** | Lacunas do menu e dos mortos (seção 3). |
| 3. Botão de avançar sempre visível, cinza → verde | ✅ Coerente | Hoje o botão só é criado quando `_stepAnalyzed` é `true` ([SftSettingsModalView.cs:799](../modded-V4/UI/SftSettingsModalView.cs#L799)). Criar sempre e alternar cor e `interactable`. |
| 4. Ajuste manual fino no calibrador | ✅ Coerente, com 1 regra | Os sliders precisam manter a ordem `VAD < Sussurro < Normal < Teto`, que a calibração automática já respeita. Sem essa regra, o jogador cria limiares invertidos. |

---

## 6. Coesão entre as specs

| Conflito | Specs | Recomendação |
|---|---|---|
| Mesma função `RemoteSpeaker.OnAudioFilterRead` | 023 e 028 (`AUD-04-11.1`) | Fazer juntas: um teste de áudio em vez de dois. |
| Mesmo arquivo `PlayerVolumeMixerHUD.cs` | 024 (`AUD-04-02`) e 026 (`AUD-04-06`) | Ou fazer juntas, ou a 024 faz só as 2 linhas e a 026 vem depois. |
| `micClip = null` depende da remoção do `_audioSource` | 025 (`AUD-04-03.1`) e 026 (`AUD-04-07`) | Mover `AUD-04-03.1` para a 026. |
| Bug misturado com otimização | 029 (`AUD-04-15` + caches) | Tirar `AUD-04-15` da 029 e pôr no grupo de bugs. |
| Gravidade de `AUD-04-02` | Relatório 04 | 🔴 → 🟡 (seção 5.1). |

---

## 7. Proposta de reorganização (Decisão D3)

| Grupo | Conteúdo | Origem |
|---|---|---|
| **A. Bugs — fazer já** | `AUD-04-01` + `AUD-04-11.1`; `AUD-04-15` + `CONF-04-01`; `AUD-04-02` (2 linhas); `AUD-04-04`; `AUD-04-05.1`; `AUD-04-05.2` (versão de 1 linha) | 023, 024.1, 025, 028, 029.4 |
| **B. UX** | Spec 024 itens 2 a 4, depois da Decisão D2 | 024 |
| **C. Limpeza** | `AUD-04-06` a `AUD-04-09` sem os itens de D1; `AUD-04-03.1`; `AUD-04-03.4` via `RequestHandler`; a escolha de D1 | 025.3, 026 |
| **D. Otimizações que valem** | `AUD-04-10.1` (com teste); `AUD-04-12.2` (com os 2 cuidados); `AUD-04-13.3`; `AUD-04-14.2`; opcionais: `AUD-04-10.2`, `AUD-04-11.2`, `AUD-04-11.3`, `AUD-04-12.1`, `AUD-04-12.4` | 027, 028, 029 |
| **E. Descartados** | `AUD-04-05.3`, `AUD-04-03.2`, `AUD-04-03.3`, `AUD-04-11.4`, `AUD-04-12.3`, `AUD-04-13.1`, `AUD-04-13.2`, `AUD-04-14.1` | — |

---

## 8. O que esta conferência não verificou

| Ponto | Por que importa | Como verificar |
|---|---|---|
| O canal de voz do menu é afetado por `AUD-04-01` | Depende da distância entre a câmera do menu e a origem | Teste de canal de menu com dois jogadores, antes e depois da correção |
| `transform.position` na thread de áudio não lança erro | Inferido do Canal 0 funcionar | Procurar `can only be called from the main thread` no `LogOutput.log` de uma raid com voz |
| O `Singleton<GameWorld>` é liberado na mesma sequência do `Dispose` | Se não for, a nova tentativa automática reabre o microfone 5 s depois do fim da raid | Teste de 10 s no menu em `AUD-04-04` |
| `GetData` com buffer maior que o clipe (mic a 44,1 kHz) | Decide se o buffer atual já tem defeito nesses microfones | Teste de `AUD-04-10.1` com mic a 44,1 kHz |
| `GetData` volta ao começo do clipe sozinho | Decide se o ramo de virada pode ser simplificado | Teste de `AUD-04-10.1` |
| Frequência do anúncio de canal (10 s) | Só dimensiona o custo de `AUD-04-03.4` | Ler o chamador em `MenuVoipHUD.cs:240-262` |

---

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-08 | Claude | Criação: conferência dos achados `AUD-04-01` a `AUD-04-15`, novos achados `CONF-04-01` a `CONF-04-03`, decisões D1 a D3 e reorganização das specs 023 a 029. |
