# 033 — Gatilhos automáticos da concussão · Review Técnica 01

**Mod:** TRL-ImmersiveCombatMedicine
**Spec técnica revisada:** [033-gatilhos-automaticos-concussao-02-spec-tech.md](033-gatilhos-automaticos-concussao-02-spec-tech.md)
**Data:** 2026-11-11

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 11 · Total: 11

**Conferido e correto na spec (não vira ponto):** `DoContusion`/`BluntContusion` (`ActiveHealthController.cs:4174-4189`), `Contusion` nested protected com `ForceResidue` (`:1097-1105`), `AddEffect` sem mesclar `IStackable` (`:3516-3541`), `Player.method_88` (`Player.cs:29013-29020`), `StartTinnitusEffect(float, AudioClip)` público de instância (`BetterAudio.cs:1281`), `Explosion(this IExplosiveItem, Vector3, string, …)` (`GClass2085.cs:299`), fórmula da concussão (`GClass2085.cs:250-262`), `ApplyDamageInfo(…, float absorbed)` com `BluntContusion` (`Player.cs:30463`, chamada em `:30481`), `TraumaState.IsFainted/FaintedPlayerIds/BlackoutTimers` (`TraumaState.cs:18,25,36`), `ConcussionShaderBundle.Status/State`, `ConfigMasterEnabled`. Auditoria de overrides (AP-03): `OnHealthEffectAdded/Removed` só têm override em `ObservedPlayer` (`ObservedPlayer.cs:738,748`, jogador remoto) — a decisão de filtrar por `IsYourPlayer` está certa. A guarda de `DoContusion` dentro de `Explosion` é segura: a única chamada de `DoContusion` ali é a de `GClass2085.cs:262`; `ApplyLightAndSoundHealthEffects` é chamado **sem** `contusionSettings` (`GClass2085.cs:362`, `GClass2080.cs:64-70`).
**Não verificado nesta review:** `ObservedPlayer.cs`, `BotPlayerBridge.cs:36-43`, `IHealthController.cs:48`, `Player.cs:28341-28345` (citados na spec) e o corpo de `TraumaEngine` — conferir no `/code-mod`.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🔴 Bloqueador | `OnHealthEffectAdded` dispara no **início** do efeito (após 0,1 s), não na criação: o contexto de tipo se perde | ✅ Resolvido |
| PA-01-02 | C — Erro de Lógica | 🔴 Bloqueador | `Presenting` só é calculado no Tick: na 1ª concussão o visual e o zunido nativos escapam | ✅ Resolvido |
| PA-01-03 | C — Erro de Lógica | 🟡 Importante | Stubs não compilam no 4.0 (`IContusion`, `MotionBlur`, `GameWorld.AllAlivePlayersList` estático, nomes `__0/__1`) | ✅ Resolvido |
| PA-01-04 | A — Gap | 🟡 Importante | Remédios: duração da concussão é 0 em 5 de 9 itens, e o uso do remédio sem concussão ativa não passa pelo gancho | ✅ Resolvido |
| PA-01-05 | B — Edge Case | 🟡 Importante | Fontes nativas sem contexto viram `Other` (headset não age), contra a spec funcional (mina e luz e som são acústicas) | ✅ Resolvido |
| PA-01-06 | A — Gap | 🟡 Importante | `Explosion` serve a granada, claymore, artilharia e armadilhas de mapa: escopo e exceções do vanilla indefinidos | ✅ Resolvido |
| PA-01-07 | B — Edge Case | 🟡 Importante | `OnHeadHit` "ao final" do Postfix existente é pulado por `return`s do desmaio; fragmento de granada duplica a zona | ✅ Resolvido |
| PA-01-08 | B — Edge Case | 🟡 Importante | Evento de início pode repetir (`UnPauseEffect`) e `OnHealthEffectRemoved(null)` existe: adoção precisa ser idempotente | ✅ Resolvido |
| PA-01-09 | A — Gap | 🟡 Importante | Faltam arquivos, stubs e pontos de chamada que os stubs usam (`ConcussionTriggerCfg`, `ConcussionMeds`, `Tick`, queda…) | ✅ Resolvido |
| PA-01-10 | A — Gap | 🟡 Importante | Sem pontos de extensão para o 034 e para o acúmulo (tipos de fonte, zunido por fonte, contador e multiplicadores) | ✅ Resolvido |
| PA-01-11 | A — Gap | 🟢 Menor | Linhas citadas com deriva de 1 e nomes de parâmetro Harmony frágeis | ✅ Resolvido |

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

