# 033 — Auditoria do sync de loot e inventário no coop (notas para investigar depois)
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Fork de trabalho:** `modded-V4-teste-sync` (mais recente)
**Status:** ⚪ Backlog. Só anotação, sem spec nem código ainda.
**Criado:** 2026-11-04
**Origem:** conferência do item [032](../032-destruicao-loot-chao-fantasma-visual/) (motor elétrico do SIVAN).

## Por que existe

O item 032 trata o sintoma (modelo no chão), mas a causa do motor aparecer na mochila e no chão ao mesmo tempo não foi encontrada. Antes de mexer de novo, queremos entender como o sync funciona de ponta a ponta.

## O que investigar

1. **FIKA original x nosso fork.** Comparar `references/fika-plugin/` com `modded-V4-teste-sync` em:
   - convidado lootando (chão, corpo, container);
   - inventário convidado → host;
   - inventário host → convidado (incluindo operações de bots);
   - o que acontece quando um lado rejeita ou não consegue aplicar uma operação.

   Separar o que já vem do FIKA do que nossos itens mudaram (002, 012, 016, 018, 022, 023, 030, 031, 032).
2. **Referência da indústria (fonte externa).** Como jogos multiplayer tratam isso: servidor autoritativo, previsão no cliente com reconciliação, posse de item, reenvio do estado completo ao detectar divergência. Comparar com o modelo do FIKA, em que o cliente só aplica depois do `Started` do host.
3. **Conclusão esperada:** dizer se dá para ter um caminho de ressincronização geral, em vez de um remendo por sintoma.

## Fatos já conferidos (raid de 2026-11-02, logs em `../032-destruicao-loot-chao-fantasma-visual/logs/`)

- O host aplicou a coleta do motor: o host viu o item sumir, e nenhuma das 21 rejeições é a primeira coleta.
- Nas 9 rejeições seguintes (ops 630–640), o objeto clicado pelo convidado tem endereço no chão (`TraderControllerClass+Class2455`) e destino (2,2) na mochila. Logo, a explicação "um só objeto, sobrou o modelo" não fecha.
- Duas hipóteses abertas:
  - **A:** duas cópias com o mesmo id no convidado (mais provável; origem não encontrada).
  - **B:** operação presa entre o início e a conclusão. O jogo desenha o item no destino ao iniciar e só tira do chão ao concluir, mas não foi achado ponto de trava.
- Colete dessincronizado: 11 rejeições no `wild_vest` do SIVAN (ops 614–651), com a mesma célula ocupada no host e livre no convidado.
- Operação alheia descartada no convidado: linha 5395 do log, `netId 25`, "Not enough space in target". O log não diz qual item era.
- O relatório do item 032 cita "Op 628/629", `Succeeded`, `DestroyLoot` e uma mensagem de erro que não existem nos logs.

## Perguntas em aberto

- O SIVAN extraiu com o motor? O item na mochila estava normal?
- De onde viria uma segunda cópia do item no convidado?
- O que ocupava a célula do colete no host?
- Quem é o `netId 25`?
- Qual cópia do inventário do convidado vale ao fim da raid?

## Ideias de diagnóstico (ainda não aplicadas)

- Logar cada coleta do chão bem-sucedida no convidado.
- Contar itens do chão com o mesmo id.
- Logar item e dono da operação descartada.
- Na Camada 2 do item 032, comparar o id do erro com o id do item.
