# 031 — Autoridade do dono sobre o próprio equipamento
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Fork:** `modded-V4-teste-sync`
**Status:** Backlog — **não iniciar antes** de testar os itens 029/030 em raid e haver evidência de rollback ou divergência que eles não resolveram.
**Criado:** 2026-10-23

## Visão geral

Hoje o host é a autoridade sobre **todo** inventário: o convidado só aplica uma operação depois de o host confirmar. Quando a cópia do host diverge da do convidado, o host recusa a operação e o convidado sofre um rollback. O caso mais frustrante seria a recarga: o jogador recarrega, o host desfaz, e na hora de atirar a arma está sem munição. Hoje não há evidência de que isso aconteça (ver Comportamento atual), mas o desenho permite.

A proposta é a **autoridade por dono**, prática conhecida de netcode: cada parte do estado tem **um único escritor**, que é a fonte da verdade, e os outros replicam. Enquanto o jogador está vivo e consciente, **só ele** mexe no próprio equipamento (no EFT não se tira item de jogador vivo). Então ele pode ser a verdade dessa região sem risco de duplicidade. Se o host discordar, em vez de rollback o host pede o estado inteiro ao dono e corrige a própria cópia.

O limite do modelo, validado no código em 2026-10-23: **quando o jogador está caído, outros jogadores podem saquear o inventário dele**. Nesse período existem dois escritores e a autoridade precisa passar para o host, como num corpo.

## Comportamento atual

- **Autoridade única no host:** o convidado aplica a operação só depois do "comecei" do host. Uma recusa do host vira rollback (antes do item 030 havia também recusas *falsas*, criadas pelo timeout de 5 s do cliente).
- **Sem ressincronização de conteúdo:** existe só o realinhamento do contador de operações; o conteúdo divergido nunca é corrigido.
- **Evidência até aqui:** no log do convidado da raid `7ACIPL`, as 8 divergências do arquivo inteiro ("status mismatch") foram todas falsas, criadas pelo timeout de 5 s, que o item 030 removeu. Nenhum rollback de recarga foi observado. Um caso real ainda não visto: host com exceção depois de já ter dito "comecei" (item 030, code review CR-01-01).
- **Caído = saqueável (validado no código):**
  - o **coma do FIKA** (sangrando, revivível) cria sobre o jogador uma interação com "Reviver" e, se a opção do servidor `allowLooting` estiver ligada, **"Search"**, que abre o inventário do jogador caído para quem interage e permite tirar itens dele;
  - o **desmaio do TRL-ImmersiveCombatMedicine** hoje **é** o mesmo estado caído do FIKA (o ICM chama o "derrubar" do FIKA ao desmaiar; o desacoplamento está planejado no item 015 do ICM, ainda não feito). Portanto o desmaio também é saqueável quando `allowLooting` está ligado;
  - o padrão de `allowLooting` no código é desligado; o usuário relata que o saque de jogador caído acontece nas raids dele, então a opção está ligada na instalação em uso.
- **Já houve uma tentativa errada no fork V2** (item 012): host e quem recebia a replicação "consertavam sozinhos" operações que não batiam (auto-reconciliação de origem, auto-cura de slot na recarga). Vários escritores adivinhando → carregador de tambor da PPSH com dono diferente em cada máquina. Revertido pelo item 017. Este item **não** repete isso: um escritor por região, e quem discorda pede o estado inteiro, não adivinha.

## Comportamento desejado

1. **Regiões de autoridade:**

   | Região | Dono da verdade | Quando o host discorda |
   |---|---|---|
   | Equipamento do jogador **vivo e consciente** (slots, rig, bolsos, mochila, arma na mão, carregadores, munição, recarga) | O próprio jogador | Sem rollback: o host pede o estado do equipamento ao dono, substitui a própria cópia e repassa aos outros |
   | Fronteira com o mundo (lootar do chão, de container ou de corpo; largar item no chão) | Host | Rollback (inevitável: alguém pegou antes) |
   | Jogador **caído** (coma ou desmaio) **com saque liberado** | Host | Rollback para quem saqueia, como num corpo |
   | Jogador morto (corpo) | Host | Como hoje |

2. **Troca de autoridade ao cair:** no instante em que o jogador cai e o saque está liberado, a autoridade do equipamento passa para o host. Operações do próprio jogador em voo nesse instante terminam pelo resultado do host.
3. **Volta da autoridade ao levantar** (revivido ou acordado): antes de o jogador recuperar a autoridade, o **host manda o estado do equipamento para ele**, porque outros podem ter tirado itens. Só depois o jogador volta a ser o dono.
4. **Detecção sem adivinhar:** cada inventário de jogador tem um contador de revisão que acompanha as operações. Divergência = revisão diferente, não "a operação não bateu".
5. **Ressincronização limpa:** durante a troca de estado, as operações daquele jogador ficam pausadas; o estado vai inteiro; o host repassa o resultado aos outros clientes.
6. **Saque desligado** (`allowLooting` desligado): caído continua sendo região do dono; não há troca de autoridade.

## Critérios de aceite

