# TRL-ImmersiveCombatMedicine — Propriedades (F12 / BepInEx)

> **Data:** 2026-07-12<br>
> **Status:** 🟢 Vivo<br>
> **Responsáveis:** Guilherme<br>
> **Referências:** [docs/coop-heal-matrix.md](./docs/coop-heal-matrix.md)<br>

---

Fonte única de verdade das `ConfigEntry` expostas no menu F12 (regra do repo: toda entry nova atualiza este arquivo). Config gravada em `BepInEx/config/com.trl.immersivecombatmedicine.cfg`.

## Seção 1. Geral (Trauma)

| Nome (key) | Tipo | Padrão | Faixa | Tooltip |
|---|---|---|---|---|
| Ativar Mod | bool | `true` | — | Liga ou desliga todo o funcionamento do mod. |
| Concussion Enabled | bool | `true` | — | — | Liga ou desliga TODO o sistema de concussão do ICM (imagem, som, movimento, gatilhos, esforço e sub-concussão). Desligado = o jogo usa a concussão nativa. A calibragem fina saiu do F12. |

## Seção 2. Mecanicas (Trauma)

| Nome (key) | Tipo | Padrão | Faixa | Tooltip |
|---|---|---|---|---|
| Sistema de Desmaio | bool | `true` | — | Ativa o desmaio ao receber muito dano massivo. |
| Dive Into Prone | bool | `true` | — | Quando o ICM derruba o personagem (desmaio, tropeção, perna quebrada), ele se joga no chão com a animação de mergulho do jogo, mesmo sem estar correndo. Desligado = só deita, como antes. |

## Seção 3. Balanceamento (Trauma)

| Nome (key) | Tipo | Padrão | Faixa | Tooltip |
|---|---|---|---|---|
| Duracao Minima do Desmaio | float | `20` | 5–120 | Duração MÍNIMA (segundos) do desmaio — sorteada uniformemente até o máximo abaixo a cada novo desmaio (independente de sorteios anteriores). ALINHAR ENTRE TODOS OS PEERS. Se este valor for maior que o Máximo, os dois são trocados antes do sorteio (config sempre produz um resultado válido). |
| Duracao Maxima do Desmaio | float | `20` | 5–120 | Duração MÁXIMA (segundos) do desmaio — sorteada uniformemente a partir do Mínimo acima a cada novo desmaio. ALINHAR ENTRE TODOS OS PEERS. Com Mínimo == Máximo, o comportamento é idêntico a uma duração fixa (caso degenerado do sorteio, não um caso especial). |

## Seção 4. Keybinds (Medic)

| Nome (key) | Tipo | Padrão | Faixa | Tooltip |
|---|---|---|---|---|
| Medic Interact Key | KeyboardShortcut | `F` | — | Tecla para FECHAR o modo medico (a abertura e pelo painel nativo de interacao, tecla F do jogo). |
| Medic Interact Mode | EBandAidPressMode | `Hold` | Press·Hold·DoubleTap | Modo de ativação: Press (aperta e solta), Hold (segura), DoubleTap (aperta 2x). |
| Emergency Drop Key | KeyboardShortcut | `F` | — | Tecla para drop emergencial do item durante animação de cura. |
| Emergency Drop Mode | EBandAidPressMode | `Press` | Press·Hold·DoubleTap | Modo de ativação do drop emergencial. |
| Medic Interact Distance | float | `3.5` | 1–15 | Distancia (m) do prompt E do acionamento do modo medico (mesma regra). |

## Seção 5. Debug

| Nome (key) | Tipo | Padrão | Faixa | Tooltip |
|---|---|---|---|---|
| Invisivel para Bots | bool | `false` | — | DEBUG (host-only): bots deixam de mirar/atirar no jogador. Atirar num bot re-agroa por ≤2 s. Peers Fika continuam visíveis. |

## Seção 5. Trauma 2.0 (Motor)

Motor de estados do Trauma 2.0 (spec 002). Semântica: o motor publica sempre que `Ativar Mod` (master legado) **e** `Enable Trauma 2.0` estiverem on; estado neutro = rastrear e logar, zero efeito de gameplay. Keys em EN (migração dos textos antigos p/ i18n EN/PT entregue no item 010, `MedicLocale`). Entradas "Avançado" só aparecem com *Advanced settings* habilitado no F12.

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| Enable Trauma 2.0 | bool | `true` | — | — | Liga o motor de estados de trauma. Sem consumidores ligados não há NENHUM efeito de gameplay — só rastreamento e log. Desligar mid-raid publica a saída de todos os estados ativos. |
| Include Adrenaline As Painkiller | bool | `true` | — | — | Berserk/adrenalina conta como analgésico (paridade com o jogo — é o que o EFT considera em OnPainkillers). |
| One-Shot Cooldown Seconds | float | `4` | 3–5 | — | Anti-thrash (decisão 19): o mesmo one-shot involuntário (agachar/cair) não re-dispara nesse intervalo, por jogador e por tipo. Ciclos internos dos consumidores são isentos. |
| Reconciliation Polling Hz | float | `2` | 1–4 | Sim | Frequência do polling de reconciliação (cobre só caminhos sem evento: cirurgia FullRestore, revive do Fika, transit heal). Teto 4 Hz (D19). |
| Verbose Engine Log | bool | `false` | — | Sim | Loga detalhes de avaliação/polling. Transições de estado e supressões são SEMPRE logadas, independente desta opção. |

## Seção 6. Trauma 2.0 (Consumidores)

Toggle POR consumidor (comportamento 9 da spec funcional 002): cada consumidor se auto-gateia e, ao ser desligado mid-raid, desfaz os próprios efeitos. Todos nascem **OFF** até os itens 003+ entregarem.

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| Legs Effects | bool | `true` | — | — | Mancar N1/N2 + agachar involuntário (item 003). Governado pelo master Trauma 2.0; desligar mid-raid desfaz caps e cancela agachares pendentes. (Key renomeada na entrega do 003 — ver tabela Renomeadas.) |
| Fall Cycle | bool | `true` | — | — | Cair + ciclo de levantar (item 004). Governado pelo master Trauma 2.0; desligar mid-raid destrava o levantar na hora, cancela quedas pendentes e libera bots (o mancar interim do 003 NÃO volta). OFF com Legs Effects ON: o aviso (toast) da 1ª ocorrência da linha Cair ainda aparece — registry de consumidores é por região (PA-01-14). (Key renomeada na entrega do 004 — ver tabela Renomeadas.) |
| Arms Effects | bool | `true` | — | — | Tremor contínuo + cancelamento de ADS escalonado (item 005). Governado pelo master Trauma 2.0; desligar mid-raid remove o tremor e cancela o lockout. (Key renomeada na entrega do 005 — ver tabela Renomeadas.) |
| Stomach Effects | bool | `true` | — | — | Agachar involuntário probabilístico ao zerar o estômago (item 006). Governado pelo master Trauma 2.0; desligar mid-raid cancela agachares pendentes DO ESTÔMAGO (não toca os de pernas); o "sem ar" legado NÃO volta. (Key renomeada na entrega do 006 — ver tabela Renomeadas.) |
| Blackout 2.0 | bool | `true` | — | — | Gatilho percentual de desmaio (item 007): tórax ≥50% da vida atual (piso 25 de dano absoluto) rola p=50%, imune sob analgésico; cabeça ≥25% da vida atual (piso 10) rola p=50%, p=25% sob analgésico. Governado pelo master "Sistema de Desmaio" — este toggle decide SÓ a lógica de entrada (percentual ou nenhuma); o limiar fixo legado NÃO volta mesmo desligado. (Key renomeada na entrega do 007 — ver tabela Renomeadas.) |
| Pain Voice | bool | `true` | — | — | Falas de dor ao ferir membro (item 019): perna/braço FRATURADO usa a fala dedicada do jogo (`LegBroken`/`HandBroken` — os mesmos gatilhos que os bots usam nesse evento); membro zerado e estômago zerado usam o grito de agonia; perder a mira por braço ferido usa ofego (`OnBreath`). Analgésico cala e bots são mudos (regras copiadas do vanilla — `Player.cs:31241`). Não fala em spawn ferido, ao curar, nem durante desmaio. Só áudio: desligar não altera nenhum efeito de gameplay. |
| Debug Test Consumer | bool | `false` | — | Sim | Consumidor de teste SEM efeito de gameplay: registra-se ATIVO para as TRÊS regiões (pernas/braços/estômago), destravando o toast/i18n para validação (AC5 da spec funcional). |

## Removidas

| Nome (key) | Removida em | Motivo |
|---|---|---|
| Shoulder Tap Key / Shoulder Tap Mode | 2026-07-12 (CR-01-15) | O toque no ombro virou ação do painel nativo de interação — keybind própria ficou morta. Valores salvos no .cfg dos usuários ficam órfãos (inofensivo). |
| Sistema de Pernas | 2026-07-25 (item 010) | Legado Trauma 2.0 aposentado (D10, item 003), sem leitura funcional fora da key — removida junto do campo `ConfigLegsEnabled`. |
| Sistema de Braços | 2026-07-25 (item 010) | Legado Trauma 2.0 aposentado (D10, item 005), sem leitura funcional fora da key mojibake já migrada (CR-02, 2026-07-12) — removida junto do campo `ConfigArmsEnabled` e do bloco de migração one-time do mojibake em `MigrateOrphanedConfigKeys()`. |
| Sistema de Estomago | 2026-07-25 (item 010) | Legado Trauma 2.0 aposentado (D10, item 006), sem leitura funcional fora da key — removida junto do campo `ConfigStomachEnabled`. |

