# 032 — Destruição de Loot do Chão e Auto-Cura de Fantasma Visual
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Status:** Concluído
**Fork:** `modded-V4-teste-sync`
**Criado:** 2026-11-02
**Evidências:** [logs/](logs/) (`guest-sivan-LogOutput.log`, `host-LogOutput.log`)

## Visão geral

Em partidas cooperativas, quando um jogador convidado coleta um item solto no chão (loose loot, ex.: motor elétrico), a operação de inventário (`MoveOperationClass`) é processada com sucesso no Host e no inventário do próprio jogador. No entanto, em determinados cenários o modelo 3D do item permanece visível no chão na tela do convidado como um "resíduo fantasma", embora já tenha sumido na tela do Host e já esteja dentro da mochila do convidado.

Ao ver o item ainda no chão, o convidado tenta coletá-lo novamente, gerando rejeições sucessivas do Host (`Could not find item owner with id`) porque o dono do item no mundo já foi descartado no servidor. Este item introduz a limpeza direta e garantida do `LootItem` 3D do chão no cliente ao concluir a operação com sucesso (prevenção) e a auto-eliminação do GameObject 3D caso o jogador tente interagir com um item cujo dono já não existe mais no mundo (auto-cura).

## Comportamento atual

1. O cliente do convidado envia a operação de coleta do chão (`From is GClass3390`) via `InventoryPacket` para o Host.
2. O Host processa a operação no `ObservedInventoryController`, move o item para o inventário do jogador, chama `GameWorld.DestroyLoot` e o modelo 3D desaparece da cena do Host. O Host responde com `EOperationStatus.Started` e `EOperationStatus.Succeeded`.
3. O cliente do convidado recebe a confirmação e executa `Operation.method_0` e `Operation.Dispose()`.
4. No cliente do convidado, a destruição do modelo 3D físico depende exclusivamente da subscrição de eventos nativa `LootItem.RemoveLootItem` acionada por `ItemOwner.RemoveItemEvent`. Devido à natureza desacoplada/assíncrona da execução do FIKA, o evento frequentemente não se propaga a tempo para o `LootItem` físico da cena ou o binding é perdido, deixando o GameObject 3D renderizado no chão.
5. O jogador vê o item na mochila, mas também vê o 3D no chão, parecendo uma duplicação.
6. Ao tentar coletar o 3D novamente, o Host rejeita com `Could not find item owner with id: <id>` porque o item já foi removido da lista autoritativa do mundo no Host.

## Comportamento desejado

1. **Prevenção:** Ao concluir uma operação de inventário bem-sucedida cuja origem era o chão (`From is GClass3390`), o manipulador do cliente (`ClientInventoryOperationHandler`) deve verificar ativamente se o `LootItem` 3D daquele item ainda está presente na cena (`Singleton<GameWorld>.Instance.LootList`) e forçar sua destruição imediata via `DestroyLoot(lootItem)`.
2. **Auto-Cura:** Se o jogador clicar em um `LootItem` no chão e o Host rejeitar a operação com o erro contendo `Could not find item owner with id`, o cliente deve reconhecer que o item físico não existe mais no servidor, localizar o `LootItem` pelo ID rejeitado e destruí-lo imediatamente da cena do cliente, eliminando o fantasma visual sem spammar erros futuros.

## Critérios de aceite

- [ ] Quando um convidado coleta um item do chão, o modelo 3D desaparece imediatamente de sua tela ao término da operação, sem deixar resíduos visuais.
- [ ] O item é mantido íntegro no inventário/mochila do convidado e do Host.
- [ ] Se por qualquer motivo um item 3D fantasma persistir na tela e o jogador tentar coletá-lo, a resposta de erro `Could not find item owner` destrói imediatamente o modelo 3D local.
- [ ] **Fika/multiplayer:** O Host e outros clientes continuam recebendo a replicação normal de inventário e mundo; nenhuma regressão na visualização de outros jogadores.
- [ ] **Estado entre raids:** N/A: os GameObjects de `LootItem` são vinculados exclusivamente ao ciclo de vida da cena de raid ativa e limpos no descarregamento da raid.

## Corner cases

- [ ] **Item coletado é contêiner ou mochila com itens dentro:** A destruição do `LootItem` pai deve limpar toda a hierarquia visual do mundo sem corromper os itens internos que foram para a mochila.
- [ ] **Tentativa de destruir LootItem já nulo ou destruído:** O método deve checar nulos e tratar exceções silenciosamente com log de diagnóstico, evitando `NullReferenceException`.
- [ ] **Interação simultânea de dois jogadores no mesmo item:** Se o jogador A pegou primeiro, a tentativa subsequente do jogador B que receber `Could not find item owner` destruirá o item na tela do jogador B sem quebrar seu inventário.

## Fora de escopo

- Alterações na lógica de contêineres órfãos dropados no chão (já cobertos pelo Item 018).
- Mudanças na autoridade global de inventário (escopo do Item 031).

## Referências

- [`references/eft-decompiled/Assembly-CSharp/EFT.Interactive/LootItem.cs:218, 429-443`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/LootItem.cs#L218)
- [`references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs:1570-1597`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L1570)
- [`mods/FIKA/backlog/018-container-orfao-dropado-sem-refresh/018-container-orfao-dropado-sem-refresh-05-asbuild.md:80-81`](../018-container-orfao-dropado-sem-refresh/018-container-orfao-dropado-sem-refresh-05-asbuild.md#L80)
- Log do Host (`E:\Tarkov Red Line\BepInEx\LogOutput.log:4079`) e Convidado (`LogOutput (30).log:6241`)

## Histórico

| Data | Evento |
|---|---|
| 2026-11-02 | Item criado com base em relato in-game e diagnóstico cruzado de logs |

