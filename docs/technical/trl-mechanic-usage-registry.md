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
| R5 | **A cada mecânica nova, o agente pergunta ao Guilherme** se ela entra ou não no bônus. | "cada mecânica, você me pergunta se ela vai entrar ou não como bônus" |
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

## 4. Pergunta obrigatória na spec de cada mecânica

Ao escrever a spec funcional de uma mecânica nova num mod TRL, o agente pergunta ao Guilherme se ela **entra no bônus**. A resposta fica registrada na spec. Se entrar, a mecânica:
- recebe um `mechanics[].id` estável;
- passa a avisar o servidor, conforme a §2.

## 5. Em aberto

- O valor exato do mínimo de uso (R4).
- Desligar a mecânica só nos momentos de combate escapa da regra do tempo. Uma saída é dar mais peso ao tempo em combate, e para isso o servidor também precisaria registrar quando o jogador está em combate.
- O peso de cada mecânica no bônus.

---

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-14 | Guilherme | Criado a partir das decisões da chamada de voz (sessão BodyCamera). |
| 2026-12-14 | Umbigo Preto | docs(handling): H-035 bonus rule, proportional to usage time with a minimum |
| 2026-12-14 | Claude | §2.1: ponto único do TRL-Mobility e caso de um recurso com mais de uma chave |
| 2026-12-14 | Umbigo Preto | feat(TRL-Handling): item 034 server part and per-item log (0.2.0) |
