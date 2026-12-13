# 003 — camera-olha-acoes-arma

**Mod:** BodyCamera (só no fork `modded-V2`)
**Status:** Backlog
**Criado:** 2026-12-13

## Visão geral

Hoje a câmera do BodyCamera só se vira para um ponto da arma na checagem de carregador: ela olha o topo do carregador. Este item leva o mesmo efeito para as outras ações de manuseio — recarga, checar câmara, esvaziar câmara, desengasgar e inspeção — cada uma olhando para o ponto onde a ação acontece. Cada ação ganha uma força própria de 0 a 1 no menu F8, incluindo a checagem de carregador, para o jogador ligar só as que quiser.

Decisões do usuário em 2026-12-13:
- **Ponto do olhar:** cada ação olha o seu ponto (recarga: encaixe do carregador; câmara, esvaziar e desengasgar: janela de ejeção; inspeção: centro da arma).
- **"Puxar ferrolho":** entram esvaziar a câmara e desengasgar a arma. Ciclar o ferrolho depois de cada tiro (armas de ferrolho e escopeta pump) fica de fora.
- **Opções no F8:** uma força de 0 a 1 por ação, no mesmo formato do "Mag Check Look" atual.

## Termos criados nesta spec

- **Olhar da ação:** o giro da câmera em direção ao ponto da arma onde a ação acontece, que entra suave no começo da ação e sai suave no fim.
- **Ponto do olhar:** o lugar da arma para onde a câmera se vira em cada ação.

## Comportamento atual

Pela leitura do código do `modded-V2` (versão 2.0.1). Nada disto foi observado em jogo.

- **Todas as opções do BodyCamera ficam só no menu F8.** O autor esconde todas do F12.
- **"Mag Check Look"** (aba "Weapon", grupo "RELOAD & CHECKS", 0 a 1, padrão 0,50): na checagem de carregador, a câmera se vira para o topo do carregador. O giro entra em 0,3 s, sai em 0,4 s e não passa de 60° em nenhuma direção. 0 desliga; 1 centraliza o topo do carregador na tela.
- **"Handling Camera"** (mesma aba e grupo, 0 a 2, padrão 1,00): durante recarga (carregador vazio ou com munição), inspeção, checar câmara e checagem de carregador, a câmera faz um balanço gravado de poucos graus que acompanha o movimento das mãos. É uma força única para todas as ações. A checagem de câmara usa o mesmo balanço da checagem de carregador. Esse balanço não aponta para nenhum ponto da arma.
- **Recarga, checar câmara e inspeção:** só têm o balanço do "Handling Camera". Não há olhar da ação.
- **Esvaziar câmara e desengasgar:** pelo código lido, nenhuma das duas é reconhecida pelo BodyCamera; não têm nem o balanço. A confirmação de como o jogo nomeia essas ações fica para a spec técnica.

## Comportamento desejado

1. **Olhar da ação por ação**, com o mesmo jeito de entrar e sair da checagem de carregador (entra em 0,3 s, sai em 0,4 s, limite de 60°):

   | Ação | Ponto do olhar | Opção no F8 |
   |---|---|---|
   | Checagem de carregador | Topo do carregador (como hoje) | "Mag Check Look" (já existe) |
   | Recarga (vazia e com munição) | Encaixe do carregador na arma | "Reload Look" |
   | Checar câmara | Janela de ejeção | "Chamber Check Look" |
   | Esvaziar câmara | Janela de ejeção | "Unload Chamber Look" |
   | Desengasgar a arma | Janela de ejeção | "Malfunction Look" |
   | Inspeção | Centro da arma, acompanhando o giro da arma nas mãos | "Inspect Look" |

2. **Opções no F8:** cada linha acima é uma força de 0 a 1, na aba "Weapon", grupo "RELOAD & CHECKS", ao lado do "Handling Camera". 0 desliga o olhar daquela ação; 1 põe o ponto do olhar no centro da tela. Cada opção tem texto de ajuda em inglês e em russo, como as demais do menu. As novas opções também ficam escondidas do F12, como todas as do mod.
3. **"Mag Check Look"** mantém nome, faixa e padrão, para que o valor que o jogador já salvou continue valendo.
4. **"Handling Camera"** continua como está e soma o balanço gravado ao olhar da ação.
   <!-- review: confirmar com o usuário se o balanço gravado deve continuar somando ao olhar ou se o olhar substitui o balanço nas ações que ganham olhar. -->
5. **Padrão das opções novas:** 0,50, igual ao "Mag Check Look".
   <!-- review: com padrão 0,50, quem atualizar o mod passa a ver o olhar em todas as ações sem mexer em nada. Alternativa: padrão 0 (desligado) nas novas. Decisão do usuário. -->

