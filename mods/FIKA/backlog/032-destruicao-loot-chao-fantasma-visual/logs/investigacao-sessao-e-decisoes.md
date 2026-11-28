# Relatório de Investigação, Discussão de Soluções e Decisões da Sessão (Item 032)
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Data:** 2026-11-02  
**Contexto:** Investigação e resolução do bug de modelo 3D de loot ("fantasma visual") permanecer no chão após coleta bem-sucedida pelo convidado.  
**Arquivos de Log Analisados:**
- Convidado (SIVAN): [`guest-sivan-LogOutput.log`](guest-sivan-LogOutput.log) (~545 KB)
- Host (Erick Saraiva): [`host-LogOutput.log`](host-LogOutput.log) (~419 KB)

---

## 1. O que foi encontrado nos logs

### A. Sequência de Ações do Jogador Convidado (SIVAN)
1. **Localização e Reorganização de Espaço:**
   - O Convidado encontrou um motor elétrico solto no chão (`loose loot`) e não tinha espaço imediato na mochila.
   - O jogador manipulou seu inventário (moveu itens internos e dropou itens no chão) para liberar o volume de grid necessário (2x2 slots).
2. **Coleta Bem-Sucedida do Motor Elétrico (Op 628 / 629):**
   - O Convidado iniciou a operação `MoveOperationClass` transferindo o motor elétrico da raiz do mundo (`From is GClass3390`, que representa o chão no EFT) para a sua mochila.
   - O pacote de rede `InventoryPacket` foi transmitido ao Host.
3. **Recebimento e Execução pelo Host:**
   - No log do Host (`host-LogOutput.log`), a operação foi recebida no `ObservedInventoryController`, validada e executada com sucesso (`EOperationStatus.Succeeded`).
   - O Host chamou nativamente `Singleton<GameWorld>.Instance.DestroyLoot(lootItem)`.
   - **Resultado no Host:** O modelo 3D do motor elétrico desapareceu imediatamente do mundo na tela do Host.
4. **Divergência Visual no Convidado ("Fantasma Visual"):**
   - No cliente do Convidado (`guest-sivan-LogOutput.log`), o motor elétrico entrou logicamente na mochila do jogador (o inventário aceitou a inserção e o item ficou utilizável).
   - Porém, a subscrição reativa nativa de eventos do EFT (`ItemOwner.RemoveItemEvent += RemoveLootItem`) falhou em destruir fisicamente o GameObject 3D na hierarquia da cena do Unity no cliente do convidado.
   - **Resultado no Convidado:** O motor elétrico estava na mochila, mas o modelo 3D continuava visível no chão, gerando a forte ilusão de que o item havia sido "duplicado".

### B. Tentativas Repetidas de Coleta e a Cascata de Rejeições (Op 630 a 640)
1. Ao ver o motor elétrico ainda renderizado no chão, o Convidado acreditou que havia um segundo motor disponível e tentou coletá-lo sucessivas vezes.
2. Como o motor original já havia sido retirado do mundo e transferido para a mochila, a entidade de mundo correspondente (`ItemOwner` associado ao chão) já não existia mais no Host.
3. Para cada novo clique do Convidado, o cliente despachava uma nova operação `Move` tentando retirar um item que já não pertencia mais ao mundo.
4. O Host rejeitou cada uma dessas requisições com a mensagem exata registrada nos logs:
   ```text
   [Error  :   Fika.Core] ClientInventoryOperationHandler::ReceiveStatusFromServer - Status was failed: Move - Could not find item owner with id 08.01.2025_00:03:19_0.00000000000000_...
   ```
5. Essas 9 rejeições consecutivas inundaram os logs do Convidado até que o jogador percebeu que o item no chão era inerte/incoletável.

---

## 2. O que foi discutido na sessão para tentar sanar o problema

Durante a sessão, diversas hipóteses e abordagens foram levantadas e analisadas criticamente com base no código descompilado do EFT (`Assembly-CSharp`), código do FIKA (`Fika.Core`) e no relato dos jogadores:

### Hipótese 1: Dessincronização de Grid por Reorganização Prévia
- **Discussão:** Foi levantada a possibilidade de que as movimentações anteriores feitas pelo Sivan (drop de itens para abrir espaço) tivessem ficado desatualizadas entre o Convidado e o Host. Sob essa premissa, o motor estaria tentando entrar em slots que o Host ainda considerava ocupados, gerando falha de colisão.
- **Por que foi refutada:** O relato direto do Host ("eu vi o motor sumir do chão e o Sivan viu o motor entrar na mochila dele") somado ao log do Host comprovou que a operação original **não falhou**! O Host aceitou a transição e atualizou a mochila do Convidado no servidor sem qualquer rejeição de grid. O grid estava 100% sincronizado.

### Hipótese 2: Snapshot Preventivo de Contêineres (Opção 2 inicial)
- **Discussão:** Foi sugerido salvar um snapshot do contêiner antes de operações arriscadas e realizar um rollback automático caso a operação fosse rejeitada pelo servidor.
- **Por que foi descartada:**
  1. No gerenciamento de inventário do EFT, reverter programaticamente o estado de um contêiner para um snapshot anterior enquanto o jogador continua manipulando outros itens cria colisões catastróficas de identificadores (`Item.Id`) no dicionário de itens gerenciados, gerando exceções de chaves duplicadas e corrupção de estado.
  2. Mais importante: o problema em questão não era uma operação falha que precisava ser revertida, mas sim uma operação bem-sucedida cujo modelo visual 3D externo não foi apagado. O snapshot não teria efeito nenhum sobre o GameObject 3D no chão.