## Renomeadas (migração automática)

| Key | Mudança | Migração |
|---|---|---|
| Sistema de Braços | 2026-07-12 (CR-02-04): a key gravada tinha bytes de encoding quebrado (`Sistema de BraÃ§os`) e foi corrigida — identidade mudou | `MigrateOrphanedConfigKeys()` no Awake copia o valor órfão 1× e REMOVE a key antiga do .cfg (CR-03-01: sem o remove, a migração re-rodava todo boot e clobberava mudanças do usuário) |
| Legs Effects (item 003) → Legs Effects | 2026-07-19 (code-review 1 do 003): **rename-at-delivery** — a key nova nasce ON para todos; o `false` do placeholder das v1.2.x não era escolha do usuário | `MigrateOrphanedConfigKeys()` DELETA a entry órfã SEM copiar o valor + `Config.Save` (lição CR-03-01: sem o delete, o BepInEx re-persiste a key morta). **Padrão a repetir** nos placeholders `Arms Effects (item 005)` / `Stomach Effects (item 006)` / `Blackout 2.0 (item 007)` na entrega de cada item. |
| Fall Cycle (item 004) → Fall Cycle | 2026-07-19 (item 004, v1.5.0): **rename-at-delivery** — a key nova nasce ON para todos; o `false` do placeholder não era escolha do usuário | `MigrateOrphanedConfigKeys()` DELETA a entry órfã SEM copiar o valor + `Config.Save` (mesmo padrão do 003). |
| Arms Effects (item 005) → Arms Effects | 2026-07-19 (item 005, v1.6.0): **rename-at-delivery** — a key nova nasce ON para todos; o `false` do placeholder não era escolha do usuário | `MigrateOrphanedConfigKeys()` DELETA a entry órfã SEM copiar o valor + `Config.Save` (mesmo padrão do 003/004). |
| Stomach Effects (item 006) → Stomach Effects | 2026-07-19 (item 006, v1.7.0): **rename-at-delivery** — a key nova nasce ON para todos; o `false` do placeholder não era escolha do usuário | `MigrateOrphanedConfigKeys()` DELETA a entry órfã SEM copiar o valor + `Config.Save` (mesmo padrão do 003/004/005). |
| Blackout 2.0 (item 007) → Blackout 2.0 | 2026-07-19 (item 007, v1.8.0): **rename-at-delivery** — a key nova nasce ON para todos; o `false` do placeholder não era escolha do usuário | `MigrateOrphanedConfigKeys()` DELETA a entry órfã SEM copiar o valor + `Config.Save` (mesmo padrão do 003/004/005/006). |
| Duracao do Desmaio → Duracao Minima do Desmaio / Duracao Maxima do Desmaio | 2026-07-19 (item 008, v1.9.0): **migração por CÓPIA** (diferente do rename-at-delivery acima) — o valor antigo era uma escolha REAL do usuário (P-2.13/P-2.15), não um placeholder inerte; descartá-lo seria regressão de UX | `MigrateOrphanedConfigKeys()` copia o valor órfão para **AMBOS** os campos novos (`Min` e `Max` = valor antigo) + `Config.Save`, reproduzindo o comportamento fixo anterior exatamente (parse com `NumberStyles.Float`/`CultureInfo.InvariantCulture` — PA-01-01 da review técnica, evita corrupção do valor em culturas pt-BR/de-DE). |

## Seção 7. Trauma 2.0 (Pernas)

Consumidor de pernas (item 003). Alvos em % da velocidade **baseline composta** (Strength + classe/skill); se a penalidade vanilla for mais dura que o alvo, vale o vanilla (clamp logado — o mod nunca acelera). Efetivo do N2 = `min(N2, N1)` (warn 1× quando o clamp atua). **Interim do FallCycle removido no 004**: a linha Cair não recebe mais o cap N2 deste consumidor — o mancar da JANELA do ciclo é do 004 (causa própria, independente do toggle `Legs Effects`); com o `Fall Cycle` OFF, a linha Cair fica **sem efeito** do mod (o interim não volta).

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| N1 Target Total Speed Percent | float | `80` | 50–95 | — | Velocidade TOTAL experienciada no Mancar N1, em % do baseline (composto com classe/skill). Se a penalidade vanilla for mais dura que o alvo, vale o vanilla (clamp logado — nunca acelera o jogador). |
| N2 Target Total Speed Percent | float | `55` | 30–90 | — | Velocidade TOTAL experienciada no Mancar N2, em % do baseline. Mesma regra de clamp do N1. Se configurado ACIMA do N1, vale o efetivo min(N2, N1) — N2 nunca é mais leve que N1 (warn no log, 1x). |
| Block Sprint On N2 | bool | `true` | — | — | Em Mancar N2 o sprint fica bloqueado, inclusive sob analgésico (o vanilla libera sprint com analgésico; este toggle mantém o bloqueio do mod). N1 segue a regra vanilla. |
| Bot Crouch Dip Seconds | float | `0.7` | 0.3–1.5 | Sim | Duração do dip de agachar de bot FORA de combate antes de devolver a pose (em combate o SAIN restaura sozinho). |

## Seção 8. Trauma 2.0 (Queda)

Consumidor do ciclo de queda (item 004, spec 004 §3). Timers lidos por `.Value` no **início de cada fase** (deadline absoluto): mudanças no F12 valem a partir da PRÓXIMA fase iniciada — contagem em andamento nunca é re-baseada. O sprint da JANELA é sempre bloqueado (contrato do cap N2 do ciclo — **não** respeita `Block Sprint On N2` da seção 7). Pisos > 0 intencionais (documentados nos tooltips).

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| Fall Window Seconds | float | `3` | 1–10 | — | JANELA: tempo DE PÉ antes de cair de novo com as duas pernas quebradas (linha Cair). Conta do fim do levantar; mudanças valem a partir da PRÓXIMA janela iniciada. Piso 1s intencional (0 degeneraria em prone permanente). |
| Fall Block Seconds | float | `15` | 5–60 | — | BLOQUEIO: tempo no chão sem poder levantar após cada queda (tentar dá som de dor e nada acontece; rastejar é livre). Mudanças valem a partir do PRÓXIMO bloqueio iniciado. Piso 5s intencional (0 anularia o ciclo, conflitando com o anti-thrash do motor). |
| Bot Fall Hold Seconds | float | `15` | 5–120 | — | Tempo MÍNIMO que um bot com linha Cair fica no chão SEM combater antes de a IA poder levantar (ao levantar, é re-derrubado enquanto a condição durar). Separado dos timers humanos. |

## Seção 9. Trauma 2.0 (Braços)

Consumidor de braços (item 005, spec 005 §3). Timers lidos por `.Value` a cada uso (sem cache). Efetivo da linha Z2+Q2 = `min` dos três timers — a linha mais severa nunca fica mais lenta que as menos severas (warn no log, 1×); Z2 vs Q2 entre si é livre (decisão 3 é default, não invariante). Estado neutro: `Arms Effects` off = zero efeito de braços do mod (só rastreamento/log do motor). Bots são EXCLUÍDOS de tremor e cancela-ADS (funcional 5 — log de exclusão).

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| ADS Cancel Seconds (Zeroed x2) | float | `4` | 1–10 | — | Segundos de mira sustentada com 2 braços ZERADOS até o cancelamento do ADS. Soltar a mira reseta o timer. |
| ADS Cancel Seconds (Fractured x2) | float | `3` | 1–10 | — | Segundos com 2 braços FRATURADOS até o cancelamento (fratura pior que zerado por design — decisão 3). |
| ADS Cancel Seconds (Zeroed + Fractured x2) | float | `2` | 1–10 | — | Segundos com 2 braços zerados E 2 fraturados. Efetivo = min dos três timers — a linha mais severa nunca fica mais lenta que as outras (warn no log, 1x). |
| Re-ADS Lockout Seconds | float | `1.5` | 1.0–1.5 | — | Bloqueio de re-mirar após o cancelamento (persiste à troca de arma). Tentativa durante o bloqueio dispara voz de dor (1 por janela). Faixa fixada pela decisão 17 (1–1,5 s). |

## Seção 10. Trauma 2.0 (Estômago)

Consumidor de estômago (item 006, spec 006 §3). Roll p=75%/25% (sem/com analgésico) na transição REAL de entrada da linha `StomachZeroed`, usando o analgésico LATCHED do instante da zerada (D8 — nunca re-consultado). Re-rola a cada zerada nova; estômago que permanece zerado não re-rola. Sliders lidos por `.Value` a cada roll (sem cache) e **independentes entre si — sem clamp** (diferente do `min(N2, N1)` do 003: aqui não há invariante de severidade a proteger; inverter é permitido, premissa para o item 011). Agachar reusa a primitiva do 003 (`TraumaPose.TryInvoluntaryCrouch`/`BotCrouchDip`) por chamada DIRETA, sem publicar no barramento de one-shot do motor — o cooldown anti-thrash (seção 5) é compartilhado com o agachar de pernas (dois agachares na mesma janela de 3-5s colapsam em um). Bots inclusos (mesmo roll, mesmo log). Sem voz dedicada (paridade com o agachar silencioso do 003).

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| Stomach Crouch Chance Percent | float | `75` | 0–100 | — | Chance (%) de agachar involuntário ao ZERAR o estômago SEM analgésico ativo. Rolada 1× por zerada (curar e zerar de novo rola de novo; estômago que permanece zerado não re-rola). 0 = nunca agacha (rolls seguem logados); 100 = sempre. |
| Stomach Crouch Chance Under Painkiller Percent | float | `25` | 0–100 | — | Chance (%) com analgésico ativo NO INSTANTE da zerada (valor congelado nessa hora — tomar/expirar analgésico depois não muda nada até a próxima zerada). Independente do slider sem analgésico — sem trava entre eles; inverter é permitido. |

