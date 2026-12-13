# BodyCamera — mudanças do modded-V2 para reaplicar no SPT 4.1

> **Data:** 2026-12-13<br>
> **Status:** 🟢 Vivo<br>
> **Responsáveis:** Guilherme<br>
> **Referências:** [relatorio-auditoria-codigo-01.md](./relatorio-auditoria-codigo-01.md) · [backlog do mod](../backlog/mod-backlog.md)<br>

---

## Resumo

O BodyCamera nasceu para o SPT 4.1.6 (versão 1.1.0, autor RedSparrow1337). Aqui ele tem três pastas:

| Pasta | O que é | Vai para o 4.1? |
|---|---|---|
| `original/` | Código do autor, para 4.1.6, intocado | É a base no 4.1 |
| `modded/` | Port puro para 4.0.13: só troca nomes do jogo 4.1 pelos do 4.0 (item 001) | **Não.** No 4.1 os nomes originais já servem |
| `modded-V2/` | Port + as nossas mudanças (itens 002 em diante) | **Sim.** Este documento lista o que reaplicar |

Para ver só as nossas mudanças, sem o ruído da troca de nomes do port, compare `modded/` com `modded-V2/`:

```powershell
git diff --no-index mods/BodyCamera/modded mods/BodyCamera/modded-V2
```

Cada item abaixo diz o que muda, em quais arquivos, e o que observar no 4.1. Os detalhes de cada mudança (motivo, linha a linha) estão nos documentos do item no backlog; o "as-built" (`05-asbuild.md`) é o que foi de fato feito e prevalece sobre a spec.

**Como manter:** cada item novo feito no `modded-V2` ganha uma seção aqui, no mesmo formato, no commit em que é codado.

## Termos criados neste documento

- **Nome 4.0 / nome 4.1**: o mesmo elemento do jogo tem nome ilegível no 4.0 (`GClass2016`, `method_1`) e nome legível no 4.1 (`ReloadExternalMagOperation`). Os nomes 4.1 citados aqui vêm da tabela [consolidated-mappings.txt](../../../docs/files-from-4.1/consolidated-mappings.txt); são rótulos, conferir no decompile 4.1 antes de usar.

## Situação dos itens

| Item | Versão no V2 | Estado | Commits |
|---|---|---|---|
| 002 — correção da auditoria 01 | 2.0.0 → 2.0.1 | Codado e compilado; falta teste em jogo | `a40d7a8c`, `ead27de7` |
| 003 — câmera olha cada ação da arma | 2.1.0 → 2.1.1 | Codado, revisado e compilado; falta teste em jogo | docs `c8416950`…`7df5951c`; código `ad928f61` e o commit da code review |

---

## Item 002 — correção da auditoria 01

**Documentos:** [as-built](../backlog/002-correcao-auditoria-01/002-correcao-auditoria-01-05-asbuild.md) · [code review 01](../backlog/002-correcao-auditoria-01/002-correcao-auditoria-01-04-code-review-01.md) · [auditoria](./relatorio-auditoria-codigo-01.md) (achados `AUD-01-NN`).

A auditoria achou 37 defeitos no código 1.1.0. Eles valem igualmente no 4.1, porque o port não mudou lógica. Grupos de mudança:

### 002.1 — Limpeza de fim de raid

- **O que muda:** arquivo novo `BodyCamRaid.cs`. No fim da raid, ele roda uma lista de passos de limpeza, cada um com proteção própria contra erro: câmera, estados, mundo, mão esquerda, sobreposição, lente, bipe, sons, respiração, marca da checagem de munição, recuo e câmera do cano. O fim de raid é detectado por um Postfix em `GameWorld.OnDestroy` e pela passagem de "em raid" para "fora da raid". O Postfix ignora a destruição de um mundo que não é o da raid. Com Debug Logging, uma linha `Raid end:` mostra `sources playing=`, `holds=` e `camera states=`.
- **Arquivos:** `BodyCamRaid.cs` (novo). Também mudam `Plugin.cs`, `BodyCamSounds.cs`, `BodyCamBreath.cs`, `BodyCamBeep.cs`, `BodyCamLeftHand.cs`, `BodyCamOverlay.cs`, `BodyCamGunCam.cs`, `BodyCamRecoil.cs` e `BodyCamMagCheck.cs`: cada um ganhou `StopAll` ou `Clear` e a propriedade `HoldsRaidObjects`.
- **No 4.1:** `GameWorld.OnDestroy` tem o mesmo nome. Conferir se o 4.1 mudou o fluxo de fim de raid (`BaseLocalGame`).

### 002.2 — Lente em um passe de shader

