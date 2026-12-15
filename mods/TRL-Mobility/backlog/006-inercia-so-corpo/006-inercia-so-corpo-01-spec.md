# 006 — Inércia só no corpo

**Mod:** TRL-Mobility
**Status:** Em progresso — código 0.10.0 compilado; **padrão aguardando o Guilherme** (pergunta enviada em 2026-12-14 22:58)
**Criado:** 2026-12-14

## Visão geral

Refaz o C5 do StancesAndMobility (reanálise §5.3). A inércia antiga nunca chegou ao personagem do jogador nem aos bots (achado 1), então hoje o jogo roda com a inércia normal. O 006 deixa o corpo mais pesado (arrancada, freada, troca de direção, inclinar, pular) sem mexer na velocidade de virar a arma. Ajuste sem saturar: `Lerp(inércia do jogo, 1, força)`.

## Pendente

- Padrão (chave e força base): desligada, leve 0,3 ou média 0,5. Hoje o código está com a chave desligada e a força 0,3 provisória.
- Bônus: entra pelo critério da R5 (deixa o jogo mais difícil), contando só com a chave ligada; `mechanics[].id` proposto `body-inertia`.
- Spec técnica, revisão, as-built e linhas na lista de teste: a fazer.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Esboço da spec com o código 0.10.0; padrão pendente |