**`OnHealthEffectAdded` dispara no início do efeito (após 0,1 s), não na criação: o contexto de tipo se perde**

**Problema:** A spec (§0, §1.2, §2, §5 `AdoptContusionPatch`) trata `Player.OnHealthEffectAdded` como "efeito adicionado" e usa o campo estático `ConcussionShockMeter.Context` (ligado no Prefix de `Explosion`/gatilhos e limpo no `Finalizer`) para tipar a fonte. Mas `Player` liga esse método a **`EffectStartedEvent`** e `OnHealthEffectRemoved` a **`EffectResidualEvent`** (`Player.cs:28660-28661`). `DoContusion` cria o efeito com `delay = 0,1 s` (`ActiveHealthController.cs:4177-4180`); a criação dispara `EffectAddedEvent` na hora (`:585-596`), mas `EffectStartedEvent` só sai na transição Added→Started (`:542`), 0,1 s depois. Quando o Postfix de adoção roda, o `Finalizer` da explosão e o `finally` do `OursBypass` já zeraram `Context` ⇒ **toda** fonte nativa é adotada como `Other`.

**Por que importa:** a redução do headset (só acústica), o tipo "impacto/queda/despertar" e todos os critérios com "o log informa o tipo da fonte" ficam errados; o headset nunca reduz a granada. O padrão `Context` estático da spec não funciona com um evento assíncrono.

**Sugestão:** trocar o `Context` por **tickets pendentes**: `ConcussionShockMeter.PendingKinds` (lista curta de `{Kind, Strength, WorkTime, ExpiresAt}`), preenchida por um helper único `ConcussionTriggers.ApplyNative(ActiveHealthController ahc, float duration, float strength, EShockKind kind)` que **empilha o ticket e só então** chama `ahc.DoContusion(duration, strength)` (com `OursBypass` só durante a chamada). No `Adopt`, consumir o primeiro ticket com `|Strength − s| < 0,001`, `|WorkStateTime − d| < 0,01` e `Time.time < ExpiresAt` (1 s); sem ticket ⇒ tipo pela regra do PA-01-05. Remover `Context` e o `Finalizer` que o limpa (o `Finalizer` de `InVanillaExplosion` continua). Corrigir §0 (linha do `OnHealthEffectAdded`), §1.2, §2, o diagrama da §6 ("EffectStarted/Residual") e a evidência do check 8 da §9. `OnHealthEffectRemoved` (residual) continua servindo para encerrar a fonte, inclusive quando o `ForceResidue` é nosso.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** Tickets pendentes `{tipo, força, duração, expira em 1 s}` empilhados por `ConcussionTriggers.ApplyNative` antes do `DoContusion`; `Adopt` casa por força e duração. Contexto estático removido. Spec técnica §0, §1.2, §2, §5 e §6 corrigidas (eventos de início/residual).

---

### PA-01-02 · C — Erro de Lógica · 🔴 Bloqueador — ✅ Resolvido em 2026-11-11

**`Presenting` só é calculado no Tick: na 1ª concussão o visual e o zunido nativos escapam**

**Problema:** No stub de `ConcussionShockMeter`, `Presenting` é atribuído **dentro de `Tick`** e zerado em `ResetAll`; a §7 diz que o `Tick` "roda só com fontes vivas". Os Prefixes de supressão (`SuppressNativeContusionVisual`, `SuppressNativeTinnitus`) leem `Presenting`. Na primeira concussão da raid ainda não há fonte, `Tick` nunca rodou e `Presenting == false` ⇒ o visual nativo é aplicado e, pior, `Player.OnHealthEffectAdded` chama `method_88` → `StartTinnitusEffect` (`Player.cs:28982-28985, 29013-29020`) **antes** de o Postfix de adoção existir (o tinnitus é chamado dentro do próprio método original).

**Por que importa:** exatamente o cenário que o critério "sem efeito duplicado" pede (a 1ª granada da raid) mostra a imagem nativa, ouve o zunido nativo e o do ICM. Também falta separar quem é dono de quê: suprimir o zunido nativo sem o 031 ativo deixa o jogador sem zunido, e suprimir o visual com o 030 suspenso (ex.: "Disable With Upscaler") deixa sem visual nenhum.