- **O que muda:** a lente era desenhada com ~17 desenhos GL por quadro. Agora é um desenho de tela cheia com o shader do `bodycam_lens.bundle`. A rampa da vinheta e a sujeira usam texturas lineares. `BodyCamLensBundle.cs` carrega o bundle uma vez por sessão; sem o bundle, a lente desliga e o log mostra um aviso. Com Debug Logging, uma linha de medição sai a cada 30 s.
- **Arquivos:** `BodyCamLens.cs`, `BodyCamLensBundle.cs` (novo), `BodyCamera.csproj` (referência a `UnityEngine.AssetBundleModule`), projeto `unity-shader-project/` (gera o bundle).
- **No 4.1:** o bundle depende da versão do Unity do jogo. **Gerar de novo** se a versão do Unity do 4.1 for diferente da do 4.0.

### 002.3 — Câmera devolvida ao jogo e erros limitados

- **O que muda:**
  - `CameraAllowed` roda no Prefix e no Postfix da câmera.
  - Ao desligar, `DeactivateAll` devolve a pose da câmera ao jogo uma vez.
  - Cada patch tem `try` próprio.
  - `BodyCamLogThrottle.cs` limita erro repetido a 1 linha por segundo por motivo.
  - Os `catch` vazios passaram a registrar um aviso, uma vez por motivo e só com Debug Logging.
  - O Postfix desativa só o controller atual.
  - A câmera é procurada de novo quando `Camera.main` muda.
  - Opção nova `Force Camera Error`, na seção Debug, para teste.
- **Arquivos:** `Plugin.cs`, `BodyCamLogThrottle.cs` (novo), `BodyCamMenuText.cs`, `BodyCamAdjust.cs`, `PROPRIEDADES.md`.

### 002.4 — Sons e respiração

- **O que muda:**
  - Patch novo em `Player.OnPhraseTold`: silencia só o som local da fala durante a respiração.
  - O som da bala passando virou Prefix, achado pela assinatura do método e não pelo nome, com o mesmo raio e o mesmo teste de colisor do jogo (`hit.GetType() == typeof(BodyPartCollider)`).
  - `Stop()` leva o volume a zero.
  - Os clipes de áudio e os WAVs são lidos uma vez por sessão.
  - Um loop com volume zero para de tocar.
  - O bipe destrói os clipes que criou.
  - O microfone remove o filtro do ouvinte quando `Camera Mic` = 0 ou fora da raid, e silencia o filtro antes de destruí-lo.
- **Arquivos:** `BodyCamBreath.cs`, `BodyCamSounds.cs`, `BodyCamBeep.cs`, `BodyCamMic.cs`.
- **No 4.1:** o som da bala imita `FlyingBulletSoundPlayer.method_1` (nome 4.0). No 4.1 o método terá nome legível, e a busca por assinatura continua valendo. Conferir também o corpo de `Player.OnPhraseTold`: no 4.0 ele só chama `method_33(clip)`.

### 002.5 — Checagem de munição

- **O que muda:** o painel de munição do jogo some **só** na checagem de munição. Antes sumia também na troca de modo de disparo e de zeragem. Um patch marca a origem: `BodyCamAmmoCheckMarkPatch`, com Prefix, Postfix e Finalizer em `ShowAmmoDetails`. Se o patch não conseguir se instalar, o painel volta ao comportamento do 1.1.0 (`AmmoMarkBroken`).
- **Arquivos:** `BodyCamMagCheck.cs`, `Plugin.cs`.
- **No 4.1:** o alvo no 4.0 é `EftBattleUIScreen.GClass3865.ShowAmmoDetails`; o nome 4.1 é `EftBattleUIScreen.EftBattleUIScreenController.ShowAmmoDetails` (implementa `IBattleUIScreenController`, que no 4.0 é `GInterface472`). **Trocar o `typeof`** no `GetTargetMethod`.

### 002.6 — Custo por quadro e código morto

- **O que muda:**
  - `BodyCamRecoil.cs`:
    - raios de quina a 20 Hz no lugar de todo quadro;
    - acesso direto a `PlayerBones`;
    - animação local guardada por quadro.
  - `BodyCamAimDot.cs`: acesso direto a `CurrentFireport` e `WeaponDirection`, no lugar de reflexão.
  - `BodyCamHandling.cs`: o resultado de "esta operação é recarga?" fica guardado por tipo de operação.
  - `BodyCamBodyView.cs`:
    - a resposta de nível de detalhe fica guardada por renderer;
    - os materiais são lidos numa lista reaproveitada.
  - `BodyCamMenu.cs`: os grupos de cada aba do F8 são montados uma vez.
  - `BodyCamOverlay.cs`: as linhas do relógio só são refeitas quando muda o segundo, o nome ou o dispositivo.
  - Removidos:
    - `BodyCamLookShake.cs`, que ninguém chamava;
    - `BodyCamHitShotPatch`;
    - `AddPoint`, `_corners`, `CurrentProfile` e `Close`.