## Seção 11. Trauma 2.0 (Desmaio)

> **v1.21.0:** `Wake Concussion Enabled`, `Wake Concussion Seconds` e `Blackout Blur Lead Seconds` saíram do F12 (valores fixos: 15 s, 15 s e 0,5 s). As demais desta seção continuam no F12.


Gatilho percentual de desmaio (item 007, spec 007 §3) — substitui os limiares fixos absolutos legados (tórax ≥35 / cabeça ≥10, sem gate de analgésico). Compara o dano do hit contra a vida da parte IMEDIATAMENTE ANTES daquele hit (não a vida atual pós-dano, não a vida máxima). Cada hit (pellet/fragmento) é avaliado individualmente — sem agregação. As probabilidades de roll (50% tórax, 50%/25% cabeça) são **constantes fixas no código** (`TraumaBlackoutTrigger`), não configuráveis — só os 4 números abaixo são expostos. Governado pelo `Blackout 2.0` (seção 6, sub-toggle da lógica de entrada) e pelo master `Sistema de Desmaio` (seção 2, que segue controlando o pipeline inteiro).

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| Chest Faint Percent Threshold | float | `50` | 0–100 | — | % da vida ATUAL do tórax (pré-tiro) que um hit precisa remover para rolar desmaio (p=50%; imune sob analgésico — decisão 9). Precisa TAMBÉM atingir o piso absoluto abaixo (decisão 15). |
| Head Faint Percent Threshold | float | `25` | 0–100 | — | % da vida ATUAL da cabeça (pré-tiro) que um hit precisa remover para rolar desmaio (p=50% sem analgésico, p=25% sob analgésico — cabeça NÃO fica imune). Precisa TAMBÉM atingir o piso absoluto abaixo. |
| Chest Faint Absolute Damage Floor | float | `25` | 0–100 | — | Piso de segurança (decisão 15): dano ABSOLUTO mínimo no hit do tórax, além do percentual acima — evita desmaio por hit percentualmente grande mas fisicamente insignificante (ex.: 5 de dano em tórax com 8 de vida = 62% mas só 5 de dano). |
| Head Faint Absolute Damage Floor | float | `10` | 0–100 | — | Piso de segurança (decisão 15): dano ABSOLUTO mínimo no hit da cabeça, além do percentual acima. |
| Wake Concussion Enabled | bool | `true` | — | — | Ao acordar (fim do desmaio ou reanimado por aliado/queda real do FIKA) o personagem recebe a concussão do ICM, sem zunido. Desligado = acorda sem concussão. Desligar o desmaio no F12 durante um desmaio acorda normal. |
| Wake Concussion Seconds | float | `15` | 1–60 | — | Duração (segundos) da concussão ao acordar, incluindo a dissipação final. |
| Blackout Audio Delay Seconds | float | `1` | 0–5 | — | Atraso (segundos) antes de o som do jogo começar a abaixar quando você desmaia, para dar tempo de ouvir o corpo cair. 0 = abaixa na hora, como antes. Vale a partir do próximo desmaio. |
| Silence Downed Voice | bool | `true` | — | — | Personagem desmaiado ou caído (FIKA) não fala nem grita: nenhuma fala sai, nem a do FIKA nem a do jogo base, para você e para os bots. Desligado = só o silêncio do desmaio do ICM de antes. |
| Blackout Blur Lead Seconds | float | `0.5` | 0–2 | — | Segundos de visão com o efeito de concussão (sem zunido) ANTES de a tela escurecer quando você desmaia; o personagem já está caindo. 0 = a tela escurece na hora, como antes. Vale a partir do próximo desmaio. |
| Wake Eyes Open Seconds | float | `0.5` | 0–3 | — | Ao acordar, as pálpebras (o mesmo efeito de olhos fechando do desmaio) abrem em tantos segundos, com a concussão já por baixo. Também esconde o começo da animação de pegar a arma. 0 = abre na hora, como antes. |

## Seção 13. Bots (Desmaio)

Desorientação do bot ao acordar do desmaio (item 028, v1.16.0). Duas fases: **desorientado** (não atira, não mira, não corre, cambaleia) e **recuperação** (atira com mira péssima que melhora aos poucos até o normal). Os valores são lidos uma vez a cada despertar: mudar uma opção vale a partir do **próximo** bot que acordar. Estado neutro: `Bot Daze Enabled` desligado **ou** `Bot Daze Intensity` = 0 (o bot acorda ativo, como antes). Min > Max é normalizado por troca. Os coeficientes de precisão do "pior nível" são constantes de código (calibradas em jogo), não opções.

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| Bot Daze Enabled | bool | `true` | — | — | Liga a desorientação de bots ao acordar do desmaio: ficam sem reagir e depois atiram com mira péssima que melhora aos poucos. Desligado = o bot acorda ativo, como antes. Vale a partir do próximo despertar. |
| Bot Daze Intensity | float | `1` | 0–2 | — | Multiplicador de intensidade para bots. Escala a duração das duas fases; abaixo de 1 também suaviza a penalidade de mira inicial, acima de 1 só alonga as durações. 0 desliga o efeito. |
| Bot Daze Idle Min Seconds | float | `2` | 0,5–15 | — | Tempo MÍNIMO (segundos) em que o bot acorda desorientado: não atira, não mira e cambaleia. Sorteado entre mínimo e máximo a cada despertar. |
| Bot Daze Idle Max Seconds | float | `4` | 0,5–15 | — | Tempo MÁXIMO (segundos) da fase desorientada. Se for menor que o mínimo, os dois são trocados. |
| Bot Daze Recovery Min Seconds | float | `10` | 1–60 | — | Tempo MÍNIMO (segundos) da recuperação: o bot já atira, mas com precisão péssima que melhora até o normal. |
| Bot Daze Recovery Max Seconds | float | `15` | 1–60 | — | Tempo MÁXIMO (segundos) da recuperação. Se for menor que o mínimo, os dois são trocados. |
| Bot Daze Stagger Speed Percent | float | `30` | 10–100 | — | Velocidade máxima do bot na fase desorientada, em % da velocidade normal. Cambaleio = essa velocidade + paradas curtas aleatórias. |

## Seção 14. Concussão (Protótipo)

> **v1.21.0 — fora do F12:** esta seção já está calibrada e **não aparece mais no F12**. Os valores abaixo são os **padrões fixos** do código (os valores calibrados do usuário); para mudar um, altera-se o padrão no código (`ConcussionInternalConfig`). Continua no F12 só `Concussion Enabled` (seção 1) e a seção 16 (cambaleio).


