# 001 — Port do Scope Handjob do SPT 4.1.6 para o SPT 4.0.13

**Mod:** Scope-Handjob
**Status:** 🟡 Em progresso (compilado; falta validar em jogo)
**Criado:** 2026-12-05

## Visão geral

O Scope Handjob 1.3.0 (upstream `cb6a513`) foi escrito para o SPT 4.1.6. No 4.1 o cliente do EFT tem nomes legíveis; no 4.0 os mesmos tipos e membros têm nomes ofuscados (`GClass…`, `method_…`, `Single_…`). O port troca os nomes e **não muda comportamento**: o mod deve fazer no 4.0 exatamente o que faz no 4.1.

A primeira conversão foi feita pelo Antigravity (diff guardado em [antigravity-conversion.patch](antigravity-conversion.patch), relato dele em [antigravity-VERSAO_SPT.md](antigravity-VERSAO_SPT.md)). Este item revisa essa conversão e corrige o que ela errou.

## Comportamento atual

- `original/` (4.1) não compila nem carrega no 4.0.
- A conversão do Antigravity compila, mas três trocas apontam para o membro errado do 4.0 (ver [04-code-review-01](001-port-spt-41-to-40-04-code-review-01.md)).

## Comportamento desejado

A mão esquerda vai até a mira e mexe no anel / alavanca / botão / magnificador antes de a ampliação mudar, como no 4.1, inclusive:

- anel de zoom desenhado girando para o mesmo lado da ampliação;
- recarga, checagem de pente/câmara, portas e saque esperando a mão voltar;
- segundo estágio de uma porta já iniciada **nunca** esperando a mão;
- mão livre para trocar zoom durante tiro automático, como durante tiro semi.

## Critérios de aceite

1. Compila contra o `Assembly-CSharp` do SPT 4.0.13 com 0 erros e 0 avisos.
2. No `LogOutput.log`, o mod registra `[ScopeHandjob] 1.3.0 ready, N scope poses` e nenhum `not active, a game method could not be hooked`.
3. Roda do mouse numa mira variável (ex.: Vudu): a mão vai ao anel, o anel desenhado gira no sentido da ampliação e para nas pontas certas.
4. Tecla de modo em mira de alavanca (Specter DR), magnificador (HHS-1) e botão (FLIR RS-32): mão vai, peça mexe, modo troca.
5. Com a mão fora da empunhadura: `R` (recarga) espera a mão voltar e depois recarrega; abrir porta espera; a porta não trava no meio.
6. Em tiro automático, girar o zoom não manda a mão de volta "às pressas" por "the gun needs the left hand".
7. **FIKA:** cliente e host veem a troca de modo da mira do outro jogador (o mod usa o `SetScopeMode` do `FikaClientFirearmController`).
8. **Entre raids:** raid 1 → sair → raid 2 sem erro no log e com a mão funcionando.

## Corner cases

- Mira sem anel (ponto vermelho fixo): mod não faz nada.
- Duas miras (canted): tecla de modo sem mirar vai para a mira principal.
- Stance Overhaul ausente: o suporte a Short Stock se desliga sozinho com aviso no log.
- PiP Disabler instalado e ligado: o mod fica inativo.

## Fora de escopo

- Novas funções, mudança de GUID / nome do plugin, publicação.
- Suporte ao `TRL-StancesAndMobility` (namespace `CameraRotationMod`, diferente do Stance Overhaul que o mod procura).

## Referências

- Upstream: https://github.com/runrunromeo/Scope-Handjob @ `cb6a513`
- Assembly 4.0: `references/eft-decompiled/Assembly-CSharp/`
- Assembly 4.1: `../RedLine-SPT-4.1/references/eft-decompiled/Assembly-CSharp/`

## Histórico

| Data | Evento |
|---|---|
| 2026-12-05 | Spec criada a partir da revisão da conversão do Antigravity |