**Sugestão:** transformar em propriedades **calculadas na hora** (baratas), independentes do Tick: `PresentingVisual => Cfg.Enabled && Master.Value && ConcussionShaderBundle.Status == State.Loaded && !ConcussionVisualCfg.DisabledByUpscaler && SuppressionPatchesApplied` e `PresentingAudio => Cfg.Enabled && Master.Value && AudioLayerAvailable && SuppressionPatchesApplied` (o `AudioLayerAvailable` nasce no 031). `SuppressNativeContusionVisual` usa `PresentingVisual`; `SuppressNativeTinnitus` usa `PresentingAudio`. Implementar de fato a "flag de sanidade por patch aplicado" que a §7 promete: após `PatchAll`, conferir com `Harmony.GetPatchedMethods()` (ou contagem de `TargetMethods()` não vazia) cada alvo de supressão e gravar `SuppressionPatchesApplied`; sem isso, nada é suprimido nem apresentado. Mostrar a lógica no stub (hoje ela só existe em prosa).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `PresentingVisual` e `PresentingAudio` agora são propriedades calculadas na hora (`ConcussionPresentation`), com registro real de sanidade dos patches de supressão após `PatchAll`. Spec técnica §1.4, §5, §7.

---

### PA-01-03 · C — Erro de Lógica · 🟡 Importante — ✅ Resolvido em 2026-11-11

**Stubs não compilam no 4.0 (`IContusion`, `MotionBlur`, `GameWorld.AllAlivePlayersList` estático, nomes `__0/__1`)**

**Problema:** (a) `IContusion` e `IEffect.Type` aparecem como `effect is IContusion`; no 4.0 o tipo é `GInterface352` (o alias `IContusion` é rótulo do 4.1, `consolidated-mappings.txt:1970`) — o stub não compila e pinar `GInterface352` viola o AP-09. (b) `typeof(MotionBlur)` e `typeof(CC_Wiggle)` em `SuppressNativeContusionVisual`: `CC_Wiggle`/`CC_DoubleVision` estão no Assembly-CSharp (`CC_Wiggle.cs`, `CC_DoubleVision.cs`), mas `MotionBlur` **não está** no dump nem no csproj do ICM (nenhuma `Reference` de pós-processamento). (c) `GameWorld.AllAlivePlayersList` é **membro de instância** (`GameWorld.cs:556`), o stub o usa como estático. (d) `Postfix(IExplosiveItem __0, Vector3 __1)` usa índices; o Harmony aceita, mas a assinatura real tem nomes (`grenadeItem`, `explosionPosition`, `GClass2085.cs:299`).

**Por que importa:** o stub é "compilável" por contrato da skill; o `/code-mod` herda erros de compilação e, pior, um filtro `is` que nunca casa deixa a supressão silenciosamente inerte.

**Sugestão:** reconhecer o efeito de concussão por **tipo aninhado nomeado**: `static readonly Type Contusion = AccessTools.Inner(typeof(ActiveHealthController), "Contusion")` e `Contusion.IsInstanceOfType(effect)` (o nome `Contusion` é o da classe `ActiveHealthController.cs:1097`, igual ao uso já feito para `Tremor` em `TraumaTremor`). Para os 3 consumidores, comparar `ctor.GetParameters()[1].ParameterType.Name` com `"CC_Wiggle"`, `"MotionBlur"`, `"CC_DoubleVision"` (sem `typeof`). Usar `Singleton<GameWorld>.Instance.AllAlivePlayersList`. Nomear os parâmetros do Postfix `grenadeItem` e `explosionPosition`. Manter `ActiveHealthController.GClass3008` **apenas** para `ForceResidue` com a mesma nota de precedente de `TraumaTremor.cs:20` (ou chamar `ForceResidue` por reflexão cacheada, como `BandAidNetworkHandler.cs:742`).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** Concussão reconhecida por tipo aninhado nomeado (`AccessTools.Inner`), consumidores por nome do componente no ctor (sem `typeof(MotionBlur)`), `GameWorld` por instância, parâmetros nomeados `grenadeItem`/`explosionPosition`; `GClass3008` só em `ForceResidue` (precedente `TraumaTremor.cs:20`). Spec técnica §5.

---

