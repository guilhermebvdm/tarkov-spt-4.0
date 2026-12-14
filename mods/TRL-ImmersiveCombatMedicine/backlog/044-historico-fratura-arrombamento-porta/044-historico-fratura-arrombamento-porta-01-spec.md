# 044 — Histórico de Fratura por Raid e Re-fratura ao Arrombar Porta — Spec Funcional

- **Item:** `044-historico-fratura-arrombamento-porta`
- **Mod:** `TRL-ImmersiveCombatMedicine`
- **Target / Fork:** `modded-V6`
- **Data:** 2026-12-08
- **Status:** 🔵 Em andamento

---

## 1. Objetivo

Registrar um histórico **por raid** de ossos quebrados (fraturas) especificamente para a **perna direita** e o **braço direito**. Mesmo após o jogador curar a fratura durante a raid (usando tala, medkit com cura de fratura ou cirurgia), o membro permanece registrado como fragilizado até o fim da raid. Se o jogador decidir arrombar uma porta usando aquele membro:

- **Chutar a porta (parado ou andando)** → usa a **perna direita** → se a perna direita já quebrou nesta raid, ela **quebra novamente**.
- **Trombar correndo na porta (breach em sprint)** → usa o **braço direito** → se o braço direito já quebrou nesta raid, ele **quebra novamente**.

Ao encerrar a raid (extração, morte, MIA, desconexão ou saída forçada), o histórico é completamente limpo e não vaza para a raid seguinte.

---

## 2. Escopo e Regras de Comportamento

1. **Membros monitorados (exclusivo):**
   - Apenas **perna direita** (`RightLeg`) e **braço direito** (`RightArm`).
   - Fraturas na perna esquerda ou braço esquerdo **não** entram no histórico e **não** provocam re-fratura ao arrombar porta.
2. **Registro do histórico na raid:**
   - Qualquer fratura ocorrida na perna direita ou no braço direito durante a raid (tiro, queda, estimulante, spawn já fraturado etc.) marca aquele membro no histórico da raid.
   - Curar a fratura (tala, Alu Splint, Grizzly, Surv12 etc.) **não** apaga o histórico da raid.
   - O histórico **não** é consumido em uso único: se o jogador re-quebrar ao arrombar, passar tala novamente e arrombar outra porta na mesma raid, quebra novamente.
3. **Gatilho de arrombamento de porta:**
   - **Chute (sem sprint):** verifica histórico da **perna direita**. Se houver histórico e o membro não estiver atualmente fraturado nem zerado/destruído, aplica nova fratura na perna direita.
   - **Trombada correndo (com sprint):** verifica histórico do **braço direito**. Se houver histórico e o membro não estiver atualmente fraturado nem zerado/destruído, aplica nova fratura no braço direito.
   - O gatilho vale **tanto** quando a porta abre (arrombamento bem-sucedido) **quanto** quando a porta resiste (porta trancada ou lado errado — o impacto físico ocorre igual).
   - O momento da re-fratura deve coincidir com o **impacto** na porta, não com o início da aproximação.
4. **Limpeza entre raids:**
   - O histórico pertence estritamente à raid corrente e é limpo no encerramento e no início de toda raid (incluindo trânsito entre mapas).
5. **Configuração F12:**
   - Toggle em `6. Trauma 2.0 (Consumidores)` (`Breach Re-Fracture`, padrão `true`), governado também pelo master geral do mod (`ConfigMasterEnabled`). Desligar mid-raid impede novas re-fraturas sem quebrar o jogo.

---

## 3. Critérios de Aceite

- **AC1 (Perna direita + tala + chute):** Jogador quebra a perna direita na raid, cura com tala, e chuta uma porta (aberta ou trancada) → a perna direita quebra novamente no instante do impacto.
- **AC2 (Braço direito + tala + breach correndo):** Jogador quebra o braço direito na raid, cura com tala, e arromba uma porta correndo → o braço direito quebra novamente no instante do impacto.
- **AC3 (Isolamento de membros):**
  - Quebrar apenas a perna esquerda ou o braço esquerdo e arrombar porta (chutando ou correndo) **não** gera fratura.
  - Quebrar apenas o braço direito e **chutar** porta parado **não** quebra a perna direita nem o braço direito.
  - Quebrar apenas a perna direita e arrombar porta **correndo** **não** quebra o braço direito nem a perna direita.
- **AC4 (Sem histórico prévio):** Arrombar porta (chutando ou correndo) sem ter quebrado o respectivo membro nesta raid **não** gera fratura.
- **AC5 (Repetibilidade na mesma raid):** Após re-quebrar no chute e passar tala de novo na mesma raid, chutar outra porta quebra novamente.
- **AC6 (Membro zerado/destruído ou já fraturado):** Se o membro já estiver fraturado ou estiver zerado (blacked), o gatilho é no-op seguro (sem erro ou duplicação de efeito).
- **AC7 (Estado entre raids — critério padrão):** Sair da raid (extração, morte ou MIA) e iniciar uma segunda raid limpa totalmente o histórico. Na segunda raid, sem nova fratura, arrombar porta não quebra osso; auditoria de purga (`TraumaPurge`) reporta resíduo `0`.
- **AC8 (Fika / Multiplayer — critério padrão):** Em raid cooperativa Fika, o arrombamento de porta por outro jogador (espelho remoto) **nunca** quebra osso do jogador local nem altera o histórico local; o arrombamento do próprio jogador local aplica a fratura apenas em si mesmo com propagação nativa pelo Fika.
- **AC9 (Desligar no F12):** Com o toggle `Breach Re-Fracture` (ou o master do mod) desligado, arrombar porta não dispara re-fratura.

---

## 4. Corner Cases

1. **Spawn já fraturado:** Jogador entra na raid trazendo fratura da raid anterior no perfil, passa tala no início da raid e depois chuta uma porta → como a fratura existiu nesta raid, o histórico registra o membro no spawn e o chute re-quebra.
2. **Breach cancelado antes do impacto:** Se o jogador iniciar interação de breach correndo mas a animação for interrompida antes do impacto, o marcador temporário de "breach em sprint" não deve ficar preso e contaminar um chute parado futuro.
3. **Analgesia ativa (Painkiller):** Analgésico mascara a dor, não regenera osso calcificado — a re-fratura ocorre normalmente mesmo sob analgésico (o jogador segue podendo andar/correr conforme regras de analgésico + Trauma 2.0).
4. **Bots (IA):** Escopo restrito a jogadores humanos (`!player.IsAI`); bots arrombando portas não acionam o sistema.
5. **Esconderijo (Hideout):** O sistema não opera no Hideout (`HideoutGameWorld`).
