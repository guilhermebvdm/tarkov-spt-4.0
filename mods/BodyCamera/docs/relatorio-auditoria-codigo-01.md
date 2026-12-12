---
title: "Relatório de Auditoria Técnica de Código — BodyCamera (Review 01)"
date: 2026-12-11
status: 🟢 Vivo
authors: Guilherme + agente
---

# Relatório de Auditoria Técnica de Código — BodyCamera (Review 01)

**Escopo:** `mods/BodyCamera/modded-V2/`, 17.552 linhas. É o port do BodyCamera 1.1.0 (RedSparrow1337, MIT, upstream `246ba4e`) para o SPT 4.0.13 / EFT 0.16.9, com só a troca de nomes do EFT ([backlog/001](../backlog/001-port-spt-41-to-40/001-port-spt-41-to-40-05-asbuild.md)).
**Modo:** padrão, 6 dimensões. Fiz a varredura com 4 subagentes só de leitura e conferi cada achado no código 1.1.0. As linhas citadas são as do `modded-V2`.
**Base de comparação:** decompile 4.0.13 (`references/eft-decompiled/Assembly-CSharp/`) e FIKA (`references/fika-plugin/Fika.Core/`).
**Nada foi executado em jogo.** Toda afirmação vem da leitura do código; quando um eixo não foi provado, o achado está marcado como **Suspeita**.

> **Nota de base.** A varredura começou sobre o código da tag `v1.1.0`, que no GitHub aponta para o commit do 1.0.0 (`9bfcf99`). O port foi refeito sobre o 1.1.0 real (`246ba4e`) e os achados foram reconferidos nele:
> - **Corrigidos no 1.1.0:** a versão do plugin (`1.0.0` → `1.1.0`).
> - **Mudaram de forma:** o "Look Shake" saiu da configuração, mas `BodyCamLookShake.cs` ficou no projeto sem nenhum chamador (AUD-01-26). O 1.1.0 também passou a desligar os patches de câmera quando o jogador sai da raid, o que reduziu o AUD-01-03.

## 1. Resumo Executivo da Auditoria

| Severidade | Quantidade | Descrição |
|---|---|---|
| 🔴 **Crítico** | 0 | — |
| 🟠 **Alto** | 4 | Custo da lente por quadro; câmera livre e espectador do FIKA presos; respiração reagindo a toda bala do mapa; impacto que nunca dispara no FIKA |
| 🟡 **Médio** | 12 | Fim de raid incompleto, nomes ofuscados com um único `try`, entrada travada pelo menu, rede do FIKA, logs sem limite, alocações e trabalho por quadro |
| 🔵 **Baixo** | 10 | `catch` vazios, código morto, recursos que ficam alocados, flags de falha que não voltam |
| 💡 **Otimização** | 1 | Melhorias preventivas agrupadas |

O mod **não acumula memória raid após raid**. Os problemas pesados são de **custo por quadro** (lente, sobreposição, raios) e de **suposições de jogo solo** que quebram no FIKA.

### Termos criados nesta auditoria

**Passe de tela cheia** — um desenho que cobre a tela inteira; a GPU paga o custo de cada pixel.
**Chamada GL imediata** — cada vértice (`GL.Vertex3`, `GL.TexCoord2`, `GL.Color`) enviado um por um pela CPU, sem uma malha pronta na memória.
**Loop silencioso** — `AudioSource` que continua tocando em loop com volume 0 em vez de parar.
**Fim de raid parcial** — a limpeza que o 1.1.0 faz quando `Plugin.InRaid` vira falso: desliga os patches e limpa a câmera, mas deixa outros campos estáticos apontando para a raid que acabou.

## 2. Tabela de Achados

