# 003 — V2 Compatibilidade e Otimizações

**Mod:** LoadAmmoAnim  
**Target:** `modded-V2`  
**Status:** 🟡 Em andamento (Aguardando validação in-game)  
**Data:** 2026-10-28  

> ⚠️ **Restrição de Aceite Mandatória:** Este item NÃO pode ser fechado como concluído (`🟢 Entregue`) antes do teste in-game e aprovação explícita do usuário.

---

## 1. Visão Geral

O mod `LoadAmmoAnim` reproduz animações 3D em primeira pessoa durante o processo de carregar e descarregar carregadores no SPT 4.0, integrando modelos procedurais reais anexados aos ossos das mãos do jogador através de um controlador customizado derivado de `Player.UsableItemController` (`LoadAmmoBundleController`). O mod possui integração profunda e bidirecional com o `SPT-ContinuousLoadAmmo` (CLA) e suporte a multiplayer cooperativo via `Fika.Core`.

Com a modernização do `SPT-ContinuousLoadAmmo` para sua versão `modded-V2` (v1.2.0), é indispensável criar o fork correspondente `modded-V2` para o `LoadAmmoAnim`, auditando chamadas IL, eliminando gargalos de reflexão, garantindo a interoperabilidade com o CLA V2 e reforçando a segurança do ciclo de vida das mãos e coroutines.

---

## 2. Comportamento Atual e Oportunidades de Melhoria

1. **Varredura Excessiva de Assemblies no `ClaStopOnHandsChangePatch`:**
   - Atualmente, para resolver o método `StopLoadingOnHandsChange` de `ContinuousLoadAmmo.Controllers.LoadAmmoController`, o patch executa `AppDomain.CurrentDomain.GetAssemblies().SelectMany(a => a.GetTypes())`.
   - Essa operação gera alocações de múltiplos arrays temporários no heap e percorre dezenas de milhares de tipos de todo o domínio de execução.
   - O uso de `AccessTools.TypeByName("ContinuousLoadAmmo.Controllers.LoadAmmoController")` e busca direta de método resolve o tipo instantaneamente sem poluição de memória.

2. **Reflexão Repetida em `HandsDiag.ClaEstado()`:**
   - Similar ao patch acima, a inspeção de telemetria em `HandsDiag.ClaEstado()` realiza `AppDomain.CurrentDomain.GetAssemblies().SelectMany` para inspecionar `Instance` e `IsActive`. Deve ser substituída por resolução canônica via `AccessTools.TypeByName`.
   - Adicionalmente, `HandsDiag` deve possuir uma flag booleana explícita `Enabled` para permitir controle de telemetria sem poluição excessiva em raids de produção.

3. **Defensividade no Ciclo de Vida do `AnimLoop` (`LoadAmmoAnimDriver`):**
   - No `AnimLoop`, a coroutine monitora o término da carga. Se ocorrer uma troca abrupta de controlador de mãos externamente (ex.: o jogador morre, sofre interrupção crítica ou tem o controlador destruído por outro processo), a coroutine deve encerrar imediatamente, liberando instâncias e garantindo que `session.IsOurAnimation = false` e limpando referências ativas.

4. **Sincronia Estrita com o CLA V2:**
   - Garantir que `ClaSetEmptyHandsPatch`, `ClaStopOnHandsChangePatch` e `ClaTrySetLastEquippedWeaponPatch` continuem funcionando em perfeita harmonia com as assinaturas e delegates em cache do CLA V2.

5. **Isolamento em Fork `modded-V2` e Versionamento SemVer:**
   - O desenvolvimento deve ser isolado na pasta `modded-V2/`, sem tocar na pasta `modded/`.
   - Incremento da versão de `1.8.17` para `1.8.18` em `Directory.Build.props`, refletindo em todos os subprojetos (`Client`, `ClientFika`, `Server`).
   - Compilação isolada na pasta local de builds sem mover binários para o diretório de instalação do SPT.

---

## 3. Critérios de Aceite

- [ ] Fork `mods/LoadAmmoAnim/modded-V2/` criado e estruturado com os 3 subprojetos (`LoadAmmoAnimClient`, `LoadAmmoAnimClientFika`, `LoadAmmoAnimServer`).
- [ ] Otimização de reflexão em `ClaStopOnHandsChangePatch` e `HandsDiag.ClaEstado()` utilizando `AccessTools.TypeByName`.
- [ ] Adição da flag `Enabled` configurável em `HandsDiag.cs` para controle centralizado de telemetria compartilhada com o CLA V2.
- [ ] Blindagem no `AnimLoop` do `LoadAmmoAnimDriver` contra controladores de mãos desincronizados ou nulos.
- [ ] Versão SemVer incrementada para `1.8.18` em `Directory.Build.props`.
- [ ] Compilação Release realizada com 0 erros e 0 avisos em todos os 3 subprojetos.
- [ ] Indexação e validação via ferramenta `il-index` confirmando resolução correta dos alvos Harmony e integridade de chamadas cruzadas.
- [ ] Status mantido em `🟡 Em andamento` até testes e aprovação in-game do usuário.