### PA-01-04 · A — Gap · 🟡 Importante — ✅ Resolvido em 2026-11-11

**Remédios: a duração da concussão é 0 em 5 de 9 itens, e o uso do remédio sem concussão ativa não passa pelo gancho**

**Problema:** (a) A §3 manda tirar a duração do mascaramento do estimulante de `DamageEffects[Contusion].Duration`. No `items.json`, `effects_damage.Contusion.duration` é **0** em morfina, ibuprofeno, bálsamo, eTG-change e Grizzly; só Propital (240), Trimadol (180), adrenalina (60) e PNB (40) têm valor. O efeito analgésico real do item está em `effects_damage.Pain.duration` (morfina 300, ibuprofeno 280, bálsamo 350; Propital 240, adrenalina 60, Trimadol 180). eTG-change e PNB não têm `Pain`. (b) O item 034 (decisão do usuário: "remédios protegem da sub-concussão enquanto fazem efeito") precisa saber que **um remédio foi usado mesmo sem concussão ativa**. Mas `MedEffect.Residue` só chama `method_16<Contusion>` → `ForceResidue()` quando há um efeito ativo (`ActiveHealthController.cs:3626-3634`, `FindActiveEffect`); sem efeito ativo `ForceResidue` nunca é chamado e o gancho do stub (`ContusionForceResiduePatch`) não dispara. (c) `method_16` remove **um só** efeito (o primeiro encontrado), mas `Contusion` é empilhável (`IStackable`); a spec não diz que a atenuação vale para todas as fontes vivas.

**Por que importa:** o mascaramento do estimulante e a proteção do 034 ficam com duração 0 ou não disparam; a morfina e o ibuprofeno "protegeriam" por 0 s.

**Sugestão:** mover o gancho de uso para o **Prefix de `MedEffect.Residue`** (`:1863`): ali ler `MedItem.TemplateId` e `HealthEffectsComponent_0.DamageEffects`; se o item tem entrada `Contusion` (mesmo sem concussão ativa) e `Bool_2 == false`, chamar `ConcussionMeds.OnMedUsed(templateId, protectionSeconds)`. A duração = `max(DamageEffects[Contusion].Duration, DamageEffects[Pain].Duration)`; se continuar 0 (eTG-change, Grizzly), usar tabela por `TemplateId` (Grizzly = 0, sem proteção; eTG-change = valor a decidir, proposta 120 s — `<!-- decisão do usuário -->`). O `ForceResidue` do `Contusion` continua sendo só o ponto de "converter remoção em atenuação" e a atenuação vale para **todas** as fontes vivas. Atualizar §3 (tabela de remédios), §5 (stub) e §6 (fluxo) e registrar que o remédio é lido uma vez por uso (o `Residue` roda uma vez).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** Gancho de uso movido para o Prefix de `MedEffect.Residue` (roda mesmo sem concussão ativa); atenuação vale para todas as fontes vivas; tabela por `TemplateId` com durações. **Decisão do usuário:** bálsamo e Grizzly **não** protegem a sub-concussão (o bálsamo continua atenuando como analgésico na 033); eTG-change = 120 s. Spec técnica §1.6, §3, §5.

---

### PA-01-05 · B — Edge Case · 🟡 Importante — ✅ Resolvido em 2026-11-11

**Fontes nativas sem contexto viram `Other` (headset não age), contra a spec funcional (mina e luz e som são acústicas)**

**Problema:** A spec funcional (tabela "Proteção por tipo de golpe") diz que **explosão, mina e luz e som** são acústicas (headset reduz 40% do som). O stub só tipa como `Acoustic` o caminho `Explosion`; mina, luz e som e o resto dos chamadores nativos caem em `Other`, e a opção `Unknown Source Is Acoustic` vem **desligada** (§3). Chamadores nativos de `DoContusion` (índice de chamadas): `Player.cs:14592` (tiro de luz e som), `Minefield.cs:128` (mina), `EFT.GameTriggers/HandlerEffect.cs:75` (zona de mapa), `ActiveHealthController.cs:2941` (efeito colateral de estimulante), `GClass3978.cs:91,94`, `TestEffect.cs:303`.

**Por que importa:** o critério "mina/luz e som adotados com headset reduzindo o som" falha por padrão; o jogador de headset ouve mina e flashbang como sem proteção.

