# Logs de Evidência — Item 032: Loot Fantasma Visual no Convidado

Este diretório contém os logs brutos capturados na raid cooperativa de 2026-11-02, documentando a reprodução exata e servindo como evidência histórica para o bug e a validação da solução implementada no item 032.

> 📖 **Documentação Completa da Sessão:**  
> Para a análise aprofundada de tudo o que foi encontrado nos logs, as hipóteses debatidas, os motivos do descarte das opções 2 e 3 e a arquitetura da solução aplicada, consulte o relatório:  
> 👉 **[`investigacao-sessao-e-decisoes.md`](investigacao-sessao-e-decisoes.md)**

---

## Arquivos de Log

1. **[`guest-sivan-LogOutput.log`](guest-sivan-LogOutput.log)**
   - **Origem:** Cliente Convidado (Jogador SIVAN)
   - **Tamanho:** ~545 KB
   - **Papel:** Convidado que encontrou o item no chão (motor elétrico), organizou o inventário, coletou o item com sucesso para sua mochila, mas continuou visualizando o modelo 3D físico renderizado no chão ("loot fantasma"). Ao tentar interagir repetidamente com o objeto visual fantasma, gerou uma sequência de falhas de inventário com erro `Could not find item owner with id ...`.

2. **[`host-LogOutput.log`](host-LogOutput.log)**
   - **Origem:** Cliente Host (Jogador Erick Saraiva)
   - **Tamanho:** ~419 KB
   - **Papel:** Host autoritativo que recebeu e processou a operação original de coleta (Op 628/629) enviada pelo SIVAN. O Host aceitou a mudança de inventário e removeu o modelo 3D físico do chão localmente via `GameWorld.DestroyLoot`. Para o Host, o chão ficou imediatamente vazio e limpo. Ao receber as tentativas subsequentes (Op 630 em diante), o Host rejeitou com razão, pois o item não existia mais no mundo (`Could not find item owner`).

---

## Correlação Chave de Eventos nos Logs

### 1. Sucesso da Coleta Inicial (O Item Entra na Mochila do Convidado)
- **Log do Convidado:** Operação de inventário (Op 628/629) despachada para o Host solicitando mover o item da raiz do chão (`GClass3390`) para a mochila.
- **Log do Host:** Host recebe o pacote de operação, valida a capacidade e aceita a transição (`EOperationStatus.Succeeded`). O Host executa `DestroyLoot` e o item some para o Host.
- **Divergência Visual:** No cliente do Convidado, a subscrição reativa nativa de eventos do EFT (`ItemOwner.RemoveItemEvent += RemoveLootItem`) falha em destruir o GameObject 3D físico, deixando a malha visual estática no chão.

### 2. Tentativas Repetidas de Coleta do Fantasma (Operações 630 a 640)
- O convidado clica novamente no modelo 3D que ainda vê no chão, tentando coletar:
  ```text
  [Error  :   Fika.Core] ClientInventoryOperationHandler::ReceiveStatusFromServer - Status was failed: Move - Could not find item owner with id 08.01.2025_00:03:19_0.00000000000000_...
  ```
- O erro é rejeitado pelo Host porque o dono no mundo (`ItemOwner`) já foi descartado quando o motor elétrico foi recolhido.
- Essas falhas poluíram os logs do convidado com 9 tentativas infrutíferas até o jogador desistir.

---

## Solução Vinculada
A implementação desenvolvida no item 032 (`Fika.Core.dll` v2.10.6):
- **Prevenção (`HandleResult`):** Garante a destruição física imediata via `Singleton<GameWorld>.Instance.DestroyLoot` na conclusão bem-sucedida da Op 628/629, impedindo o surgimento do modelo fantasma.
- **Auto-Cura (`ReceiveStatusFromServer`):** Caso qualquer rejeição `Could not find item owner` ocorra para uma tentativa de coleta do chão, o cliente do convidado destrói o modelo 3D fantasma local instantaneamente, cessando qualquer interação residual.