## Critérios de aceite

- [ ] **Recarga:** com "Reload Look" = 1, durante uma recarga de fuzil e de pistola, o encaixe do carregador fica perto do centro da tela até o fim da recarga, conferido por captura de tela no meio da animação. Com "Reload Look" = 0, a câmera se comporta como na 2.0.1.
- [ ] **Janela de ejeção:** com a opção correspondente = 1, ao checar câmara, ao esvaziar câmara e ao desengasgar, a janela de ejeção fica perto do centro da tela durante a ação. Com a opção = 0, a câmera se comporta como na 2.0.1.
- [ ] **Inspeção:** com "Inspect Look" = 1, a câmera acompanha o centro da arma enquanto ela gira nas mãos durante a inspeção, sem tremer.
- [ ] **Checagem de carregador:** com "Mag Check Look" no valor salvo antes da atualização, a checagem se comporta como na 2.0.1.
- [ ] **Entrada e saída:** em cada ação o giro começa e termina sem salto visível. Interromper a ação (correr, trocar de arma, cancelar a recarga) leva a câmera de volta à posição normal em até 0,4 s.
- [ ] **Menu:** as cinco opções novas aparecem no F8, aba "Weapon", grupo "RELOAD & CHECKS", com ajuda em inglês e russo; o valor escolhido fica salvo no `BodyCamera.cfg` e volta igual depois de reiniciar o jogo.
- [ ] **Fika/multiplayer:** numa raid FIKA com 2 jogadores, quando um jogador recarrega, checa câmara, desengasga ou inspeciona, só a câmera dele se move; a câmera do outro jogador não muda, e nenhum dos dois logs (nem o do host headless, se houver) mostra erro do BodyCamera.
- [ ] **Estado entre raids:** morrer ou sair da raid no meio de uma recarga ou inspeção não deixa a câmera desviada na raid seguinte (raid 1 → extração ou morte → raid 2), e a linha de fim de raid continua mostrando `holds=none`.

## Corner cases

- [ ] **Arma sem carregador destacável** (escopeta de tubo, revólver, fuzil carregado cartucho a cartucho): a recarga não tem encaixe de carregador.
  <!-- review: decidir o ponto do olhar nesse caso — janela de ejeção (por onde entram os cartuchos na maioria dessas armas) ou nenhum olhar, só o balanço do "Handling Camera". -->
- [ ] **Recarga rápida** (soltar o carregador no chão) e recarga normal: as duas têm o olhar da recarga.
- [ ] **Ação começada em mira (ADS):** o olhar só entra quando o jogo tira a arma da mira; se o jogo mantiver a mira, o olhar não puxa a câmera para fora do alvo.
- [ ] **Ponto do olhar a mais de 60° do centro:** o giro para no limite de 60°, como na checagem de carregador.
- [ ] **Ações em sequência** (checar câmara logo depois da recarga, recarga logo depois de desengasgar): a câmera passa de um ponto ao outro sem voltar ao centro no meio e sem salto.
- [ ] **Desligar o BodyCam ou abrir o F8 no meio da ação:** a câmera volta à posição do jogo sem tranco.
- [ ] **Terceira pessoa do BodyCam e câmera no cano:** o olhar segue a mesma regra que a checagem de carregador segue hoje nesses modos.
- [ ] **Modo "Weapon" da zona morta (mira livre):** durante o olhar da ação, a arma não fica deslocada em relação ao que a câmera mostra.
- [ ] **Mods que alteram essas animações** (na lista de mods do usuário há mods de checagem de carregador e de recarga, como "Mag Check Interrupt" e "Load Ammo Anim"): o olhar começa e termina junto com a ação real, mesmo quando a animação é cortada ou trocada por outro mod.
- [ ] **Pane durante a recarga** (a arma engasga logo depois de recarregar): o olhar passa da recarga para o desengasgar sem salto.

## Fora de escopo

- [ ] Ciclar o ferrolho depois de cada tiro em armas de ferrolho e escopeta pump (decisão do usuário, 2026-12-13).
- [ ] `original/` e o fork `modded/` (pedido do usuário: só no `modded-V2`).
- [ ] A definir

## Referências

- [Item 002 — correção da auditoria 01](../002-correcao-auditoria-01/002-correcao-auditoria-01-01-spec.md) (versão 2.0.1, base deste item)
- [PROPRIEDADES.md](../../PROPRIEDADES.md)

## Histórico

| Data | Evento |
|---|---|
| 2026-12-13 | Item criado via `/add-backlog-item` |
