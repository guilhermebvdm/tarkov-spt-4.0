# 002 — correcao-auditoria-01 · As-Built

**Mod:** BodyCamera (fork `modded-V2`)
**Spec funcional:** [002-correcao-auditoria-01-01-spec.md](002-correcao-auditoria-01-01-spec.md)
**Spec técnica:** [002-correcao-auditoria-01-02-spec-tech.md](002-correcao-auditoria-01-02-spec-tech.md)
**Última review técnica:** [002-correcao-auditoria-01-03-spec-tech-review-01.md](002-correcao-auditoria-01-03-spec-tech-review-01.md)
**Build inicial:** 2026-12-12

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Build

- `bash .agents/scripts/compile-mod.sh BodyCamera --src modded-V2`: 0 erros, 0 avisos.
- `BodyCamera.dll` **2.0.1**, 4.544.512 bytes, em `mods/BodyCamera/builds/client/`, depois da code review 01. Não instalado no jogo. (Build inicial: 2.0.0, 4.541.952 bytes.)
- `bodycam_lens.bundle` (19.028 bytes) em `mods/BodyCamera/builds/shaders/`, gerado no A2.
- Instalação manual: os dois arquivos em `BepInEx\plugins\BodyCamera\`, ao lado da pasta `sounds\`. Sem o bundle, a lente fica desligada e o log mostra um aviso; o resto do mod funciona.
- Não verificado em jogo: nada deste item foi executado numa raid ainda.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/BodyCamera/modded-V2/BodyCamRaid.cs` | Limpeza de fim de raid (`RaidTeardown`), zera o número da instância no início (`OnRaidStart`), linha de diagnóstico e o Postfix em `GameWorld.OnDestroy`. |
| CRIADO | `mods/BodyCamera/modded-V2/BodyCamLensBundle.cs` | Carrega o `bodycam_lens.bundle` da pasta da DLL uma vez por sessão; sem ele, desliga a lente com aviso. |
| CRIADO | `mods/BodyCamera/modded-V2/BodyCamLogThrottle.cs` | Erro repetido: no máximo 1 linha por segundo por motivo. `catch` antes vazio: 1 aviso por motivo, só com Debug Logging. |
| CRIADO | `mods/BodyCamera/PROPRIEDADES.md` | Criado com a opção nova `Force Camera Error`. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamLens.cs` | Um desenho de tela cheia com o shader do bundle no lugar dos ~17 desenhos GL; rampa da vinheta e sujeira em texturas lineares; `ReleaseTextures`/`HeldBytes`; linha de medição a cada 30 s; opção `Force Camera Error`. |
| MODIFICADO | `mods/BodyCamera/modded-V2/Plugin.cs` | `CameraAllowed` no Prefix e no Postfix; `DeactivateAll` devolve a câmera ao jogo; `try` por patch; fim de raid ligado à transição `InRaid`; tremor de impacto no `BodyCamHitNotePatch`; `FindCamera` em cache; versão 2.0.0; código morto removido. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamBreath.cs` | Patch novo em `Player.OnPhraseTold` (silencia só o som local); bala passando como Prefix por assinatura com o mesmo raio e colisor do jogo; `Stop()` com volume zero; clipes ficam na sessão; `StopAll`/`PlayingCount`. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamHit.cs` | Removido `BodyCamHitShotPatch` (Prefix em `ApplyShot`). |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamMagCheck.cs` | Marca de origem `FromAmmoCheck` e `BodyCamAmmoCheckMarkPatch`; o painel do jogo só some na checagem de munição; `AddPoint` removido. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamSounds.cs` | `StopAll`/`PlayingCount`; loop em volume zero para; WAVs lidos uma vez por sessão. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamBeep.cs` | `ResetAudio` destrói os clipes criados. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamLeftHand.cs` | `Clear` e `HoldsPlayer`. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamOverlay.cs` | `ClearRaid`; linhas do relógio refeitas só quando o segundo, o nome ou o dispositivo mudam. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamGunCam.cs` | `ResetForRaid`; `_corners` removido. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamRecoil.cs` | Raios de quina a 20 Hz; acesso direto a `PlayerBones`; animação local em cache por quadro; erros limitados a 1 linha por segundo; `CurrentProfile` removido. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamAimDot.cs` | Acesso direto a `CurrentFireport`/`WeaponDirection` no lugar da reflexão. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamHandling.cs` | Teste de "operação de recarga" guardado por tipo (`Dictionary<Type, bool>`). |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamBodyView.cs` | Resposta de LOD guardada por renderer; materiais lidos em lista reaproveitada. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamMenu.cs` | Grupos de cada aba montados uma vez. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamMenuText.cs` | Entrada `Force Camera Error` na seção Debug; `Close` removido. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamMic.cs` | Filtro removido do ouvinte com `Camera Mic` = 0 ou fora da raid; montado na thread principal. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamAdjust.cs` | `catch` com aviso único. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamera.csproj` | Versão 2.0.0; referência a `UnityEngine.AssetBundleModule`. |
| REMOVIDO | `mods/BodyCamera/modded-V2/BodyCamLookShake.cs` | Classe sem chamador (AUD-01-26). |
| MODIFICADO | `.diagramas.md` | Diagrama de sequência do fim de raid e da lente. |