- [ ] Com o host forçado a divergir no equipamento de um convidado vivo (meio de teste a definir), uma recarga do convidado **não** sofre rollback: a arma fica carregada no convidado, e o host e um terceiro jogador passam a ver o mesmo estado.
- [ ] Um item lootado do chão que outro jogador pegou antes continua sendo recusado (rollback), sem aparecer em dois lugares.
- [ ] Jogador caído com saque liberado: o que um colega tira do inventário dele some do inventário do caído **em todas as máquinas**. Ao ser revivido/acordar, o jogador vê o inventário já sem esses itens, sem item fantasma e sem item duplicado.
- [ ] Dois colegas saqueando o mesmo caído ao mesmo tempo: o mesmo item só vai para um deles.
- [ ] Nenhuma divergência detectada por contador de revisão fica sem correção até o fim da raid.
- [ ] **Fika/multiplayer:** vale com host jogador e host headless; o terceiro cliente sempre termina vendo o mesmo estado que o host.
- [ ] **Estado entre raids:** raid1 → sair → raid2: contadores, autoridade e estados de ressincronização recomeçam do zero; morrer, extrair ou fechar o jogo (alt-F4) caído ou no meio de uma ressincronização não deixa estado preso.

## Corner cases

- [ ] **Cair no meio de uma recarga:** a operação em voo termina pelo host; ao levantar, o host manda o estado.
- [ ] **Ser revivido enquanto alguém está com o inventário dele aberto:** o saque em andamento termina antes de a autoridade voltar ao dono (ou é encerrado).
- [ ] **Desmaio desacoplado do coma** (se o item 015 do ICM for feito): se o desmaio deixar de ser saqueável, ele volta a ser região do dono; este item não pode depender de desmaio = coma.
- [ ] **Outros escritores no equipamento de um jogador vivo** precisam ser auditados antes da spec técnica. Candidatos: reset de mãos do HANB feito pelo host; curar aliado (ICM/Band-Aid: de qual inventário sai o item?); consumo do desfibrilador no revive (do inventário de quem revive); mods do host que movem itens (UIFixes). Qualquer escritor que não seja o dono quebra a premissa e precisa ser tratado.
- [ ] **Convidado desconecta caído:** corpo/estado segue com o host.
- [ ] **Reconexão (itens 009/028):** o jogador que volta recebe o estado do host antes de reassumir a autoridade.
- [ ] **Jogador caído tenta abrir o próprio inventário:** já é bloqueado hoje nos dois estados (validado no código em 2026-10-23):
  - **coma do FIKA:** ao cair, o FIKA marca o jogador como não vivo, e o filtro de comandos do EFT recusa **todo** comando de jogador não vivo, inclusive abrir o inventário (`GamePlayerOwner.method_13` termina em `return Player.HealthController.IsAlive`; o patch de morte do FIKA põe `IsAlive = false`, `ClientHealthController_Kill_Patch.cs:20-24`);
  - **desmaio do ICM:** o ICM chama o "derrubar" do FIKA direto, sem passar por esse patch, então o jogador provavelmente continua marcado como vivo. Mas o próprio ICM bloqueia todo comando exceto Esc enquanto o desmaio dura (`TRL-ImmersiveCombatMedicine/modded-V4/Patches/Trauma/InputPatches.cs:20-34`).
- [ ] **Inventário já aberto no instante de cair:** possível brecha, **não comprovada**. Nem o FIKA nem o ICM fecham a tela de inventário ao derrubar o jogador (não foi encontrado código para isso), e arrastar itens na tela não passa pelo filtro de comandos. Testar: abrir o inventário, cair (coma e desmaio) e tentar mover itens. Se funcionar, fechar a tela ao cair, porque nesse período a autoridade é do host.

## Fora de escopo

- [ ] Implementar antes de testar 029/030 e ter evidência de rollback.
- [ ] Desacoplar desmaio do coma (item 015 do TRL-ImmersiveCombatMedicine).
- [ ] Autoridade sobre itens do mundo (chão, containers, corpos), que continuam do host.

## Referências

- Validação no código (2026-10-23): FIKA `Main/Components/ReviveInteractable.cs:26` (`AllowLooting` vindo da config do servidor) e `:187-229` (ações "Reviver" e "Search"; o "Search" abre o inventário do jogador caído); config do servidor `FikaConfigClient.cs:88-89` (`allowLooting`, padrão desligado). ICM `TRLImmersiveCombatMedicinePlugin.cs:612` (desmaio chama o "derrubar" do FIKA) e backlog do ICM item 015 (desacoplar, ⚪).
- Histórico do erro no V2: itens FIKA 012 e 017 (`backlog/017-remove-auto-cura-reload-item-fantasma/017-remove-auto-cura-reload-item-fantasma-01-spec.md`).
- Itens relacionados: 029 (barreira), 030 (espera passiva e code review CR-01-01), 009/028 (reconexão), 026 (o "derrubar" do FIKA mexe no `DamageCoeff`, interceptado pela proteção de spawn).

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Item criado a partir da discussão sobre rollback de recarga e ressincronização, incluindo a validação de que jogador caído (coma ou desmaio) é saqueável com `allowLooting` ligado. |
| 2026-10-23 | Marcador "jogador caído mexe no próprio inventário?" resolvido por leitura de código: abrir o inventário é bloqueado nos dois estados; resta testar o caso do inventário já aberto no instante de cair. |
