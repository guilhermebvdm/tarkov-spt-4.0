# 008 — Mão ocupada em prone

**Mod:** TRL-Mobility
**Status:** Em progresso
**Criado:** 2026-12-14

## Visão geral

Porta o C8 do TRL-StancesAndMobility ([reanálise](../../docs/01-reanalise-corpo-stancesandmobility.md) §4): deitado (prone), o personagem não se move enquanto uma ação de mão acontece (checar carregador, checar câmara, examinar a arma). Ganha a chave no F12 que o mod antigo não tinha e o filtro por referência antes de qualquer outra leitura.

## Comportamento atual

- No StancesAndMobility, o bloqueio roda para todo personagem em todo quadro (`ProneHandsBusyMovementBlockPatch`), procura o jogador por reflexão a cada chamada e não tem chave para desligar.
- No jogo vanilla, dá para rastejar enquanto checa o carregador; a recarga já trava o movimento no próprio jogo.

## Comportamento desejado

- Deitado, enquanto a mão está ocupada com uma ação, o personagem não se move; ao terminar a ação, volta a rastejar.
- Em pé e agachado, nada muda (vanilla).
- Chave no F12 `Block Movement While Hands Busy`, ligada por padrão (mesmo comportamento do mod antigo), sob a chave geral.
- Só para o próprio personagem (regra 8); bots e outros jogadores não são afetados por este cliente.
- Custo: para todo outro personagem, uma comparação por quadro; o trabalho só acontece no próprio personagem.

## Critérios de aceite

- [ ] Deitado, checar o carregador e apertar W: o personagem não sai do lugar até a animação terminar; depois volta a rastejar.
- [ ] Agachado e em pé, checar o carregador e andar: o personagem anda (vanilla).
- [ ] Com a chave desligada no F12 (ou a chave geral desligada) no meio da raid: deitado, checar o carregador e rastejar funciona (vanilla).
- [ ] Debug Overlay mostra o custo do recurso abaixo de 0,05 ms.
- [ ] **Fika/multiplayer:** com dois jogadores, o bloqueio vale só para quem tem a chave ligada; o outro jogador vê o personagem parado (a posição chega pela rede do jogo). Bots no headless não são afetados.
- [ ] **Estado entre raids:** a referência ao jogador é solta no fim da sessão; na raid seguinte, o bloqueio vale para o novo personagem.

## Corner cases

- [ ] Arma de mão diferente de arma de fogo (faca, granada, remédio): sem animador de arma, nada é bloqueado.
- [ ] Mão ocupada ao deitar: o bloqueio começa assim que o personagem está deitado.
- [ ] TRL-StancesAndMobility instalado junto, com o bloqueio dele: os dois zeram o mesmo movimento; resultado igual, sem conflito. A trava do StancesAndMobility não tem chave: com ele instalado, ela vale sempre, mesmo com a do Mobility desligada.
- [ ] Morte durante a ação de mão: nada a fazer; a sessão termina pelo descarte do mundo.

## Bônus (registro de uso)

Padrão: [docs/technical/trl-mechanic-usage-registry.md](../../../../docs/technical/trl-mechanic-usage-registry.md) §4.

- **Entra no bônus? Não.** Guilherme, 2026-12-14 22:36, por chamada de voz na sessão BodyCamera: "Não, não entra no bônus. Ele vai ser padrão para os jogadores. Pode deixar a chave de Enable/Disable, se você for colocar. Mas ele não entra como dificuldade."
- Sem `mechanics[].id`; não avisa o servidor.
- Ligado por padrão; a chave `Block Movement While Hands Busy` continua.

## Fora de escopo

- [ ] Chave no StancesAndMobility para desligar o bloqueio dele: não será feita (Guilherme, 2026-12-14 22:34: "deixa ele quietinho").

## Referências

- `mods/TRL-StancesAndMobility/modded/Patches/ProneHandsBusyMovementBlockPatch.cs` — comportamento a portar (ideia, não código).

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec funcional criada, com revisão inline (`/review-spec`): critérios Fika e entre raids, corner cases de arma não-de-fogo e convivência |
| 2026-12-14 | Seção Bônus (padrão `trl-mechanic-usage-registry.md`); pergunta ao Guilherme pendente |
| 2026-12-14 | Chave do C8 no StancesAndMobility 2.30.0 |
| 2026-12-14 | Chave do C8 no StancesAndMobility cancelada (22:34) |
| 2026-12-14 | Bônus: não entra (Guilherme, 22:36) |