Concussão visual **própria** do ICM (itens 029/030, v1.18.0, **protótipo**): **shader** aplicado sobre a imagem viva do jogo (visão dupla com zoom nas bordas, ondulação, vinheta, perda de cor e separação de cores) somado a um balanço de câmera nos três eixos (a arma não acompanha). O shader vem do arquivo `icm_concussion.bundle`, gerado a partir do projeto Unity em `unity-shader-project/` (guia: `unity-shader-project/LEIA-ME.md`) e copiado para a **pasta do plugin**, junto com a DLL; sem ele só o balanço de câmera roda (um aviso no log). Ligada pela **tecla de teste** (padrão: ponto do teclado numérico); apertar de novo durante o efeito o encerra com saída suave. Não usa o efeito de concussão nativo do jogo. Todos os valores são **provisórios, para teste** — só viram definitivos após validação em jogo. Ao encerrar, o log do BepInEx grava `[Concussao] resumo` (visual aplicado ou não, suspensões, maior quadro, FPS durante × antes). Os valores visuais e `Intensity` valem ao vivo; duração e rampas, na entrada/saída; `Apply Point`, na próxima vez que o efeito liga. As opções de fotos do item 029 (`Ghost *`, `Capture Point`) foram **removidas**; valores antigos no `.cfg` ficam órfãos e são ignorados.

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| Intensity | float | `0.5` | 0–1 | — | Intensidade geral do efeito. 0 = nenhuma alteração visível. |
| Double Vision Enabled | bool | `true` | — | — | Liga a visão dupla (a imagem aparece duplicada e oscilando). |
| Double Vision Distance | float | `0.5` | 0–1 | — | Distância entre as duas imagens. 0 = sem duplicação. |
| Oscillation Speed | float | `0.5` | 0–1 | — | Velocidade da oscilação da visão dupla e da ondulação (0 = 0,2 ciclo por segundo; 1 = 2 ciclos por segundo, o limite de conforto). |
| Edge Zoom Enabled | bool | `true` | — | — | Amplia a imagem o suficiente para nunca aparecer borda ou área vazia. Desligado = só para comparação. |
| Wave Strength | float | `0.4` | 0–1 | — | Intensidade da ondulação da imagem (efeito de tontura). 0 = sem ondulação. |
| Vignette Strength | float | `0.5` | 0–1 | — | Escurecimento das bordas da tela. 0 = sem vinheta. |
| Desaturation Strength | float | `0.4` | 0–1 | — | Perda de cor da imagem. 0 = cor normal. |
| Chromatic Strength | float | `0.3` | 0–1 | — | Leve separação das cores, mais forte nas bordas. 0 = sem separação. |
| Camera Sway Enabled | bool | `true` | — | — | Liga o balanço de câmera nos três eixos (a arma não acompanha). |
| Sway Pitch Degrees | float | `4` | 0–20 | — | Amplitude máxima do balanço de cima para baixo, em graus (na intensidade 1). 0 = eixo parado. |
| Sway Yaw Degrees | float | `5` | 0–20 | — | Amplitude máxima do balanço para os lados, em graus (na intensidade 1). 0 = eixo parado. |
| Sway Roll Degrees | float | `8` | 0–20 | — | Amplitude máxima da inclinação lateral da câmera, em graus (na intensidade 1). 0 = eixo parado. |
| Ramp In Seconds | float | `0.5` | 0–5 | — | Tempo para o efeito chegar à intensidade total. 0 = entra na hora. Vale na próxima vez que o efeito ligar. |
| Quality | enum | `High` | `High` / `Low` | **sim** | Qualidade do efeito. Baixa usa menos leituras da imagem por pixel (mais leve, menos suave). |
| Apply Point | enum | `AfterImageEffects` | `BeforeImageEffects` / `AfterImageEffects` | **sim** | Em que ponto da renderização o efeito é aplicado. "Depois" é o que funciona no jogo (o "Antes" é descartado pelo pipeline do EFT). Vale na próxima vez que o efeito for ligado. |
| Pause On Render Change | bool | `true` | — | **sim** | Guarda de segurança: suspende por 0,4 s a camada visual ao entrar/sair da mira com LUNETA (óptica) ou quando a resolução/alvo de renderização muda (ex.: mods de resolução dinâmica com DLSS/FSR), para evitar piscadas pretas. Mira de ponto vermelho e de ferro não interrompem o efeito. O balanço de câmera continua. |
| Disable With Upscaler | bool | `false` | — | **sim** | Desliga só a camada visual (o balanço de câmera continua) quando DLSS ou FSR estão ligados. Use se notar piscadas ou rastros com upscaler. |
| Blink Enabled | bool | `true` | — | — | Piscada bem rápida (as pálpebras do jogo, as mesmas do desmaio) no início da concussão por impacto: explosão, pancada na cabeça e queda. Nunca na flashbang. Desligado = sem piscada. |
| Blink Close Seconds | float | `0.07` | 0,03–0,3 | — | Quanto tempo as pálpebras levam para fechar na piscada (segundos). |
| Blink Open Seconds | float | `0.2` | 0,05–0,6 | — | Quanto tempo as pálpebras levam para abrir na piscada (segundos); ao abrir a visão já está com o efeito de concussão. |
| Blink Min Strength | float | `0.3` | 0–1 | — | Força mínima da concussão (0 a 1) para piscar. Concussões mais fracas não piscam. Pausa fixa de 3 s entre piscadas. |
| Render Path | enum | `Auto` | Auto / CommandBuffer / ImageEffect | **sim** | Por onde o efeito é desenhado. Auto = desenhado junto com o efeito de pálpebras do jogo (antes do upscaler, na resolução de renderização) quando há FSR/DLSS, e CommandBuffer sem upscaler. Ferramenta de teste: ImageEffect ou CommandBuffer forçam um dos dois. Vale ao reiniciar o efeito. |
| Flip Vertical (Image Effect) | bool | `false` | — | **sim** | Ferramenta de teste do caminho 'ImageEffect': inverte verticalmente o efeito se a imagem aparecer de cabeça para baixo. |
| Capture Source | enum | `Auto` | Auto / CurrentActive / CameraTarget | **sim** | De onde o efeito lê a imagem. Auto = a imagem FINAL da tela quando há FSR/DLSS (corrige o efeito aparecer só num retângulo reduzido) e a imagem atual da câmera sem upscaler. Ferramenta de teste: se o efeito sumir ou ficar errado, tente CurrentActive ou CameraTarget. Vale ao reiniciar o efeito. |
| Full Viewport | bool | `false` | — | **sim** | Ferramenta de teste: desenha o efeito na tela inteira em vez de no retângulo real da câmera. Com FSR/DLSS o padrão (desligado) segue o retângulo da câmera; ligue só se a imagem ficar menor que a tela. Vale ao reiniciar o efeito. |
| Flip Vertical | bool | `false` | — | **sim** | Ferramenta de teste: inverte verticalmente o efeito se a imagem aparecer de cabeça para baixo. Vale ao vivo. |

## Seção 15. Concussão (Áudio)

> **v1.21.0 — fora do F12:** esta seção já está calibrada e **não aparece mais no F12**. Os valores abaixo são os **padrões fixos** do código (os valores calibrados do usuário); para mudar um, altera-se o padrão no código (`ConcussionInternalConfig`). Continua no F12 só `Concussion Enabled` (seção 1) e a seção 16 (cambaleio).


Áudio da concussão (item 031, **protótipo**): zunido com o som do próprio jogo, abafamento, distorção, eco e redução do volume do mundo, todos no mesmo nível de choque do efeito visual. O abafamento e o volume do mundo vão pelo **mixer do jogo** (não pelo volume global), então a voz do SFT não é reduzida; o volume global carrega só o fator do desmaio. Os filtros de distorção e eco existem só enquanto há efeito.

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| Audio Enabled | bool | `true` | — | — | Liga o áudio da concussão. Desligado = o efeito fica só visual. |
| Ring Volume | float | `0.2` | 0–1 | — | Volume do zunido. 0 = sem zunido. |
| Muffle Intensity | float | `0.8` | 0–1 | — | Intensidade do abafamento (ouvido tampado). 0 = sem abafamento. |
| Distortion Intensity | float | `1` | 0–1 | — | Intensidade da distorção do som do mundo. 0 = sem distorção. |
| Echo Intensity | float | `0.7` | 0–1 | — | Intensidade do eco curto (filtro do ouvinte) e da reverberação do mixer do jogo. 0 = sem eco. |
| World Volume Reduction | float | `0.35` | 0–0.7 | — | Quanto o volume do mundo cai com choque máximo. 0 = inalterado. |
| Ring Tail Multiplier | float | `1.1` | 1–3 | — | A duração total do zunido é a do efeito visual × este valor. 1 = acaba junto. |
| Headset Reduction | float | `0.4` | 0–0.8 | — | Quanto um headset reduz o som do efeito em fontes acústicas (explosão, mina, luz e som). Nunca anula. |
| Suppress Native Tinnitus | bool | `true` | — | **sim** | Suprime o zunido nativo do jogo enquanto o do ICM está no ar. Desligado = os dois podem tocar. |
| Muffle Min Frequency Hz | float | `800` | 300–4000 | **sim** | Frequência de corte com abafamento máximo. |
| Echo Delay Ms | float | `150` | 30–300 | **sim** | Atraso do eco (milissegundos). Abaixo de ~100 ms o eco vira um som metálico em vez de eco. |

## Seção 16. Concussão (Movimento)

> **v1.21.1:** esta seção **voltou ao F12** (era a única da concussão fora do F12 que o usuário quer calibrar: frequência do andar bêbado e do tropeção). Quando achar os valores bons, eles são fixados no código.


Movimento da concussão (item 032, **protótipo**): **andar bêbado** (empurrões de lado intermitentes e variação de velocidade), **sprint cortado**, **tropeção** (queda sem prender), **balanço das mãos** (reaproveita a "stamina dos braços" do jogo sem gastar a real) e **peso/atraso da arma** (a arma fica para trás ao girar; a câmera e o mouse não mudam). Tudo proporcional ao nível de choque do medidor; analgésico e morfina não reduzem o movimento.

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| Movement Enabled | bool | `true` | — | — | Liga o movimento da concussão (cambaleio, sprint, tropeção, mãos e arma). Desligado = só imagem e som. |
| Stagger Enabled | bool | `true` | — | — | Liga o andar bêbado (desvio lateral e variação de velocidade). |
| Stagger Max Lateral Percent | float | `30` | 0–60 | — | Desvio lateral médio máximo do andar (% do passo), feito por empurrões de lado intermitentes. |
| Stagger Max Speed Variation Percent | float | `15` | 0–40 | — | Variação máxima de velocidade (%). |
| Stagger Wave Speed | float | `0.5` | 0–1 | — | Velocidade das ondas do cambaleio (máx. ~1 variação por segundo). |
| Sprint Cut Enabled | bool | `true` | — | — | Bloqueia o sprint com choque acima do limiar. |
| Sprint Cut Threshold | float | `0.35` | 0–1 | — | Choque a partir do qual o sprint é bloqueado. 1 = nunca. |
| Stumble Enabled | bool | `true` | — | — | Choque grave pode derrubar o personagem (sem prendê-lo). |
| Stumble Threshold | float | `0.8` | 0–1 | — | Choque a partir do qual pode haver tropeção. 1 = nunca. |
| Stumble Chance Percent | float | `35` | 0–100 | — | Chance de tropeçar a cada 3 s acima do limiar. |
| Stumble Min Interval Seconds | float | `20` | 5–120 | — | Intervalo mínimo entre tropeções. |
| Bot Ground Hold Seconds | float | `2` | 0.5–10 | — | Tempo que o bot fica no chão depois de tropeçar. |
| Crouch Factor | float | `0.4` | 0–1 | — | Quanto do cambaleio resta agachado (deitado = 0). |
| Hands Sway Enabled | bool | `true` | — | — | Mãos e arma balançam como braços sem stamina (não gasta a stamina real). |
| Hands Sway Percent | float | `70` | 0–100 | — | Intensidade máxima do balanço das mãos (100 = braços sem stamina). |
| Weapon Lag Enabled | bool | `true` | — | — | A arma e as mãos ficam para trás ao girar a câmera (peso). A câmera não muda. |
| Weapon Lag Percent | float | `40` | 0–100 | — | Intensidade do atraso da arma. 0 = sem atraso. |
| Weapon Lag Ads Percent | float | `100` | 0–100 | — | Atraso ao mirar (ADS) em % do valor do quadril. 0 = sem atraso em ADS. |
| Stagger Without Input | bool | `true` | — | — | O andar bêbado da concussão também move o personagem parado, sem comando de andar (item 035). |
| Stagger Idle Min Level | float | `0.5` | 0–1 | — | Nível de choque mínimo para o cambaleio agir sem comando (item 035). |
| Test Key Concuss Nearest Bot | KeyboardShortcut | nenhuma | — | **sim** | Tecla de teste: aplica a concussão completa ao bot sob a mira (ou o mais próximo até 30 m). |