### Hipótese 3: Barreira Sequencial Síncrona de Inventário (Opção 3 inicial)
- **Discussão:** Foi sugerido travar o inventário do Convidado em cada arraste de item, enfileirando as ações e só permitindo o próximo movimento após o Host retornar o ACK (confirmação de rede) da operação anterior.
- **Por que foi descartada:**
  1. Adiciona um atraso severo de tempo de ida e volta de rede (RTT completo: 30 a 150 ms por item). Em momentos de organização rápida de mochila ou saque sob fogo cruzado, o inventário ficaria engasgado e extremamente arrastado ("lagado").
  2. Como a operação original do motor elétrico foi aceita pelo Host quase instantaneamente, a barreira sequencial teria permitido a operação normalmente e o modelo 3D fantasma continuaria no chão da mesma forma.

### O Ponto de Inflexão da Discussão
O relato de que o Host viu o item sumir do chão e o Convidado viu o item entrar na mochila foi a prova definitiva:
- A lógica de inventário gerenciada pelo FIKA/EFT funcionou com sucesso.
- O defeito era puramente **visual e localizado no cliente do convidado**: o GameObject 3D (`LootItem`) órfão na cena do Unity não foi destruído pelo evento reativo nativo.

---

## 3. O que foi decidido e aplicado

Decidiu-se aplicar uma solução cirúrgica e resiliente em **dupla camada** em [`ClientInventoryOperationHandler.cs`](../../modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs):

### Camada 1: Prevenção Ativa na Conclusão de Coleta do Chão (`HandleResult`)
- **Decisão:** Não confiar cegamente que a subscrição de eventos nativa do EFT consiga sempre encontrar e destruir o GameObject 3D a tempo após uma coleta do chão.
- **Implementação:**
  - Em `HandleResult`, ao concluir uma operação com sucesso (`OperationResult?.Succeed == true || serverStatus == EOperationStatus.Succeeded`):
  - Verifica se a origem do item é o chão (`moveOp.From is GClass3390`).
  - Invoca o helper seguro `CleanupWorldLootItemIfPresent(moveOp.Item?.Id)`.
  - Este método busca o `LootItem` na lista global de loot da cena (`Singleton<GameWorld>.Instance.LootList`) e, se ainda existir, dispara `gameWorld.DestroyLoot(lootItem)`.
  - O modelo 3D é sumariamente eliminado do mundo local, prevenindo qualquer resíduo fantasma na raiz.

### Camada 2: Auto-Cura Reativa em Rejeições de Dono Inexistente (`ReceiveStatusFromServer`)
- **Decisão:** Caso ocorra qualquer anomalia ou atraso visual onde o jogador veja um modelo 3D que já não existe no Host, a primeira tentativa de clique deve auto-destruir o objeto visual em vez de continuar exibindo-o.
- **Implementação:**
  - Em `ReceiveStatusFromServer`, no bloco de falha (`EOperationStatus.Failed`):
  - Verifica se a operação vinha do chão (`failedMove.From is GClass3390`) e se a mensagem de erro do Host contém `"Could not find item owner"`.
  - Ao identificar essa condição (prova irrefutável de que o item já foi recolhido no servidor), aciona `CleanupWorldLootItemIfPresent(failedMove.Item?.Id)`.
  - O GameObject 3D fantasma é destruído imediatamente no cliente, cessando qualquer tentativa subsequente de clique.

### Preservação e Segurança Arquitetural
- **Proteção de Contêineres:** A checagem `From is GClass3390` restringe a ação estritamente a itens soltos no piso. Itens retirados de contêineres no chão (mochilas dropadas, caixas de munição, jaquetas) possuem `From` como `GridItemAddress` e não acionam a destruição do contêiner pai.
- **Tolerância a Nulos e Idempotência:** `CleanupWorldLootItemIfPresent` valida a instanciação do `GameWorld`, a existência da lista de loot e protege toda a execução com `try/catch` e logging em `FikaGlobals.LogError`. Se o EFT já tiver destruído o objeto nativamente, o método retorna silenciosamente sem qualquer custo.

### Versionamento e Compilação
- **SemVer:** Incrementado para `v2.10.6` em `FikaPlugin.cs` e `Fika.Core.csproj`.
- **Isolamento de Build:** Compilação realizada com sucesso (`dotnet build -c Release`), gerando binários estritamente dentro da pasta do mod (`mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Build/BepInEx/plugins/Fika.Core.dll`), sem qualquer cópia para as pastas do jogo.
- **Ciclo de Backlog:** Documentação integralizada no item 032 ([Spec Funcional](../032-destruicao-loot-chao-fantasma-visual-01-spec.md), [Spec Técnica](../032-destruicao-loot-chao-fantasma-visual-02-spec-tech.md), [Tech Review](../032-destruicao-loot-chao-fantasma-visual-03-spec-tech-review-01.md), [Code Review](../032-destruicao-loot-chao-fantasma-visual-04-code-review-01.md), [As-Built](../032-destruicao-loot-chao-fantasma-visual-05-asbuild.md) e [Sessão 19](../../memory/sessions.md)).

