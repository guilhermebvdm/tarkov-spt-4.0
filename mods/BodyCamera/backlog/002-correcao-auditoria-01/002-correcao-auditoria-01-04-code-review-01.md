# 002 — correcao-auditoria-01 · Code Review 01

**Mod:** BodyCamera (fork `modded-V2`, 2.0.0, commit `a40d7a8c`)
**Spec funcional:** [002-correcao-auditoria-01-01-spec.md](002-correcao-auditoria-01-01-spec.md)
**Spec técnica:** [002-correcao-auditoria-01-02-spec-tech.md](002-correcao-auditoria-01-02-spec-tech.md)
**Asbuild:** [002-correcao-auditoria-01-05-asbuild.md](002-correcao-auditoria-01-05-asbuild.md)
**Data:** 2026-12-12

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

**Como foi feita:** leitura do diff do commit `a40d7a8c` em duas frentes. Uma revisão independente, sem acesso às conclusões do autor, cobriu a lente, o fim de raid, a trava da câmera, os alvos dos patches, a thread de áudio e os caches. A conferência contra os critérios da spec funcional foi feita à parte. Os achados foram conferidos no código e no Assembly antes de entrar aqui. Nada foi executado em jogo. Sem memória prévia do mod (`mods/BodyCamera/memory/` não existe).

**Conferido sem defeito:**
- **Lente:** todos os parâmetros do shader batem com o desenho GL antigo: olho de peixe, ângulos e pesos do borrão, intervalo de UV da sujeira, raios, centro e escala da vinheta, inversão da sobreposição e do menu, alfa 1.
- **Alvos dos patches:** a assinatura de `method_1`, `OnPhraseTold`, `ApplyDamageInfo`, `ShowAmmoDetails` e `GameWorld.OnDestroy`, incluindo as sobrescritas do FIKA.
- **Thread de áudio do microfone:** sem corrida que lance exceção.
- **Caches:** os de LOD, grupos do menu, relógio e tipo de operação.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 11 · Total: 11

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | C — Gap vs. spec | 🟠 | Menu F8 continua aberto depois da morte e trava o espectador | ✅ Aplicado |
| CR-01-02 | B — Bug latente | 🟠 | Mundo, arma e mãos da raid continuam presos no menu | ✅ Aplicado |
| CR-01-03 | C — Gap vs. spec | 🟡 | Linha de diagnóstico de fim de raid sempre diz "nada preso" | ✅ Aplicado |
| CR-01-04 | B — Bug latente | 🟡 | Vento, giro e respiração voltam a tocar por até 0,5 s depois do fim de raid | ✅ Aplicado |
| CR-01-05 | B — Bug latente | 🟡 | Fim de raid disparado pela destruição de um mundo que não é o da raid | ✅ Aplicado |
| CR-01-06 | B — Bug latente | 🟡 | Filtro do microfone pode ficar preso ao ouvinte sem referência | ✅ Aplicado |
| CR-01-07 | D — Arquitetura | 🟡 | Um único `try` envolve toda a limpeza de fim de raid | ✅ Aplicado |
| CR-01-08 | B — Bug latente | 🟢 | Postfix de uma câmera desativa os estados de todas | ✅ Aplicado |
| CR-01-09 | B — Bug latente | 🟢 | Câmera guardada por até 0,5 s se `Camera.main` trocar | ✅ Aplicado |
| CR-01-10 | B — Bug latente | 🟢 | Se o patch da marca de munição quebrar, o contador do BodyCam perde o texto | ✅ Aplicado |
| CR-01-11 | E — Legibilidade | 🟢 | Comentários: conceito do `GInterface472` e frase errada sobre o FIKA | ✅ Aplicado |

## Categorias

- **A — Crítico** — bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente** — comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec** — código não implementa critério de aceite, corner case, ou AC da spec.
- **D — Arquitetura** — viola padrões do repo, duplica código, leak de estado, abuso de reflection.
- **E — Legibilidade/manutenção** — nomes ruins, comentário "porquê" ausente, código morto, complexidade desnecessária.
- **F — Melhoria opcional** — refactor de qualidade, micro-otimização, simplificação.

## Impacto

- 🔴 **Bloqueador** — fix obrigatório antes de fechar o item.
- 🟠 **Forte** — fix recomendado; pode ser deferido para `06-fix-NN.md` futuro.
- 🟡 **Médio** — anotar, decidir caso a caso.
- 🟢 **Menor** — opcional.

---

## Pontos

### CR-01-01 · C — Gap vs. spec · 🟠 · ✅ Aplicado em 2026-12-12

**Menu F8 continua aberto depois da morte e trava o espectador**