## Seção 17. Concussão (Gatilhos)

> **v1.21.0 — fora do F12:** esta seção já está calibrada e **não aparece mais no F12**. Os valores abaixo são os **padrões fixos** do código (os valores calibrados do usuário); para mudar um, altera-se o padrão no código (`ConcussionInternalConfig`). Continua no F12 só `Concussion Enabled` (seção 1) e a seção 16 (cambaleio).


Gatilhos automáticos da concussão (item 033, **protótipo**): o jogo continua criando a concussão nativa (ícone e remédios) e o ICM troca só a apresentação, num **medidor de choque** único. Explosão em 3 zonas, tiro na cabeça, queda e remédios realistas.

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| Triggers Enabled | bool | `true` | — | — | Liga os gatilhos automáticos da concussão do ICM. Desligado = só a tecla de teste e o comportamento vanilla. |
| Grenade Enabled | bool | `true` | — | — | Liga a concussão de explosão em 3 zonas (forte, média e fraca). Desligado = só a concussão nativa de granada. |
| Grenade Strong Zone Meters | float | `6` | 1–10 | — | Distância mínima (metros) da zona forte, usada quando a explosão é fraca (a zona forte é no mínimo esta ou 1,33× o raio forte do explosivo). |
| Grenade Medium End Intensity Percent | float | `45` | 0–100 | — | Intensidade (%) ao fim da zona média (onde o jogo zera a concussão nativa). |
| Grenade Weak Reach Factor | float | `2.5` | 1–5 | **sim** | Alcance da zona fraca como múltiplo do raio de concussão do explosivo (aproximação do alcance do servidor). |
| Grenade Weak Needs Line Of Sight | bool | `true` | — | — | A zona fraca exige linha de visão (parede zera). |
| Grenade Wall Factor | float | `0.5` | 0–1 | **sim** | Fator da intensidade nas zonas forte e média com parede no meio. |
| Head Hit Enabled | bool | `true` | — | — | Tiro ou golpe na cabeça que você sobrevive gera concussão (e não se houver desmaio). Fragmentos de granada ficam por conta da zona da explosão. |
| Head Hit Min Damage | float | `5` | 0–50 | — | Dano total mínimo do golpe na cabeça para gerar concussão. |
| Max Shock Per Hit | float | `0.8` | 0–1 | — | Choque máximo gerado por um único golpe. |
| Helmet Reduction Percent | float | `25` | 0–80 | — | Quanto um capacete com proteção reduz o choque de impacto na cabeça. |
| Fall Enabled | bool | `true` | — | — | Queda grande gera concussão. |
| Fall Min Damage | float | `15` | 0–100 | — | Dano de queda mínimo para gerar concussão. |
| Combine Cap | float | `1` | 0.5–1 | **sim** | Teto do nível de choque combinado de várias fontes. |
| Realistic Meds Enabled | bool | `true` | — | — | Remédios atenuam a concussão em vez de removê-la na hora. Desligado = o jogo remove como no vanilla. |
| Analgesic Attenuation Percent | float | `28` | 0–100 | — | Atenuação (%) de imagem e som por ibuprofeno e bálsamo; não muda o cambaleio. |
| Stimulant Mask Percent | float | `60` | 0–100 | — | Quanto (%) os estimulantes mascaram o choque enquanto fazem efeito. |
| Morphine Attenuation Percent | float | `25` | 0–100 | — | Atenuação (%) de imagem e som pela morfina; não cura e não muda o cambaleio. |
| Stimulant Rebound Percent | float | `40` | 0–100 | — | Parte (%) do choque mascarado que volta ao fim do estimulante. |
| Bots Triggers Enabled | bool | `true` | — | — | Bots recebem os mesmos gatilhos (desorientação e tropeço). |
| Native Sources Are Acoustic | bool | `true` | — | **sim** | Fontes nativas sem tipo conhecido (mina, luz e som, zona de mapa) contam como acústicas para o headset. O efeito colateral de estimulante nunca conta. |

## Seção 18. Concussão (Esforço)

> **v1.21.0 — fora do F12:** esta seção já está calibrada e **não aparece mais no F12**. Os valores abaixo são os **padrões fixos** do código (os valores calibrados do usuário); para mudar um, altera-se o padrão no código (`ConcussionInternalConfig`). Continua no F12 só `Concussion Enabled` (seção 1) e a seção 16 (cambaleio).


Esforço, agravante e sub-concussão (item 034, **protótipo**): uma **barra de esforço** (giro de câmera acima de uma tolerância, sprint e pulo) agrava a concussão e pode levar ao desmaio; depois da concussão fica uma **sub-concussão** de 5 minutos com pulsos leves e esporádicos de visão dupla (1 a 5 s) que aumentam com o esforço até a **recaída**; as concussões são **cumulativas** (2ª e 3ª mais fortes, apagão na 3ª) e os remédios protegem da sub-concussão enquanto fazem efeito. O giro da câmera nunca é alterado (só medido).

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| Effort Enabled | bool | `true` | — | — | Liga o esforço, o agravante e a sub-concussão. Desligado = só a concussão do 033. |
| Effort Sensitivity | float | `1` | 0–2 | — | Quão rápido o esforço enche a barra. 0 = a barra nunca sobe. |
| Sprint Counts As Effort | bool | `true` | — | — | Correr conta como esforço. |
| Jump Counts As Effort | bool | `true` | — | — | O pouso de pulo ou queda conta como esforço (proporcional à altura da queda). |
| Hold Concussion While Bar Full | bool | `true` | — | — | Enquanto a barra de esforço estiver cheia, a contagem de duração da concussão fica reiniciada (a concussão não acaba); só quando a barra deixa de estar cheia a contagem começa a cair. |
| Seconds To Fill Sprinting | float | `25` | 5–120 | — | Tempo para encher a barra só correndo. |
| Effort Per Meter Fallen | float | `0.17` | 0–0.5 | — | Esforço somado no pouso por metro de queda (1 m ≈ 0,17; 3 m ≈ 0,5). |
| Landing Min Fall Meters | float | `0.5` | 0–2 | — | Queda menor que isso (pulinho) não conta. |
| Landing Max Effort | float | `0.6` | 0.1–1 | — | Teto do esforço de um único pouso. |
| Weight Effort Multiplier Max | float | `1.5` | 1–3 | — | Multiplicador do esforço de sprint e pouso com sobrepeso máximo (peso leve = ×1). |
| Turn Burst Window Seconds | float | `0.15` | 0.05–0.5 | — | Janela curta em que os graus girados são somados para detectar giro MUITO rápido. |
| Turn Burst Threshold Degrees | float | `60` | 10–120 | — | Graus girados na janela a partir dos quais o giro conta como esforço. |
| Effort Per Degree | float | `0.003` | 0–0.01 | — | Quanto cada grau girado em rajada soma na barra (estalo de 90° ≈ 0,09; de 180° ≈ 0,36). |
| Rest Seconds To Empty | float | `8` | 5–120 | — | Tempo de repouso para esvaziar a barra cheia. |
| Aggravation Max Shock | float | `0.5` | 0–0.5 | — | Acréscimo máximo de choque pelo esforço. 0 = sem agravante. |
| Warning From Bar | float | `0.7` | 0–1 | — | A partir de quanto da barra o aviso (visão estreita e som abafado) começa. 1 = sem aviso. |
| Aggravation Faint Enabled | bool | `true` | — | — | Esforço demais com choque alto pode fazer desmaiar. |
| Aggravation Faint Min Shock | float | `0.6` | 0–1 | — | Choque mínimo para desmaiar por esforço. 1 = nunca. |
| Aggravation Faint Full Seconds | float | `15` | 1–15 | — | Tempo com a barra cheia para desmaiar. |
| Faint Protection Seconds | float | `60` | 10–300 | — | Proteção contra novo desmaio por esforço (e apagão) depois de acordar. |
| Subconcussion Enabled | bool | `true` | — | — | Liga a sub-concussão (pulsos e recaída) depois da concussão. |
| Vertigo Enabled | bool | `true` | — | — | Tontura visual leve enquanto a barra de esforço SOBE. Sai quando a barra estabiliza ou desce. |
| Vertigo Max Intensity Percent | float | `20` | 0–60 | — | Intensidade da vertigem com a barra cheia (% da visão dupla); cresce com o valor da barra. |
| Subconcussion Seconds | float | `120` | 30–900 | — | Duração da sub-concussão (1ª concussão). |
| Pulse Min Seconds | float | `1` | 0.5–5 | — | Duração mínima de um pulso de visão dupla. |
| Pulse Max Seconds | float | `5` | 1–10 | — | Duração máxima de um pulso (≥ mínima). |
| Pulse Max Intensity Percent | float | `20` | 0–60 | — | Intensidade máxima do pulso (% da visão dupla da concussão). |
| Pulse Interval Start Seconds | float | `40` | 5–300 | — | Intervalo médio entre pulsos no início, em repouso. |
| Pulse Interval End Seconds | float | `120` | 5–600 | — | Intervalo médio entre pulsos no fim, em repouso. |
| Pulse Interval Full Bar Seconds | float | `10` | 3–60 | — | Intervalo médio com a barra cheia. |
| Relapse Enabled | bool | `true` | — | — | Esforço na sub-concussão pode causar uma nova concussão. |
| Relapse Full Bar Seconds | float | `12` | 1–30 | — | Tempo com a barra cheia para a recaída. |
| Relapse Shock | float | `0.5` | 0.1–1 | — | Choque-base da recaída (antes dos multiplicadores). |
| Relapse Seconds | float | `8` | 3–30 | — | Duração-base da recaída. |
| Relapse Min Interval Seconds | float | `120` | 10–300 | — | Intervalo mínimo entre recaídas. |
| Meds Protect Subconcussion | bool | `true` | — | — | Remédios protegem da sub-concussão enquanto fazem efeito. |
| Accumulation Enabled | bool | `true` | — | — | Concussões seguidas ficam mais fortes (2ª e 3ª). Desligado = toda concussão vale como a 1ª. |
| Accumulation Window Seconds | float | `15` | 0–60 | **sim** | Concussões dentro dessa janela contam como uma. |
| Relapse Counts In Accumulation | bool | `true` | — | — | A recaída conta como concussão no acúmulo. |
| Duration Multiplier 2nd | float | `2` | 1–4 | — | Multiplicador de duração da 2ª concussão. |
| Duration Multiplier 3rd Plus | float | `2` | 1–4 | — | Multiplicador de duração da 3ª concussão em diante. |
| Intensity Multiplier 2nd | float | `1.4` | 1–3 | — | Multiplicador de intensidade da 2ª concussão (teto 1). |
| Intensity Multiplier 3rd Plus | float | `1.7` | 1–3 | — | Multiplicador de intensidade da 3ª concussão em diante (teto 1). |
| Subconcussion Seconds 2nd | float | `180` | 30–1200 | — | Duração da sub-concussão após a 2ª concussão. |
| Subconcussion Seconds 3rd Plus | float | `240` | 30–1200 | — | Duração da sub-concussão após a 3ª concussão. |
| Effort Multiplier 2nd | float | `1.25` | 1–3 | — | Quão mais rápido a barra sobe com a 2ª concussão. |
| Effort Multiplier 3rd Plus | float | `1.5` | 1–3 | — | Quão mais rápido a barra sobe com a 3ª concussão em diante. |
| Blackout On Third Enabled | bool | `true` | — | — | A 3ª concussão forte pode causar apagão (desmaio). |
| Blackout On Third Chance Percent | float | `35` | 0–100 | — | Chance de apagão na 3ª concussão. |
| Blackout On Third Min Intensity | float | `0.5` | 0–1 | — | Intensidade mínima da 3ª concussão para o apagão. |
| Test Key Fill Effort Bar | KeyboardShortcut | nenhuma | — | **sim** | Tecla de teste: enche a barra de esforço. |
| Test Key Start Subconcussion | KeyboardShortcut | nenhuma | — | **sim** | Tecla de teste: inicia a sub-concussão agora. |

