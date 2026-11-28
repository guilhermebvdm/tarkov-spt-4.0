# 017 — config-adicional-sobrescreve-raider-nativo

**Mod:** TRL-DynamicSpawn
**Status:** Backlog
**Criado:** 2026-10-21

## Visão geral

A rotina que ajusta as ondas nativas de chefes do EFT (`AdjustVanillaBossWaves`) trata Raiders (`pmcBot`) como se fossem mais um "chefe único" e aplica a configuração do painel pensada pra outra feature — a fila de bots adicionais/não-nativos — direto na onda nativa deles. Como a config ativa tem a chance de Raiders em Labs zerada, isso desativa por completo o spawn nativo de Raiders nesse mapa, mesmo a Labs vanilla tendo 16 ondas próprias de Raiders (35%-60% de chance, em 5 zonas diferentes, incluindo `BotZoneGate1`/`BotZoneGate2`).

## Comportamento atual

`AdjustVanillaBossWaves` (chamada 1x por raid, só no host) itera todas as ondas nativas de chefe do mapa atual e, pra cada uma, procura um "dono" dela num mapa de nomes conhecidos. Pra chefes únicos (Sanitar, Tagilla, Knight, etc.) isso faz sentido — só existe 1 por mapa, então a config do painel serve tanto pra ajustar a onda nativa quanto pra decidir se um extra nasce num mapa sem onda nativa. Mas Raiders (`"pmcbot"`) e Rogues (`"exusec"`) também estão nesse mesmo mapa, e eles são facção/esquadrão, não chefe único — a Labs tem 16 ondas nativas distintas de Raiders, cada uma com sua própria chance e zona.

Quando a onda é reconhecida, o código sobrescreve incondicionalmente `wave.BossChance` (e a zona, se configurada) com o valor do painel — sem checar se o valor é zero nem se a onda pertence a essa feature. Hoje a config ativa (`config.json`) tem `pmcBot.spawnChance.laboratory = 0`, então as 16 ondas nativas de Raiders em Labs são todas reescritas pra 0% — Raiders nunca mais nascem lá, mesmo o jogo base rodando perfeitamente sem o mod. Isso contradiz a intenção já documentada em outro ponto do próprio código (`Patches.cs`, bloco que explicitamente "permite... raiders (pmcbot)... nativos" e usa uma flag dedicada, `DisableVanillaRaiders`, como único controle sobre eles). `pmcUSEC`/`pmcBEAR` (os bots-PMC nativos de Labs) já ficam de fora desse mapa de nomes — não sofrem esse problema.

## Comportamento desejado

`AdjustVanillaBossWaves` deixa de reconhecer `"pmcbot"` como um nome ajustável — ondas nativas de Raiders ficam 100% intocadas, igual já acontece hoje com `pmcUSEC`/`pmcBEAR`. A config "Raiders" do painel (chance por mapa, zona, grupo) continua existindo e funcionando normalmente, mas só pras duas features pra que ela foi desenhada: a fila de bots adicionais em mapas sem onda nativa de Raiders, e o "Random Raider Group" (esquadrão bônus). O único controle sobre Raiders nativos continua sendo a flag dedicada já existente (`DisableVanillaRaiders`).

## Critérios de aceite

- [ ] Em Labs, Raiders nativos voltam a nascer com a chance e as zonas originais do jogo (incluindo `BotZoneGate1`/`BotZoneGate2`), sem nenhuma reescrita do mod.
- [ ] A config "Raiders" do painel deixa de influenciar a onda nativa em qualquer mapa onde Raiders já são nativos — continua valendo só pra fila de bots adicionais (mapas sem onda nativa, ex: Customs) e pro "Random Raider Group".
- [ ] `DisableVanillaRaiders = true` continua sendo o único jeito de desativar Raiders nativos (comportamento já existente em `Patches.cs`, não deve mudar).
- [ ] Mapas sem onda nativa de Raiders continuam recebendo Raiders via a fila de bots adicionais normalmente, usando a config do painel sem regressão.
- [ ] Com o log de depuração ativado (`enableDebugLogs`), toda onda nativa encontrada registra: nome, chance/zona originais do jogo, se bateu com algum nome conhecido do mod, e o resultado final (ajustada para X% / deixada intocada) — permite confirmar em uma raid real tanto o diagnóstico de Labs/Raiders quanto investigar a assimetria de Lighthouse/Rogues sem precisar reabrir o código.
- [ ] **Fika/multiplayer:** N/A: o ajuste de ondas nativas já roda só no host (mesmo guard já usado por toda a lógica de spawn do mod); a correção não abre nenhuma superfície de rede nova.
- [ ] **Estado entre raids:** N/A: a correção remove uma linha de reconhecimento de nome de um mapa estático existente — não adiciona nenhuma coleção ou flag nova que precise de limpeza por raid.