**Sugestão:** inverter o padrão: fonte nativa **sem ticket** = `Acoustic`, exceto o efeito colateral de estimulante (`ActiveHealthController.cs:2941`), que deve ser tipado `Other` por contexto (Prefix/Finalizer no método do `Stimulator` que contém essa chamada, com o ticket do PA-01-01). Renomear a opção para `Native Sources Are Acoustic` (padrão **ligado**) e documentar a lista de chamadores na §0. `HandlerEffect`/`GClass3978` ficam como acústicos por enquanto (a definir se algum é impacto).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** Fonte nativa sem ticket = `Acoustic` (opção renomeada `Native Sources Are Acoustic`, padrão ligado); efeito colateral de estimulante reconhecido pelo chamador (`Stimulator`) ⇒ `Other`. **Decisão do usuário:** mina e luz e som são acústicas. Spec técnica §0, §1.2, §3, §5.

---

### PA-01-06 · A — Gap · 🟡 Importante — ✅ Resolvido em 2026-11-11

**`Explosion` serve a granada, claymore, artilharia e armadilhas de mapa: escopo e exceções do vanilla indefinidos**

**Problema:** `GClass2085.Explosion` é chamado por `EFT/Grenade.cs:411` (granada de mão), `MineDirectional.cs:259` (claymore), `HandlerExplosion.cs:56` (armadilha de mapa), `ArtilleryProjectileClient.cs:100` e `ArtilleryServerProjectileClass.cs:179`. O Postfix da spec aplica as 3 zonas a **qualquer** `IExplosiveItem` com `Contusion.z > 0`. Também ignora duas exceções do vanilla: `IsDummy` (retorna cedo, `GClass2085.cs:301`) e bots com `GRENADE_DAMAGE_IGNORE` (`:314`). A decisão de FIKA ("TODO confirmar") não traz o argumento que resolve: o Postfix roda **no mesmo método** que roda o vanilla, então herda o mesmo local de execução da chamada nativa de `DoContusion` (`:262`).

**Por que importa:** pode aplicar concussão a explosões que a spec funcional não descreve (artilharia, armadilha) com intensidade pensada para granada, e aplicar a um bot que o jogo ignora.

**Sugestão:** declarar na §1/§2 o escopo: "todo `IExplosiveItem` com `Contusion.z > 0` (granada, claymore, artilharia, armadilhas de mapa) recebe as zonas; alcance de granada e raios por item vêm do próprio `Contusion`/`MaxExplosionDistance`". Replicar no Postfix `if (grenadeItem.IsDummy) return;` e pular bot com `GRENADE_DAMAGE_IGNORE` (ou documentar que bots são sempre incluídos — decisão a registrar). Trocar o TODO de FIKA por esse argumento ("mesma localidade da chamada nativa"), mantendo o teste 5 da §8 como verificação.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** Escopo documentado (granada, claymore, armadilha de mapa, artilharia: todo `IExplosiveItem` com `Contusion.z > 0`); `IsDummy` e `GRENADE_DAMAGE_IGNORE` respeitados; TODO de FIKA trocado pelo argumento "mesmo método do vanilla, mesma localidade". Spec técnica §1.5, §5, §6, §7.

---

### PA-01-07 · B — Edge Case · 🟡 Importante — ✅ Resolvido em 2026-11-11

**`OnHeadHit` "ao final" do Postfix existente é pulado por `return`s do desmaio; fragmento de granada duplica a zona**

**Problema:** A §5 diz "acrescentar ao final" de `DamageTriggerPatch.Postfix`. O Postfix atual tem `return` no início do bloco do desmaio quando o jogador já está desmaiado ou o bot está em cooldown (`HealthPatches.cs:70-73`) e `return` ao desmaiar (`:122`); tudo depois só roda se o bloco não retornou, e o bloco inteiro some se `ConfigBlackoutEnabled` estiver desligado. Além disso o Harmony **executa o Postfix mesmo quando o Prefix retorna `false`** (hit bloqueado em desmaiado): hoje isso é seguro só porque `OnHeadHit` tem a própria guarda. Por fim, `DamageType` não é filtrado: um fragmento de granada na cabeça (`GrenadeFragment`/`Explosion`) gera **também** a concussão da zona da mesma explosão.

**Por que importa:** hit de cabeça deixa de gerar concussão em bot em cooldown ou com blackout desligado; e a granada gera duas fontes (que só se unem pela janela de 15 s do 034).