| ID | Severidade | Arquivo / Linha | Categoria | Descrição Resumida |
|---|---|---|---|---|
| `AUD-01-01` | 🟠 Alto | `BodyCamLens.cs:212-342` | Custo por quadro | A lente, ligada por padrão, copia a tela e faz ~17 passes de tela cheia e ~92 mil chamadas GL imediatas a cada quadro |
| `AUD-01-02` | 🟠 Alto | `Plugin.cs:1370-1416` | FIKA / ciclo de vida | O patch da câmera não confere morte nem ponto de vista: prende a câmera livre e o espectador do FIKA |
| `AUD-01-03` | 🟡 Médio | `Plugin.cs:849`, `BodyCamLeftHand.cs:25-26`, `Plugin.cs:1017` | Retenção entre raids | Sem gancho de fim de raid; o fim de raid parcial deixa `StartedWorld`, a mão esquerda e o dicionário `States` presos à raid anterior |
| `AUD-01-04` | 🟡 Médio | `Plugin.cs:567-578` | Fragilidade de patch | Um único `try` liga todos os patches; um alvo ofuscado que falhar desliga os seguintes em silêncio |
| `AUD-01-05` | 🟠 Alto | `BodyCamBreath.cs:550-563` | Lógica | O patch de bala passando chama `OnFlyBy()` para todo trecho de trajetória de toda bala do mapa |
| `AUD-01-06` | 🟠 Alto | `BodyCamHit.cs:229-267` | FIKA (AP-03) | `Player.ApplyShot` nunca roda para o jogador local no FIKA: o tremor de impacto não dispara em coop |
| `AUD-01-07` | 🟡 Médio | `BodyCamMenu.cs:1427-1456` | Entrada | Com o menu F8 aberto, o `InputManager` inteiro é pulado e o personagem pode manter o último comando |
| `AUD-01-08` | 🟡 Médio | `BodyCamBreath.cs:515-547` | FIKA | Pular `PhraseSpeakerClass.Play` para `OnBreath` também pula o envio da respiração aos outros jogadores |
| `AUD-01-09` | 🟡 Médio | `BodyCamRecoil.cs:610-652` | AP-04 (Suspeita) | O deslocamento da raiz da arma pode desviar a direção do tiro, que sai do cano |
| `AUD-01-10` | 🟡 Médio | `Plugin.cs:1390`, `Plugin.cs:2089`, `BodyCamRecoil.cs:1357/1370/1395` | Log | `catch` de patch por quadro grava `LogError` com stack trace sem limite de frequência |
| `AUD-01-11` | 🟡 Médio | `BodyCamSounds.cs:609-622`, `BodyCamBreath.cs:459-477` | Loop silencioso | Depois da 1ª raid, 8 loops de som e 4 de respiração continuam tocando a volume 0, inclusive no menu |
| `AUD-01-12` | 🟡 Médio | `BodyCamOverlay.cs:473-474`, `BodyCamFont.cs:163-183` | GC / IMGUI | A sobreposição remonta as strings do relógio a cada quadro e desenha cada glifo 4 vezes |
| `AUD-01-13` | 🟡 Médio | `BodyCamRecoil.cs:761-762` | Física por quadro | A inclinação na quina faz até 10 raios e 1 esfera por quadro |
| `AUD-01-14` | 🟡 Médio | `Plugin.cs:2971-2980` | Busca por quadro | `FindCamera` chama `GetComponentsInChildren` e `Camera.main` em todo quadro |
| `AUD-01-15` | 🟡 Médio | `BodyCamBeep.cs:46-74` | Recurso nativo | `ResetAudio` zera até 6 `AudioClip` criados com `AudioClip.Create` sem `Destroy` |
| `AUD-01-16` | 🟡 Médio | `BodyCamSounds.cs:289`, `BodyCamBreath.cs` (carga de WAV) | E/S na thread principal | Leitura síncrona dos WAVs do disco no início de cada raid |
| `AUD-01-17` | 🔵 Baixo | `BodyCamBodyView.cs:283`, `:502`, `:680-681` | GC | O `Sync` da visão do corpo aloca `LOD[]` e arrays de materiais 4 vezes por segundo |
| `AUD-01-18` | 🔵 Baixo | `BodyCamMenu.cs:854-873`, `BodyCamLens.cs:344` | GC | O menu aberto aloca `HashSet`, `List` e `ToArray` a cada evento de `OnGUI` |
| `AUD-01-19` | 🔵 Baixo | `BodyCamAimDot.cs:165-171`, `BodyCamRecoil.cs:302-313/371`, `BodyCamHandling.cs:241` | Reflexão | Reflexão por quadro para membros públicos, que o próprio mod já acessa direto em outro arquivo |
| `AUD-01-20` | 🔵 Baixo | `BodyCamMic.cs:76`, `:133`, `:178` | Thread de áudio | O filtro de microfone nunca é removido do `AudioListener` e aloca na thread de áudio |
| `AUD-01-21` | 🔵 Baixo | `BodyCamLens.cs:77`, `:1042` | VRAM | As RenderTextures da lente ficam alocadas a sessão toda (~25 MB em 1080p) |
| `AUD-01-22` | 🔵 Baixo | `BodyCamGunCam.cs:178/262`, `BodyCamAimDot.cs:77-82` | Estado velho (AP-08) | Depois de uma exceção, a câmera no cano e o ponto de mira ficam desligados até reiniciar o jogo |
| `AUD-01-23` | 🔵 Baixo | 12 arquivos (lista no detalhe) | Exceção silenciosa | 43 `catch` sem log, 27 deles vazios |
| `AUD-01-24` | 🔵 Baixo | `BodyCamMagCheck.cs:620-645` | Efeito colateral | Esconder o painel de munição também esconde a mensagem de modo de disparo |
| `AUD-01-25` | 🔵 Baixo | `Plugin.cs:1376-1386`, `:580-581` | Colisão da câmera (Suspeita) | Ao desligar, a varredura de colisão do EFT parte da pose do BodyCam e pode prender a câmera |
| `AUD-01-26` | 🔵 Baixo | `BodyCamLookShake.cs`, `BodyCamRecoil.cs:40`, `Plugin.cs:1080/1293`, outros | Código morto | 1 classe e 6 membros sem nenhum chamador |
| `AUD-01-27` | 💡 Otimização | vários | Preventivo | Estado de raid recalculado por 5 sistemas, saída cedo de PWA de bot, arma apoiada, patches sempre ativos |

## 3. Detalhamento dos Achados