## Seção 19. Reação ao Impacto

Reação direcional ao impacto (item 035, **protótipo**): o corpo reage **na direção do tiro ou da explosão** — câmera e lean inclinam juntos, o corpo gira para a direção da inércia e, no nível forte, o personagem mergulha no chão. Três níveis (fraco, médio, forte) pela região (cabeça/tronco), a munição (comum, ≥ 3000 J, escopeta) e a blindagem (reduz o nível). **Fraco:** câmera + lean + passos laterais. **Médio:** câmera + lean + giro + 2 passos freando. **Forte:** câmera + lean + giro + mergulho (o mergulho vem **desligado** até validar em jogo). Uma reação por vez; durante cura/cirurgia só câmera e lean. Independe da chave geral da concussão.

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| Impact Reaction Enabled | bool | `true` | — | — | Liga todo o sistema de reação ao impacto (tranco, lean, giro e mergulho). Desligado = o personagem não reage à direção do tiro. |
| Camera Tilt Enabled | bool | `true` | — | — | Inclinação rápida da câmera para o lado do empurrão. |
| Fast Lean Enabled | bool | `true` | — | — | Lean (inclinação do corpo) rápido junto com a câmera; volta quando a reação termina. |
| Body Turn Enabled | bool | `true` | — | — | Giro do corpo para a direção da inércia nos níveis médio e forte. Trava a mira durante a reação. |
| Dive Enabled | bool | `false` | — | — | Mergulho no chão logo depois do giro no nível forte. Desligado até validar em jogo. |
| Bots Enabled | bool | `true` | — | — | Os bots também reagem (passos, giro e mergulho; sem câmera nem lean). |
| Explosions Enabled | bool | `true` | — | — | Explosões empurram pelo nível da zona da concussão. |
| Steps Medium | int | `2` | 0–4 | — | Passos curtos para a frente no nível médio, freando a inércia (depois do giro). |
| Max Turn Degrees | float | `90` | 30–90 | — | Giro máximo do corpo (proporcional à força e ao ângulo do tiro). |
| Turn Speed Degrees Per Second | float | `300` | 120–720 | — | Velocidade do giro; define também a duração da volta do lean (o lean termina com o giro). |
| Camera Tilt Degrees | float | `6` | 0–15 | — | Inclinação máxima da câmera (roll) no tiro mais forte. |
| Lean Rise Seconds | float | `0.12` | 0.05–0.3 | — | Tempo para o lean chegar à inclinação máxima. |
| Reaction Cooldown Seconds | float | `0.4` | 0.1–2 | — | Pausa mínima entre reações do mesmo alvo. |
| Dive Cooldown Seconds | float | `3` | 1–15 | — | Pausa mínima entre mergulhos do mesmo alvo. |
| Aim Lock Max Seconds | float | `2.5` | 1–5 | — | Tempo máximo da trava de mira/movimento. Liberada antes se a reação acabar, o jogador morrer ou desmaiar. |
| Lateral Step Seconds | float | `0.3` | 0.15–0.6 | — | Duração de cada passo da reação (laterais no fraco, para a frente no médio). |
| Movement Reaction Lockout Seconds | float | `3` | 0–15 | — | Depois de uma reação que MEXE o corpo (giro, passos ou mergulho), os tiros seguintes neste tempo só dão susto de câmera e lean, sem mover o personagem. Rajada não empurra o personagem várias vezes. 0 = sem trava. |
| Stumble Block After Hit Seconds | float | `4` | 0–15 | — | Depois de um tiro com reação (ou golpe na cabeça), o tropeço da concussão (cair para a frente) não sorteia por este tempo: o mergulho do tiro é só o da reação ao impacto, na direção do tiro. 0 = sem bloqueio. |
| Camera Pitch Degrees | float | `5` | 0–15 | — | Empurrão da câmera para cima (tiro de frente) ou para baixo (tiro de trás, na nuca) e volta. 0 = sem empurrão vertical. |
| Step Burst Percent | float | `100` | 0–100 | — | Passos de reação em 'arrancada': começam rápidos (até a velocidade máxima de andar) e vão freando, como quem segura a inércia. 0 = passos na velocidade normal. |
| Camera Pitch Flip | bool | `false` | — | **sim** | Ferramenta de teste: inverte o sentido do empurrão vertical da câmera (cima/baixo) se estiver trocado. |
| Spring Frequency Hz | float | `3.2` | 1.5–8 | — | Rapidez da mola do lean e da câmera: maior = reage e volta mais depressa; menor = movimento mais lento e pesado. |
| Spring Damping Ratio | float | `0.42` | 0.15–1 | — | Quanto a mola 'balança': baixo = passa do ponto e balança mais; 1 = chega suave, sem balançar. |
| Reaction Variation Percent | float | `12` | 0–30 | — | Variação aleatória pequena de força, rapidez e giro a cada reação (para não ficar sempre igual). 0 = sempre igual. |
| Reaction Intensity | float | `1` | 0–2 | **sim** | Multiplica a inclinação da câmera, o lean e o giro. 1 = padrão. |
| Level Cut Medium | float | `1.2` | 0.6–3 | **sim** | Pontuação mínima para o nível médio (fraco = 0,5 fixo). |
| Level Cut Strong | float | `2` | 0.8–4 | **sim** | Pontuação mínima para o nível forte. |
| Bot Range Meters | float | `80` | 20–150 | **sim** | Só bots a esta distância do jogador reagem (os outros são ignorados). |
| Bot Max Reacting | int | `4` | 1–10 | **sim** | Quantos bots podem estar reagindo ao mesmo tempo. |
| Pellets For Medium | int | `2` | 1–12 | **sim** | Quantos chumbos do mesmo disparo precisam acertar (cabeça ou tronco) para o nível médio. |
| Pellets For Strong | int | `4` | 1–12 | **sim** | Quantos chumbos do mesmo disparo precisam acertar para o nível forte. |
| Camera Tilt Flip | bool | `false` | — | **sim** | Ferramenta de teste: inverte o lado da inclinação da câmera se ela inclinar para o lado errado. |
| Impact Diagnostics Log | bool | `true` | — | **sim** | Diagnóstico temporário: registra no log os primeiros golpes recebidos (direção, origem, disparo, munição) e o resumo de custo no fim da raid. |

## Seção 20. Concussão (Pálpebras)

Pálpebras **próprias** da concussão (shader `Hidden/ICM/Lids` no `icm_concussion.bundle`; **precisa do bundle novo** na pasta do plugin): duas pálpebras (cima e baixo) com cobertura linear em % da altura da tela, bordas suaves, formato de olho e **sem escurecer o resto da imagem**. Oscilam (cada uma no seu ritmo) com a amplitude acompanhando a força da concussão; o fim é gradual.

