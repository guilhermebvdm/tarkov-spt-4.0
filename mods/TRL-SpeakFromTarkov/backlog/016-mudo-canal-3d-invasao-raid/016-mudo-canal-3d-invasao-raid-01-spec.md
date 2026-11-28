# 016 — Jogador que invade a raid fica mudo no canal de voz posicional até falar primeiro

**Mod:** TRL-SpeakFromTarkov
**Status:** Backlog
**Criado:** 2026-09-24

## Visão geral

O mod retransmite voz posicional (3D, com atenuação por distância) entre jogadores próximos, e mantém um cache de "pra qual conexão de rede mandar a voz de cada jogador" que só é preenchido quando aquele jogador específico transmite pelo menos um pacote de voz na raid atual. Um jogador que invade uma raid já em andamento fica sem esse cache preenchido pra ele mesmo (do ponto de vista de quem já está retransmitindo) até ele próprio falar pela primeira vez — até lá, ele não recebe a voz posicional de nenhum outro jogador próximo, mesmo que eles estejam falando ativamente. É um "apagão de áudio" unilateral: o invasor não ouve ninguém, mas assim que ele fala uma vez, passa a ouvir normalmente.

## Comportamento atual

- O mod guarda, por jogador, a referência de rede necessária pra mandar a voz dele pra outros jogadores próximos.
- Essa referência só é aprendida no momento em que aquele jogador específico transmite seu primeiro pacote de voz na raid — não existe nenhum outro momento (como "jogador conectou") que preencha essa informação antes disso.
- Um jogador que invade a raid e nunca falou ainda simplesmente não está nesse cache — quando outro jogador próximo fala, a retransmissão da voz dele tenta usar essa referência, não encontra, e descarta silenciosamente o pacote de voz pro invasor.
- O invasor não ouve ninguém no canal de voz posicional (3D) até ele mesmo transmitir pelo menos uma vez — a partir daí, o problema se resolve sozinho pro resto da raid.

## Comportamento desejado

- Um jogador que invade uma raid já em andamento precisa conseguir ouvir a voz posicional de outros jogadores próximos desde o momento em que se conecta, sem precisar falar primeiro pra "se cadastrar" no sistema.

## Critérios de aceite

- [ ] Jogador B invade uma raid em andamento e, sem nunca ter transmitido voz, consegue ouvir o Jogador A (que está próximo e falando) normalmente, com a atenuação 3D correta.
- [ ] O comportamento atual (jogador que fala aprende a referência necessária) continua funcionando pra quem já está na raid desde o início — a correção não pode regredir esse caminho.
- [ ] Jogadores que já estavam na raid desde o início continuam ouvindo uns aos outros normalmente após a correção.
- [ ] **Fika/multiplayer:** o comportamento correto se aplica independente de quantos jogadores invadem a raid depois do início, e independente da ordem em que cada um fala pela primeira vez.
- [ ] **Estado entre raids:** N/A — o cache de retransmissão é por raid, sem nenhuma persistência entre raids.

## Corner cases

- [ ] Jogador B invade a raid e, antes mesmo de qualquer outro jogador falar, ele próprio fala primeiro — não deve haver nenhum efeito colateral negativo da correção nesse caso (que já funciona hoje).
- [ ] Múltiplos jogadores invadindo a raid em sequência rápida, nenhum deles jamais falando — todos devem conseguir ouvir jogadores que já estavam presentes e falando, mesmo sem nunca terem transmitido nada eles mesmos.
- [ ] Jogador que invade a raid e imediatamente desconecta (reconexão rápida) — a correção não deve deixar referências de rede obsoletas causando erro ao tentar retransmitir voz pra uma conexão que não existe mais.

## Fora de escopo

- [ ] A definir

## Referências

- Investigação técnica realizada em auditoria de compatibilidade com o item 010 do backlog do FIKA (Join In Progress / Invasão) — mecanismo identificado: o cache de retransmissão de voz posicional só é populado quando o jogador RECEPTOR já transmitiu pelo menos um pacote de voz nesta raid, o que deixa quem entra tardiamente e ainda não falou sem receber voz de ninguém.
- Efeito colateral relacionado, mas distinto, do que já foi corrigido no item 014 deste mesmo backlog (`014-spatial-culling-host-side`) — aquele item corrigiu a resolução de conexão de rede por jogador (misturando dois espaços de numeração incompatíveis) e documentou como "limitação conhecida" que a primeira fala do host pode não alcançar quem ainda não abriu o microfone; esta investigação mostra que o efeito real é mais amplo — o invasor fica mudo em relação a QUALQUER jogador (não só o host) até ele mesmo falar, não o contrário.
- Mesma classe de problema identificada e corrigida no item 014 do backlog do FIKA (bots nunca reconheciam jogador invasor como inimigo, por causa de uma checagem pontual cedo demais que falhava silenciosamente pra quem chegava depois).

## Histórico

| Data | Evento |
|---|---|
| 2026-09-24 | Item criado via `/add-backlog-item`, a partir de auditoria de compatibilidade com a feature de invasão de raid em andamento do FIKA (item 010) — refina a limitação conhecida documentada no item 014 deste mod |
