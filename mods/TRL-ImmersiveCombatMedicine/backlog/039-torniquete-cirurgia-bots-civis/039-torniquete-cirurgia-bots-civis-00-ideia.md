# 039 — Adaptação de Torniquetes e Cirurgia (Itens 036/037) para Bots Aliados e Civis (Ideia / Backlog Futuro)

> **Status:** 📋 Registrado no backlog (futuro)
> **Contexto:** Hoje os Itens 036 e 037 são restritos a **jogadores humanos (`!player.IsAI`)** para evitar conflitos com mods de IA (SAIN / ORBIT).

## Motivação
Futuramente haverá um mod de IA com **civis** (e/ou bots aliados de esquadrão) que podem ficar feridos em combate e precisarão ser estabilizados e tratados por jogadores médicos usando a mesma mecânica completa do ICM (torniquete segurando sangramento pesado piscando → cirurgia/hemostático → remoção do torniquete pelo Painel Médico do Inventário).

## Requisitos Técnicos a Resolver Quando For Implementado
1. **Filtro de elegibilidade (`IsEligibleForTourniquetSystem(Player)`):** diferenciar bots inimigos (continuam excluídos) de **bots civis / aliados do esquadrão** (elegíveis).
2. **Trava anti-loop na IA (SAIN / ORBIT / Vanilla `BotMedecine`):** enquanto o bot/civil estiver com torniquete ativo contendo um `HeavyBleeding`, impedir que a IA tente se curar em loop infinito por enxergar `HasEffect(HeavyBleeding) == true`.
3. **Gestão de isquemia/remoção:** definir se civis/bots aliados entram em isquemia/necrose ou ficam estabilizados aguardando remoção pelo médico no Painel Médico do Inventário (Item 038, clique direito no badge `TQ`).
4. **Inventário:** decidir se bots/civis usam estado lógico apenas (sem precisar materializar item físico em `tq_ally_1..4`) ou se devolvem o torniquete ao médico na remoção.