**Local:** [`mods/BodyCamera/modded-V2/BodyCamMenu.cs:149-155`](../../modded-V2/BodyCamMenu.cs#L149)

**Problema:** o menu só fecha quando `Plugin.InRaid` fica falso. `InRaid` exige só que `MainPlayer` exista (`Plugin.cs:759-763`), e o jogador morto continua sendo o `MainPlayer` até o mundo da raid ser destruído.

```csharp
if (!Plugin.InRaid)
{
    if (Open)
        ForceClose();
    return;
}
```

Com o menu aberto, `BodyCamMenuInputPatch` e `BodyCamMenuFixedInputPatch` pulam `InputManager.Update`/`FixedUpdate` (`BodyCamMenu.cs:1466-1497`).

**Por que importa:** a spec funcional pede, em "Corner cases": "Morrer com o menu F8 aberto: o menu fecha e o BodyCam se desliga sem prender a câmera do espectador". Hoje o BodyCam se desliga (trava `CameraAllowed`), mas o menu fica aberto e o teclado do jogo continua bloqueado: a câmera de espectador não responde até o jogador fechar o menu. A spec técnica não tratou esse caso.

**Sugestão:** em `BodyCamMenu.Tick`, fechar também quando o jogador local morreu:

```csharp
var main = Singleton<GameWorld>.Instance?.MainPlayer;
bool alive = main != null && main.HealthController != null && main.HealthController.IsAlive;
if (!Plugin.InRaid || !alive)
{
    if (Open) ForceClose();
    return;
}
```

Teste em jogo: abrir o F8, morrer, mover a câmera de espectador.

**Decisão:**
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `BodyCamMenu.cs`: `Tick` fecha o menu quando `LocalPlayerAlive()` (novo, lê `MainPlayer.HealthController.IsAlive`) é falso, além de quando `InRaid` é falso.

---

### CR-01-02 · B — Bug latente · 🟠 · ✅ Aplicado em 2026-12-12

**Mundo, arma e mãos da raid continuam presos no menu**

**Local:** [`mods/BodyCamera/modded-V2/Plugin.cs:794`](../../modded-V2/Plugin.cs#L794), [`BodyCamRaid.cs:18-37`](../../modded-V2/BodyCamRaid.cs#L18)

**Problema:** `UpdateWeaponReady` troca `_raidWorld` só quando `world != _raidWorld`. No menu, `world` é nulo e `_raidWorld` é o mundo destruído; o `!=` do Unity trata objeto destruído como nulo, então a comparação dá falso e o campo nunca é zerado.

```csharp
if (world != _raidWorld)   // null vs destroyed: "equal" in Unity
{
    _raidWorld = world;
```

O `RaidTeardown` também não limpa outros campos estáticos que apontam para objetos da raid:
- `BodyCamGunCam`: `_weapon`, `_fireport`, `_weaponModel`, `_camera`.
- `BodyCamMagCheck`: `_weapon`, `_mag`, `_palm`, `_renderers`.
- `BodyCamRecoil`: `_handsWeapon`, `_pushTarget`, `_shoveTarget`, `_deltaRoot`, `_muzzleCached`, `_palmCached`.
- `BodyCamSounds._player`.

**Por que importa:** o critério "Estado entre raids" da spec funcional exige que, no menu, o mod não guarde o jogador nem o mundo da raid encerrada. Com essas referências, o mundo destruído e o que ele referencia ficam na memória até a próxima raid ou o hideout (AUD-01-03 só parcialmente resolvido).

**Sugestão:**
1. `Plugin.cs:794`: trocar por `if (!ReferenceEquals(world, _raidWorld))`.
2. Expor `Plugin.ClearRaidWorld()` (zera `_raidWorld`) e chamá-lo no `RaidTeardown`.
3. Acrescentar ao `RaidTeardown`: `BodyCamMagCheck.Reset()` (ou um `ClearRaid()` que zere os 4 campos), `BodyCamGunCam.ClearRaid()` e `BodyCamRecoil.ClearRaid()` zerando os campos listados, e zerar `BodyCamSounds._player`.

**Decisão:**
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada com um ajuste: em vez de criar `ClearRaid()` no Recoil e no MagCheck, o fim de raid chama o `BodyCamRecoil.ResetForRaid()` que já existia, que zera os campos do Recoil (inclusive alvos de empurrão) e chama `BodyCamMagCheck.Reset()`.
**Aplicação:** `Plugin.cs`: comparação por `ReferenceEquals` em `UpdateWeaponReady`, novo `ClearRaidWorld()`. `BodyCamGunCam.cs`: novo `ClearRaid()`. `BodyCamSounds.cs`: `StopAll` zera `_player`. `BodyCamRaid.cs`: chama `ClearRaidWorld`, `BodyCamRecoil.ResetForRaid` e `BodyCamGunCam.ClearRaid`.

---

### CR-01-03 · C — Gap vs. spec · 🟡 · ✅ Aplicado em 2026-12-12

**Linha de diagnóstico de fim de raid sempre diz "nada preso"**

**Local:** [`mods/BodyCamera/modded-V2/BodyCamRaid.cs:24`](../../modded-V2/BodyCamRaid.cs#L24), `:54-61`

**Problema:** `Plugin.StartedWorld = null` roda antes de `Diagnostic()`, então `Plugin.StartedWorld != null` é sempre falso. O diagnóstico também só olha `BodyCamLeftHand`, não os campos do CR-01-02.

**Por que importa:** a verificação C1 do checklist ("nenhuma referência presa") e o critério "Estado entre raids" usam essa linha. Do jeito atual ela passa mesmo com referências presas.

**Sugestão:** fazer o diagnóstico conferir, **depois** da limpeza, cada campo estático que segura objeto da raid: `_raidWorld`, `StartedWorld`, os campos de `BodyCamGunCam`, `BodyCamMagCheck`, `BodyCamRecoil`, `BodyCamSounds._player`, `BodyCamLeftHand`. Cada classe expõe um `HoldsRaidObjects` booleano. A linha mostra quais ainda seguram algo (`holds: none` ou a lista). Assim ela mede o resultado da limpeza em vez de repetir o que a limpeza acabou de fazer.

**Decisão:**
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `BodyCamRaid.Diagnostic` monta `holds=none` ou a lista das classes que ainda seguram objeto da raid, a partir de `HoldsRaidObjects` novo em `Plugin`, `BodyCamGunCam`, `BodyCamMagCheck`, `BodyCamRecoil`, `BodyCamSounds` e `BodyCamBreath` (mais o `BodyCamLeftHand.HoldsPlayer` existente). As consultas usam `ReferenceEquals`, não o `==` do Unity.

---

### CR-01-04 · B — Bug latente · 🟡 · ✅ Aplicado em 2026-12-12

**Vento, giro e respiração voltam a tocar por até 0,5 s depois do fim de raid**

**Local:** [`mods/BodyCamera/modded-V2/BodyCamSounds.cs:172`](../../modded-V2/BodyCamSounds.cs#L172), [`BodyCamBreath.cs:473`](../../modded-V2/BodyCamBreath.cs#L473)

**Problema:**
- `BodyCamSounds.StopAll` para as fontes, mas `_built` continua verdadeiro. O `Update` não sai cedo (`if (!_on && !_built) return;`, `:646`). Os volumes suavizados (vento, giro, tremor) caem aos poucos e ficam acima de `SilentVolume` por alguns quadros, e `LoopLayer.Tick` chama `Play()` de novo.
- `BodyCamBreath.StopAll` não zera `_on`. No quadro seguinte `want` é falso, mas `_on` só cai em 0,5 s (`OnFade`), e `Set()` volta a tocar os loops com volume acima de `SilentVolume`.

**Por que importa:** a spec pede que nada continue tocando no menu depois de sair no meio de um tiroteio. Hoje sobra um rabo de som de até 0,5 s na tela de fim de raid. A linha de diagnóstico pode até mostrar 0, porque ela roda no mesmo quadro do `StopAll`.

**Sugestão:**
- `BodyCamSounds.StopAll`: chamar `_instance.Rebuild()` (destrói `_host` e zera `_built`; as fontes são recriadas na próxima raid; os clipes ficam).
- `BodyCamBreath.StopAll`: acrescentar `_instance._on = 0f;` e `_instance._run = 0f;`.

**Decisão:**
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `BodyCamSounds.StopAll` chama `Rebuild()` depois de parar as fontes. `BodyCamBreath.StopAll` zera `_on` e `_run`.

---

### CR-01-05 · B — Bug latente · 🟡 · ✅ Aplicado em 2026-12-12

**Fim de raid disparado pela destruição de um mundo que não é o da raid**

**Local:** [`mods/BodyCamera/modded-V2/BodyCamRaid.cs:76-80`](../../modded-V2/BodyCamRaid.cs#L76)

**Problema:** o Postfix em `GameWorld.OnDestroy` chama `RaidTeardown` para qualquer `GameWorld`. O jogo também cria e destrói o mundo do hideout (`EFT/TarkovApplication.cs:302`) e o `NarrateGameWorld` (`:561`, `:676`). O `Destroy` do Unity acontece no fim do quadro, depois do `Release` do singleton. A limpeza zera `StartedWorld`, apaga os estados da câmera e libera as texturas sem conferir qual mundo foi destruído.

**Por que importa:** se um desses mundos for destruído depois do início da raid, o BodyCam perde a lente e a respiração pelo resto da raid (`StartedWorld` nulo). Não confirmei a ordem real: a carga da raid é assíncrona e o mundo anterior provavelmente é destruído antes. Por isso o impacto fica como médio.

**Sugestão:** no Postfix:

```csharp
if (Plugin.StartedWorld != null && !ReferenceEquals(__instance, Plugin.StartedWorld))
    return;
```

O caminho da transição `InRaid` continua cobrindo o caso sem `StartedWorld`.

**Decisão:**
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto, com `ReferenceEquals` também no teste de `StartedWorld`.
**Aplicação:** `BodyCamRaid.cs`: o Postfix de `GameWorld.OnDestroy` retorna sem limpar quando há raid iniciada e o mundo destruído não é o dela.

---

### CR-01-06 · B — Bug latente · 🟡 · ✅ Aplicado em 2026-12-12

**Filtro do microfone pode ficar preso ao ouvinte sem referência**

**Local:** [`mods/BodyCamera/modded-V2/BodyCamMic.cs:69-75`](../../modded-V2/BodyCamMic.cs#L69)

**Problema:** quando o ouvinte do jogo fica inativo, o código apaga a referência ao filtro (`_filter = null`) sem zerar o alvo nem destruir o componente. Se o fim da raid desativar o ouvinte no mesmo quadro em que o alvo vai a 0, o filtro fica no `GameObject` com o alvo antigo. Se esse ouvinte voltar a ficar ativo, ele volta a processar o som, e o `Tick` não o corrige mais, porque `_filter` é nulo.

**Por que importa:** o AUD-01-20 prometia que nada fica no ouvinte do jogo com `Camera Mic` = 0 ou fora da raid. Não verifiquei se o EFT reativa o mesmo ouvinte.

**Sugestão:** antes de `_filter = null`, quando `_filter` não for nulo: `_filter._target = 0f; Destroy(_filter);`.

**Decisão:**
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `BodyCamMic.cs`: antes de perder a referência, zera `_target` e destrói o filtro.

---

### CR-01-07 · D — Arquitetura · 🟡 · ✅ Aplicado em 2026-12-12

**Um único `try` envolve toda a limpeza de fim de raid**

**Local:** [`mods/BodyCamera/modded-V2/BodyCamRaid.cs:20-37`](../../modded-V2/BodyCamRaid.cs#L20)

**Problema:** se `DeactivateAll` (que mexe em `BodyCamBodyView` e `BodyCamThirdEffects`, objetos de um mundo sendo destruído) lançar exceção, todo o resto é pulado: estados, `StartedWorld`, texturas, sons.

**Por que importa:** é o mesmo defeito que o AUD-01-04 corrigiu nos patches. Uma etapa quebrada não deveria deixar as outras sem rodar.

**Sugestão:** um `try` por etapa, com um helper `Step(string name, Action a)` que captura e grava via `BodyCamLogThrottle.Error("teardown " + name, ...)`.

**Decisão:**
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `BodyCamRaid.cs`: cada etapa da limpeza roda em `Step(nome, ação)`, com erro limitado por `BodyCamLogThrottle.Error("teardown <nome>")`.

---

### CR-01-08 · B — Bug latente · 🟢 · ✅ Aplicado em 2026-12-12

**Postfix de uma câmera desativa os estados de todas**

**Local:** [`mods/BodyCamera/modded-V2/Plugin.cs:1450`](../../modded-V2/Plugin.cs#L1450)

**Problema:** quando a trava reprova no Postfix de um `PlayerCameraController`, `DeactivateAll(false)` marca `Active = false` em **todos** os estados e não devolve a câmera de nenhum. Se existir um segundo controller cujo LateUpdate já rodou no quadro, a câmera dele fica na pose do BodyCam. Normalmente existe um só controller, por isso o impacto é menor.

**Sugestão:** no Postfix, desativar só o `current` (`current.Active = false; ClearReactions(current);`) e fazer os resets globais (`HasLead`, `ThirdWeight`, `BodyCamGunCam.Deactivate`, `BodyCamBodyView.Clear`, `BodyCamThirdEffects.Tick(null, false)`), sem tocar nos outros estados.

**Decisão:**
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `Plugin.cs`: os resets compartilhados saíram para `ResetSharedState()`, usado por `DeactivateAll` e pelo Postfix; o Postfix desativa só o estado do controller atual.

---

### CR-01-09 · B — Bug latente · 🟢 · ✅ Aplicado em 2026-12-12

**Câmera guardada por até 0,5 s se `Camera.main` trocar**

**Local:** [`mods/BodyCamera/modded-V2/Plugin.cs:1457-1464`](../../modded-V2/Plugin.cs#L1457)

**Problema:** o cache só procura a câmera de novo quando ela fica nula ou desabilitada, ou a cada 0,5 s. Antes `FindCamera` preferia `Camera.main` a cada quadro. Se `Camera.main` passar a ser outra câmera filha e a antiga continuar ativa, o BodyCam move a câmera antiga por até 0,5 s.

**Sugestão:** acrescentar à condição de nova busca `|| !ReferenceEquals(Camera.main, activeCamera)`. `Camera.main` já é uma consulta barata no Unity 2022.

**Decisão:**
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada com um ajuste: a comparação é com o `Camera.main` visto na última busca (campo novo `BodyCamState.MainAtLastCheck`), não com a câmera guardada. Comparar com a câmera guardada faria uma busca completa a cada quadro sempre que `Camera.main` não fosse filha do controller.
**Aplicação:** `Plugin.cs`: nova condição de busca `!ReferenceEquals(Camera.main, current.MainAtLastCheck)`.

---

### CR-01-10 · B — Bug latente · 🟢 · ✅ Aplicado em 2026-12-12

**Se o patch da marca de munição quebrar, o contador do BodyCam perde o texto**

**Local:** [`mods/BodyCamera/modded-V2/BodyCamMagCheck.cs:629-634`](../../modded-V2/BodyCamMagCheck.cs#L629)

**Problema:** o Prefix do painel só repassa o texto ao contador do BodyCam (`OnPanelText`) com `FromAmmoCheck` ligado. Se `GClass3865` sumir numa atualização do jogo, o patch da marca fica desligado e o contador do BodyCam também deixa de mostrar a munição. O comentário diz que só o painel do jogo volta.

**Sugestão:** expor `Plugin.IsPatchBroken(typeof(BodyCamAmmoCheckMarkPatch))` (consulta `_brokenPatches`). Quando a marca estiver quebrada, o Prefix volta ao comportamento 1.1.0: repassa o texto sempre e esconde pelo `HideTarkovPanel`.

**Decisão:**
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada com um ajuste: em vez de consultar `_brokenPatches` a cada chamada, `SetPatchActive` liga o campo `Plugin.AmmoMarkBroken` quando é o patch da marca que falha.
**Aplicação:** `Plugin.cs`: campo `AmmoMarkBroken`. `BodyCamMagCheck.cs`: o Prefix do painel só passa direto quando `FromAmmoCheck` está desligado e a marca não está quebrada.

---

### CR-01-11 · E — Legibilidade · 🟢 · ✅ Aplicado em 2026-12-12

**Comentários: conceito do `GInterface472` e frase errada sobre o FIKA**

**Local:** [`mods/BodyCamera/modded-V2/BodyCamMagCheck.cs:645-649`](../../modded-V2/BodyCamMagCheck.cs#L645), [`BodyCamRaid.cs:73`](../../modded-V2/BodyCamRaid.cs#L73)

**Problema:**
1. O comentário do `BodyCamAmmoCheckMarkPatch` cita `GInterface472` sem o conceito da tabela de deofuscação (`GInterface472 = IBattleUIScreenController`). `GClass3865` não tem entrada na tabela.
2. `BodyCamRaid.cs:73` diz que o FIKA não herda de `GameWorld`. É falso: `FikaClientGameWorld` e `FikaHostGameWorld` herdam de `ClientLocalGameWorld`. Nenhum dos dois sobrescreve `OnDestroy`, então o patch continua valendo.

**Sugestão:** anexar "(GInterface472 = IBattleUIScreenController)" ao comentário e trocar a frase do FIKA por "FIKA's game worlds derive from ClientLocalGameWorld and do not override OnDestroy".

**Decisão:**
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `BodyCamMagCheck.cs`: comentário com `GInterface472 = IBattleUIScreenController` e a nova volta ao 1.1.0. `BodyCamRaid.cs`: frase do FIKA corrigida.

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-12-12 | Code review 01 criada via `/code-review` |
| 2026-12-12 | Aplicação de 11 achados via `/apply-code-review` — IDs aplicados: CR-01-01 a CR-01-11 (CR-01-02, 09 e 10 com ajuste descrito na Resolução); rejeitados: nenhum. BodyCamera 2.0.1 |
