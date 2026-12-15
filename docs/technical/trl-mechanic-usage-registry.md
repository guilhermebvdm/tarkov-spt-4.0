---
title: Registro de uso de mecânicas (padrão TRL para o bônus)
date: 2026-12-14
status: 🟢 Vivo
authors: Guilherme + agente
---

# Registro de uso de mecânicas — padrão TRL

Padrão que **todo mod TRL** segue quando tem mecânica que pode valer bônus, por exemplo XP por partida, a quem joga com ela ligada. O próprio mod de bônus ainda não existe. Este documento fixa o que cada mod precisa entregar desde já, para que o mod de bônus possa ser feito depois sem mexer nos outros.

> **Estado:** padrão decidido pelo Guilherme em 14/12/2026, numa chamada de voz. Nada implementado. Os primeiros mods a seguir o padrão são o TRL-Handling (item H-035) e o TRL-Mobility.

---

## 1. Decisões

| # | Decisão | Palavras do Guilherme |
|---|---|---|
| R1 | O registro é **por mecânica**, não por mod. O estado do `Enable Mod (Global)` entra junto, porque desligado ele desliga todas as mecânicas. | — |
| R2 | A fonte confiável é a **parte de servidor de cada mod**, nunca o que o cliente diz no fim da partida. | "vamos fazer esses registros no servidor" |
| R3 | O formato do registro é **um padrão único** para todos os mods TRL. | "ele precisará ser um padrão, pra que todos os mods que a gente for colocar essa mecânica de bônus sigam esse padrão" |
| R4 | O bônus de cada mecânica é **proporcional ao tempo de uso** na raid. Abaixo de um mínimo de uso, por exemplo 50%, o bônus daquela mecânica é zero. | "Sim, concordo" |
| R5 | **O agente decide sozinho**, pelo critério da §4, se cada mecânica nova entra no bônus. Ele registra a decisão e o motivo na spec e avisa o Guilherme, que pode mudar. Em 2026-12-14 às 22:44, essa regra substituiu a anterior, em que o agente perguntava ao Guilherme a cada mecânica. | "sobre você conseguir decidir sozinho… são mecânicas mais difíceis, que é a base do mod. Por exemplo, a postura… entra como bônus" |
| R6 | A dependência corre num sentido só: o mod de bônus depende dos registros. Os mods de mecânica funcionam iguais sem o mod de bônus. | — |

## 2. O que cada mod entrega

1. **Ponto único de mudança.** O estado de cada mecânica muda em um único lugar do código. No TRL-Handling, esse lugar é o `Feature.TurnOn`/`TurnOff`, que liga e desliga uma mecânica; no TRL-Mobility, o `Feature.SetActive` (`mods/TRL-Mobility/modded/Client/Core/Feature.cs`). É ali que entra o aviso ao servidor. Quando um recurso tem mais de uma chave de ligar (no TRL-Mobility, o item 009 tem agachar e inclinar), cada chave que entra no bônus é uma mecânica própria (`mechanics[].id`), e o aviso sai também quando a chave muda.
2. **Aviso ao servidor.** Durante a raid, o cliente avisa à parte de servidor do mod cada vez que uma mecânica marcada como "entra no bônus" liga ou desliga. O aviso leva o horário.
3. **Registro por partida.** A parte de servidor guarda, por jogador e por partida, a lista desses avisos e o início e o fim da raid.
4. **Leitura para o bônus.** A parte de servidor permite ao mod de bônus ler esse registro no formato da §3.

## 3. Formato do registro (rascunho, versão 1)

A versão 1 fica fechada quando o primeiro mod implementar o registro. Depois disso, mudar o formato exige subir a versão.

| Campo | Significado |
|---|---|
| `schemaVersion` | versão do formato; começa em `1` |
| `mod` | GUID do mod, por exemplo `com.trl.handling` |
| `profileId` | jogador |
| `raidId` | identificador da partida |
| `raidStart` / `raidEnd` | início e fim da raid, no relógio do servidor |
| `mechanics[]` | uma entrada por mecânica que entra no bônus |
| `mechanics[].id` | nome estável da mecânica, por exemplo `posture`; não muda entre versões do mod |
| `mechanics[].events[]` | lista de `{ time, on }`, com o horário de cada liga/desliga |

O mod de bônus calcula o tempo ligado de cada mecânica a partir dos eventos. Ele não precisa saber como a mecânica funciona.

## 4. Decisão obrigatória na spec de cada mecânica

Ao escrever a spec funcional de uma mecânica nova num mod TRL, o agente decide se ela **entra no bônus**, pelo critério abaixo.

**Entra** a mecânica que é base do mod e muda muito o jeito de jogar, deixando o jogo mais difícil. Exemplo: a troca de postura da arma. Quem não usa não ganha o bônus dela; quem usa ganha.

**Fica fora** a mecânica que:
- é ajuste de conforto;
- deixa o jogo igual ao normal ou mais fácil;
- só garante algo que outra mecânica já faz.

A decisão e o motivo ficam registrados na spec, e o Guilherme recebe um aviso. Ele pode mudar a decisão. Se entrar, a mecânica:
- recebe um `mechanics[].id` estável;
- passa a avisar o servidor, conforme a §2.

Decisões já tomadas, que servem de referência para o critério:

