# 017 — Remove auto-cura de slot no ReloadMagPacket (item fantasma) — volta ao passthrough nativo

**Mod:** FIKA
**Status:** Backlog
**Criado:** 2026-09-26

## Visão geral

O item 012 deste backlog introduziu, entre outras correções, uma "auto-cura de slot" no processamento da recarga de arma replicada (`ReloadMagPacket`): quando o destino do carregador ejetado parece ocupado do ponto de vista de quem recebe o pacote, o código tenta reagir por conta própria — procurando outro slot livre no equipamento do jogador, ou, na falta de opção, forçando o descarte do carregador no chão — sem nunca informar quem originalmente fez a recarga sobre essa decisão. Investigação real desta sessão (log de raid, comparação linha a linha com o código original do FIKA em `mods/FIKA/original/`, e leitura do próprio mod UIFixes que motivou o item 012) confirmou que essa "auto-cura" nunca existiu no FIKA original — o comportamento nativo é simplesmente replicar fielmente a decisão já tomada, de forma completa e definitiva, pela máquina do jogador que está recarregando — e que ela é a causa direta de um bug real observado em raid: um carregador de tambor (PPSH, 71 tiros) ficou com posse dividida entre cliente e host, gerando erros irrecuperáveis (`Trying to get parent of an item that doesn't have a parent`) e uma cascata de dezenas de operações de inventário travadas.

## Comportamento atual

- Quando um jogador recarrega a arma, seu próprio cliente decide, de forma completa e definitiva, onde o carregador ejetado vai parar — incluindo, se genuinamente não houver espaço em lugar nenhum do equipamento (mesmo considerando a vaga que o carregador novo está prestes a liberar), decidir descartá-lo no chão. Essa decisão nasce de uma busca já exaustiva, feita com informação sempre atualizada (a própria máquina do jogador), e é comunicada aos demais via um pacote de replicação.
- Quem recebe esse pacote (o host, e potencialmente outros clientes) hoje não se limita a replicar essa decisão: primeiro testa, com sua própria cópia do inventário daquele jogador (que pode estar desatualizada), se o endereço recebido "ainda" está livre. Se achar que não está, ignora a decisão já tomada e tenta decidir sozinho outra coisa — procurando um slot alternativo, ou, na falta de um, forçando o descarte do carregador no chão — sem nunca avisar o jogador que originalmente recarregou.
- Quando essa segunda decisão diverge da que o jogador dono da arma já tomou (por exemplo: o host decide descartar no chão um carregador que o cliente, com informação mais precisa, já havia colocado num slot válido), as duas máquinas passam a discordar sobre onde aquele item está. Operações futuras sobre esse item falham de forma irrecuperável, e a fila de operações de inventário daquele jogador pode travar em cascata.

## Comportamento desejado

- Quem recebe o pacote de recarga replicada aplica fielmente a decisão já tomada pelo jogador que recarregou, sem tentar validar, corrigir ou substituir essa decisão com sua própria cópia (potencialmente desatualizada) do inventário. Isso inclui o caso de descarte no chão: se o pacote diz que o carregador foi pro chão, ele vai pro chão em todo mundo, sem segunda-adivinhação.

## Critérios de aceite

- [ ] Um jogador com o colete/mochila genuinamente sem espaço algum (incluindo a vaga que o carregador novo está liberando) recarrega a arma — o carregador ejetado é descartado no chão de forma consistente pra todo mundo conectado, sem gerar nenhum erro de "item sem pai" nem travar operações de inventário futuras daquele jogador.
- [ ] Um jogador com espaço disponível recarrega normalmente — o carregador ejetado vai pro slot correto, replicado fielmente pra todo mundo, sem nenhuma tentativa de realocação por parte de quem recebe o pacote.
- [ ] O caso de swap-no-mesmo-slot resolvido pelo UIFixes (carregador ejetado ocupa a vaga que o carregador novo está liberando) continua funcionando normalmente — esse caso nem passa pelo caminho deste item, mas a correção não pode interferir nele.
- [ ] Nenhum carregador fica com posse divergente entre cliente e host (item "fantasma") após uma sequência de recargas rápidas repetidas, incluindo carregadores de formato não-padrão (tambores 2x2, carregadores estendidos).
- [ ] **Fika/multiplayer:** o comportamento correto se aplica tanto no host comum quanto no headless, e independe de quantos jogadores humanos estão conectados.
- [ ] **Estado entre raids:** N/A — a decisão de onde um carregador vai é tomada do zero a cada recarga, sem nenhuma persistência entre raids.