## Corner cases

- [ ] Rogues (`exUsec`) em Lighthouse têm exatamente o mesmo acoplamento no código (mesmo mapa de nomes, mesma config zerada pra Lighthouse) — mas o usuário confirmou que Rogues nascem normalmente lá hoje. **Não remover esse mapeamento como parte deste item** — a causa da assimetria entre Labs/Raiders e Lighthouse/Rogues ainda não está confirmada (hipótese: o spawn de Rogues em Lighthouse pode depender de um gatilho scriptado/dinâmico, não da lista estática de ondas que o mod ajusta no começo da raid). Ficar restrito a `"pmcbot"` nesta correção; o log de diagnóstico (ver critério de aceite acima) é o que vai permitir investigar Rogues/Lighthouse com dado real antes de decidir se vale tocar nesse lado também.
- [ ] Usuário configura uma chance customizada pra Raiders num mapa onde eles JÁ são nativos (não só Labs) — confirmar que a onda nativa continua intocada mesmo assim; a config não deve "vencer" a onda nativa em nenhum mapa, só preencher a lacuna onde não há onda nativa.
- [ ] `DisableVanillaRaiders = true` numa raid em Labs — confirmar que o bloqueio em `Patches.cs` continua funcionando normalmente após a remoção do acoplamento em `AdjustVanillaBossWaves` (são pontos de código diferentes; não deveria haver interação, mas vale confirmar que um não dependia do outro silenciosamente).
- [ ] Mapa com múltiplas zonas nativas de Raiders (Labs tem 5, incluindo os 2 Gates) — confirmar que, sem o override do mod, a variedade de zonas nativas volta a funcionar por completo, não só as 3 zonas que estavam configuradas no painel.
- [ ] Reconhecimento de onda nativa (função separada, usada pra decidir se Raiders entram na fila de bots adicionais) é independente do reconhecimento usado pra ajustar a onda — continua enxergando a onda nativa de Labs como existente mesmo depois desta correção, senão Raiders passariam a cair incorretamente também na fila de bots adicionais, duplicando o spawn (mesma classe de bug do item 016 — chefe/esquadrão sendo clonado por dois caminhos ao mesmo tempo). Verificar isso explicitamente antes de fechar o item.

## Fora de escopo

- [ ] Remover o mesmo acoplamento para Rogues (`exUsec`) em Lighthouse — decisão explícita do usuário nesta sessão: Rogues já nascem normalmente lá hoje, então não faz sentido arriscar mudar um caminho que funciona sem entender por que a assimetria existe. Fica para investigação futura (o log de diagnóstico deste item é o primeiro passo dessa investigação, não uma correção).

## Referências

- [016-elite-nao-nativo-clona-boss/](../016-elite-nao-nativo-clona-boss/) — item anterior na mesma área de código (`DynamicSpawnManager.cs`), usado como modelo de fluxo.
- Comentário em `Patches.cs` ("Permite todos os outros bosses reais, elites, snipers, raiders (pmcbot), rogues (exusec) e cultistas nativos") — evidência da intenção original já documentada no próprio mod.
- Dados reais de `base.json` da Labs (SPT): 16 ondas nativas de `pmcBot`, chances de 35% a 60%, espalhadas por `BotZoneFloor1`, `BotZoneFloor2`, `BotZoneBasement`, `BotZoneGate1` e `BotZoneGate2`.
- Relato original: amigo do usuário jogou ~6 raids em Labs com uma quest de matar Raiders e não encontrou nenhum.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-21 | Item criado via `/add-backlog-item` |
| 2026-10-21 | Revisão `/review-spec` — 1 gap corrigido (corner case sobre independência do reconhecimento de onda nativa, pra evitar duplicação de spawn — mesma classe do item 016) + "Fora de escopo" preenchido com a exclusão explícita de Rogues/Lighthouse |