### AUD-01-01 · A lente refaz a imagem inteira a cada quadro
- **Severidade:** 🟠 Alto
- **Evidência:** forte para frequência e contagem; o custo em GPU não foi medido.
- **Execução:** por quadro × 1 × raid inteira, com `Lens Effects` ligado por padrão.
- **Localização no Mod:** [BodyCamLens.cs:251](../modded-V2/BodyCamLens.cs#L251) (`ScreenCapture.CaptureScreenshotIntoRenderTexture`), corrotina `Loop` em [BodyCamLens.cs:212](../modded-V2/BodyCamLens.cs#L212).
- **Causa Raiz:** depois de copiar a tela, a lente desenha cada efeito num passe próprio, montando a geometria vértice a vértice na CPU:
  - correção de alfa;
  - borrão radial com 12 cópias, numa malha de 32×18 quads (~27 mil vértices);
  - sujeira, com 3 cópias;
  - vinheta com 41 anéis (~16 mil vértices);
  - sobreposição.
- **Impacto Técnico Real:** CPU e GPU ocupadas o tempo todo enquanto a câmera está ativa. É o maior custo do mod por ordem de grandeza.
- **Proposta de Correção:**
  - *Abordagem atual:* captura da tela, mais ~17 passes de tela cheia montados com chamadas GL imediatas.
  - *Abordagem otimizada:* um único shader (olho de peixe, borrão, vinheta e sujeira juntos) aplicado em `OnRenderImage` ou num `CommandBuffer` da câmera, sem `ScreenCapture`. Caminho mais curto, sem shader novo: trocar a geometria GL por uma `Mesh` construída uma vez e desenhada com `Graphics.DrawMeshNow`, e reduzir o número de cópias do borrão.
- **Como validar:** medir o tempo de quadro com a lente ligada e desligada, no mesmo ponto do mapa, antes e depois.
- **Decisão:**
  - `[ ]` Pendente
  - `[ ]` Aceitar sugestão
  - `[x]` Aceitar com modificação: lente reescrita como shader único (decisão 2026-12-11)
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-02 · A câmera livre e o espectador do FIKA ficam presos
- **Severidade:** 🟠 Alto
- **Evidência:** forte (leitura do mod e do FIKA); não reproduzido em jogo.
- **Localização no Mod:**
  - [Plugin.cs:1376](../modded-V2/Plugin.cs#L1376): o Prefix só confere `state.Active` e `Plugin.Running`.
  - [Plugin.cs:1402](../modded-V2/Plugin.cs#L1402): o Postfix usa o mesmo critério.
  - `Plugin.Running` ([Plugin.cs:749](../modded-V2/Plugin.cs#L749), que lê `InRaid` em [Plugin.cs:721](../modded-V2/Plugin.cs#L721)) só exige que `MainPlayer` exista e não seja do hideout.
- **Referência Cruzada:**
  - FIKA `Main/FreeCamera/FreeCameraController.cs:110`: a câmera livre é anexada à própria câmera principal.
  - FIKA `Main/FreeCamera/FreeCameraController.cs:479-484`: troca o ponto de vista.
  - FIKA `Main/FreeCamera/FreeCamera.cs:433-483`: move a câmera no `Update`.
- **Causa Raiz:** quando o jogador morre, extrai ou ativa a câmera livre, `MainPlayer` continua existindo e o BodyCamera continua ativo:
  1. O Prefix devolve a câmera ao `LastTarkovPosition` guardado, desfazendo o movimento da câmera livre.
  2. O Postfix grava a pose do peito do corpo.
- **Impacto Técnico Real:** no coop, o modo espectador e a câmera livre ficam inutilizáveis enquanto o BodyCam estiver ligado. Em solo, a câmera continua sendo calculada depois da morte.
- **Proposta de Correção:**

```csharp
// no início do Prefix e do Postfix
Player p = __instance.Player;
if (p == null || p.PointOfView != EPointOfView.FirstPerson ||
    p.HealthController == null || !p.HealthController.IsAlive)
{
    if (GetState(__instance).Active) BodyCamLateUpdatePatch.DeactivateAll();
    return;
}
```

- **Como validar:** raid FIKA, morrer com o BodyCam ligado e confirmar que o espectador se move. Repetir com a câmera livre.
- **Decisão:**
  - `[ ]` Pendente
  - `[x]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-03 · Fim de raid incompleto
- **Severidade:** 🟡 Médio
- **Evidência:** forte para a retenção; o tamanho em memória não foi medido.
- **Localização no Mod:**
  - [Plugin.cs:849](../modded-V2/Plugin.cs#L849): `StartedWorld` nunca é zerado.
  - [BodyCamLeftHand.cs:25-26](../modded-V2/BodyCamLeftHand.cs#L25): `_player` e os ossos da mão esquerda.
  - [Plugin.cs:1017](../modded-V2/Plugin.cs#L1017): o dicionário `States`, que guarda `Transform`s da câmera.
- **Causa Raiz:** não há patch em `GameWorld.OnDestroy` nem em `BaseLocalGame.Stop` (AP-01). O 1.1.0 trouxe um fim de raid parcial ([Plugin.cs:646-654](../modded-V2/Plugin.cs#L646) → `SyncPatches` → `DeactivateAll`, [Plugin.cs:1320](../modded-V2/Plugin.cs#L1320)):
  - **Limpa:** a câmera no cano e a visão do corpo.
  - **Marca como inativo, sem remover:** os estados.
  - **Não toca:** os campos acima, nem as RenderTextures da lente (AUD-01-21).
- **Impacto Técnico Real:** o `Player` e o `GameWorld` da raid anterior ficam vivos até o próximo `OnGameStarted`. Isso eleva o pico de memória no carregamento da raid seguinte. Não cresce raid após raid.
- **Proposta de Correção:** um `RaidTeardown()` idempotente (guarda `_ended`), chamado por Postfix em `GameWorld.OnDestroy` e em `BaseLocalGame.Stop`. Ele zera `StartedWorld`, chama `BodyCamLeftHand` e `BodyCamThirdEffects` com nulo e executa `States.Clear()`.
- **Decisão:**
  - `[ ]` Pendente
  - `[x]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-04 · Um `try` para todos os patches, com alvos ofuscados
- **Severidade:** 🟡 Médio
- **Evidência:** forte para o `try`. O comportamento de `ModulePatch.Enable` diante de alvo nulo é inferido.
- **Localização no Mod:** [Plugin.cs:567-578](../modded-V2/Plugin.cs#L567). Os nomes ofuscados introduzidos pelo port são:
  - `GClass2038` e `EutilityType_0` (`BodyCamHandling.cs`, `BodyCamMagCheck.cs`);
  - `GClass774` (`BodyCamBreath.cs`);
  - `GClass2085` e `method_5` (`BodyCamHit.cs`);
  - `method_1` (`BodyCamBreath.cs`, `BodyCamBodyView.cs`);
  - `hashSet_0` (`BodyCamBodyView.cs`).
- **Causa Raiz:** o laço que liga os patches fica dentro de um único `try`. Se o 7º alvo (`BodyCamFallPatch`, `method_5`) falhar, os quatro seguintes nunca são ligados: respiração, bala passando, visão noturna e térmica. O erro se repete a cada entrada e saída de raid (AP-09). Todos os alvos existem no 4.0.13; o risco é de uma atualização do EFT.
- **Proposta de Correção:** `try/catch` dentro de `SetPatchActive`, um por patch, marcando o patch como indisponível e logando uma vez. Resolver os alvos ofuscados por assinatura (tipo de retorno + parâmetros), não por nome.
- **Decisão:**
  - `[ ]` Pendente
  - `[x]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-05 · A respiração reage a toda bala do mapa
- **Severidade:** 🟠 Alto
- **Evidência:** forte (leitura nas duas pontas).
- **Localização no Mod:** [BodyCamBreath.cs:550-563](../modded-V2/BodyCamBreath.cs#L550): Postfix em `FlyingBulletSoundPlayer.method_1` que chama `BodyCamBreath.OnFlyBy()` sem condição.
- **Referência Cruzada:**
  - [FlyingBulletSoundPlayer.cs:96-111](../../../references/eft-decompiled/Assembly-CSharp/FlyingBulletSoundPlayer.cs#L96): o original só toca som se `normal.magnitude <= _minMaxRadius.y` e se a bala não acertou o corpo.
  - [GClass897.cs:140](../../../references/eft-decompiled/Assembly-CSharp/GClass897.cs#L140): a condição `num < 0f && num > vector.magnitude` nunca é verdadeira, então `method_1` é chamado para cada trecho de trajetória.
- **Causa Raiz:** o Postfix roda depois do original, mesmo quando o original decidiu não tocar nada.
- **Impacto Técnico Real:** com tiroteio distante, o estresse da respiração (`_stress`, limitado a 2) satura, e o jogador ouve respiração de susto sem bala nenhuma perto.
- **Proposta de Correção:** trocar por um Prefix que lê `normal.magnitude` e `_minMaxRadius.y` (campo em cache) e só chama `OnFlyBy()` quando a passagem é real.
- **Decisão:**
  - `[ ]` Pendente
  - `[x]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-06 · O tremor de impacto nunca dispara no FIKA
- **Severidade:** 🟠 Alto
- **Evidência:** forte.
- **Localização no Mod:** [BodyCamHit.cs:229-267](../modded-V2/BodyCamHit.cs#L229): Prefix em `Player.ApplyShot`.
- **Referência Cruzada:** FIKA `Main/Players/FikaPlayer.cs:784-801` sobrescreve `ApplyShot` sem chamar `base`:
  - tiro de humano devolve `null`;
  - tiro de bot, sniper e mina vai para `SimulatedApplyShot`.

  Já `ApplyDamageInfo` chama `base` (`FikaPlayer.cs:781` e `:1895`).
- **Causa Raiz:** AP-03. O alvo é virtual e o override do FIKA nunca passa pela base.
- **Impacto Técnico Real:** em coop, levar tiro não gera tremor nenhum. Em solo, o Prefix roda antes das saídas do original (jogador morto, dano bloqueado) e usa o dano antes da armadura ([Player.cs:30404-30418](../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L30404)).
- **Proposta de Correção:** mover `BodyCamHit.OnHit` para o Postfix de `Player.ApplyDamageInfo`, que já é patcheado pelo `BodyCamHitNotePatch`, filtrando por `DamageType`.
- **Decisão:**
  - `[ ]` Pendente
  - `[x]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-07 · O menu F8 pula o `InputManager` inteiro
- **Severidade:** 🟡 Médio
- **Evidência:** Suspeita. Não segui o comando até o estado de movimento.
- **Localização no Mod:** [BodyCamMenu.cs:1427-1456](../modded-V2/BodyCamMenu.cs#L1427): Prefix em `InputManager.Update` e `FixedUpdate` que retorna `!BlockGameInput`.
- **Referência Cruzada:** `EFT.InputSystem/InputManager.cs:198-238`: `UpdateInput` mantém o estado das teclas e `TranslateDelegate` entrega os comandos ao jogador.
- **Causa Raiz:** com o menu aberto, e por até 2 s depois de fechar, os eventos de soltar tecla (`EndSprinting`, `EndShooting`) não chegam.
- **Impacto Técnico Real:** se uma tecla estava pressionada ao abrir o menu, o personagem provavelmente continua correndo ou atirando.
- **Proposta de Correção:** deixar `UpdateInput` rodar e só esvaziar a lista de comandos e zerar os eixos antes da entrega ao jogador.
- **Como validar:** segurar W, abrir o F8, soltar W e ver se o personagem para.
- **Decisão:**
  - `[ ]` Pendente
  - `[ ]` Aceitar sugestão
  - `[x]` Aceitar com modificação: corrigir só se o teste em jogo descrito acima confirmar o defeito (decisão 2026-12-11)
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-08 · A respiração do jogo some para os outros jogadores no FIKA
- **Severidade:** 🟡 Médio
- **Evidência:** forte.
- **Localização no Mod:** [BodyCamBreath.cs:515-547](../modded-V2/BodyCamBreath.cs#L515): Prefix em `PhraseSpeakerClass.Play` que retorna `false` para `OnBreath`.
- **Referência Cruzada:**
  - `PhraseSpeakerClass.cs:229-238`: o evento `OnPhraseTold` fica dentro de `Play`.
  - FIKA `FikaPlayer.cs:1284-1293`: o FIKA envia o `PhrasePacket` a partir desse evento.
- **Impacto Técnico Real:** no coop, os outros jogadores deixam de ouvir o jogador ofegante. A respiração do BodyCam só toca localmente.
- **Proposta de Correção:** silenciar só a reprodução local, por volume ou mixer, e deixar o evento seguir. Ou documentar o efeito como escolha.
- **Decisão:**
  - `[ ]` Pendente
  - `[x]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-09 · O deslocamento da arma pode desviar o tiro
- **Severidade:** 🟡 Médio
- **Evidência:** Suspeita. Não conferi a ordem entre o tiro e a reposição da pose.
- **Localização no Mod:** [BodyCamRecoil.cs:610-652](../modded-V2/BodyCamRecoil.cs#L610) (`AfterWeaponPose`): balanço, inércia, zona morta da arma e empurrão do cano deslocam e giram a raiz da arma.
- **Referência Cruzada:** `EFT/Player.cs:12090`: `WeaponDirection` vem de `CurrentFireport`, que é filho da raiz.
- **Causa Raiz:** só a checagem de sobreposição de arma é isolada (`BodyCamOverlapPatch`). O tiro não é.
- **Impacto Técnico Real:** se confirmado, o tiro segue a arma deslocada e não a mira. No modo "Weapon" da zona morta isso pode ser intencional, já que a arma fica atrás da mira de propósito.
- **Proposta de Correção:** testar parado, com balanço alto, atirando numa parede. Se houver desvio fora do modo "Weapon", desfazer o deslocamento em volta de `InitiateShot`, como o `BodyCamOverlapPatch` já faz. Caso contrário, documentar como intencional.
- **Decisão:**
  - `[ ]` Pendente
  - `[ ]` Aceitar sugestão
  - `[x]` Aceitar com modificação: corrigir só se o teste em jogo descrito acima confirmar o defeito (decisão 2026-12-11)
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-10 · Erro em patch por quadro grava no log a cada quadro
- **Severidade:** 🟡 Médio
- **Evidência:** forte. O custo só aparece quando há erro.
- **Localização no Mod:**
  - [Plugin.cs:1390](../modded-V2/Plugin.cs#L1390) (Prefix da câmera);
  - [Plugin.cs:2089](../modded-V2/Plugin.cs#L2089) (Postfix da câmera);
  - [BodyCamRecoil.cs:1357](../modded-V2/BodyCamRecoil.cs#L1357), `:1370` e `:1395` (sobreposição e deslocamento da arma).
- **Causa Raiz:** `LogError(... + ex)` com stack trace e sem limite. O `OnGUI` do mesmo arquivo já limita com `Time.frameCount % 600` ([Plugin.cs:627](../modded-V2/Plugin.cs#L627)).
- **Impacto Técnico Real:** um erro persistente grava um stack trace por quadro em disco, o que derruba o FPS e enche o `LogOutput.log`.
- **Proposta de Correção:** o mesmo limite do `OnGUI`, ou logar a primeira ocorrência e desligar o subsistema.
- **Decisão:**
  - `[ ]` Pendente
  - `[x]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-11 · Loops silenciosos depois da primeira raid
- **Severidade:** 🟡 Médio
- **Evidência:** forte.
- **Localização no Mod:**
  - [BodyCamSounds.cs:609-622](../modded-V2/BodyCamSounds.cs#L609): `if (!_on && !_built) return;` deixa de valer depois que `_built` vira verdadeiro.
  - [BodyCamBreath.cs:459-477](../modded-V2/BodyCamBreath.cs#L459): `SetVolumes` chama `Play()` mesmo com volume 0.
- **Impacto Técnico Real:** 8 fontes de vento, roupa e tremor e 4 de respiração tocam a volume 0 pelo resto da sessão: no menu, no hideout e com o mod desligado. O mixer de áudio processa essas vozes.
- **Proposta de Correção:** `Stop()` quando o volume-alvo chega a ~0 ou quando `_on` é falso, e voltar cedo depois do fade.
- **Decisão:**
  - `[ ]` Pendente
  - `[x]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-12 · A sobreposição recria texto a cada quadro
- **Severidade:** 🟡 Médio
- **Evidência:** forte.
- **Localização no Mod:** [BodyCamOverlay.cs:473-474](../modded-V2/BodyCamOverlay.cs#L473) (`ToString("yyyy-MM-dd  HH:mm:ss")`, concatenação, `Trim().ToUpperInvariant()`) e [BodyCamFont.cs:172](../modded-V2/BodyCamFont.cs#L172) (`DrawVhs` desenha cada glifo 4 vezes).
- **Impacto Técnico Real:** 3 a 6 strings novas por quadro e cerca de 150 desenhos IMGUI, embora o relógio só mude uma vez por segundo.
- **Proposta de Correção:** guardar `line1` e `line2` e remontar só quando o segundo, o nome ou o dispositivo mudarem.
- **Decisão:**
  - `[ ]` Pendente
  - `[x]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-13 · Raios de quina a cada quadro
- **Severidade:** 🟡 Médio
- **Evidência:** forte para a frequência; custo não medido.
- **Localização no Mod:** [BodyCamRecoil.cs:761-762](../modded-V2/BodyCamRecoil.cs#L761). Com `Corner Tilt` ligado (padrão 25°), o mod lança até 10 `RaycastNonAlloc` e 1 `SphereCastNonAlloc` por quadro com a arma no quadril. Cada um percorre os colisores com `IsChildOf`.
- **Proposta de Correção:** sondar a 15–20 Hz, ou só quando o jogador anda ou gira. O amortecimento já suaviza o resultado.
- **Decisão:**
  - `[ ]` Pendente
  - `[x]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-14 · Busca da câmera a cada quadro
- **Severidade:** 🟡 Médio
- **Evidência:** forte.
- **Localização no Mod:** [Plugin.cs:2971-2980](../modded-V2/Plugin.cs#L2971), chamada em [Plugin.cs:1418](../modded-V2/Plugin.cs#L1418). Faz `GetComponentsInChildren(true)` na hierarquia do `PlayerCameraController` e chama `Camera.main` duas vezes, para detectar uma troca de câmera que é rara.
- **Proposta de Correção:** guardar a câmera e só refazer a busca quando ela ficar nula ou desabilitada, ou a cada 0,5 s, como o `NextResolveTime` já faz.
- **Decisão:**
  - `[ ]` Pendente
  - `[x]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-15 · Clipes do bipe sem `Destroy`
- **Severidade:** 🟡 Médio
- **Evidência:** forte para a falta de liberação. A recuperação pelo `UnloadUnusedAssets` do jogo é inferida.
- **Localização no Mod:** [BodyCamBeep.cs:46-74](../modded-V2/BodyCamBeep.cs#L46). `ResetAudio` zera `_clip`, `_recClip` e `_adjustClips[]`, todos criados com `AudioClip.Create`, sem `Destroy`. É chamado a cada início de raid.
- **Proposta de Correção:** `Destroy` antes de zerar, como `BodyCamSounds` e `BodyCamBreath` já fazem.
- **Decisão:**
  - `[ ]` Pendente
  - `[x]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-16 · WAVs lidos do disco na thread principal a cada raid
- **Severidade:** 🟡 Médio
- **Evidência:** forte.
- **Localização no Mod:** [BodyCamSounds.cs:289](../modded-V2/BodyCamSounds.cs#L289) (`File.ReadAllBytes`, 4 arquivos por quadro até completar) e a carga equivalente em `BodyCamBreath.cs`. Todo início de raid descarta e relê todos os WAVs.
- **Impacto Técnico Real:** engasgo no começo da raid. A liberação está pareada, então não há vazamento.
- **Proposta de Correção:** manter os clipes durante a sessão e recriar só as `AudioSource`, ou ler os bytes em segundo plano e criar o `AudioClip` na thread principal.
- **Decisão:**
  - `[ ]` Pendente
  - `[x]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

### AUD-01-17 a AUD-01-26 · Achados baixos

| ID | Achado e prova | Correção proposta |
|---|---|---|
| `AUD-01-17` | Com a visão do corpo ativa, o `Sync` roda a cada 0,25 s ([BodyCamBodyView.cs:283](../modded-V2/BodyCamBodyView.cs#L283)). Em cada rodada, `GetLODs()` aloca por renderer (`:502`) e `sharedMaterials` é lido 3 vezes por cópia, cada leitura alocando um array (`:680-681`). | Guardar o resultado de `GetLODs`, incluindo o negativo, e a contagem de materiais no `Rebuild`. |
| `AUD-01-18` | Com o menu aberto, cada evento de `OnGUI` aloca `HashSet`, `List` e `ToArray` ([BodyCamMenu.cs:854-873](../modded-V2/BodyCamMenu.cs#L854)). `UpdateMenuBlur` aloca um `int[]` por quadro ([BodyCamLens.cs:344](../modded-V2/BodyCamLens.cs#L344)). | Montar os grupos uma vez por troca de aba; array `static readonly` para os divisores. |
| `AUD-01-19` | Reflexão por quadro para membros públicos: `CurrentFireport` e `WeaponDirection` em [BodyCamAimDot.cs:165-171](../modded-V2/BodyCamAimDot.cs#L165), `PlayerBones` e `Fireport` em [BodyCamRecoil.cs:302-313](../modded-V2/BodyCamRecoil.cs#L302), com boxing de `Vector3`. Também `op.GetType().Name` em [BodyCamHandling.cs:241](../modded-V2/BodyCamHandling.cs#L241). O mod já usa `fc.CurrentFireport` direto em `BodyCamGunCam.cs`. | Acesso direto e tipado; um `Dictionary<Type, Kind>` para o nome da operação. |
| `AUD-01-20` | O filtro de microfone fica preso ao `AudioListener` do EFT e nunca é removido ([BodyCamMic.cs:76](../modded-V2/BodyCamMic.cs#L76)). `Build` (`:133`) aloca filtros na thread de áudio. `OnAudioFilterRead` (`:178`) roda por buffer mesmo com `Camera Mic` = 0. Os campos compartilhados são `volatile`, sem corrida perigosa. | Pré-alocar na thread principal; destruir o componente com `Camera Mic` = 0 ou fora da raid. |
| `AUD-01-21` | As RenderTextures `_frame`, `_overlay`, `_menu` e `_blur[6]` ([BodyCamLens.cs:77](../modded-V2/BodyCamLens.cs#L77), `:1042`) ficam alocadas a sessão toda depois do 1º uso: cerca de 25 MB em 1080p e 100 MB em 4K. Na troca de resolução o release está certo. | Liberar quando `IsActive()` ficar falso ou no fim de raid (AUD-01-03). |
| `AUD-01-22` | `BodyCamGunCam._failed` ([BodyCamGunCam.cs:178](../modded-V2/BodyCamGunCam.cs#L178), `:262`) nunca volta a falso. `BodyCamAimDot.Reset()` ([BodyCamAimDot.cs:82](../modded-V2/BodyCamAimDot.cs#L82)) não tem chamador (busca por `BodyCamAimDot.Reset` vazia). Uma exceção desliga a câmera no cano e o ponto de mira até reiniciar o jogo (AP-08). | Chamar os dois resets no início de raid. |
| `AUD-01-23` | 43 `catch` sem log, 27 vazios. Contagem por script que lê o corpo de cada `catch`. Vazios por arquivo: `BodyCamBreath.cs` 7 (111, 127, 140, 184, 195, 323, 437); `BodyCamBodyView.cs` 5 (198, 784, 882, 1034, 1061); `BodyCamBeep.cs` 3; `BodyCamRecoil.cs` 3 (751, 998, 1216); `BodyCamHit.cs` 2 (264, 289, dentro dos patches de tiro e queda); `BodyCamSounds.cs` 2; `BodyCamMagCheck.cs` 2; `Plugin.cs` 2 (2576, 3221); `BodyCamAimDot.cs` 1. | Logar uma vez por motivo, atrás de `Debug Logging`; prioridade para os que ficam dentro de patch. |
| `AUD-01-24` | O Prefix em `AmmoCountPanel.Show(string,string)` ([BodyCamMagCheck.cs:620-645](../modded-V2/BodyCamMagCheck.cs#L620)) esconde o painel durante a checagem de munição. `ShowFireMode` usa o mesmo método (`EFT.UI/AmmoCountPanel.cs:19-35`), então a mensagem de modo de disparo também some nessa janela. | Só esconder quando a chamada vier da checagem de munição. |
| `AUD-01-25` | Suspeita. O original faz uma varredura com colisão a partir da posição atual da câmera (`FirstPersonCameraOperationClass.cs:45-85`). Ao desligar ([Plugin.cs:580-581](../modded-V2/Plugin.cs#L580)), a varredura do quadro seguinte parte da pose do BodyCam e pode prender a câmera em colisão por alguns quadros. | Restaurar `LastTarkovPosition` uma última vez ao desativar. |
| `AUD-01-26` | Código sem chamador (busca por nome devolve só a definição): `BodyCamLookShake.cs` inteiro (o 1.1.0 removeu a opção, mas deixou a classe); `CurrentProfile` ([BodyCamRecoil.cs:40](../modded-V2/BodyCamRecoil.cs#L40)); `SampleTime` e `StepSpring` ([Plugin.cs:1080](../modded-V2/Plugin.cs#L1080), `:1293`); `AddPoint` (`BodyCamMagCheck.cs:558`); `_corners` (`BodyCamGunCam.cs:48`); `Close` (`BodyCamMenuText.cs:74`). Não procurei uso por reflexão. | Remover. |

**Decisão (2026-12-11):** todos aceitos. O AUD-01-25 é suspeita: só se corrige se o teste em jogo confirmar.

### AUD-01-27 · Melhorias preventivas (agrupadas)
- **Severidade:** 💡 Otimização · **Evidência:** melhoria preventiva.
- Cinco sistemas recalculam "em raid, vivo, ligado" a cada quadro, e `Plugin.InRaid` usa `GetType().Name` uma vez por quadro ([Plugin.cs:737-738](../modded-V2/Plugin.cs#L737)). Um estado único atualizado por evento resolveria os cinco.
- O Postfix em `ApplyComplexRotation` roda para a animação de arma de cada jogador. A saída cedo para quem não é o jogador local refaz `Singleton` e `MainPlayer` duas vezes ([BodyCamRecoil.cs:45](../modded-V2/BodyCamRecoil.cs#L45)). Melhor guardar a referência local e comparar com `ReferenceEquals`.
- Arma apoiada (bipé, parede, estacionária) também recebe balanço e inércia: o mod não confere `IsMountedState`.
- Os patches em `InputManager` e o `Camera.onPreCull` ([BodyCamGunCam.cs:87](../modded-V2/BodyCamGunCam.cs#L87)) ficam sempre ativos. Custam uma leitura de bool; aceitável.
- `Lens Flip Picture` e `Lens Flip Overlay` estão na seção "99. Debug", mas corrigem a imagem do usuário.
- **Decisão:** `[x]` Aceitar (2026-12-11)

### Conferido sem problema

- **Inicialização e alvos de patch:** `GameWorld.OnGameStarted` não tem override no EFT nem no FIKA.
- **Overrides do FIKA que chamam `base`:** `InitiateShot`, `CheckAmmo` e `WeaponOverlapping` (`FikaClientFirearmController.cs`). Todos filtram o jogador local.
- **`ApplyComplexRotation`:** não é virtual e o original relê a raiz a cada quadro, então o deslocamento não se acumula.
- **`PlayerCameraController.LateUpdate`:** só o jogador local tem esse componente (`CoopGame.cs:354`).
- **Saque e portas:** o raio de interação usa `LootRaycastOrigin`, não a câmera, então mover a câmera não os afeta.
- **Eventos:** `GClass2085.OnExplosion` e `Camera.onPreCull` são assinados uma vez por boot, com guarda. As lambdas de `SettingChanged` vivem o tempo do plugin.
- **AP-07:** `SetVision` chama o `method_1` patcheado, mas a guarda `_forcing` impede a reentrada.
- **Threads:** o mod não usa `Task`, `Thread` nem `async`. Só `OnAudioFilterRead` roda fora da thread principal (AUD-01-20).
- **Configuração:** nenhum `ConfigEntry` fica sem leitura. Nenhuma classe de patch fica sem ser ligada.

## 4. Plano de Ação e Recomendações

1. **🟠 primeiro.**
   - AUD-01-02 e AUD-01-06 quebram o FIKA, que é o cenário padrão deste repo.
   - AUD-01-05 distorce o comportamento da respiração.
   - AUD-01-01 é o maior custo de desempenho.
2. **Fim de raid e robustez:** AUD-01-03, AUD-01-04, AUD-01-10 e AUD-01-22, num mesmo item. São mudanças pequenas e de baixo risco.
3. **Custo por quadro:** AUD-01-11 a AUD-01-14, AUD-01-17 a AUD-01-19.
4. **Testes em jogo antes de decidir:** AUD-01-07, AUD-01-09 e AUD-01-25 são suspeitas; cada uma tem o teste descrito no detalhe.
5. **Correção:** agrupar os achados aceitos num item de backlog (`/add-backlog-item BodyCamera`) e seguir o ciclo normal, citando `// ref: AUD-01-NN` no código. Não há achado só de configuração.

> **Observação de autoria.** O BodyCamera é de RedSparrow1337 e o pedido foi um port só de conversão. Corrigir estes achados muda o comportamento do mod. Os que valem também para o 4.1.6 (todos, exceto o AUD-01-04) podem ser reportados ao autor.

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-11 | Guilherme | Criação — auditoria padrão (6 dimensões) do `modded-V2` sobre o port do 1.1.0 (`246ba4e`) |
| 2026-12-11 | Guilherme | Decisões: os 27 achados aceitos, AUD-01-01 como shader único; AUD-01-07, AUD-01-09 e AUD-01-25 dependem de teste em jogo |