## Corner cases

- [ ] Jogador recarrega repetidamente e rápido (ciclo de "ZZ"/drop de emergência entre recargas) — nenhuma recarga anterior deixa estado pendente que confunda a próxima.
- [ ] Jogador que já estava na raid antes de outro invadi-la recarrega a arma enquanto o invasor ainda está sincronizando seu próprio inventário — a replicação da recarga continua fiel, sem o cliente do invasor (com visão ainda mais desatualizada que a de um jogador comum) tentando "corrigir" a decisão.
- [ ] Carregador ejetado tem formato incomum (tambor 2x2, carregador estendido) — o descarte no chão (quando genuinamente não há espaço) continua funcionando igual a qualquer outro carregador, já que a decisão vem pronta de quem recarregou.
- [ ] Interação com o UIFixes desligado ou ausente — o comportamento nativo do FIKA (sem UIFixes envolvido) continua sendo apenas replicar a decisão do cliente, igual ao caso com UIFixes.

## Fora de escopo

- Qualquer mudança em `ClientInventoryOperationHandler.cs` (o fix de rollback do item 012, que resolve o caso "Manodavis" — permanece como está, não tem relação com este item).
- Qualquer mudança em `FikaPlayer.cs` (reconciliação tardia de respostas do watchdog), `SplitOperationDescriptorPatch.cs` ou `MoveOperationDescriptorPatch.cs` (reconciliação de origem) — nenhum desses tem relação com o bug deste item.
- Qualquer mudança no UIFixes (`mods/UIFixes/modded/`) — o comportamento dele já está correto e não precisa de ajuste.

## Referências

- Investigação real desta sessão: log de raid do headless (`AddClientToBotEnemies`/`HandleInventoryPacket`) mostrando o carregador de tambor da PPSH com posse divergente entre cliente e host, e a cascata de operações travadas resultante.
- Comparação linha a linha entre `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs` (nosso fork) e `mods/FIKA/original/Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs` (FIKA original) — confirmando que a "auto-cura" não existe no original.
- Leitura de `mods/UIFixes/modded/src/Patches/ReloadInPlacePatches.cs` (`SwapIfNoSpacePatch`) — confirmando que o UIFixes já faz busca exaustiva (incluindo a vaga que o carregador novo libera) antes de deixar o nativo decidir descartar no chão, e que o autor do UIFixes já projetou o sistema especificamente para evitar o travamento tipo "Manodavis" através do caminho nativo (`ReloadMagPacket`), não através deste item.
- `mods/FIKA/backlog/012-desync-recarga-swap-uifixes-auto-cura/012-desync-recarga-swap-uifixes-auto-cura-05-asbuild.md` — confirma que a auto-cura (`ReloadMagPacket.cs`) nunca teve caso/log próprio documentado, diferente do fix de rollback (`ClientInventoryOperationHandler.cs`), que resolve o caso "Manodavis" com causa raiz completa.
- Pesquisa externa sobre padrões de sincronização de inventário em jogos multiplayer: consistência forte/exata é o padrão esperado pra inventário (diferente de posição/movimento), e exploits de duplicação historicamente nascem exatamente do padrão "servidor aceita/substitui com ajuste unilateral sem verificar contra uma única fonte de verdade" — o oposto do que este item propõe.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Item criado via `/add-backlog-item`, a partir de investigação real de bug em raid (carregador fantasma da PPSH) e comparação extensa com o código original do FIKA e do UIFixes |
| 2026-09-26 | Revisão `/review-spec` — nenhum gap bloqueador identificado; critérios já verificáveis, corner cases cobrem invasão/formato não-padrão/UIFixes ausente, escopo explicitamente delimitado contra os outros arquivos do item 012 |
