# 033 — Gatilhos automáticos da concussão · Spec Técnica

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [033-gatilhos-automaticos-concussao-01-spec.md](033-gatilhos-automaticos-concussao-01-spec.md)
**Review aplicada:** [033-gatilhos-automaticos-concussao-03-spec-tech-review-01.md](033-gatilhos-automaticos-concussao-03-spec-tech-review-01.md) (11 pontos resolvidos em 2026-11-11)
**Criado:** 2026-11-11 · **Revisado:** 2026-11-11 (rev. 2)

> Fonte primária de verdade: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/), os dados do servidor SPT (`references/spt-source/.../database/templates/items.json`), o código do FIKA e o do próprio mod (`modded-V5`, v1.18.2). **Protótipo:** decisões provisórias até o teste em jogo; **entrega conjunta** com 031, 032 e 034 (um único build).

## 0. Evidência que sustenta as decisões

| Fato | Evidência |
|---|---|
| A concussão nativa é o efeito `Contusion` (classe aninhada **protegida** de `ActiveHealthController`; implementa a interface de concussão `GInterface352` e a de empilhável `GInterface331` ⇒ **cada chamada cria um efeito novo**, não mescla) | [ActiveHealthController.cs:1097](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L1097); `AddEffect` só mescla tipos **não** empilháveis [:3516-3541](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L3516); `consolidated-mappings.txt:1970,2012` (rótulos 4.1 — **não pinar**, AP-09) |
| `DoContusion(applyTime, strength)` cria o efeito (delay 0,1 s, trabalho = `applyTime`, resíduo = `applyTime/2`, força = `strength`) e **ignora** se `!IsAlive` ou `DamageCoeff<=0`; `BluntContusion(parte, absorvido)` cria o efeito só na **cabeça** com `absorvido >= 10` (força 0,5) | [ActiveHealthController.cs:4174-4189](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L4174) |
| **Máquina de estados do efeito:** criar ⇒ `EffectAddedEvent` na hora; após o delay ⇒ `EffectStartedEvent`; ao fim do trabalho ou `ForceResidue` ⇒ `EffectResidualEvent`; depois `EffectRemovedEvent`. `UnPauseEffect` reemite os eventos de um efeito já existente | [ActiveHealthController.cs:542, 572-583, 585-640](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L585) |
| **`Player.OnHealthEffectAdded` é ligado a `EffectStartedEvent` (início, +0,1 s) e `OnHealthEffectRemoved` a `EffectResidualEvent`** (não a Added/Removed); o jogo também chama `OnHealthEffectRemoved(null)` | [Player.cs:28660-28661, 26676](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L28660) |
| No início do efeito de concussão o `Player` liga o zunido (`method_88` → `StartTinnitusEffect`, só se **não** for IA e **sem** `HeadphonesItemClass` no slot de ouvido); dentro do **próprio** `OnHealthEffectAdded`, antes de qualquer Postfix | [Player.cs:28982-28985, 29013-29020](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L28982); [BetterAudio.cs:1281](../../../../references/eft-decompiled/Assembly-CSharp/BetterAudio.cs#L1281) (`public void StartTinnitusEffect(float, AudioClip = null)`) |
| O visual nativo vem de 3 consumidores do `EffectsController`: `Class645` (`CC_Wiggle`), `Class646` (`MotionBlur`), `Class635` (`CC_DoubleVision`); cada `AddEffect(IEffect)` só age se `effect.Type` está na lista de tipos válidos (concussão **e** outros, ex.: pouca vida); `DeleteEffect` de um efeito nunca adicionado é no-op | [EffectsController.cs:1398-1400, 794-830](../../../../references/eft-decompiled/Assembly-CSharp/EffectsController.cs#L1398); `CC_Wiggle.cs`, `CC_DoubleVision.cs` estão no Assembly-CSharp; **`MotionBlur` não está** no dump nem nas referências do ICM |
| A interface pública `IEffect` expõe `Type`, `State`, `WorkStateTime`, `Strength`, `CurrentStrength`, `OverallDuration`, `Active`, `Residual` (**não** `ForceResidue`); `ForceResidue()`/`ForceRemove()` são `public virtual` de `GClass3008` (nested público de `ActiveHealthController`; precedente: `TraumaTremor.cs:20`) | [IEffect.cs](../../../../references/eft-decompiled/Assembly-CSharp/IEffect.cs); [ActiveHealthController.cs:189,217,277,550-565](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L189) |
| **Remédios:** `MedEffect.Residue` percorre os `DamageEffects` do item e, para `Contusion`, chama `method_16<Contusion>(Head)`, que **só remove o primeiro efeito ativo encontrado** e **só se existir** (`FindActiveEffect`); a `Duration` do item só é usada para `Pain`; estimulantes passam pelo mesmo `Residue` | [ActiveHealthController.cs:1863-1930, 3626-3634](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L1863) |
| **Durações no servidor** (`items.json`): `Contusion.duration` = 0 em morfina, ibuprofeno, bálsamo, eTG-change e Grizzly; 240 Propital, 180 Trimadol, 60 adrenalina, 40 PNB. `Pain.duration`: morfina 300, ibuprofeno 280, bálsamo 350, Propital 240, adrenalina 60, Trimadol 180 (eTG-change e PNB sem `Pain`). IDs: morfina `544fb3f34bdc2d03748b456a`, ibuprofeno `5af0548586f7743a532b7e99`, bálsamo `5751a89d24597722aa0e8db0`, Grizzly `590c657e86f77412b013051d`, Propital `5c0e530286f7747fa1419862`, eTG-change `5c0e534186f7747fa1419867`, adrenalina `5c10c8fd86f7743d7d706df3`, PNB `637b6179104668754b72f8f5`, Trimadol `637b620db7afa97bfc3d7009` | `items.json` (`_props.effects_damage`) |
| **Granada:** `Explosion(this IExplosiveItem grenadeItem, Vector3 explosionPosition, string, ISharedBallisticsCalculator, Item, Func<DamageInfoStruct>, float, float, Vector3?, bool)` (`GClass2085` = EFT.ExplosionSharedMethods, rótulo 4.1). Retorna cedo se `IsDummy`; ignora bots com `GRENADE_DAMAGE_IGNORE`; coleta jogadores num raio `max(MaxExplosionDistance·2, Blindness.y, Contusion.y)`; `InverseLerp(Contusion.y, Contusion.x, distância) × Contusion.z`; só se > 2 s e só para **não-IA**: `DoContusion(duração, 1f)` — a **única** chamada de `DoContusion` dentro do método (`ApplyLightAndSoundHealthEffects` é chamado **sem** `contusionSettings`) | [GClass2085.cs:299-310, 314, 134, 250-262, 362](../../../../references/eft-decompiled/Assembly-CSharp/GClass2085.cs#L299); [GClass2080.cs:20-70](../../../../references/eft-decompiled/Assembly-CSharp/GClass2080.cs#L20) |
| **Quem chama `Explosion`:** granada de mão, claymore, armadilha de mapa e artilharia | [Grenade.cs:411](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Grenade.cs#L411); [MineDirectional.cs:259](../../../../references/eft-decompiled/Assembly-CSharp/MineDirectional.cs#L259); [HandlerExplosion.cs:56](../../../../references/eft-decompiled/Assembly-CSharp/EFT.GameTriggers/HandlerExplosion.cs#L56); `ArtilleryProjectileClient.cs:100`, `ArtilleryServerProjectileClass.cs:179` |
| **Quem chama `DoContusion` (nativo):** luz e som `Player.cs:14592`; mina `Minefield.cs:128`; zona de mapa `HandlerEffect.cs:75`; efeito colateral de **estimulante** `ActiveHealthController.cs:2941` (dentro de `Stimulator.method_6`); `GClass3978.cs:91,94`; `TestEffect.cs:303` | busca por `DoContusion(` no dump |
| `ContusionDistance` existe no servidor (10/12/11/9 m) mas **não é lido pelo cliente** (nenhuma ocorrência no dump) | busca no dump (vazia) |
| O jogo já faz o tremor de arma da explosão (`ForceReact.GrenadeShake_CO`) — é nativo e **continua** | [GClass2085.cs:128-132](../../../../references/eft-decompiled/Assembly-CSharp/GClass2085.cs#L128) |
| `OnHealthEffectAdded/Removed` são `virtual`; **um** override: `ObservedPlayer` (FIKA, jogador **remoto**) | [Player.cs:28939](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L28939); [ObservedPlayer.cs:738,748](../../../../references/fika-plugin/Fika.Core/Main/Players/ObservedPlayer.cs#L738) |
| `Player.ApplyDamageInfo(DamageInfoStruct, EBodyPart, EBodyPartColliderType, float absorbed)` é `virtual` e chama `BluntContusion(parte, absorbed)` | [Player.cs:30463, 30481](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L30463) |
| O ICM já intercepta `ApplyDamageInfo`: Prefix escudo (`High`) e Postfix `Low` com a decisão do desmaio, que tem `return`s (já desmaiado/cooldown de bot, e ao desmaiar); o Harmony executa o Postfix **mesmo quando o Prefix retorna false** | [HealthPatches.cs:9-143](../../modded-V5/Patches/Trauma/HealthPatches.cs#L9) |
| Queda: o dano chega por `IHealthController.ApplyDamageEvent` com `DamageType == Fall`; `TraumaEngine` já assina esse evento | [IHealthController.cs:48](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/IHealthController.cs#L48) (**confirmar no code-mod**); `TraumaEngine.cs:397,432` |
| `GameWorld.AllAlivePlayersList` é membro de **instância** | [GameWorld.cs:556](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L556) |
| Headset: `Equipment.GetSlot(EquipmentSlot.Earpiece).ContainedItem is HeadphonesItemClass`; a máscara de obstáculos do vanilla para linha de visão da granada é `LayerMaskClass.GrenadeObstaclesColliderMask` | [Player.cs:29012](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L29012); [GClass2080.cs:28](../../../../references/eft-decompiled/Assembly-CSharp/GClass2080.cs#L28) |

## 1. Estratégia

**Princípio: adotar o efeito nativo como estado e trocar só a apresentação.** O jogo continua criando e removendo a concussão (ícone, tempo, interação com remédios); o ICM (a) **converte cada efeito nativo em uma fonte de um medidor de choque único**, (b) **suprime a apresentação nativa** quando ele mesmo pode apresentar e (c) apresenta pelo próprio pipeline (imagem 030, som 031, movimento 032). Os gatilhos do ICM (granada em 3 zonas, tiro na cabeça, queda, despertar) **também passam pelo efeito nativo** por um helper único, `ConcussionTriggers.ApplyNative`, que chama `DoContusion` — assim o ícone existe e os remédios funcionam do mesmo jeito.

1. **Medidor de choque (`ConcussionShockMeter`).** Lista de fontes `{Kind, Peak, Start, Duration, Atten, Counts, NoRing, Native}`. Nível de cada fonte: **constante até os últimos `F = min(5 s, duração/2)`** e `smoothstep` a zero. Saídas: `VisualLevel`, `HearingLevel` (abafamento/distorção/volume; redução de headset **só** nas fontes acústicas), **`RingLevel`** (zunido; ignora fontes `NoRing`) e `MoveLevel`; todas combinam as fontes com retorno decrescente `1 − Π(1 − pico_i·env_i·fator_i)`, com teto `Combine Cap`. Ao fim da duração **da nossa fonte** o efeito nativo é encerrado por `ForceResidue()`.
2. **Tipagem por tickets (PA-01-01).** `OnHealthEffectAdded` só dispara no **início** do efeito (+0,1 s), então um "contexto" estático já foi limpo. Cada gatilho do ICM chama `ApplyNative(ahc, duração, força, tipo)`, que **empilha um ticket** `{tipo, força, duração, expira em 1 s}` e só então chama `DoContusion`. O `Adopt` consome o ticket que casa com `|Strength − força| < 0,001` e `|WorkStateTime − duração| < 0,01`. Sem ticket: **`Acoustic`** (padrão ligado, PA-01-05), exceto o efeito colateral de estimulante, reconhecido pelo chamador (pilha de chamada com `Stimulator`) ⇒ `Other`.
3. **Adoção idempotente (PA-01-08).** Postfix em `Player.OnHealthEffectAdded`/`OnHealthEffectRemoved` (base; só jogador local, `IsYourPlayer`; o override do FIKA é remoto): `Adopt` deduplica por referência; `Remove` tolera `null`. A concussão é reconhecida por **tipo aninhado nomeado** (`ActiveHealthController.Contusion`), não por interface ofuscada. Desmaiado/caído: o efeito é encerrado na hora e nenhuma fonte é criada.
4. **Supressão da apresentação nativa, separada em visual e áudio (PA-01-02).** Duas propriedades **calculadas na hora** (não no Tick): `PresentingVisual` (3 consumidores) e `PresentingAudio` (zunido). Prefix nos `AddEffect` dos 3 consumidores (resolvidos pelo **nome do tipo do componente** no construtor: `CC_Wiggle`, `MotionBlur`, `CC_DoubleVision`) e em `BetterAudio.StartTinnitusEffect`. A "flag de sanidade" é real: o `Plugin` registra cada classe de supressão e só habilita a apresentação quando **todos** os alvos foram patchados.
5. **Gatilhos.** (a) **Explosão** (granada, claymore, armadilha de mapa, artilharia — todo `IExplosiveItem` com `Contusion.z > 0`, exceto `IsDummy`): Prefix+Postfix em `Explosion` (método estático **resolvido por varredura**). O Prefix liga `InVanillaExplosion` e o Prefix de `DoContusion` **cancela** a chamada nativa do vanilla; o Postfix calcula as **3 zonas** por jogador/bot vivo e aplica. (b) **Tiro/golpe na cabeça:** **segundo Postfix** em `ApplyDamageInfo` (`ConcussionHeadHitPatch`), que **ignora** `Explosion`/`GrenadeFragment`/`Landmine` (a zona da explosão já cobre — decisão do usuário) e hit na janela do desmaio. (c) **Queda:** assinatura do `ApplyDamageEvent` do jogador local. (d) **Gatilhos nativos** (mina, luz e som, estimulante, zonas, outros mods): seguem pelo caminho nativo e são adotados como `Acoustic`/`Other`. (e) **Despertar (027):** `ApplyNative(..., Wake)` uma vez.
6. **Remédios (PA-01-04).** Prefix em `MedEffect.Residue` (roda uma vez por uso, **mesmo sem concussão ativa**): lê `MedItem.TemplateId` e os `DamageEffects`; se o item tem `Contusion` e não foi interrompido, chama `ConcussionMeds.OnMedUsed(templateId)` (atenuação das fontes vivas, máscara de estimulante e **proteção da sub-concussão** do 034). Prefix em `Contusion.ForceResidue` devolve `false` **só** com o contexto de remédio ligado e os remédios realistas ligados (a concussão **não** é removida). A atenuação vale para **todas** as fontes vivas.
7. **Bots.** Sem efeito nativo: `ConcussionBotShock.Apply(bot, pico, duração, tipo)` aciona a desorientação do 028 (`TraumaBotDaze.Begin` ganha um fator) e, com o 032, cambaleio/tropeção. Só o **host**.
8. **Pontos de extensão do 034 e do acúmulo (PA-01-10; revisados pela review 01 do 034).** O 034 acrescenta ao medidor `BaseLevel`, `EpisodePeak`/`TakeEpisodePeak`, `LiveSourceCount` e `Extra` (spec técnica do 034, §5), e o `Remove` mantém a fonte se o efeito nativo terminar antes dela. `EShockKind` já inclui `Aggravation`, `Pulse`, `Relapse`; `Source` tem `Counts` e `NoRing`; o medidor expõe `HearingLevel` e `RingLevel` separados e `Level(kindMask)`; `Adopt` chama `ConcussionAccumulation.OnNewSource(...)` (no-op ×1 no 033; o 034 o implementa).

*Descartado:* cancelar a concussão nativa e criar só a nossa (perderia ícone e remédios); `Transpiler` em `Explosion` (frágil); reimplementar o raio do servidor (`ContusionDistance` não chega ao cliente — usamos uma aproximação, §7); contexto estático para tipar fontes (não funciona com evento assíncrono — PA-01-01).

## 2. Pontos de patch

| Alvo | Tipo | Motivo |
|---|---|---|
| [`Player.OnHealthEffectAdded`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L28939) / `OnHealthEffectRemoved` (`virtual`; ligados a `EffectStartedEvent`/`EffectResidualEvent`) | **Postfix** | Adotar/encerrar fonte do jogador local (`IsYourPlayer`; `null`-safe; deduplica) |
| `EffectsController.Class645/646/635.AddEffect` (resolvidos pelo **nome** do tipo do componente no ctor: `CC_Wiggle`, `MotionBlur`, `CC_DoubleVision`) | **Prefix** (3) | Suprimir o visual nativo da concussão quando `PresentingVisual` |
| [`BetterAudio.StartTinnitusEffect`](../../../../references/eft-decompiled/Assembly-CSharp/BetterAudio.cs#L1281) | **Prefix** | Suprimir o zunido nativo quando `PresentingAudio` |
| `ExplosionSharedMethods.Explosion(this IExplosiveItem, Vector3, …)` (estático, por varredura) | **Prefix + Finalizer + Postfix** | Janela "explosão" + zonas de concussão (humano e bot) |
| [`ActiveHealthController.DoContusion`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L4174) | **Prefix** | Cancelar a chamada **nativa** durante a nossa explosão; classificar chamador `Stimulator` |
| [`ActiveHealthController.BluntContusion`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L4182) | **Prefix** | Cancelar o efeito nativo de cabeça **do jogador local** (a regra de cabeça do ICM o substitui) |
| [`Player.ApplyDamageInfo`](../../modded-V5/Patches/Trauma/HealthPatches.cs#L9) (`virtual`) | **2º Postfix** (`Priority.VeryLow`, classe nova) + 1 linha no ramo `shouldFaint` do Postfix existente | Fonte "golpe na cabeça" sem tocar nos `return`s do desmaio |
| `ActiveHealthController.MedEffect.Residue` (aninhada protegida) | **Prefix + Finalizer** | Uso de remédio (mesmo sem concussão ativa) + contexto para o `ForceResidue` |
| `ActiveHealthController.Contusion.ForceResidue` (aninhada protegida, override, [:1102](../../../../references/eft-decompiled/Assembly-CSharp/EFT.HealthSystem/ActiveHealthController.cs#L1102)) | **Prefix** | Converter "remove" em "atenua" só com contexto de remédio |
| `IHealthController.ApplyDamageEvent` | **Evento** (assinatura em runtime, desinscrita em `ResetAll`) | Fonte "queda" |

**AP-03 (virtual):** `OnHealthEffectAdded/Removed` virtuais com **um** override (`ObservedPlayer`, remoto) → patch na base + `IsYourPlayer`. `ApplyDamageInfo` virtual: já patchado na base pelo ICM (desmaio) e o novo Postfix usa o mesmo alvo. `DoContusion`, `BluntContusion`, `StartTinnitusEffect`, `Explosion` e `Residue` não são virtuais; `Contusion.ForceResidue` é override local único. **TODO confirmar** com `il-index overrides` o conjunto de overrides de `ForceResidue` (`MedEffect`/`Pain` não são concussão).

## 3. Novas propriedades F12 (BepInEx)

Seção **`17. Concussão (Gatilhos)`**, valores **provisórios**; lidas por **cache** atualizado em `ConfigFile.SettingChanged` filtrado por seção (padrão de `ConcussionVisualCfg`).

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `17. Concussão (Gatilhos)` | `Triggers Enabled` | bool | `true` | — | — | Liga os gatilhos automáticos da concussão do ICM. Desligado = só a tecla de teste e o comportamento vanilla. |
| `17. Concussão (Gatilhos)` | `Grenade Enabled` | bool | `true` | — | — | Liga a concussão de explosão em 3 zonas (forte, média e fraca). Desligado = só a concussão nativa de granada. |
| `17. Concussão (Gatilhos)` | `Grenade Strong Zone Meters` | float | `2` | 1–4 | — | Distância mínima (metros) da zona forte, usada quando a explosão é fraca (a zona forte é no mínimo esta ou 1,33× o raio forte do explosivo). |
| `17. Concussão (Gatilhos)` | `Grenade Medium End Intensity Percent` | float | `45` | 0–100 | — | Intensidade (%) ao fim da zona média (onde o jogo zera a concussão nativa). |
| `17. Concussão (Gatilhos)` | `Grenade Weak Reach Factor` | float | `2.5` | 1–5 | **sim** | Alcance da zona fraca como múltiplo do raio de concussão do explosivo (aproximação do alcance do servidor). |
| `17. Concussão (Gatilhos)` | `Grenade Weak Needs Line Of Sight` | bool | `true` | — | — | A zona fraca exige linha de visão (parede zera). |
| `17. Concussão (Gatilhos)` | `Grenade Wall Factor` | float | `0.5` | 0–1 | **sim** | Fator da intensidade nas zonas forte e média com parede no meio. |
| `17. Concussão (Gatilhos)` | `Head Hit Enabled` | bool | `true` | — | — | Tiro ou golpe na cabeça que você sobrevive gera concussão (e não se houver desmaio). Fragmentos de granada ficam por conta da zona da explosão. |
| `17. Concussão (Gatilhos)` | `Head Hit Min Damage` | float | `5` | 0–50 | — | Dano total mínimo do golpe na cabeça para gerar concussão. |
| `17. Concussão (Gatilhos)` | `Max Shock Per Hit` | float | `0.8` | 0–1 | — | Choque máximo gerado por um único golpe. |
| `17. Concussão (Gatilhos)` | `Helmet Reduction Percent` | float | `25` | 0–80 | — | Quanto um capacete com proteção reduz o choque de impacto na cabeça. |
| `17. Concussão (Gatilhos)` | `Fall Enabled` | bool | `true` | — | — | Queda grande gera concussão. |
| `17. Concussão (Gatilhos)` | `Fall Min Damage` | float | `15` | 0–100 | — | Dano de queda mínimo para gerar concussão. |
| `17. Concussão (Gatilhos)` | `Combine Cap` | float | `1.0` | 0.5–1 | **sim** | Teto do nível de choque combinado de várias fontes. |
| `17. Concussão (Gatilhos)` | `Realistic Meds Enabled` | bool | `true` | — | — | Remédios atenuam a concussão em vez de removê-la na hora. Desligado = o jogo remove como no vanilla. |
| `17. Concussão (Gatilhos)` | `Analgesic Attenuation Percent` | float | `28` | 0–100 | — | Atenuação (%) de imagem e som por ibuprofeno e bálsamo; não muda o cambaleio. |
| `17. Concussão (Gatilhos)` | `Stimulant Mask Percent` | float | `60` | 0–100 | — | Quanto (%) os estimulantes mascaram o choque enquanto fazem efeito. |
| `17. Concussão (Gatilhos)` | `Morphine Attenuation Percent` | float | `25` | 0–100 | — | Atenuação (%) de imagem e som pela morfina; não cura e não muda o cambaleio. |
| `17. Concussão (Gatilhos)` | `Stimulant Rebound Percent` | float | `40` | 0–100 | — | Parte (%) do choque mascarado que volta ao fim do estimulante. |
| `17. Concussão (Gatilhos)` | `Bots Triggers Enabled` | bool | `true` | — | — | Bots recebem os mesmos gatilhos (desorientação e tropeço). |
| `17. Concussão (Gatilhos)` | `Native Sources Are Acoustic` | bool | `true` | — | **sim** | Fontes nativas sem tipo conhecido (mina, luz e som, zona de mapa) contam como acústicas para o headset. O efeito colateral de estimulante nunca conta. |

**Remédios — tabela por `TemplateId` (decisão do usuário, 2026-11-11):**

| Remédio | Atenuação (033) | Máscara de estimulante | Proteção da sub-concussão (034) |
|---|---|---|---|
| Ibuprofeno `5af0…7b99` | analgésico (−28%) | — | **280 s** (`Pain.Duration`) |
| Morfina `544f…456a` | morfina (−25%) | — | **300 s** (`Pain.Duration`) |
| Bálsamo Estrela Dourada `5751…0db0` | analgésico (−28%) | — | **nenhuma** (não entra na lista de proteção) |
| Kit Grizzly `590c…3051d` | nenhuma | — | **nenhuma** |
| Propital `5c0e…1a0862` | — | 60% por `Contusion.Duration` (240 s) | 240 s |
| Trimadol `637b…3d7009` | — | 60% por 180 s | 180 s |
| Adrenalina `5c10…6df3` | — | 60% por 60 s | 60 s |
| PNB / Product 16 `637b…2b72f8f5` | — | 60% por 40 s | 40 s |
| eTG-change `5c0e…1a0867` | — | 60% por **120 s** (sem duração no jogo) | **120 s** |

A duração é lida de `HealthEffectsComponent.DamageEffects` (`max(Contusion.Duration, Pain.Duration)`) quando o item é de proteção; a tabela acima **prevalece** (bálsamo, Grizzly = 0; eTG-change = 120 s). **TODO confirmar** o acesso em runtime a `DamageEffects`; fallback: esta tabela por `TemplateId`.

**Semântica (AP-05):** estado neutro = vanilla (`Triggers Enabled=false`, `Realistic Meds Enabled=false`). Os `ConfigEntry` são lidos no **evento** ou por cache; nada por quadro no caminho quente.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V5/Patches/Trauma/ConcussionShockMeter.cs` | CRIAR | Fontes, tickets de tipo, três+1 níveis (`RingLevel`), fade final, máscara/rebote, `Level(kindMask)`, gancho `ConcussionAccumulation` |
| `modded-V5/Patches/Trauma/ConcussionPresentation.cs` | CRIAR | `PresentingVisual`/`PresentingAudio` calculados na hora + registro de sanidade dos patches de supressão |
| `modded-V5/Patches/Trauma/ConcussionTriggerCfg.cs` | CRIAR | Cache dos 21 `ConfigEntry` da seção 17 (`Init(ConfigFile)`) |
| `modded-V5/Patches/Trauma/ConcussionAdoptPatches.cs` | CRIAR | Postfix `OnHealthEffectAdded/Removed`, Prefix dos 3 consumidores, do zunido, `BluntContusion`, `DoContusion` |
| `modded-V5/Patches/Trauma/ConcussionExplosionPatch.cs` | CRIAR | Varredura do `Explosion` + Prefix/Finalizer/Postfix com as 3 zonas (humano e bot) |
| `modded-V5/Patches/Trauma/ConcussionMedPatches.cs` | CRIAR | `MedEffect.Residue` (uso + contexto) e `Contusion.ForceResidue` |
| `modded-V5/Patches/Trauma/ConcussionMeds.cs` | CRIAR | Tabela por `TemplateId`, atenuação, máscara de estimulante, rebote, proteção (consumida pelo 034) |
| `modded-V5/Patches/Trauma/ConcussionTriggers.cs` | CRIAR | `ApplyNative`, `IsLocalAhc`, `OnFall` (assinatura/desassinatura), `HasProtectiveHelmet`, regra de cabeça |
| `modded-V5/Patches/Trauma/ConcussionHeadHitPatch.cs` | CRIAR | 2º Postfix de `ApplyDamageInfo` (não toca nos `return`s do desmaio) |
| `modded-V5/Patches/Trauma/ConcussionBotShock.cs` | CRIAR | Aplicação aos bots (host) — liga o 028 e o 032 |
| `modded-V5/Patches/Trauma/ConcussionAccumulation.cs` | CRIAR | Stub no-op (`OnNewSource` devolve ×1); o 034 o implementa |
| `modded-V5/Patches/Trauma/HealthPatches.cs` | MODIFICAR | **Uma** linha no ramo `shouldFaint`: `TraumaState.LastFaintAt[id] = now` e `ConcussionShockMeter.OnFaintStarted()` |
| `modded-V5/Patches/Trauma/ConcussionPrototype.cs` (030) | MODIFICAR | Passa a ler o nível do medidor (a tecla de teste vira **fonte de teste**); some o envelope próprio |
| `modded-V5/Patches/Trauma/TraumaBotDaze.cs` (028) | MODIFICAR | `Begin(bot, now, fator)` |
| `modded-V5/Patches/Trauma/TraumaState.cs` / `TraumaPurge.cs` | MODIFICAR | `LastFaintAt`; `ResetAll` → `ConcussionShockMeter.ResetAll()` + `ConcussionTriggers.Unbind()`; audit de resíduo |
| `modded-V5/TRLImmersiveCombatMedicinePlugin.cs` | MODIFICAR | 21 `ConfigEntry`; registro dos patches de supressão com sanidade; **`ConcussionShockMeter.Tick` em `Update` antes de `ConcussionPrototype.Tick`**; versão |
| `PROPRIEDADES.md` | MODIFICAR | Seção 17 |
| `backlog/027-.../…-02-spec-tech.md` | **ATUALIZAR** | Concussão de despertar = `ApplyNative(..., Wake)` **uma vez** (some o laço de reaplicação e o véu próprio) |

## 5. Stubs de código

```csharp
// modded-V5/Patches/Trauma/ConcussionShockMeter.cs
using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    // PA-01-10: já inclui os tipos que o 034 usa
    internal enum EShockKind { Other, Acoustic, Impact, Fall, Wake, Test, Aggravation, Pulse, Relapse }

    /// <summary>Item 033 — medidor de choque único (jogador local). Estado LIMPO por ResetAll (AP-01).</summary>
    internal static class ConcussionShockMeter
    {
        private sealed class Source
        {
            public EShockKind Kind; public float Peak, Start, Duration; public float Atten = 1f;
            public bool Counts = true;                 // 034: Wake/Pulse/Aggravation não contam no acúmulo
            public bool NoRing;                        // 031/034: Relapse não tem zunido
            public IEffect Native;                     // efeito nativo (ícone/ForceResidue); null para fontes só nossas (034)
        }
        private struct Ticket { public EShockKind Kind; public float Strength, Work, ExpiresAt; }

        private static readonly List<Source> _sources = new List<Source>(8);
        private static readonly List<Ticket> _tickets = new List<Ticket>(4);
        internal static float VisualLevel, HearingLevel, RingLevel, MoveLevel;     // atualizados 1x por Tick

        // PA-01-01: tipo da fonte vem de TICKET (o evento de início chega +0,1 s depois da chamada)
        internal static void PushTicket(EShockKind kind, float strength, float work)
            => _tickets.Add(new Ticket { Kind = kind, Strength = strength, Work = work, ExpiresAt = Time.time + 1f });

        private static EShockKind TakeKind(IEffect e)
        {
            float now = Time.time;
            for (int i = _tickets.Count - 1; i >= 0; i--) if (_tickets[i].ExpiresAt < now) _tickets.RemoveAt(i);   // limpa vencidos
            for (int i = 0; i < _tickets.Count; i++)
            {
                var t = _tickets[i];
                if (Mathf.Abs(t.Strength - e.Strength) < 0.001f && Mathf.Abs(t.Work - e.WorkStateTime) < 0.01f)   // ref: ActiveHealthController.cs:189,277
                { _tickets.RemoveAt(i); return t.Kind; }
            }
            return ConcussionTriggers.IsStimulatorCaller ? EShockKind.Other
                 : (ConcussionTriggerCfg.NativeAcoustic ? EShockKind.Acoustic : EShockKind.Other);               // PA-01-05
        }

        internal static void Adopt(Player me, IEffect native)
        {
            for (int i = 0; i < _sources.Count; i++) if (ReferenceEquals(_sources[i].Native, native)) return;      // PA-01-08: UnPauseEffect reemite o evento
            if (TraumaState.IsFainted || TraumaState.BlackoutTimers.ContainsKey(me.ProfileId)) { ConcussionNative.ForceResidue(native); return; }  // desmaio prevalece
            float peak = Mathf.Clamp01(native.Strength);
            float dur = Mathf.Max(0.5f, native.WorkStateTime);                                       // ref: ActiveHealthController.cs:277
            EShockKind kind = TakeKind(native);
            ConcussionAccumulation.OnNewSource(kind, ref peak, ref dur);                             // 034 implementa; no 033 é no-op ×1
            _sources.Add(new Source { Kind = kind, Peak = peak, Start = Time.time, Duration = dur, Native = native,
                                      Counts = kind != EShockKind.Wake && kind != EShockKind.Pulse && kind != EShockKind.Aggravation,
                                      NoRing = kind == EShockKind.Relapse });
        }

        internal static void Remove(IEffect native)                                                  // EffectResidualEvent
        {                                                                                            // PA-034-01-08: se o efeito nativo termina ANTES da fonte, a fonte continua
            if (native == null) return;                                                              // PA-01-08: null-safe
            for (int i = _sources.Count - 1; i >= 0; i--)
            {
                var s = _sources[i]; if (!ReferenceEquals(s.Native, native)) continue;
                bool early = s.Start + s.Duration - Time.time > 1f;
                if (early && !ConcussionNative.RemovalByUs && !ConcussionMeds.VanillaRemoval) s.Native = null;   // continua só nossa (aviso único no log)
                else _sources.RemoveAt(i);
            }
        }

        internal static void Tick(float now, Player me)
        {
            if (_sources.Count == 0 && _tickets.Count == 0) { VisualLevel = HearingLevel = RingLevel = MoveLevel = 0f; return; }
            float v = 1f, h = 1f, r = 1f, m = 1f;
            bool headset = me.Equipment.GetSlot(EquipmentSlot.Earpiece).ContainedItem is HeadphonesItemClass;   // ref: Player.cs:29012
            float cut = headset ? ConcussionAudioCfg.HeadsetReduction : 0f;                        // 031: só fontes acústicas
            float mask = ConcussionMeds.MaskFactorNow(now);                                          // estimulante: 1 − máscara
            for (int i = _sources.Count - 1; i >= 0; i--)
            {
                var s = _sources[i];
                float t = now - s.Start;
                if (t >= s.Duration) { ConcussionNative.ForceResidue(s.Native); _sources.RemoveAt(i); continue; }   // o nosso tempo manda: ícone acompanha
                float F = Mathf.Min(5f, s.Duration * 0.5f);
                float env = t <= s.Duration - F ? 1f : 1f - Mathf.SmoothStep(0f, 1f, (t - (s.Duration - F)) / F);
                float p = s.Peak * env * mask;
                bool acoustic = s.Kind == EShockKind.Acoustic || s.Kind == EShockKind.Relapse;
                v *= 1f - p * s.Atten;
                h *= 1f - p * s.Atten * (acoustic ? 1f - cut : 1f);
                if (!s.NoRing) r *= 1f - p * s.Atten * (acoustic ? 1f - cut : 1f);
                m *= 1f - p;                                                                         // movimento: sem atenuação de analgésico/morfina
            }
            float cap = ConcussionTriggerCfg.CombineCap;
            VisualLevel = Mathf.Min(cap, 1f - v); HearingLevel = Mathf.Min(cap, 1f - h);
            RingLevel = Mathf.Min(cap, 1f - r); MoveLevel = Mathf.Min(cap, 1f - m);
        }

        // 034 (PA-034-01-02): avisa o esforço ANTES de limpar as fontes (ele precisa ver LiveSourceCount > 0)
        internal static void OnFaintStarted() { ConcussionEffort.OnFaintStarted(); foreach (var s in _sources) ConcussionNative.ForceResidue(s.Native); _sources.Clear(); ConcussionMeds.ClearMasks(); _tickets.Clear(); }
        internal static void ResetAll() { _sources.Clear(); _tickets.Clear(); ConcussionMeds.ResetAll(); VisualLevel = HearingLevel = RingLevel = MoveLevel = 0f; }
    }

    /// <summary>ForceResidue via o nested público GClass3008 (precedente: TraumaTremor.cs:20; IEffect não expõe ForceResidue).</summary>
    internal static class ConcussionNative
    {
        internal static bool RemovalByUs;                                                                         // true só DENTRO do nosso ForceResidue (o evento residual é síncrono)
        internal static void ForceResidue(IEffect e)
        { if (e == null) return; RemovalByUs = true; try { (e as ActiveHealthController.GClass3008)?.ForceResidue(); } finally { RemovalByUs = false; } }   // ref: ActiveHealthController.cs:550 (public virtual)
        internal static void AddWorkTime(IEffect e, float extra) { (e as ActiveHealthController.GClass3008)?.AddWorkTime(extra, false); }   // ref: ActiveHealthController.cs:636 (034: estende o ícone ao acúmulo)
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionPresentation.cs — PA-01-02: calculado NA HORA, não no Tick
namespace TRLImmersiveCombatMedicine.Trauma
{
    internal static class ConcussionPresentation
    {
        internal static bool VisualSuppressionOk;     // true só se TODOS os 3 consumidores foram patchados
        internal static bool AudioSuppressionOk;      // true só se StartTinnitusEffect foi patchado
        internal static bool AudioLayerAvailable;     // nasce no 031 (camada de zunido própria pronta)

        internal static bool Visual => ConcussionTriggerCfg.Enabled && TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value
            && ConcussionShaderBundle.Status == ConcussionShaderBundle.State.Loaded && !ConcussionVisualCfg.BlockedByUpscaler   // TODO confirmar o nome real do estado "Disable With Upscaler"
            && VisualSuppressionOk;
        internal static bool Audio => ConcussionTriggerCfg.Enabled && TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value
            && AudioLayerAvailable && AudioSuppressionOk;

        // No Plugin, depois do CreateClassProcessor(...).Patch(): Patch() devolve a lista de métodos patchados
        internal static void Register(string patchClass, int patchedCount)
        {
            if (patchClass == nameof(SuppressNativeContusionVisual)) VisualSuppressionOk = patchedCount >= 3;   // Wiggle + MotionBlur + DoubleVision
            else if (patchClass == nameof(SuppressNativeTinnitus)) AudioSuppressionOk = patchedCount >= 1;
        }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionAdoptPatches.cs (trechos)
using System; using System.Collections.Generic; using System.Reflection;
using EFT; using EFT.HealthSystem; using HarmonyLib;

namespace TRLImmersiveCombatMedicine.Trauma
{
    internal static class ConcussionTypes
    {   // PA-01-03: concussão reconhecida pelo tipo aninhado NOMEADO (não por GInterface352, rótulo/alias que muda)
        internal static readonly Type Contusion = AccessTools.Inner(typeof(ActiveHealthController), "Contusion");   // ref: ActiveHealthController.cs:1097
        internal static bool IsContusion(IEffect e) => e != null && Contusion != null && Contusion.IsInstanceOfType(e);
    }

    [HarmonyPatch(typeof(Player), nameof(Player.OnHealthEffectAdded))]       // ref: Player.cs:28939 — ligado a EffectStartedEvent (:28660)
    internal static class AdoptContusionPatch
    {
        [HarmonyPostfix] static void Postfix(Player __instance, IEffect effect)
        {
            if (!ConcussionTriggerCfg.Enabled || __instance == null || !__instance.IsYourPlayer || !ConcussionTypes.IsContusion(effect)) return;   // AP-02
            ConcussionShockMeter.Adopt(__instance, effect);
        }
    }

    [HarmonyPatch(typeof(Player), nameof(Player.OnHealthEffectRemoved))]     // ref: Player.cs:29022 — ligado a EffectResidualEvent (:28661); o jogo chama com null (:26676)
    internal static class RemoveContusionPatch
    {
        [HarmonyPostfix] static void Postfix(Player __instance, IEffect effect)
        { if (__instance != null && __instance.IsYourPlayer && ConcussionTypes.IsContusion(effect)) ConcussionShockMeter.Remove(effect); }
    }

    // Supressão do visual nativo — alvos pelo NOME do tipo do componente no ctor (AP-09; MotionBlur não está nas referências)
    [HarmonyPatch]
    internal static class SuppressNativeContusionVisual
    {
        static readonly HashSet<string> Components = new HashSet<string> { "CC_Wiggle", "MotionBlur", "CC_DoubleVision" };
        static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (Type nested in typeof(EffectsController).GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
                foreach (var ctor in nested.GetConstructors())
                {
                    var p = ctor.GetParameters();
                    if (p.Length >= 2 && Components.Contains(p[1].ParameterType.Name)) { yield return AccessTools.Method(nested, "AddEffect"); break; }   // ref: EffectsController.cs:794,803
                }
        }
        [HarmonyPrefix] static bool Prefix(IEffect effect) => !(ConcussionPresentation.Visual && ConcussionTypes.IsContusion(effect));   // false = pula o visual nativo
    }

    [HarmonyPatch(typeof(BetterAudio), nameof(BetterAudio.StartTinnitusEffect))]   // ref: BetterAudio.cs:1281
    internal static class SuppressNativeTinnitus { [HarmonyPrefix] static bool Prefix() => !ConcussionPresentation.Audio; }

    [HarmonyPatch(typeof(ActiveHealthController), nameof(ActiveHealthController.DoContusion))]   // ref: ActiveHealthController.cs:4174
    internal static class DoContusionGuard
    {
        [HarmonyPrefix] static bool Prefix()
        {
            ConcussionTriggers.IsStimulatorCaller = ConcussionTriggers.CallerIsStimulator();      // PA-01-05: efeito colateral de estimulante ⇒ Other
            return !ConcussionExplosionPatch.InVanillaExplosion || ConcussionTriggers.OursBypass; // cancela só a chamada NATIVA durante a nossa explosão
        }
    }

    [HarmonyPatch(typeof(ActiveHealthController), nameof(ActiveHealthController.BluntContusion))]   // ref: ActiveHealthController.cs:4182
    internal static class BluntContusionGuard
    { [HarmonyPrefix] static bool Prefix(ActiveHealthController __instance) => !(ConcussionTriggerCfg.Enabled && ConcussionTriggerCfg.HeadHitEnabled && ConcussionTriggers.IsLocalAhc(__instance)); }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionTriggers.cs (trechos)
using System; using System.Diagnostics; using EFT; using EFT.HealthSystem; using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    internal static class ConcussionTriggers
    {
        internal static bool OursBypass, IsStimulatorCaller;

        // PA-01-01: único caminho dos gatilhos do ICM — empilha o ticket ANTES de chamar DoContusion
        internal static void ApplyNative(ActiveHealthController ahc, float duration, float strength, EShockKind kind)
        {
            if (ahc == null) return;
            ConcussionShockMeter.PushTicket(kind, strength, duration);
            OursBypass = true;
            try { ahc.DoContusion(duration, strength); }                // ignora se !IsAlive/DamageCoeff<=0 (vanilla) — o ticket vence sozinho
            finally { OursBypass = false; }
        }

        internal static bool CallerIsStimulator()                       // chamadas raras: custo irrelevante
        {
            var st = new StackTrace(2, false);
            for (int i = 0; i < Math.Min(st.FrameCount, 6); i++)
                if (st.GetFrame(i)?.GetMethod()?.DeclaringType?.Name == "Stimulator") return true;   // ref: ActiveHealthController.cs:2279 (Stimulator), :2941 (DoContusion)
            return false;
        }

        internal static bool IsLocalAhc(ActiveHealthController a) => a != null && ReferenceEquals(a, Singleton<GameWorld>.Instance?.MainPlayer?.ActiveHealthController);

        // regra de cabeça (chamada pelo 2º Postfix) — PA-01-07
        internal static void OnHeadHit(Player p, float total, EDamageType type)
        {
            if (!ConcussionTriggerCfg.Enabled || !ConcussionTriggerCfg.HeadHitEnabled || total < ConcussionTriggerCfg.HeadMinDamage) return;
            if (type == EDamageType.Explosion || type == EDamageType.GrenadeFragment || type == EDamageType.Landmine) return;   // a zona da explosão cobre
            if (TraumaState.FaintedPlayerIds.Contains(p.ProfileId) || TraumaState.BlackoutTimers.ContainsKey(p.ProfileId)) return;   // desmaio prevalece
            float peak = Mathf.Min(ConcussionTriggerCfg.MaxPerHit, 0.25f + 0.5f * Mathf.Min(1f, total / 50f));                          // provisório
            if (HasProtectiveHelmet(p)) peak *= 1f - ConcussionTriggerCfg.HelmetReduction;                                              // TODO confirmar API do capacete (ArmorComponent no slot Headwear)
            float dur = Mathf.Lerp(3f, 12f, peak / 0.8f);
            if (p.IsYourPlayer) ApplyNative(p.ActiveHealthController, dur, peak, EShockKind.Impact);
            else if (p.IsAI && ConcussionTriggerCfg.BotsEnabled) ConcussionBotShock.Apply(p, peak, dur, EShockKind.Impact);
        }

        // queda — vida útil: Bind no 1º Tick com jogador local; Unbind no ResetAll (AP-01)
        private static IHealthController _boundHc;
        internal static void Bind(Player me)
        {
            if (_boundHc != null || me?.HealthController == null) return;
            _boundHc = me.HealthController; _boundHc.ApplyDamageEvent += OnDamage;          // ref: IHealthController.cs:48 (confirmar assinatura no code-mod)
        }
        internal static void Unbind() { if (_boundHc != null) _boundHc.ApplyDamageEvent -= OnDamage; _boundHc = null; }
        private static void OnDamage(EBodyPart part, float damage, DamageInfoStruct info)
        {
            if (info.DamageType != EDamageType.Fall || !ConcussionTriggerCfg.FallEnabled || damage < ConcussionTriggerCfg.FallMinDamage) return;
            var me = Singleton<GameWorld>.Instance?.MainPlayer; if (me == null) return;
            float peak = Mathf.Min(ConcussionTriggerCfg.MaxPerHit, 0.2f + 0.6f * Mathf.Min(1f, damage / 60f));                          // provisório
            ApplyNative(me.ActiveHealthController, Mathf.Lerp(3f, 10f, peak / 0.8f), peak, EShockKind.Fall);
        }
        internal static bool HasProtectiveHelmet(Player p) => false;                          // TODO (§7): ArmorComponent do slot Headwear
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionHeadHitPatch.cs — 2º Postfix: não mexe nos return's do desmaio (PA-01-07)
[HarmonyPatch(typeof(Player), "ApplyDamageInfo")]                     // ref: Player.cs:30463 (virtual; patch na base, como o do desmaio)
internal static class ConcussionHeadHitPatch
{
    [HarmonyPriority(Priority.VeryLow)]
    static void Postfix(Player __instance, DamageInfoStruct damageInfo, EBodyPart bodyPartType, float absorbed)   // 'absorbed' = nome real (:30463)
    {
        if (bodyPartType != EBodyPart.Head || __instance == null || !__instance.HealthController.IsAlive) return;
        if (!TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value) return;
        float now = Time.time;
        if (TraumaState.LastFaintAt.TryGetValue(__instance.ProfileId, out float t) && now - t < 0.05f) return;   // o desmaio deste mesmo hit prevalece
        ConcussionTriggers.OnHeadHit(__instance, damageInfo.Damage + absorbed, damageInfo.DamageType);          // dano TOTAL = passou + absorvido
    }
}
// HealthPatches.cs, ramo shouldFaint (UMA linha acrescentada, antes do 'return;'):
//     TraumaState.LastFaintAt[id] = now; ConcussionShockMeter.OnFaintStarted();
```

```csharp
// modded-V5/Patches/Trauma/ConcussionExplosionPatch.cs (trechos)
using System; using System.Linq; using System.Reflection; using EFT; using HarmonyLib; using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    [HarmonyPatch]
    internal static class ConcussionExplosionPatch
    {
        internal static bool InVanillaExplosion;
        // Resolvido por VARREDURA (AP-09): extensão estática "Explosion" cujo 1º parâmetro é IExplosiveItem
        static MethodBase TargetMethod() =>
            typeof(Player).Assembly.GetTypes().SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static))
                .FirstOrDefault(m => m.Name == "Explosion" && m.GetParameters().Length > 0 && m.GetParameters()[0].ParameterType == typeof(IExplosiveItem));   // ref: GClass2085.cs:299

        [HarmonyPrefix] static void Prefix(IExplosiveItem grenadeItem) { InVanillaExplosion = ConcussionTriggerCfg.Enabled && ConcussionTriggerCfg.GrenadeEnabled && grenadeItem != null && !grenadeItem.IsDummy; }
        [HarmonyFinalizer] static void Finalizer() { InVanillaExplosion = false; }               // sempre limpa (AP-07/08)

        [HarmonyPostfix] static void Postfix(IExplosiveItem grenadeItem, Vector3 explosionPosition)
        {
            if (!ConcussionTriggerCfg.Enabled || !ConcussionTriggerCfg.GrenadeEnabled || grenadeItem == null || grenadeItem.IsDummy) return;   // GClass2085.cs:301
            Vector3 c = grenadeItem.Contusion;                                                  // x raio forte, y raio zero (vanilla), z duração máxima — :250
            float x = c.x, y = c.y, z = c.z;
            if (z <= 0f || y <= 0f) return;                                                      // escopo: todo IExplosiveItem com concussão (granada, claymore, armadilha, artilharia)
            float reach = Mathf.Max(y * ConcussionTriggerCfg.WeakReachFactor, grenadeItem.MaxExplosionDistance * 1.4f);   // aproximação (§7)
            var gw = Singleton<GameWorld>.Instance; if (gw == null) return;
            var list = gw.AllAlivePlayersList;                                                   // PA-01-03: membro de instância (GameWorld.cs:556)
            for (int i = list.Count - 1; i >= 0; i--)
            {
                var p = list[i];
                float d = Vector3.Distance(p.Position, explosionPosition);
                float I = Zone(d, x, y, reach);
                if (I <= 0.05f) continue;
                I *= WallFactor(p, explosionPosition, d, y);                                     // 1 Linecast por jogador (GrenadeObstaclesColliderMask)
                float dur = z * I;
                if (dur < 1.5f) continue;
                if (p.IsYourPlayer) ConcussionTriggers.ApplyNative(p.ActiveHealthController, dur, I, EShockKind.Acoustic);
                else if (p.IsAI && ConcussionTriggerCfg.BotsEnabled && !IgnoresGrenade(p)) ConcussionBotShock.Apply(p, I, dur, EShockKind.Acoustic);   // GRENADE_DAMAGE_IGNORE (:314)
            }
        }
        internal static float Zone(float d, float x, float y, float reach) { /* forte=1; média 1→mid; fraca mid→0 em [y, reach] — ver §6 */ return 0f; }
        static float WallFactor(Player p, Vector3 pos, float d, float y) => 1f;                  // forte/média × fator; fraca exige LOS
        static bool IgnoresGrenade(Player bot) => false;                                         // lê BotOwner.Settings...Mind.GRENADE_DAMAGE_IGNORE
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionMedPatches.cs (trechos) — PA-01-04
[HarmonyPatch]
internal static class MedResidueHook
{
    static MethodBase TargetMethod() => AccessTools.Method(typeof(ActiveHealthController).GetNestedType("MedEffect", BindingFlags.NonPublic), "Residue");   // ref: :1863
    internal static string CurrentTemplateId;
    [HarmonyPrefix] static void Prefix(object __instance)
    {
        CurrentTemplateId = null;
        if (!ConcussionTriggerCfg.Enabled) return;
        if (!ConcussionMeds.TryRead(__instance, out string tpl, out bool hasContusion, out float contusionSec, out float painSec) || !hasContusion) return;   // lê MedItem.TemplateId e DamageEffects (TODO confirmar membros)
        CurrentTemplateId = tpl;
        ConcussionMeds.OnMedUsed(tpl, contusionSec, painSec);       // roda 1x por uso, mesmo SEM concussão ativa: atenuação + máscara + proteção do 034
    }
    [HarmonyFinalizer] static void Finalizer() { CurrentTemplateId = null; }
}

[HarmonyPatch]
internal static class ContusionForceResiduePatch
{
    static MethodBase TargetMethod() => AccessTools.Method(typeof(ActiveHealthController).GetNestedType("Contusion", BindingFlags.NonPublic), "ForceResidue");   // ref: :1102
    [HarmonyPrefix] static bool Prefix()
        => !(MedResidueHook.CurrentTemplateId != null && ConcussionTriggerCfg.RealisticMeds);    // com contexto de remédio e realismo ligado: NÃO remove (a atenuação já foi aplicada)
}

// ConcussionMeds (resumo da lógica): Rules por TemplateId (§3). OnMedUsed:
//   Analgesic/Morphine -> Atten nas fontes VIVAS (visual/som; movimento não);
//   Stimulant          -> máscara global (1−60%) por dur; no fim cria fonte de REBOTE (Kind.Other, Counts=false, 40% do pico mascarado, ~8 s);
//   Protection(tpl)    -> ProtectedUntil = max(ProtectedUntil, now + seg)  — lido pelo 034; bálsamo e Grizzly = 0.
// Membros públicos para o 034 (PA-034-01-09): static float ProtectedUntil; static bool IsProtected(float now) => now < ProtectedUntil;
// static bool VanillaRemoval  (true só durante o Contusion.ForceResidue que o jogo executa com 'Realistic Meds' desligado — evita que o Remove() mantenha a fonte)
```

```csharp
// modded-V5/Patches/Trauma/ConcussionAccumulation.cs — gancho do 034 (no 033 é no-op)
internal static class ConcussionAccumulation
{
    internal static void OnNewSource(EShockKind kind, ref float peak, ref float duration) { /* 034: contador + multiplicadores por número da concussão */ }
}
```

## 6. Fluxo de dados

```
GATILHOS (todos passam por ApplyNative = ticket + DoContusion)
 explosão ─▶ Explosion (Prefix: InVanillaExplosion; DoContusion NATIVO cancelado) ─▶ vanilla (dano) ─▶ Postfix: 3 zonas por jogador/bot vivo
              └▶ humano local: ApplyNative(Acoustic)   └▶ bot: ConcussionBotShock.Apply ─▶ TraumaBotDaze (028) + cambaleio/tropeço (032)
 cabeça ─▶ ApplyDamageInfo ─▶ (ICM, Postfix Low) decide DESMAIO ─▶ (ICM, 2º Postfix VeryLow) se não desmaiou e tipo ≠ explosivo: OnHeadHit ─▶ ApplyNative(Impact)
 queda ─▶ ApplyDamageEvent(Fall) ─▶ OnDamage(dano > limiar) ─▶ ApplyNative(Fall)
 mina / luz e som / zona / outro mod ─▶ DoContusion NATIVO ─▶ Acoustic (padrão)     estimulante (colateral) ─▶ DoContusion NATIVO ─▶ Other
 despertar (027) ─▶ ApplyNative(Wake) uma vez

ADOÇÃO
 DoContusion ─▶ AddEffect<Contusion>(delay 0,1 s) ─▶ [+0,1 s] EffectStartedEvent ─▶ Player.OnHealthEffectAdded
        ├▶ (dentro do método original) method_88 ─▶ StartTinnitusEffect ─ Prefix(PresentingAudio) ─▶ PULADO
        ├▶ EffectsController consumidores ─ Prefix(PresentingVisual) ─▶ PULADOS
        └▶ [Postfix] Adopt: dedupe por referência; tipo = ticket(força, duração) ou padrão; ConcussionAccumulation.OnNewSource

MEDIDOR (por Tick; Plugin.Update antes do ConcussionPrototype.Tick)
 fontes ─▶ Visual / Hearing(headset só Acoustic/Relapse) / Ring(ignora NoRing) / Move = 1 − Π(1 − pico·env·máscara·atenuação)    env: constante, fade nos últimos min(5 s, dur/2)
   ├▶ 030 (imagem)   ├▶ 031 (som + contrato SFT)   ├▶ 032 (movimento)   └▶ 034 (Level(kindMask))
   fim da fonte ─▶ ForceResidue ─▶ EffectResidualEvent ─▶ Remove (ícone some junto)

REMÉDIOS
 uso do item ─▶ MedEffect.Residue (Prefix, 1x por uso) ─▶ OnMedUsed: atenuação (vivas) / máscara+rebote (estimulante) / proteção (034)
              └▶ method_16<Contusion> ─▶ Contusion.ForceResidue (Prefix: remédio+Realistic ⇒ false; a concussão NÃO é removida)

DESMAIO: shouldFaint ─▶ LastFaintAt + OnFaintStarted: fontes limpas + ForceResidue; Adopt durante desmaio ⇒ ForceResidue imediato
```

**Zonas (fórmula):** `dForte = max(Strong Zone, 1,33·x)`; `d ≤ dForte` ⇒ 1,0; `dForte < d ≤ y` ⇒ `Lerp(1, mid, (d−dForte)/(y−dForte))`; `y < d ≤ reach` ⇒ `mid·(1 − (d−y)/(reach−y))`; acima ⇒ 0. Duração = `z · I`. A linha de visão usa `Physics.Linecast(posição, cabeça, LayerMaskClass.GrenadeObstaclesColliderMask)`: forte/média × `Wall Factor`; fraca = 0 sem visão.

**Autoridade em coop:** o Postfix roda **no mesmo método** que roda o vanilla, então herda o **mesmo local de execução** da chamada nativa de `DoContusion` (`GClass2085.cs:262`): cada máquina aplica ao **seu** jogador local e o host trata os bots (`BotPlayerBridge.ApplyDamageInfo`, **confirmar no code-mod**). O filtro é `IsYourPlayer` / `IsAI` com `BotOwner`.

## 7. Riscos e dependências

- **Alvos ofuscados por assinatura (AP-09).** `Explosion` (extensão estática em classe ofuscada) e os 3 consumidores visuais (`ClassNNN` aninhados) são resolvidos por **nome do método + tipo do 1º parâmetro** e **nome do tipo do componente no ctor**. Se um alvo não resolve, o Harmony pula o patch, o ICM loga **um** erro e a `Register(...)` deixa `VisualSuppressionOk/AudioSuppressionOk = false` ⇒ `Presenting* = false`: o vanilla manda e o ICM **não** apresenta (sem efeito duplicado).
- **Apresentação dependente do 031.** `PresentingAudio` só vale com a camada de zunido do 031 pronta (`AudioLayerAvailable`); no build conjunto os dois entram juntos.
- **`ContusionDistance` não chega ao cliente.** Alcance da zona fraca **aproximado**: `max(y × 2,5; MaxExplosionDistance × 1,4)` ⇒ RGD-5 10 m, F-1 **10 m** (servidor: 12), M67 11,2 m, VOG-17 8,4 m. **TODO confirmar** se `IExplosiveItem` expõe o valor em runtime.
- **Escopo do `Explosion`.** Vale para granada, claymore, armadilha de mapa e artilharia (todo `IExplosiveItem` com `Contusion.z > 0`); `IsDummy` retorna cedo; bots com `GRENADE_DAMAGE_IGNORE` são pulados.
- **Interação com o desmaio (ordem).** O Postfix do desmaio é `Priority.Low`; o da cabeça é `VeryLow` e **não** altera os `return`s. O Harmony roda o Postfix mesmo com Prefix `false` (hit bloqueado em desmaiado): `OnHeadHit` tem a própria guarda e a janela de 0,05 s do `LastFaintAt`.
- **Remédios.** `MedEffect.Residue` é o ponto único de uso (inclui estimulantes). `method_16` só remove um efeito e só se ele existir; por isso o gancho de uso é o `Residue`, não o `ForceResidue`. O `Contusion.ForceResidue` também é chamado por `Stimulator.method_6` para outros buffs: só age com o contexto de `Residue` ligado. **TODO confirmar** acesso a `DamageEffects`/`MedItem` em runtime (fallback: tabela do §3). O bálsamo continua atenuando como analgésico na 033; só **não** protege a sub-concussão (034).
- **Efeito empilhado.** `Contusion` é empilhável: **uma** chamada de `DoContusion` por gatilho por jogador; a janela de 15 s do 034 agrupa explosões; `Max Shock Per Hit` limita golpes.
- **Capacete.** `HasProtectiveHelmet` é stub (`false`) até confirmar `ArmorComponent` no slot `Headwear` ([Player.cs:26064](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L26064)).
- **Mod do mesmo escopo.** BringBackConcussion foi removido pelo usuário. Se for reinstalado, soma com o ICM: documentar.
- **FIKA.** `ObservedPlayer.OnHealthEffectAdded` é só remoto (filtrado por `IsYourPlayer`); nenhum pacote novo.
- **Desempenho.** Os Prefixes de supressão são comparações de bool; `CallerIsStimulator` (`StackTrace`) roda só em `DoContusion` (raro); o Postfix da explosão itera `AllAlivePlayersList` **uma vez por explosão** com 1 `Linecast` por jogador; o `Tick` do medidor sai cedo sem fontes.
- **Dependência do 027:** a concussão de despertar usa `ApplyNative(..., Wake)` (atualiza a spec técnica do 027, §4).
- **Dependência do 034:** `ConcussionAccumulation.OnNewSource`, `RingLevel`, `Level(kindMask)` e `ConcussionMeds.ProtectedUntil` são os pontos de extensão.

## 8. Checklist de implementação

- [x] `ConcussionShockMeter.cs` (fontes, tickets, 4 níveis, fade, `Level`, `ResetAll`) + `ConcussionNative`.
- [x] `ConcussionPresentation.cs` (Visual/Audio calculados na hora, `Register`) e ligação no `Plugin` após `PatchAll` (contagem dos patches de supressão).
- [x] `ConcussionTriggerCfg.cs` (cache por `SettingChanged`) + 21 `ConfigEntry` da seção 17 + `PROPRIEDADES.md`.
- [x] `ConcussionAdoptPatches.cs` (adoção idempotente, `OnHealthEffectRemoved(null)`, supressão por nome de tipo, zunido, `DoContusion`, `BluntContusion`).
- [x] `ConcussionExplosionPatch.cs` (varredura, `IsDummy`, zonas, parede/LOS, humano e bot).
- [x] `ConcussionMeds.cs` + `ConcussionMedPatches.cs` (`Residue`, `ForceResidue`, tabela por `TemplateId`, atenuação, máscara, rebote, proteção).
- [x] `ConcussionTriggers.cs` + `ConcussionHeadHitPatch.cs` (+ 1 linha no ramo `shouldFaint`; `TraumaState.LastFaintAt`), queda com `Bind`/`Unbind`, despertar.
- [x] `ConcussionBotShock.cs`, `ConcussionAccumulation.cs` (no-op) e `TraumaBotDaze.Begin(..., fator)`.
- [x] 030: `ConcussionPrototype` lê o nível do medidor; tecla de teste = fonte de teste (`Test`); remover envelope próprio, **ADS Multiplier** e saída pós-duração (decisões 2026-11-11). `Plugin.Update`: `ConcussionShockMeter.Tick` **antes** de `ConcussionPrototype.Tick`.
- [x] `TraumaState.ResetAll`/`TraumaPurge` (fontes, tickets, máscaras, `Unbind`).
- [ ] Atualizar a spec técnica do 027 (despertar = `ApplyNative(..., Wake)` único).
- [x] `dotnet build -c Release` sem erros (parte 1 do build conjunto; 1 aviso esperado `AudioLayerAvailable`, que some com a parte 031). O build único com 031/032/034 e o `/compile-mod` ficam para o fim.
- [ ] Teste 1 (sem duplicar): **1ª** granada da raid a 1 m, com FSR e sem; só a imagem/zunido do ICM (nenhum nativo); ícone presente e some com o nível; headset reduz só o som.
- [ ] Teste 2 (zonas): RGD-5 a 1/3/6/10 m; parede; log do nível e da duração; F-1/M67; claymore.
- [ ] Teste 3 (cabeça): tiro leve/forte, com/sem capacete; corpo sem efeito; **desmaio prevalece**; fragmento de granada **não** gera concussão de cabeça; golpe desmaiado sem acúmulo.
- [ ] Teste 4 (remédios): ibuprofeno, morfina, estimulante (+rebote), bálsamo (atenua, não protege), Grizzly (nada); uso **sem concussão ativa** registra a proteção; "Realistic Meds" desligado = remove.
- [ ] Teste 5 (estado/coop/bots): sair da raid com choque (3×); host/cliente; bots; mina e luz e som adotadas como acústicas; efeito colateral de estimulante como `Other`; **pausar e retomar** com concussão ativa não duplica fontes.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | `ConcussionShockMeter.ResetAll`, `ConcussionTriggers.Unbind`, tickets e máscaras zerados em `TraumaState.ResetAll` (início e fim de raid); `Finalizer`s limpam `InVanillaExplosion`/`CurrentTemplateId`; `TraumaPurge` audita. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | Adoção, remoção, queda e `BluntContusion` filtram `IsYourPlayer`/`IsLocalAhc`; explosão filtra `IsYourPlayer` e `IsAI` (host); `ObservedPlayer` (remoto) fora; nenhum pacote. |
| 3 | Alvos ofuscados/virtuais por assinatura; TODOS os overrides auditados — AP-03 | ✅ | §2: `OnHealthEffectAdded/Removed` virtuais com 1 override (`ObservedPlayer`, remoto — grep nos dois dumps); `ApplyDamageInfo` virtual patchado na base; `Explosion`, 3 consumidores resolvidos por assinatura/nome de componente; `Contusion.ForceResidue` = override local (TODO `il-index overrides`). |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | `DoContusion` (API do jogo, guarda `IsAlive`), `ForceResidue` (público virtual), eventos do efeito; sem escrita em campo interno; empilhamento mapeado (1 chamada por gatilho) e máquina de estados (Added/Started/Residual/Removed, `UnPauseEffect`) documentada na §0. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `ResetAll` + `Finalizer`s; morte → efeito residual + `ResetAll`; alt-F4: N/A. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | ✅ | §3 (neutro = vanilla; leitura por cache/evento; tabela de remédios por `TemplateId`). |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | ✅ | O nosso `DoContusion` (via `ApplyNative`) passa pelo Prefix de `DoContusion` com `OursBypass`; `try/finally` garante limpeza; `Finalizer` da explosão. |
| 8 | Flags/caches de intercept validados contra o contexto atual — AP-08 | ✅ | O tipo da fonte **não** usa flag estático de contexto (tickets por força/duração com expiração de 1 s); `Presenting*` calculado na hora; `Adopt` revalida desmaio e deduplica. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump; "não existe" conferido no `types-index.json` — AP-09 | ✅ | Linhas conferidas na review 01 e nesta revisão: `ActiveHealthController.cs:189,217,277,542,572-583,585-640,1097,1102,1863-1930,2279,2941,3516-3541,3626-3634,4174-4189`, `Player.cs:26676,28660-28661,28939,28982-29020,30463,30481`, `EffectsController.cs:794-830,1398-1400`, `GClass2085.cs:134,250-262,299-314,362`, `GClass2080.cs:20-70`, `BetterAudio.cs:1281`, `IEffect.cs`, `GameWorld.cs:556`, `ObservedPlayer.cs:738,748`. Aliases em `consolidated-mappings.txt:1970,2012` só como rótulo (não pinados). Pendentes (TODO): `ContusionDistance`, API do capacete, `DamageEffects`/`MedItem`, `IHealthController.ApplyDamageEvent`, `il-index overrides`. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT como lever. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote novo; o desvio/queda é movimento real já sincronizado pelo FIKA (item 032) e a concussão é local. |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-11 | Revisão técnica 01 aplicada (11 pontos): tickets de tipo (evento é de **início**), `Presenting*` calculado na hora e separado em visual/áudio, stubs compiláveis (tipo `Contusion` por nome, `MotionBlur` por nome, `GameWorld` de instância), remédios por `Residue` com tabela por `TemplateId`, fontes nativas acústicas por padrão, escopo do `Explosion`, 2º Postfix de cabeça sem fragmento de granada, adoção idempotente, arquivos/stubs faltantes e pontos de extensão do 034. Decisões do usuário: bálsamo e Grizzly sem proteção (eTG-change 120 s), mina/luz e som acústicas, fragmento fora da concussão de cabeça |
| 2026-11-11 | Ajustes vindos da review técnica 01 do **034**: `Remove` mantém a fonte quando o efeito nativo termina antes (flags `RemovalByUs`/`VanillaRemoval`), `OnFaintStarted` avisa o esforço antes de limpar as fontes, `ConcussionNative.AddWorkTime`, `ConcussionMeds.IsProtected/ProtectedUntil` |
| 2026-11-11 | Ajuste vindo da review técnica 01 do **031**: o medidor lê `ConcussionAudioCfg.HeadsetReduction` (a opção vive na seção 15, Áudio) |
