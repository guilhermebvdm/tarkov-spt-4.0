# 014 — Corrigir Handshake em Servidor Headless e Suprimir DeathSetup sem Rig Visual · Review Técnico 01

**Mod:** VisceralCombat  
**Spec técnica avaliada:** [014-corrigir-handshake-fika-headless-deathsetup-02-spec-tech.md](014-corrigir-handshake-fika-headless-deathsetup-02-spec-tech.md)  
**Data:** 2026-11-03  
**Status do Review:** 🟢 Aprovado com ressalvas incorporadas  

---

## 1. Análise Crítica de Premissas e Diagnóstico

### 1.1 Causa Raiz do Handshake em Headless (Verificação Matemática)
- **Premissa original (Item 010):** Assumiu que `serverCoopHandler.MyPlayer != null` em qualquer host Fika.
- **Realidade no Headless:** Em `Fika.Headless`, o processo roda como servidor dedicado autônomo sem cliente visual/player local. Conforme `references/fika-plugin/Fika.Core/Main/Components/CoopHandler.cs:38`, `MyPlayer` é inicializado exclusivamente quando há um jogador local (`FikaPlayer`). No headless, `MyPlayer == null`.
- **Consequência demonstrada no log:**
  1. `if (serverCoopHandler != null && serverCoopHandler.MyPlayer != null)` falha.
  2. `allConfirmed` permanece `false`.
  3. `presentHumanCount` permanece `0`.
  4. O log emite: `Not all 0 present players confirmed mod yet (2 ACKs total) — retrying in 10s (invasão de raid em andamento?)`.
  5. `_handshakeAcks.Count == 2` comprova que os dois clientes conectados responderam, mas o laço nunca valida a condição.
- **Conclusão:** Diagnóstico 100% exato e irrefutável.

### 1.2 Causa Raiz dos Warnings de PuppetMaster em Headless
- Em `GameStartedPatch.cs:29-32`: `if (FikaBackendUtils.IsHeadless) return;`. Logo, `VisceralEntry.Instance.effectContainer` é propositalmente nulo no headless.
- Quando um bot é abatido, `KillPatch.DeathSetup` tenta acessar `Utils.SetupPuppetMaster`, que checa `effectContainer.activeRagdollBase` (`Utils.cs:66`).
- Por ser nulo, emite warning de asset ausente e falha em localizar `PuppetMaster`, poluindo o log do servidor dedicado com warnings a cada eliminação.
- **Conclusão:** Retornar antecipadamente em `KillPatch.DeathSetup` logo após o despacho de rede (`SendRagdollSync`) resolve completamente a poluição de logs sem interferir na simulação física do servidor (o headless utiliza os colisores nativos da simulação do EFT).

---

## 2. Riscos Identificados e Medidas de Contorno

### Risco CR-01: Concorrência ao iterar `serverCoopHandler.HumanPlayers`
- **Problema:** Em C#, o uso direto de `foreach (var human in serverCoopHandler.HumanPlayers)` pode lançar `InvalidOperationException: Collection was modified` se outro jogador conectar ou desconectar no exato milissegundo de execução da corrotina.
- **Mitigação:** Copiar a lista para um array temporário (`serverCoopHandler.HumanPlayers.ToArray()`) ou iterar com índice tradicional `for (int i = 0; i < serverCoopHandler.HumanPlayers.Count; i++)` com guarda para `null`. O snapshot via `ToArray()` é leve (sala típica de 2 a 5 jogadores) e garante thread/coroutine safety.

### Risco CR-02: Falso-positivo no início da raid em Headless
- **Problema:** No início da partida em um servidor headless, `HumanPlayers` pode estar vazio (`Count == 0`) enquanto os clientes ainda estão na tela de carregamento. Se a lógica interpretasse "0 jogadores = todos confirmados", ativaria o mod antes de qualquer cliente ter enviado seu ACK.
- **Mitigação:** No ambiente headless (`isHeadless`), exigir explicitamente `presentHumanCount > 0` antes de validar `allConfirmed = true`. Se não houver clientes humanos conectados ainda, o laço deve aguardar os primeiros jogadores entrarem.

### Risco CR-03: Regressão no modo Solo ou Listen Server
- **Problema:** Em Listen Server ou Solo coop, o host não deve exigir confirmação de si mesmo.
- **Mitigação:** Quando `hostNetId.HasValue` (Listen Server), o jogador que corresponde ao host é ignorado no loop de confirmação. Se for o único jogador na sala (`presentHumanCount == 0`), `allConfirmed = true` ativa normalmente para jogo solo.

---

## 3. Veredito Técnico

A spec técnica proposta resolve ambos os sintomas apresentados no log do usuário de forma cirúrgica e segura.
As ressalvas de concorrência (`ToArray()`) e guarda de sala vazia em headless (`presentHumanCount > 0`) devem ser rigorosamente aplicadas no código.
Aprovado para implementação direta no mod (`modded/`).