> **v1.24.1:** os valores calibrados pelo usuário foram **fixados no código** (cobertura máxima 50% da altura, 60% na pálpebra de cima, borda 15%, curva de olho 0,6, opacidade 92%, balanço 0,45 Hz com profundidade 60%). Só o liga/desliga continua no F12.

| Nome (key) | Tipo | Padrão | Faixa | Avançado | Tooltip |
|---|---|---|---|---|---|
| Eyelids Enabled | bool | `true` | — | — | Durante a concussão as pálpebras ficam meio fechadas (a de cima desce um pouco, a de baixo sobe um pouco) e oscilam, diminuindo junto com a concussão. |

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-07-12 | Guilherme | Criação (CR-01-07) — 12 entries em 5 seções; registro das ShoulderTap removidas. |
| 2026-07-12 | Guilherme | CR-03: seção Renomeadas (migração da key Sistema de Braços). |
| 2026-07-13 | Guilherme | CR-04 (rodada 04): faixa 5–120 e tooltip novo em Duracao do Desmaio; micro-textos da seção 4 sincronizados literalmente com os Config.Bind (fecha o resíduo do CR-03-16). |
| 2026-07-18 | Guilherme | Item 002 (motor Trauma 2.0, v1.2.0): seções novas `5. Trauma 2.0 (Motor)` (5 entries) e `6. Trauma 2.0 (Consumidores)` (6 entries, todas OFF). Nota: a key de seção `5. Trauma 2.0 (Motor)` coexiste com `5. Debug` (strings distintas no .cfg; ordenação do F12 intercala). |
| 2026-07-19 | Guilherme | Item 003 (pernas Trauma 2.0, v1.3.0): seção nova `7. Trauma 2.0 (Pernas)` (4 entries); `Legs Effects (item 003)` passa a default ON com tooltip real; `Sistema de Pernas` (seção 2) marcado INERTE — legado de pernas aposentado (D10), remoção da key no item 010. |
| 2026-07-19 | Guilherme | Code-review 1 do 003 (v1.3.1): RENAME `Legs Effects (item 003)` → `Legs Effects` (default ON efetivo p/ todos; órfã deletada sem copiar valor) + padrão rename-at-delivery registrado p/ os placeholders 004/005/006/007. |
| 2026-07-19 | Guilherme | Item 004 (ciclo de queda, v1.5.0): seção nova `8. Trauma 2.0 (Queda)` (3 entries); RENAME `Fall Cycle (item 004)` → `Fall Cycle` (default ON; órfã deletada sem copiar valor — tabela Renomeadas); nota do interim do 003 removido na seção 7 (linha Cair sem cap N2 do 003; `Fall Cycle` OFF = linha Cair sem efeito do mod). |
| 2026-07-19 | Guilherme | Item 005 (braços Trauma 2.0, v1.6.0): seção nova `9. Trauma 2.0 (Braços)` (4 entries — 3 timers de cancela-ADS + lockout); RENAME `Arms Effects (item 005)` → `Arms Effects` (default ON; órfã deletada sem copiar valor — tabela Renomeadas); `Sistema de Braços` (seção 2) marcado INERTE — legado de braços aposentado (D10: fadiga de mira + voz "Arm"), remoção da key no item 010. |
| 2026-07-19 | Guilherme | Item 006 (estômago Trauma 2.0, v1.7.0): seção nova `10. Trauma 2.0 (Estômago)` (2 entries — chance de agachar sem/com analgésico, sliders independentes sem clamp); RENAME `Stomach Effects (item 006)` → `Stomach Effects` (default ON; órfã deletada sem copiar valor — tabela Renomeadas); `Sistema de Estomago` (seção 2) marcado INERTE — legado "sem ar" aposentado (D10), remoção da key no item 010. |
| 2026-07-19 | Guilherme | Item 007 (desmaio percentual, v1.8.0): seção nova `11. Trauma 2.0 (Desmaio)` (4 entries — 2 percentuais + 2 pisos absolutos; probabilidades de roll são constantes fixas, não expostas); RENAME `Blackout 2.0 (item 007)` → `Blackout 2.0` (default ON; órfã deletada sem copiar valor — tabela Renomeadas); limiares fixos legados (tórax ≥35/cabeça ≥10, sem gate de analgésico) REMOVIDOS do caminho de gatilho ativo — `Sistema de Desmaio` (seção 2/3) segue como master do pipeline inteiro. |
| 2026-07-19 | Guilherme | Item 008 (desmaio duração aleatória, v1.9.0): seção 3 — `Duracao do Desmaio` (campo fixo único) REMOVIDA, substituída por `Duracao Minima do Desmaio` / `Duracao Maxima do Desmaio` (mesma faixa 5–120, default 20/20); MIGRAÇÃO POR CÓPIA (não rename-at-delivery) do valor antigo para AMBOS os campos novos — tabela Renomeadas — porque o valor era escolha real do usuário, não placeholder inerte. |
| 2026-07-25 | Guilherme | Item 010 (migração de configs + release, v1.10.0): seção 2 perde `Sistema de Pernas`/`Braços`/`Estomago` (REMOVIDAS — tabela Removidas — legado Trauma 2.0 aposentado sem leitura funcional; a remoção de `Sistema de Braços` inclui o bloco de migração one-time do mojibake em `MigrateOrphanedConfigKeys()`, que escrevia nela); `Medic Interact Distance` (seção 4) default `5`→`3.5`, tooltip sem "para testes"; textos legados do Band-Aid/torniquete/ActionPanel/HUD (~25 pontos) migrados para i18n EN/PT via `MedicLocale` (classe nova, `Patches/Medical/MedicLocale.cs`) — nenhuma `ConfigEntry` nova, é migração de texto hardcoded PT para tabelas EN/PT resolvidas pelo idioma do jogo (mesmo padrão do `TraumaLocale`). |
| 2026-11-10 | Claude | Item 028 (bot acorda desorientado, v1.16.0): seção nova `13. Bots (Desmaio)` (7 entries — liga/desliga, intensidade 0–2, tempos mín/máx das duas fases, velocidade do cambaleio). |
| 2026-11-11 | Claude | Item 029 (concussão visual própria — protótipo, v1.17.0): seção nova `14. Concussão (Protótipo)` (21 entries, 2 avançadas). Valores provisórios para teste. |
| 2026-11-11 | Claude | Item 030 (concussão com shader próprio, v1.18.0): seção 14 reescrita — removidas as 10 opções de fotos do 029, adicionadas 12 (visão dupla, distância, velocidade, zoom, onda, vinheta, dessaturação, cromática, qualidade, ponto de aplicação, guarda de renderização, desligar com upscaler). 23 entries, 4 avançadas. |
| 2026-11-11 | Claude | v1.18.1 (teste do usuário no 030): `Apply Point` passa a `AfterImageEffects` por padrão ("Antes" é descartado pelo pipeline SSAA do EFT); nova opção avançada `Flip Vertical` (24 entries). |
| 2026-11-11 | Claude | v1.18.2 (teste do usuário no 030): a guarda `Pause On Render Change` passa a reagir só à mira com **luneta** (não mais a qualquer ADS) e a suspensão cai para 0,4 s. |
| 2026-11-11 | Claude | Item 033 (gatilhos automáticos, parte do build conjunto): seção nova `17. Concussão (Gatilhos)` (21 entries, 4 avançadas) e `15. Concussão (Áudio)` (11 entries, 3 avançadas — o áudio próprio chega na parte 031). Seção 14: **removidas** `Ramp Out Seconds` e `ADS Multiplier` (a saída é a dissipação dos últimos 5 s do medidor e mirar não reduz o efeito); a tecla de teste passa a adicionar uma fonte de teste ao medidor. |
| 2026-11-11 | Claude | Item 034 (esforço, agravante e sub-concussão, parte do build conjunto): seção nova `18. Concussão (Esforço)` (45 entries, 3 avançadas: janela do acúmulo e 2 teclas de teste). |
| 2026-11-11 | Claude | Item 032 (cambaleio, sprint, tropeção, mãos e atraso da arma, parte do build conjunto): seção nova `16. Concussão (Movimento)` (19 entries, 1 avançada: tecla de teste de bot). |
| 2026-11-11 | Claude | Item 031 (áudio da concussão, parte do build conjunto): sem entries novas (a seção 15 já existia desde o 033); texto da seção atualizado com o funcionamento real. |
| 2026-11-11 | Claude | v1.19.x (pedido do usuário após o 1º teste): `Dive Into Prone` (seção 2: mergulho ao deitar por desmaio, tropeço e perna quebrada) e `Wake Concussion Enabled`/`Wake Concussion Seconds` (seção 11: concussão ao acordar, parte do item 027). Flashbang passa a só cegar e dar concussão: nunca causa desmaio (apagão da 3ª concussão nem esforço). |
| 2026-11-12 | Claude | v1.19.x (item 027): `Blackout Audio Delay Seconds` e `Silence Downed Voice` (seção 11). A concussão ao acordar passa a valer também no revive e não tem zunido. |
| 2026-11-12 | Claude | v1.19.x (item 027): `Blackout Blur Lead Seconds` (seção 11, padrão 1 s): concussão visual antes de a tela escurecer ao desmaiar. |
| 2026-11-12 | Claude | v1.20.2 (item 031): eco mais audível — `Echo Intensity` padrão 0,5, `Echo Delay Ms` padrão 140 (faixa 30–300) e a mistura do eco dobrou na fórmula. Quem já tem o F12 salvo com 0,3/80 precisa ajustar à mão. |
| 2026-11-12 | Claude | v1.20.5: `Blackout Blur Lead Seconds` padrão 0,5 (era 1; quem já tem o F12 salvo precisa ajustar); `Wake Veil Seconds` (véu preto ao acordar, 0,5 s); `Full Viewport` (seção 14, avançado) — o efeito visual agora desenha no retângulo real da câmera (corrige a ampliação com FSR/DLSS); o eco também passa pelo reverb do mixer do jogo. |
| 2026-11-12 | Claude | v1.20.6: `Wake Veil Seconds` substituído por `Wake Eyes Open Seconds` (0,5 s): ao acordar as pálpebras do jogo abrem, em vez do véu preto. |
| 2026-11-12 | Claude | v1.20.7: piscada no início da concussão por impacto com as pálpebras do jogo (`Blink Enabled`, `Blink Close Seconds`, `Blink Open Seconds`, `Blink Min Strength`, seção 14). |
| 2026-11-12 | Claude | v1.20.8: `Capture Source` (seção 14, avançado): com FSR/DLSS o efeito lê a imagem final da tela (CameraTarget) e desenha na tela inteira. |
| 2026-11-12 | Claude | v1.20.9: `Render Path` e `Flip Vertical (Image Effect)` (seção 14, avançado): com FSR/DLSS o efeito de concussão passa a ser um efeito de imagem da câmera (como o DeathFade). |
| 2026-11-12 | Claude | v1.20.10: com FSR/DLSS o efeito de concussão roda pendurado no DeathFade (antes do upscaler); o componente da 1.20.9 caiu depois do upscaler e congelava a imagem. |
| 2026-11-12 | Claude | v1.20.12 (item 034): `Hold Concussion While Bar Full` (seção 18): barra de esforço cheia segura a contagem de duração da concussão. |
| 2026-11-12 | Claude | v1.21.0: calibragem da concussão saiu do F12 (seções 14–18 e 3 opções da 11); valores do usuário viraram os padrões fixos (`Ring Volume` 0,1; `Muffle` 0,8; `Distortion` 1; `Echo` 0,7; `Ring Tail` 1,1; `Echo Delay` 150; `Grenade Strong Zone` 4 (v1.21.2: 6, faixa 1–10); `Effort Sensitivity` 2; `Effort Per Jump` 0,3; `Aggravation Max Shock` 0,5; `Aggravation Faint Full Seconds` 15; tecla de teste `Minus`, tecla de bot `Equals`; flips e `Full Viewport` ligados). Nova chave geral `Concussion Enabled` (seção 1). |
| 2026-11-12 | Claude | v1.21.1: seção 16 (Concussão — Movimento: andar bêbado, corte de sprint, tropeção, mãos e atraso da arma) volta ao F12 para calibrar a frequência. |
| 2026-11-12 | Claude | v1.21.2: `Grenade Strong Zone Meters` padrão 6 m (era 4) e faixa 1–10 m (era 1–4): a zona forte da concussão de granada sobe de 4 para 6 m. |
| 2026-11-12 | Claude | v1.22.0 (item 035): seção 19 nova (Reação ao Impacto, 39 opções; v1.24.3: sem `Steps Weak`, com `Movement Reaction Lockout Seconds`; mergulho desligado por padrão) e 2 opções na seção 16 (`Stagger Without Input`, `Stagger Idle Min Level`: o cambaleio também age sem comando de andar). |
| 2026-11-12 | Claude | v1.22.1 (item 035): tecla de teste `Test Key Simulate Hit` (padrão `=`) e 6 opções `Test Shot ...` na seção 19: simulam um tiro recebido (alvo, região, munição, chumbos, blindagem, ângulo). Se `Test Key Concuss Nearest Bot` (seção 16) usar a mesma tecla, ela é ignorada. |
| 2026-11-12 | Claude | v1.22.2 (item 035): `Spring Frequency Hz`, `Spring Damping Ratio` e `Reaction Variation Percent` (seção 19): lean, câmera e giro seguem uma mola (passam do ponto e assentam) com variação aleatória pequena; as ações rodam juntas. |
| 2026-11-13 | Claude | v1.22.3 (item 035): `Camera Pitch Degrees`, `Step Burst Percent` e `Camera Pitch Flip` (seção 19): a câmera é empurrada para cima (tiro de frente) ou para baixo (nuca) e volta; os passos de reação saem em arrancada que vai freando. |
| 2026-11-13 | Claude | v1.23.0: seção 20 nova (Concussão — Pálpebras, 6 opções): meia pálpebra oscilante durante a concussão, pelo DeathFade do jogo. Item 035: `Stumble Block After Hit Seconds` (seção 19): depois de um tiro com reação o tropeço da concussão não sorteia por 4 s. |
| 2026-11-13 | Claude | v1.23.1: `Eyelids Test Value Percent` (seção 20): segura as pálpebras num valor fixo para calibrar a resposta do shader do DeathFade; log `[Palpebras] valor=...` a cada 1 s. |
| 2026-11-13 | Claude | v1.23.2: pálpebras: `Eyelids Start Percent` (novo, 25) e `Eyelids Max Percent` (agora 50) passam a ser valores na escala do `Eyelids Test Value Percent`: o shader do jogo não mostra nada abaixo de um valor, então a pálpebra sai do ponto de aparição e volta a ele no fim (final gradual). |
| 2026-11-13 | Claude | v1.24.0: pálpebras PRÓPRIAS (shader `Hidden/ICM/Lids` no bundle) no lugar do DeathFade do jogo: cobertura linear, formato de olho, sem escurecer a tela. Seção 20 refeita (9 opções): saem `Eyelids Start Percent` e `Eyelids Test Value Percent`; entram `Top Share`, `Edge Softness`, `Shape Curve`, `Darkness` e `Test Coverage`. Exige o `icm_concussion.bundle` novo. |
| 2026-11-13 | Claude | v1.24.1: calibração das pálpebras fixada no código com os valores do usuário (`Max Percent` 50, `Top Share` 60, `Edge Softness` 15, `Shape Curve` 0,6, `Darkness` 92, `Oscillation Hz` 0,45, `Depth` 60); saem do F12 as 8 opções de calibração (incluindo as de teste); fica só `Eyelids Enabled`. As entradas antigas no cfg do usuário viram órfãs (inofensivas). |
| 2026-11-13 | Claude | v1.24.3 (item 035): o nível FRACO não dá mais passos (sai `Steps Weak`; só câmera e lean); `Movement Reaction Lockout Seconds` (3 s): depois de uma reação que mexe o corpo os tiros seguintes só dão susto de câmera; tiros em sequência (≤ 1,5 s) ficam cada vez menores e o peito dá susto menor que a cabeça. Entrada `Steps Weak` do cfg do usuário vira órfã. |
| 2026-11-13 | Claude | v1.24.4: sem opções novas. Durante a reação ao impacto (item 035) e por 0,4 s depois, o andar bêbado da concussão (desvio lateral, inclusive sem comando) e o teto de velocidade do cambaleio ficam suspensos; o anda-e-para do bot desorientado também não age no bot em reação. |
| 2026-11-18 | Claude | v1.24.5: sem opções novas. Desmaiado ou caído, o som embaralhado (abafamento, eco, distorção) e o zunido continuam (piso fixo 0,85 e 0,4), sem buraco entre a concussão, o desmaio e o despertar. |
| 2026-11-18 | Claude | v1.24.6: esforço menos punitivo (`Effort Sensitivity` 1; `Turn Tolerance Deg Per Sec` 320; `Rest Seconds To Empty` 8; `Subconcussion Seconds` 120/180/240; `Pulse Max Intensity Percent` 20; `Relapse Full Bar Seconds` 12; `Relapse Min Interval Seconds` 120). Novas: `Vertigo Enabled` e `Vertigo Max Intensity Percent` (tontura visual enquanto a barra sobe). |
| 2026-11-18 | Claude | v1.24.7: giro mede RAJADA (graus numa janela de 0,15 s; ≥30° conta, 0,0022 por grau); esforço do pulo passa a ser no POUSO (por metro de queda); sprint e pouso multiplicados pelo sobrepeso (`Physical.Overweight`, até ×1,5). Removidas `Turn Tolerance Deg Per Sec`, `Seconds To Fill Turning`, `Effort Per Jump`. |
| 2026-11-18 | Claude | v1.24.8: `Ring Volume` 0,1 → 0,2. |
| 2026-11-20 | Claude | v1.24.9: removida a tecla de teste da concussão própria (`Test Key Enabled`, `Test Key`, `Test Duration Seconds`). Ficam as teclas de teste do bot, do 035 e do esforço. |
| 2026-11-20 | Claude | v1.24.10: removidos o tiro simulado (`Test Key Simulate Hit`, as 6 opções `Test Shot …` e a função `Simulate`). |
| 2026-11-28 | Claude | v1.24.11: giro menos sensível (`Turn Burst Threshold Degrees` 30 → 60; `Effort Per Degree` 0,0022 → 0,003); o giro passa a ser medido pela rotação real do personagem (graus, independe de sensibilidade/DPI); linha de log por giro rápido. |
| 2026-11-28 | Claude | v1.25.0: só a adrenalina injetável age sobre a concussão (90 s, esconde 80% de imagem e som; esforço vira dívida; rebote 10/20/30 s conforme a dívida). Ibuprofeno, morfina, bálsamo e demais estimulantes não afetam mais; `Analgesic Attenuation Percent`, `Morphine Attenuation Percent`, `Stimulant Mask Percent`, `Stimulant Rebound Percent` e `Meds Protect Subconcussion` ficam sem efeito. Corrigido: pulsos e vertigem da recuperação não apareciam desde a 1.24.9. |
