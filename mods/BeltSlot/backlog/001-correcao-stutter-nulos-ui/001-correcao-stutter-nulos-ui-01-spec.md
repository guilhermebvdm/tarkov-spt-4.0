# 001 — Correção de Stutter e Nulos na UI (BeltSlot)

**Mod:** BeltSlot  
**Status:** Backlog  
**Criado:** 2026-11-02  

## Visão geral

O mod BeltSlot causa micro-travamentos severos e repetitivos (stuttering) sempre que o jogador abre o inventário ou a tela de saque em raid. Este item tem como objetivo eliminar completamente essas falhas de interface, removendo o processamento redundante a cada quadro por item, blindando os elementos gráficos contra ausência de referências na interface e protegendo o disco contra tempestades de registros de erro.

## Comportamento atual

- Quando o jogador abre o inventário pessoal, um contêiner de saque ou o corpo de um inimigo durante a partida, o mod executa rotinas de verificação visual repetidamente para cada item exibido na tela, a cada quadro por segundo.
- Durante essas checagens, o mod tenta atualizar elementos visuais dos slots de cinto e braçadeira mesmo quando não há qualquer alteração no item equipado.
- Se os componentes visuais da interface ainda não tiverem sido instanciados ou tiverem sido destruídos na transição entre menus e raid, o mod falha internamente com erro de referência nula.
- Essas falhas ocorrem dezenas a centenas de vezes por segundo e são gravadas imediatamente no arquivo de log do jogo no disco, sobrecarregando o sistema de entrada e saída (I/O) e provocando quedas bruscas de taxa de quadros e travamentos perceptíveis para o jogador.

## Comportamento desejado

- A interface do inventário e das telas de saque deve abrir e operar com fluidez constante, sem quedas de quadros ou travamentos associados ao mod.
- A atualização gráfica dos slots de cinto e braçadeira deve ocorrer exclusivamente quando houver mudança real no equipamento ou na abertura da tela, sem polling incondicional a cada quadro para todos os itens da tela.
- Qualquer verificação em elementos gráficos da interface deve ser protegida para não falhar caso um elemento de tela ainda não esteja carregado ou não exista na tela atual (como no saque de corpos sem cinto ou contêineres).
- Em caso de inconsistência de layout visual, o mod deve se recuperar graciosamente sem gerar tempestade de mensagens de erro no disco.

## Critérios de aceite

- [ ] Abrir e fechar a interface de inventário em raid não provoca micro-travamentos nem quedas de taxa de quadros decorrentes de escrita em log.
- [ ] Saquear corpos, caixas e contêineres contendo múltiplos itens não dispara erros no log da partida.
- [ ] O comportamento visual de alternância entre o slot de braçadeira e o slot de cinto composto continua funcionando corretamente ao equipar e desequipar cintos.
- [ ] A interface lida de forma estável com o slot vazio (sem nenhum cinto ou braçadeira equipada).
- [ ] **Fika/multiplayer:** N/A: Mod puramente client-side que atua na interface local do usuário; não sincroniza estado em rede nem afeta outros jogadores da sessão cooperativa.
- [ ] **Estado entre raids:** A troca de telas e transições de cena (Menu Principal -> Raid -> Pós-Raid -> Menu Principal) preserva o funcionamento visual sem deixar referências mortas.

## Corner cases

- [ ] **Slot de braçadeira/cinto vazio:** O mod deve exibir a arte padrão desocupada sem disparar exceções.
- [ ] **Personagem Scav do jogador:** A tela de inventário do Scav deve operar normalmente sem assumir a presença obrigatória de todos os containers de PMC.
- [ ] **Saque de corpo sem suporte a cinto:** Ao saquear bots ou entidades que não possuem o slot de cinto configurado, a interface não deve tentar manipular elementos inexistentes.
- [ ] **Abertura e fechamento rápidos do inventário (spam de Tab):** A alternância rápida de telas não deve causar inconsistências de estado nem travar a interface.

## Fora de escopo

- [ ] A definir

## Referências

- Relatório de investigação: `D:\Projetos\GITHUB TARKOV\gemini-investigacao\relatorio-2-beltslot.md`

## Histórico

| Data | Evento |
|---|---|
| 2026-11-02 | Item criado no backlog via `/add-backlog-item` |
| 2026-11-02 | Revisão inline via `/review-spec`: remoção de referências a classes de código, especificação puramente funcional e critérios mensuráveis |