| Mod | Item | Mecânica | Bônus | Motivo |
|---|---|---|---|---|
| TRL-Handling | H-002 | `Enable Stances` (postura da arma) | ✅ entra | base do mod; muda muito o jogo (Guilherme, 22:44) |
| TRL-Handling | H-014 a H-022 | Manual Chambering (câmara manual, ferrolho, bomba, revólver) | ✅ entra | base do mod e a mecânica mais difícil, mais até que a postura; cada chave própria vira um `mechanics[].id` (Guilherme, 22:45) |
| TRL-Handling | H-002 | `Block Active Mount In Stance` | fora | as posturas 1 a 3 já não apoiam na parede; a trava não acrescenta dificuldade (Guilherme, 22:43) |
| TRL-Handling | H-004 | curvas da troca de postura | dentro de `posture` | fazem parte da postura; não têm registro próprio (decisão do agente pelo critério) |
| TRL-Handling | H-004 | `ADS Speed Compression (%)` | fora | ajuste de sensação; facilita armas pesadas (decisão do agente pelo critério) |
| TRL-Mobility | 008 | `Block Movement While Hands Busy` | fora | fica ligada por padrão para todos; não conta como dificuldade (Guilherme, 22:36) |
| TRL-Mobility | 009 | agachar, deitar e inclinar mais rápido | fora | deixa o jogo igual ao normal ou mais fácil (Guilherme, 22:39) |
| TRL-Mobility | 003 | `walk-speed` (andar mais devagar) e `sprint-speed` (correr mais devagar) | ✅ entram | base do mod; deixam o jogo mais difícil (decisão do agente pelo critério; Guilherme confirmou às 22:46) |
| TRL-Mobility | 004 e 005 | correr agachado e rastejar rápido | fora | dão um movimento a mais; deixam o jogo igual ou mais fácil (decisão do agente pelo critério) |
| TRL-Mobility | 006 | `body-inertia` (inércia do corpo) | ✅ entra | deixa o jogo mais difícil; conta com a chave ligada e o valor acima do normal do jogo (decisão do agente pelo critério) |
| TRL-Mobility | 007 | `hold-breath-oxygen` (gasto extra de oxigênio ao prender a respiração) | ✅ entra | deixa o jogo mais difícil; conta só com o gasto extra acima de 0 (decisão do agente pelo critério) |

## 5. Em aberto

- O que o bônus dá: experiência ou outra recompensa. O Guilherme define depois (23:35).
- O valor exato do mínimo de uso (R4).
- Desligar a mecânica só nos momentos de combate escapa da regra do tempo. Uma saída é dar mais peso ao tempo em combate, e para isso o servidor também precisaria registrar quando o jogador está em combate.
- O peso de cada mecânica no bônus. Decisão do Guilherme (22:45): o peso fica para o fim, quando se souber quantos mods e mecânicas entram, e segue a dificuldade. Mecânica mais difícil ganha mais experiência. Já se sabe que o Manual Chambering pesa mais que a postura.
- Mecânica com ajuste que pode passar do normal do jogo (no TRL-Mobility 003, o F12 aceita até ×2, mais rápido que o jogo). A proposta é o tempo só contar enquanto o valor final deixar o jogo mais difícil que o normal. Para isso, o aviso ao servidor também teria que levar o valor do ajuste.

---

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-14 | Guilherme | Criado a partir das decisões da chamada de voz (sessão BodyCamera). |
| 2026-12-14 | Umbigo Preto | docs(handling): H-035 bonus rule, proportional to usage time with a minimum |
| 2026-12-14 | Claude | §2.1: ponto único do TRL-Mobility e caso de um recurso com mais de uma chave |
| 2026-12-14 | Umbigo Preto | feat(TRL-Handling): item 034 server part and per-item log (0.2.0) |
| 2026-12-14 | Claude | R5 e §4: o agente decide pelo critério "base do mod, muda muito o jogo"; tabela das decisões já tomadas |
| 2026-12-14 | Claude | §4: Mobility 003 entra no bônus; §5: ajuste que passa do normal do jogo |
| 2026-12-14 | Claude | §4: Manual Chambering entra no bônus; §5: peso por dificuldade, decidido no fim |
| 2026-12-14 | Umbigo Preto | docs(TRL-Mobility): item 009 stays out of the bonus |
| 2026-12-14 | Umbigo Preto | feat(TRL-Handling): item 002 stance owner, technical spec and code before review (0.3.0) |
| 2026-12-14 | Umbigo Preto | docs(TRL-Mobility): item 003 joins the bonus by the criterion |
| 2026-12-14 | Umbigo Preto | docs(handling): item 002 properties, changelog and in-game tests |
| 2026-12-14 | Umbigo Preto | docs(TRL-Mobility): isolate max speed, acceleration and bot speed in the final tests |
| 2026-12-14 | Umbigo Preto | fix(TRL-Mobility): independent review of items 006-007 applied (0.11.1) |
| 2026-12-14 | Umbigo Preto | feat(TRL-Handling): item 003 technical review 01 applied (0.4.1) |
| 2026-12-15 | Umbigo Preto | feat(TRL-Handling): item 004 per-channel transition curves, aim camera without dip, ADS speed compression (0.5.0, bef... |
| 2026-12-15 | Umbigo Preto | feat(TRL-Handling): item 004 technical review 01 applied (0.5.1) |
