# 001 — Otimizações Arquiteturais, Estabilidade e Resiliência no Fork V2

**Mod:** SPT-ContinuousLoadAmmo  
**Fork:** modded-V2  
**Target:** `mods/SPT-ContinuousLoadAmmo/modded-V2/`  
**Status:** 🟡 Em andamento (Aguardando validação in-game)  
**Criado:** 2026-10-28  

> ⚠️ **Regra do Usuário:** Nenhum item deste backlog deve ser fechado como "concluído" ou marcado como `🟢 Entregue` sem a validação in-game e aprovação explícita do usuário.

---

## Visão Geral

O fork `modded-V2` do **Continuous Load Ammo** tem como objetivo preservar 100% dos recursos funcionais originais do mod (recarregamento/descarregamento contínuo em movimento fora do inventário com velocidade tática reduzida, atalho de *Quick Load* com carrossel visual no HUD e aplicação em raid de *Magazine Presets* complexos), enquanto elimina gargalos críticos de CPU/GC e vulnerabilidades de *soft-lock* identificados pela auditoria de Intermediate Language (`il-index`).

---

## Comportamento Atual

1. **Gargalo de CPU/GC por Reflexão Dinâmica:** A cada mudança de mãos (`OnHandsControllerChanged`), a cada parada de recarga (`StopLoading()`) e duas vezes por ciclo no término da operação, o mod faz uma varredura completa em todos os assemblies e tipos da `AppDomain` via LINQ (`SelectMany(GetTypes)`) para detectar se o mod `LoadAmmoAnim` está ativo ou em transição.
2. **Risco de Soft-Lock no Inventário (`_toSkip`):** As transições entre abas de inventário (Tarefas, Mapas, Painel de Itens, Perfil) usam um booleano estático nu `_toSkip` para cancelar temporariamente o cancelamento de ações (`StopProcesses`). Se qualquer tela da interface do jogo lançar uma falha/exceção durante sua abertura, o postfix não roda e `_toSkip` permanece `true`, impedindo permanentemente o jogador de cancelar processos de inventário pelo resto da raid.
3. **Exceções Assíncronas Desprotegidas:** Os patches de início de carga e descarga de carregadores usam métodos `async void` sem blocos defensivos. Se a tarefa for cancelada ou rejeitada abruptamente, a exceção borbulha para o motor da Unity sem normalizar os eventos de término (`OnLoadingEnd`), retendo limitadores de velocidade no jogador.
4. **Ciclo de Vida de Interface Incorreto:** O componente visual de interface é instanciado no `GetTargetMethod()` do patch Harmony (boot do jogo), em vez de se acoplar dinamicamente ao carregamento de cena da raid.
5. **Verificação de Acessibilidade $O(N)$ Ineficiente:** A checagem de que itens estão no colete/bolsos/contêiner percorre iterativamente toda a hierarquia de contêineres do inventário, em vez de verificar diretamente a hierarquia ascendente de slots.
6. **Alocações Desnecessárias de Yield e Diagnóstico Ativo:** Alocação repetida de `new WaitForSeconds(0.8f)` a cada ciclo e rotinas de telemetria da classe `HandsDiag` ativas em builds de produção.

---

## Comportamento Desejado (Critérios de Não-Regressão e Melhorias)

1. **Preservação Funcional Absoluta:**
   * O carregamento e descarregamento contínuo em movimento continuam funcionando exatamente com os tempos, limites de velocidade e cancelamentos táticos originais.
   * O *Quick Load* (modo penetração máxima, última bala e último preset) mantém sua seleção e exibição de notificações.
   * O carrossel de seleção de munição via atalho + scroll no HUD funciona com os mesmos visuais e bindings.
   * A aplicação de *Magazine Presets* no inventário e fora dele respeita todas as regras de Top/Loop/Bottom e fallback.
2. **Zero Varreduras de `AppDomain` em Execução:** A verificação do estado de animações do `LoadAmmoAnim` deve ser resolvida via cache estático na inicialização, eliminando qualquer busca reflexiva per-event ou per-action.
3. **Imunidade a Soft-Lock em Abas de Inventário:** A supressão de `StopProcesses` durante a navegação entre abas de inventário deve possuir salvaguarda `try-finally` estrita, garantindo que o cancelamento normal do inventário nunca fique desativado.
4. **Resiliência Assíncrona Total:** Os tratamentos de eventos de finalização de recarga devem capturar exceções com segurança e executar a normalização do estado do jogador em bloco `finally`.
5. **Ciclo de Vida Limpo:** Inicialização e destruição de GameObjects de interface associados estritamente à sessão da raid.
6. **Otimização $O(1)$ na Checagem de Slots:** Validação ascendente direta de slot raiz sem alocações adicionais no GC.

---

## Critérios de Aceite

- [ ] O recarregamento contínuo fora do inventário funciona normalmente ao caminhar, aplicando a lentidão tática configurada.
- [ ] A troca para armas (teclas 1, 2, 3), comandos de recarga rápida (tecla R), atalhos 4-0 ou clique esquerdo do mouse cancelam o carregamento e devolvem as mãos/arma sem travas.
- [ ] O atalho de *Quick Load* carrega a munição correta e exibe a notificação no HUD.
- [ ] Ao alternar entre abas do inventário (Mapa, Tarefas, Habilidades) durante um abastecimento, a recarga continua normalmente.
- [ ] O fechamento normal do inventário sem recargas ativas executa `StopProcesses()` com integridade total, sem travar o inventário.
- [ ] Zero varreduras de `AppDomain.GetAssemblies()` ou `GetTypes()` durante o ciclo de gameplay.
- [ ] **Fika/multiplayer:** Ações concorrentes e respostas de rejeição de inventário (ex.: item sendo manipulado por outro jogador) não travam a FSM local nem deixam o jogador em velocidade reduzida permanente.
- [ ] **Estado entre raids:** O ciclo Raid 1 $\rightarrow$ Extração $\rightarrow$ Menu $\rightarrow$ Raid 2 (e desconexão/morte) reconecta e limpa 100% dos componentes e listeners de UI sem vazamentos ou `NullReferenceException`.
- [ ] **Validação in-game:** Validado e explicitamente aprovado pelo usuário antes de qualquer encerramento do item.

---

## Corner Cases

- [ ] **Cancelamento Abrupto:** Jogador toma dano letal ou sofre desconexão enquanto a rotina `SetPlayerStateRoutine` está no `yield return`.
- [ ] **Concorrência com LoadAmmoAnim:** Mod de animações presente ou ausente — em ambos os cenários a restauração de mãos deve operar de forma transparente.
- [ ] **Carregador na Mochila vs Colete com `ReachablePlacesOnly = true`:** Carregador dentro de mochila é rejeitado na busca se `ReachablePlacesOnly` estiver ativo, e aceito se inativo.
- [ ] **Exceção em Aba do Inventário:** Se um mod externo falhar no `Show()` de uma aba, `StopProcesses()` do EFT deve continuar operando para o inventário padrão.

---

## Fora de Escopo

- Alterações na UI visual ou no design dos ícones do carrossel de munição.
- Novas opções no menu F12 que alterem o balanceamento padrão.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-10-28 | Item aberto no fork `modded-V2` após diagnóstico via `il-index`. |