- **No 4.1:** o acesso direto troca reflexão por campo público; conferir se os campos continuam públicos no 4.1.

### 002.7 — Menu F8 com o jogador morto (CR-01-01)

- **O que muda:** o menu F8 fecha quando o jogador local morre, para a câmera de espectador responder.
- **Arquivos:** `BodyCamMenu.cs` (`LocalPlayerAlive()`).

---

## Item 003 — câmera olha cada ação da arma

**Documentos:** [spec funcional](../backlog/003-camera-olha-acoes-arma/003-camera-olha-acoes-arma-01-spec.md) · [spec técnica](../backlog/003-camera-olha-acoes-arma/003-camera-olha-acoes-arma-02-spec-tech.md) · [review técnica 01](../backlog/003-camera-olha-acoes-arma/003-camera-olha-acoes-arma-03-spec-tech-review-01.md) · [as-built](../backlog/003-camera-olha-acoes-arma/003-camera-olha-acoes-arma-05-asbuild.md).

- **O que muda:**
  - Classe nova `BodyCamActionLook`. Ela lê a operação atual da arma do jogador local e vira a câmera para o ponto da ação:
    - recarga com carregador → encaixe do carregador; recarga cartucho a cartucho → janela de ejeção;
    - checar câmara, esvaziar câmara e desengasgar → janela de ejeção;
    - inspeção → centro da arma;
    - carregar munição com o Load Ammo Anim → carregador.
  - Arma sem janela de ejeção olha o centro da arma.
  - 5 opções novas no F8, com força de 0 a 1 e padrão 0,50.
  - O balanço gravado ("Handling Camera") passa a reconhecer a recarga pelo tipo da operação, e usa a curva sem a descida grande quando o olhar daquela ação está ligado.
- **Arquivos:** `BodyCamActionLook.cs` (novo), `Plugin.cs`, `BodyCamHandling.cs`, `BodyCamMagCheck.cs` (`FindByName` passou a `internal`), `BodyCamRaid.cs`, `BodyCamMenuText.cs`, `PROPRIEDADES.md`.
- **No 4.1, o que fica mais simples:**
  - Os tipos de operação têm nome legível. A tabela da §2 da spec técnica lista o nome 4.0 e o 4.1 de cada um. Exemplos: `GClass2015` → `BaseReloadOperation`, `GClass2016` → `ReloadExternalMagOperation`, `GClass2038` → `UtilityOperation`, `GClass2024` → `DischargeOperation`, `GClass2047` → `ExamineMalfunctionTypeOperation`, `Player.PlayerInventoryController.Class1204` → `LoadMagazineProcess`.
  - O **defeito do port** que este item corrige (a recarga com carregador sem balanço) **não existe no 4.1**. Lá, o teste por nome acha "Reload" em `ReloadExternalMagOperation`. Mesmo assim, vale reaplicar o teste por tipo (`op is BaseReloadOperation`), que é mais seguro que procurar texto no nome.

---

## Tabela de nomes do jogo usados pelas mudanças

| Uso | Nome 4.0 | Nome 4.1 (rótulo) | Onde no V2 |
|---|---|---|---|
| Alvo da marca da checagem de munição | `EftBattleUIScreen.GClass3865` | `EftBattleUIScreen.EftBattleUIScreenController` | `BodyCamMagCheck.cs:666` |
| Interface do controlador da tela de combate | `GInterface472` | `IBattleUIScreenController` | comentário em `BodyCamMagCheck.cs:658` |
| Som da bala passando (imitado) | `FlyingBulletSoundPlayer.method_1` | conferir no decompile 4.1 | `BodyCamBreath.cs:615-624` |
| Fala local | `Player.method_33` | conferir no decompile 4.1 | comentário em `BodyCamBreath.cs:583` |
| Operação utilitária da arma (item 003) | `Player.FirearmController.GClass2038` | `UtilityOperation` | `BodyCamHandling.cs` |

---

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-13 | Guilherme | Criado: itens 002 (codado, 2.0.1) e 003 (não codado) |
| 2026-12-13 | Guilherme | Item 003 codado (2.1.0) |
| 2026-12-13 | Guilherme | Item 003: code review 01 aplicada (2.1.1) |