**Sugestão:** criar um **segundo Postfix** (classe `ConcussionHeadHitPatch`, `[HarmonyPatch(typeof(Player), "ApplyDamageInfo")]`, prioridade `Priority.VeryLow`) em vez de editar o existente; o desmaio grava `TraumaState.LastFaintAt[id] = now` e o novo Postfix ignora o hit quando `now − LastFaintAt < 0,05` ou o id está desmaiado. Excluir de `OnHeadHit` os `EDamageType.Explosion`, `GrenadeFragment` e `Landmine` (já cobertos pela zona do `Explosion`); manter `Bullet`, `Sniper`, `Melee`, `Blunt` e outros (`<!-- decisão: o fragmento "pequeno" de granada conta como tiro? Recomendação: não -->`). Registrar a exclusão na §1.4 e no critério de teste 3.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** 2º Postfix `ConcussionHeadHitPatch` (`Priority.VeryLow`) em vez de editar o existente; 1 linha no ramo `shouldFaint` (`LastFaintAt`); `Explosion`/`GrenadeFragment`/`Landmine` excluídos da regra de cabeça. **Decisão do usuário:** fragmento de granada não gera concussão de cabeça. Spec técnica §1.5, §2, §5.

---

### PA-01-08 · B — Edge Case · 🟡 Importante — ✅ Resolvido em 2026-11-11

**Evento de início pode repetir (`UnPauseEffect`) e `OnHealthEffectRemoved(null)` existe: adoção precisa ser idempotente**

**Problema:** `UnPauseEffect` reexecuta `method_3`/`method_4` (`ActiveHealthController.cs:572-583`), que reemitem os eventos de adicionado/iniciado para um efeito que já existe. `PauseAllEffects` (`:3540`) guarda e reativa todos os efeitos. Além disso `Player.cs:26676` chama `OnHealthEffectRemoved(null)`. O stub de `Adopt` sempre cria uma fonte nova e `Remove` não trata `null`.

**Por que importa:** depois de uma pausa (efeitos pausados e retomados) a mesma concussão vira duas fontes e dobra o nível, o contador de acúmulo do 034 conta 2, e a remoção com `null` lança exceção no Postfix.

**Sugestão:** `Adopt` deduplica por referência (`if (_sources.Exists(s => ReferenceEquals(s.Native, native))) return;`; se existir, apenas atualiza `Duration` restante com `CurStateTimeLeft`). `Remove(IEffect e)` com guarda `e != null`. Acrescentar ao teste 5 da §8 "pausar e retomar (menu) com concussão ativa não duplica fontes".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `Adopt` deduplica por referência; `Remove` tolera `null`; teste de pausar/retomar no checklist. Spec técnica §1.3, §5, §8.

---

### PA-01-09 · A — Gap · 🟡 Importante — ✅ Resolvido em 2026-11-11

**Faltam arquivos, stubs e pontos de chamada que os stubs usam**

**Problema:** Os stubs usam símbolos que a §4 não cria nem a §5 define: `ConcussionTriggerCfg` (cache de configuração), `ConcussionMeds` (`Apply`, `TemplateIdOf`), `ConcussionTriggers` (`Apply`, `IsLocalAhc`, `HasProtectiveHelmet`, `OnFall`), `WallFactor` e `Zone` (só a segunda tem corpo), `MaskFactorNow` e o rebote (o corpo é um comentário "spec §6", e a §6 não os descreve), a inscrição de queda em `ApplyDamageEvent` (citada na §9 mas sem stub nem local de desinscrição) e **quem chama `ConcussionShockMeter.Tick`** (a §4 só diz que `ConcussionPrototype` passa a ler o nível; `Plugin.Update` chama `ConcussionPrototype.Tick` no topo).

**Por que importa:** o `/code-mod` teria de inventar a lógica de remédios, rebote, parede e queda — justamente as partes de maior risco — e a ordem entre o medidor e o 030.