## Desvios em relação à spec técnica

| Ponto | Spec | Feito | Por quê |
| --- | --- | --- | --- |
| Correção de alfa (§5.7) | Sai | Fica só com o menu F8 aberto (`FixFrameAlpha`) | O desfoque do painel do F8 lê o quadro capturado e o desenha com mistura alfa (`BodyCamMenu.cs`, `GUI.DrawTexture` com `alphaBlend`). Sem alfa 1 nesse quadro, o painel poderia ficar transparente. Fora do menu, o shader grava alfa 1 e a correção não roda. |
| Restauração da câmera ao desligar (F3 / AUD-01-25) | Só no Prefix do quadro em que o gate reprova | No Prefix **e** em `DeactivateAll` | `SyncPatches` desliga os patches de câmera na hora em que o BodyCam é desligado; o Prefix não roda mais nesse caso. `DeactivateAll(true)` devolve a pose do jogo uma vez, só para estados ativos. Quando é o próprio Postfix que desativa (morte, câmera livre), chama `DeactivateAll(false)` para não sobrescrever a pose que o jogo acabou de gravar. |
| `Force Camera Error` | Tooltip: "a câmera volta na raid seguinte" | O erro é lançado e capturado dentro do próprio Prefix, depois da restauração | O BodyCam continua funcionando com a opção ligada; o efeito é só o log limitado. O tooltip do `PROPRIEDADES.md` descreve isso. |
| Linha de medição (G4) | `frame avg`, `lens CPU avg`, `frames` | Acrescenta `lens on=<true/false>` | Saber se a janela de 30 s mediu com a lente ligada. |
| `catch` vazios (D3) | 27 da lista | 27 da lista + 8 com valor de retorno sem log (`BodyCamAdjust`, `BodyCamBodyView` 2, `BodyCamMenu`, `BodyCamMic`, `BodyCamOverlay`, `Plugin.cs:765`/`:3433`) | Mesmo custo e mesmo critério (aviso único com Debug Logging). Os 4 `catch (Exception)` de `BodyCamRecoil`/`BodyCamSounds` que já atribuem um valor seguro ficaram como estavam. |
| Lente carregada no início da raid | Não previsto | `OnRaidStart` chama `BodyCamLensBundle.EnsureLoaded()` se "Lens Effects" estiver ligado | Evita ler o arquivo no primeiro quadro da lente. |

