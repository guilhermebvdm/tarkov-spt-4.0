# 010 — Parte de servidor

**Mod:** TRL-Mobility
**Status:** Backlog
**Criado:** 2026-12-14

## Visão geral

Parte de servidor SPT própria do TRL-Mobility ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) D13). Ela guarda o trabalho de ajuste do autor (valores-base, valores de fábrica de cada ajuste do jogador, mínimo e máximo de cada ajuste e curvas) e o envia ao cliente. Sem essa resposta, nenhuma mecânica liga: quem copiar só a DLL de cliente não consegue usar o mod. Entra logo depois da base (001) e antes das mecânicas.

## Comportamento atual

- O TRL-Mobility só tem a parte de cliente (item 001). As mecânicas ainda não existem.
- No StancesAndMobility, todos os valores ficam no próprio cliente, no código ou no F12.

## Comportamento desejado

- **Parte de servidor própria**, instalada no servidor SPT (`SPT/user/mods/`), separada da do TRL-Handling.
- **O servidor guarda e envia** ao cliente: valor-base de cada valor essencial, valor de fábrica do ajuste do jogador, mínimo e máximo desse ajuste e as curvas. A resposta é igual para todos os jogadores.
- **O cliente pede os valores ao servidor** no boot, sem travar o jogo, e pede de novo no início de cada sessão enquanto não tiver recebido, a não ser que o servidor tenha dito que não tem a parte de servidor ou que é de outra versão: aí para de pedir até reiniciar o jogo.
- **Sem resposta** (parte de servidor ausente, servidor fora do ar, versão incompatível): nenhuma mecânica liga, o jogo segue vanilla e o log registra **um** aviso por execução do jogo, com o motivo.
- **Não dependem do servidor** (preferências locais, D13): `Enable Mod (Global)`, a chave de cada mecânica e `Debug Overlay`.
- **Ajuste do jogador:** cada mecânica futura terá no F12 um ajuste (multiplicador ou deslocamento) aplicado pelo cliente sobre a base do servidor, limitado ao mínimo e máximo enviados. Sem a base, o ajuste não tem efeito.
- **Versão:** servidor e cliente com formatos de resposta diferentes não se misturam; o cliente recusa e avisa.
- **Tela de depuração** mostra se os valores do servidor foram recebidos.

## Critérios de aceite

- [ ] Com a parte de servidor instalada, o log do servidor SPT mostra `TRL-Mobility-Server 0.3.0 ready at /trl/mobility/essentials` e o log do cliente mostra `Essential values loaded from server 0.3.0 (1 values, 1 curves)` no boot.
- [ ] Com `Dev Test Feature` ligado, ao entrar numa raid o log mostra `Dev test: devtest.sample = 1 (base 1, Multiplier), devtest.curve has 2 points`.
- [ ] Sem a parte de servidor: o log do cliente mostra um único aviso `Server values unavailable, mechanics stay off and the game stays vanilla: TRL-Mobility-Server is not installed...` (os erros do próprio cliente do SPT para a rota inexistente aparecem uma vez, no boot); `Dev Test Feature` (mecânica) não liga; `Debug Overlay` liga e mostra `Server values: no answer: ...`; o jogo segue normal.
- [ ] Ligar e desligar `Enable Mod (Global)` e `Debug Overlay` funciona com e sem a parte de servidor.
- [ ] **Fika/multiplayer:** host, headless e jogadores recebem os valores do mesmo servidor SPT; cada um registra `Essential values loaded` no próprio log. A parte de servidor não manda nada pela rede do FIKA.
- [ ] **Estado entre raids:** os valores recebidos valem até fechar o jogo; raid 1 → sair → raid 2 não pede de novo nem perde os valores. Sem resposta na raid 1, a raid 2 tenta de novo e, se receber, as mecânicas ligam já na raid 2.

## Corner cases

- [ ] Servidor responde com erro ou texto que não é o esperado: tratado como "sem resposta", sem exceção no log além do aviso único.
- [ ] Servidor de versão diferente (formato de resposta diferente): recusado com aviso que diz que as versões diferem.
- [ ] Vários inícios de sessão seguidos sem resposta: no máximo um pedido em andamento por vez.
- [ ] Resposta chega durante uma sessão: as mecânicas ligam na hora, como se fossem ligadas pelo F12 no meio da raid.
- [ ] Hideout: o pedido também é feito ao abrir o hideout, se ainda faltar a resposta.

## Fora de escopo

- [ ] Os valores de cada mecânica (cada item 003 a 009 acrescenta os seus no servidor).
- [ ] Proteção forte contra cópia (ofuscação, assinatura): o objetivo é só que a DLL de cliente sozinha não funcione.

## Referências

- [Reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) — D13, regra 10.
- `mods/CustomClasses/modded/Server/SkillMultipliersRouter.cs` — modelo de rota de servidor lida pelo cliente.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Item criado (D13) e spec funcional escrita, com revisão inline (`/review-spec`): critérios Fika e entre raids preenchidos, corner cases de resposta inválida e versão |
| 2026-12-14 | Ajustes da review técnica 01 (resposta definitiva para de pedir; resposta no meio da sessão liga na hora) |