**Sugestão:** acrescentar à §4 os arquivos `ConcussionTriggerCfg.cs` e `ConcussionMeds.cs` (e `OnFall` dentro de `ConcussionTriggers.cs`) e à §5 stubs mínimos: (1) `ConcussionTriggerCfg` com os 21 caches e `Init(ConfigFile)` no mesmo padrão de `ConcussionVisualCfg`; (2) `MaskFactorNow` + criação do rebote (`Source` com `Kind.Other`, `Peak = 0,4 × pico mascarado`, duração do rebote); (3) `WallFactor` por `Physics.Linecast(posição da granada, cabeça, LayerMaskClass.GrenadeObstaclesColliderMask)` — a máscara que o vanilla usa em `GClass2080.cs:29` — com `Linecast` único por jogador; (4) `OnFall` assinando `ahc.ApplyDamageEvent` do jogador local em `OnRaidStartCleanup` e removendo em `TraumaState.ResetAll`; (5) a chamada `ConcussionShockMeter.Tick(Time.time, me)` em `Plugin.Update` **antes** de `ConcussionPrototype.Tick` (a apresentação lê o resultado do mesmo quadro).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** Arquivos `ConcussionTriggerCfg.cs`, `ConcussionMeds.cs` e demais adicionados à §4; stubs de `ApplyNative`, `OnFall` (`Bind`/`Unbind`), `HasProtectiveHelmet`, rebote, parede por `GrenadeObstaclesColliderMask`; `Tick` chamado em `Plugin.Update` antes de `ConcussionPrototype.Tick`. Spec técnica §4, §5, §8.

---

### PA-01-10 · A — Gap · 🟡 Importante — ✅ Resolvido em 2026-11-11

**Sem pontos de extensão para o 034 e para o acúmulo (tipos de fonte, zunido por fonte, contador e multiplicadores)**

**Problema:** As decisões de 2026-11-11 (histórico da spec funcional do 033 e item 034) acrescentam ao medidor: tipos de fonte **agravo**, **pulso** e **recaída**; a recaída **sem a camada de zunido** (031 precisa desligar o zunido por fonte); contador de concussões acumuladas com **multiplicadores por número aplicados às fontes novas pelo medidor**; apagão na 3ª concussão e proteção por remédio. O stub tem `EShockKind { Other, Acoustic, Impact, Fall, Wake, Test }`, uma única saída `HearingLevel` e nenhum contador.

**Por que importa:** o 034 exigiria refatorar o medidor (que já existirá em código) e o 031 não teria como desligar o zunido só na recaída; o "tecla de teste conta como concussão" e "despertar não conta" dependem de um atributo da fonte que hoje não existe.

**Sugestão:** deixar já no 033 os pontos de extensão (sem implementar o 034): (a) `EShockKind` ganha `Aggravation`, `Pulse`, `Relapse`; (b) `Source` ganha `bool Counts` (false para `Wake`/`Pulse`/`Aggravation`) e `bool NoRing`; (c) o medidor expõe **dois** níveis sonoros: `HearingLevel` (abafamento/distorção/volume) e `RingLevel` (zunido, que ignora fontes `NoRing`); (d) `Adopt` chama `ConcussionAccumulation.OnNewSource(ref peak, ref duration)` (no-op no 033: devolve 1×) e o 034 o implementa; (e) `ConcussionShockMeter.Level(kindMask)` público para o 034 ler o choque total sem os pulsos. Documentar em §1 e §5 e atualizar o critério de aceite 031/033 conforme.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** `EShockKind` com `Aggravation`/`Pulse`/`Relapse`; `Source.Counts`/`NoRing`; `HearingLevel` e `RingLevel` separados; `Level(kindMask)`; `ConcussionAccumulation.OnNewSource` (no-op no 033). Spec técnica §1.8, §4, §5.

---

### PA-01-11 · A — Gap · 🟢 Menor — ✅ Resolvido em 2026-11-11

**Linhas citadas com deriva de 1 e nomes de parâmetro Harmony frágeis**

**Problema:** A §0 cita `ActiveHealthController.cs:218` para `OverallDuration`; a linha real é `:217`. Citações não conferidas nesta review estão listadas no Resumo. O Postfix de `Explosion` pelo índice `__0/__1` (já tratado no PA-01-03) é o único uso do tipo.

**Por que importa:** só manutenção; linha errada atrasa a conferência no `/code-mod`.

**Sugestão:** corrigir `:218` → `:217` e conferir, no `/code-mod`, as quatro citações não verificadas do Resumo antes de codar contra elas.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução (2026-11-11):** Linha `:217` corrigida na §0; conferência das citações não verificadas ficou para o `/code-mod` (listadas no Resumo).