## PA-01-NN resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | Sem patch em `BaseLocalGame.Stop` | `BodyCamWorldDestroyPatch` (Postfix em `GameWorld.OnDestroy`) e a transição `InRaid` → falso chamam `RaidTeardown`. |
| PA-01-02 | Número da instância | `_loggedWorldId` guarda só `GetInstanceID()`; zerado em `OnRaidStart`. |
| PA-01-03 | Marca de origem da checagem de munição | `BodyCamAmmoCheckMarkPatch` (Prefix/Postfix/Finalizer) em `EftBattleUIScreen.GClass3865.ShowAmmoDetails`. |
| PA-01-04 | Rampa só na faixa colorida | `BuildVignetteRamp`: 256 px de `x[0]` a `x[n-1]`; o shader faz o trecho até 3,0. |
| PA-01-05 | `_OverlayOn`/`_MenuOn` | `DrawOnePass` passa os dois sinais; textura inválida nunca entra na conta. |
| PA-01-06 | Opção no F8 | `"Force Camera Error"` no fim da lista Debug de `BodyCamMenuText.cs`. |
| PA-01-07 | Medição da lente | `Measure`, linha a cada 30 s com Debug Logging. |
| PA-01-08 | Tipo exato do colisor | `hit.GetType() == typeof(BodyPartCollider)` no Prefix da bala. |
| PA-01-09 | `__instance.Player` | `CameraAllowed` lê `controller.Player`. |
| PA-01-10 | Fala ocupada documentada | Comentário em `BodyCamBreathToldPatch`. |
| PA-01-11 | Erro forçado depois da restauração | `throw` depois de devolver a pose, dentro do `try` do Prefix. |
| PA-01-12 | Restauração final no Prefix | O Prefix restaura sempre que o estado está ativo, antes de checar o gate; o Postfix desativa sem tocar na câmera. |
| PA-01-13 | Texturas lineares | `_vigRamp` e `_dirtRgb` criadas com `linear: true`. |

## Testes em jogo pendentes (usuário)

1. Lente: capturas lado a lado 1.1.0 × 2.0.1 (borda colorida da vinheta, cor da sujeira, quadro sem sobreposição), com FSR/DLSS ligado e desligado; tirar o bundle da pasta e conferir o aviso no log.
2. Fim de raid com Debug Logging: a linha `Raid end:` deve mostrar `sources playing=0`, `holds=none`, `camera states=0`, em solo e no FIKA; nenhum som do BodyCam audível na tela de fim de raid.
3. Checagem de munição com carregador vazio e cheio, e troca de modo de disparo (o painel do jogo só some nas checagens).
4. Correr até ofegar com o BodyCam ligado e usar um comando de voz logo em seguida; anotar se a fala sai.
5. `Force Camera Error` ligado: no máximo 1 linha de erro por segundo e a câmera não deriva.
6. Morte e câmera livre do FIKA: a câmera passa ao jogo sem tranco. Morrer com o menu F8 aberto: o menu fecha e a câmera de espectador responde.
7. Bloco F (AUD-01-07, AUD-01-09, AUD-01-25): só com estes testes.

## Mudanças posteriores

Code review 01 aplicada (CR-01-01 a CR-01-11), versão 2.0.1:

| Ação | Arquivo | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamRaid.cs` | Limpeza em etapas com `try` próprio (CR-01-07); solta mundo, recuo, carregador e câmera do cano (CR-01-02); diagnóstico `holds=` (CR-01-03); ignora a destruição de mundo que não é o da raid (CR-01-05). |
| MODIFICADO | `mods/BodyCamera/modded-V2/Plugin.cs` | `ReferenceEquals` em `_raidWorld` e `ClearRaidWorld` (CR-01-02); Postfix desativa só o controller atual (CR-01-08); nova busca de câmera quando `Camera.main` muda (CR-01-09); `AmmoMarkBroken` (CR-01-10); versão 2.0.1. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamMenu.cs` | Menu F8 fecha com o jogador morto (CR-01-01). |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamSounds.cs` | `StopAll` destrói as fontes e solta o jogador (CR-01-02, CR-01-04). |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamBreath.cs` | `StopAll` zera o fade da respiração (CR-01-04). |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamMic.cs` | Filtro silenciado e destruído antes de perder a referência (CR-01-06). |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamGunCam.cs` | `ClearRaid` (CR-01-02). |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamMagCheck.cs` | `HoldsRaidObjects`; painel volta ao 1.1.0 se a marca quebrar (CR-01-10); comentário (CR-01-11). |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamRecoil.cs` | `HoldsRaidObjects` (CR-01-03). |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamera.csproj` | Versão 2.0.1. |

## Histórico

| Data | Evento |
| --- | --- |
| 2026-12-12 | Build concluído via `/code-mod` (2.0.0, 4.541.952 bytes) |
| 2026-12-12 | Aplicação de 11 achados de code-review 01 via /apply-code-review — IDs: CR-01-01 a CR-01-11 (2.0.1, 4.544.512 bytes) |
