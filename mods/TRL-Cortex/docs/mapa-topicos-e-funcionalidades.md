---
title: TRL-Cortex — Mapa de Tópicos, Funcionalidades e Requisitos
date: 2026-10-26
status: 🟢 Vivo
authors: Guilherme / AI Assistant
---

# TRL-Cortex — Mapa de Tópicos, Funcionalidades e Requisitos

Este documento consolida o **plano conceitual e funcional expandido** do TRL-Cortex. Ele serve como roteiro obrigatório de especificação antes do início de qualquer implementação de código, cobrindo tanto as mecânicas táticas de combate quanto a integração com o ecossistema de mods do SPT (incluindo `TRL-DynamicSpawn`, `QuestingBots`/`Orbit` e mods de facções personalizadas como `UNTAR`).

---

## 1. O Mapa de Eixos Temáticos

Para que o desenvolvimento não se perca na complexidade, todas as decisões do mod estão divididas em **8 Eixos Temáticos**:

```
                               ┌────────────────────────────────┐
                               │       TRL-CORTEX NÚCLEO        │
                               └────────────────┬───────────────┘
         ┌──────────────┬──────────────┬────────┴──────┬──────────────┬──────────────┐
         ▼              ▼              ▼               ▼              ▼              ▼
     EIXO 1         EIXO 2         EIXO 3          EIXO 4         EIXO 5         EIXO 6
    Topologia      Sensores e     Doutrina e      Comando e     Arquétipos    Compatibilidade
   e Espaço CQB    Percepção      Mecânicas        Rádio        e Facções      e Teleporte
         │              │              │               │              │              │
         └──────────────┴──────────────┼───────────────┴──────────────┴──────────────┘
                                       ▼
                       ┌───────────────────────────────┐
                       │   EIXO 7: POIs e Questing     │
                       │   EIXO 8: API para Mods Ext.  │
                       └───────────────────────────────┘
```

| Eixo | Nome | Escopo Principal |
|---|---|---|
| **Eixo 1** | **Topologia & Consciência Espacial** | Reconhecimento de cômodos, corredores, portas, janelas, escadas e andares sem depender de bakes manuais. |
| **Eixo 2** | **Modelo de Percepção & Sensores** | Visão, audição, oclusão acústica por paredes, tempo de exposição humano e culling angular prévio. |
| **Eixo 3** | **Doutrina Tática & Combate CQB** | Fatiamento de cantos (*slicing the pie*), avanço alternado (*bounding overwatch*), uso de flashbang e recuo para cura. |
| **Eixo 4** | **Comunicação, Rádio & Cadeia de Comando** | Perda de líder, transferência de comando, raio de rádio (headsets) vs grito e supressão comunicada. |
| **Eixo 5** | **Arquétipos, Moral & Psicologia** | PMCs profissionais vs Scavs caóticos vs Bosses vs Cultistas. Choque de moral e colapso de esquadrão. |
| **Eixo 6** | **Interoperabilidade & Ciclo de Vida** | Reset limpo pós-teleporte (`TRL-DynamicSpawn`), estabilidade de rede no FIKA (coop) e time-slicing. |
| **Eixo 7** | **Simulação de Raid & POIs Dinâmicos** | Pontos de interesse (quests, loot hotspots, extrações) simulando vida na raid sem scripts pesados. |
| **Eixo 8** | **Extensibilidade & Injeção de IAs Externas** | API aberta para que mods terceiros (ex: UNTAR) registrem seus próprios cérebros sem desativar o Cortex. |

---

## 2. Catálogo Detalhado de Funcionalidades Expandidas

### 2.1 Abertura de Portas: Breach Agressivo vs Entrada Furtiva
No EFT vanilla e no SAIN, bots abrem portas quase aleatoriamente ou arrombam com chute apenas por limiar estático de personalidade. No TRL-Cortex, a abertura de portas é um procedimento tático regulado por contexto:

* **Breach Dinâmico (Chute / Arrombamento):**
  * **Quando ocorre:** Em combate ativo, durante perseguição imediata a um inimigo ferido ou quando o `Squad Coordinator` autoriza uma invasão rápida com elemento surpresa.
  * **Efeito Tático:** Atordoa temporariamente quem estiver colado atrás da porta e prepara o invasor com arma pronta na altura do peito, seguido imediatamente por avanço agressivo ou arremesso de flashbang.
* **Abertura Silenciosa / Tática (Maçaneta sem Alarde):**
  * **Quando ocorre:** Quando o esquadrão está em modo de busca cautelosa, patrulha ou tentando flanquear um jogador que não sabe da presença do grupo.
  * **Efeito Tático:** O bot abaixa a postura, gira a maçaneta lentamente, minimiza o ruído acústico emitido e aguarda 1 segundo no batente observando o interior antes de cruzar o portal.
* **Arbitragem via `DoorBreachToken`:** Em qualquer cenário, apenas **um** bot assume o marco da porta; aliados formam o *Stack-Up* lateral na parede para dar cobertura imediata à entrada.

---

### 2.2 Transição de Postura: Furtivo (*Ghost/Alert*) vs Agressivo (*Combat/Assault*)
Os bots não devem operar em um binário tosco de "em paz" ou "tiroteio frenético". Existe uma gradação tática de 4 estados:

| Estado de Postura | Gatilho de Transição | Comportamento Motor | Comunicação |
|---|---|---|---|
| **0 - Patrulha Descontraída** | Nenhuma ameaça conhecida ou suspeita. | Andar relaxado, arma abaixada ou em repouso, olhar ambiente amplo. | Conversas casuais de patrulha (*chatter*). |
| **1 - Busca Furtiva (*Ghost*)** | Som suspeito distante ou pegadas recentes ouvidas, mas o bot não foi visto. | Passos lentos e agachados, fatiamento silencioso de quinas, lanternas apagadas (usam laser IR/NVG à noite). | **Silêncio de rádio absoluto**; sem barks vocais para não entregar a posição. |
| **2 - Alerta Tático (*Alert*)** | Tiros próximos ou relato de aliado no rádio com LKP aproximada. | Arma engatilhada na altura do ombro (*Ready Stance*), avanço alternado entre coberturas, pre-aim em janelas e portas. | Sussurros curtos no rádio ou gestos manuais táticos. |
| **3 - Combate Agressivo (*Assault*)** | Linha de visão direta confirmada ou emboscada sofrida. | Disparos com controle de recuo, barks intimidador/ordens de fogo, sprint agressivo para flanco ou recuo dinâmico. | Gritos de combate e coordenação em tempo real no rádio. |

---

### 2.3 Simulação de Vida na Raid: POIs Dinâmicos (Estilo Questing / Orbit)
Em vez de depender de mods externos monolíticos que criam gargalos de CPU refazendo o NavMesh inteiro, o próprio `Raid Director` do TRL-Cortex mantém um catálogo leve de **Pontos de Interesse (POIs)**:

* **POIs de Missão (*Quest Hotspots*):** Pontos notórios do mapa onde jogadores reais fazem missões (ex: Quarto 206 da Customs, Escritório da Factory, Estação de Energia do Interchange). PMCs recebem rotas de patrulha que os fazem navegar e verificar essas salas.
* **POIs de Alto Valor de Loot (*Loot Hotspots*):** Áreas ricas em contêineres e caixas militares. PMCs e Player Scavs exploram esses locais, inspecionam caixas e simulam coleta.
* **POIs de Som e Tiros (*Hearing Lure*):** Tiros não silenciados geram um POI temporário com raio de atração inversamente proporcional à distância. PMCs agressivos se deslocam para investigar a origem dos disparos.
* **Zonas de Extração Simuladas (*Exfil Logic*):** Nos últimos 30% a 40% do tempo de raid, PMCs que acumularam tempo de sobrevivência ou sofreram baixas no esquadrão planejam uma rota de fuga gradual até uma das extrações válidas do mapa, saindo de cena naturalmente.

---

### 2.4 Compatibilidade com Teleporte e Ciclo de Vida (`TRL-DynamicSpawn`)
O mod `TRL-DynamicSpawn` otimiza a densidade da raid mantendo uma "bolha de segurança" em volta do jogador e **teleportando grupos inteiros de bots** distantes para novas zonas ativas. 

No SAIN, um teleporte quebra a IA porque os componentes internos continuam tentando alcançar a cobertura ou o inimigo da posição antiga (gerando bots que correm o mapa inteiro em linha reta ou travam).

No TRL-Cortex, teremos um método oficial e limpo de ciclo de vida:
```csharp
public static void OnBotTeleported(BotOwner bot, Vector3 newPosition, BotZone newZone)
```
**O que o reset do Cortex fará instantaneamente:**
1. **Limpeza do Blackboard Pessoal:** Zera `GoalEnemy`, esquece a LKP antiga e anula o status de combate prévio.
2. **Descarte de Cobertura e Navegação:** Libera o `CoverSlot` antigo imediatamente, anula caminhos pendentes no NavMesh e reseta a rota de movimento.
3. **Reancoragem Tática:** O bot acorda no novo ponto em estado `Patrulha Descontraída` ou `Alerta Tático`, sendo integrado à nova `BotZone` e aguardando atribuição de POI pelo Diretor.
4. **Sem Alocação:** Executado de forma cirúrgica e síncrona sem instanciar novos objetos ou coroutines.

---

### 2.5 Extensibilidade: API para IAs e Facções Externas (Ex: UNTAR, Mods de Facção)
O SAIN possui um design fechado: ou o bot roda a lógica do SAIN, ou ele é forçado a voltar para a IA vanilla da BSG. Não há meio-termo.

O TRL-Cortex introduz uma interface de plug-in leve:
```csharp
public interface ICortexBrainProvider
{
    string ProviderId { get; }
    bool ShouldControlBot(BotOwner bot);
    void OnAssignBot(BotComponent botComponent);
    AICoreLayerClass<BotOwner> CreateCustomCombatLayer(BotOwner bot);
}
```
* **O que isso permite:**
  * Mods de terceiros (como um mod de Capacetes Azuis da ONU / **UNTAR**) podem registrar sua própria lógica pacificadora (não atirar em quem não atira, guardar postos de controle específicos).
  * O bot do UNTAR **continua aproveitando** o raycast multi-thread, a prevenção de colisão de portas e a física de cobertura do TRL-Cortex, mas usa a sua própria árvore de tomada de decisão para quando disparar ou advertir o jogador.

---

### 2.6 Sistema de Moral, Pânico e Colapso de Esquadrão
O combate no Tarkov é psicológico. A perda de companheiros deve desestruturar o grupo:

* **Choque de Baixa de Líder:**
  * Se o líder do esquadrão for abatido, o esquadrão sofre um estado de desorientação temporário (1.5s a 3.0s).
  * O segundo membro de maior poder assume o comando (*Radio Succession*).
* **Colapso de Scavs (Pânico e Fuga Desesperada):**
  * Scavs possuem limiar de coragem baixo. Se 2 membros de um bando morrerem em menos de 5 segundos, os sobreviventes entram em **Pânico**:
    * Gritam falas de desespero;
    * Podem disparar às cegas enquanto correm (*blind fire / spray and pray*);
    * Desistem da área e fogem para becos, salas escuras ou cantos do mapa.
* **Disciplina Militar de PMCs (Retirada em Cortina de Fumaça):**
  * PMCs não entram em pânico cego; eles executam um **Protocolo de Retirada Tática (*Break Contact*)**:
    * O membro de suporte arremessa uma granada de fumaça ou flashbang para bloquear a visão do atacante;
    * O esquadrão recua em avanço invertido (*peel back*), cobrindo a retirada mútua passo a passo até um ponto cego.

---

### 2.7 Segurança de Linha de Fogo (*Safe Cone / Friendly Fire Prevention*)
No Tarkov base, bots frequentemente atiram nas costas de companheiros que cruzam a frente de sua arma.
* O TRL-Cortex implementa uma checagem geométrica ultraleve antes de autorizar o gatilho:
  * Um cilindro ou cone estreito projetado a partir do cano da arma até o alvo.
  * Se a caixa de colisão de um companheiro de esquadrão interceptar esse cone, o bot **trava o dedo**, move-se lateralmente para abrir ângulo ou grita: *"Sai da frente!"*.

---

### 2.8 Iluminação Tática Adaptativa (Flashlight Strobe, Lasers e NVGs)
* **PMCs:** Em ambientes escuros ou durante a limpeza de cômodos, operam a lanterna tática em pulsos rápidos (*Strobing*) no momento da invasão para ofuscar a visão do jogador sem denunciar sua posição com antecedência. Se equipados com óculos de visão noturna (NVGs), alternam automaticamente para lasers infravermelhos (IR).
* **Scavs:** Deixam lanternas comuns acesas continuamente (denunciando sua aproximação de longe) ou operam na penumbra sem auxílio tático, reagindo com susto a feixes de luz direta em seus olhos.

---

### 2.9 Cobertura Mútua para Cura e Recarga (*Buddy Overwatch*)
No SAIN e no EFT, se um bot toma dano, ele simplesmente se agacha atrás de uma pedra e tenta se curar sozinho, mesmo que o jogador esteja avançando.
* No TRL-Cortex:
  * O bot ferido envia um pedido de socorro: `RequestMedicalCover(bot)`.
  * O Squad Coordinator elege o aliado mais próximo para **travar a mira na quina de aproximação** e disparar fogo de supressão agressivo enquanto o companheiro enrola o curativo ou aplica o CMS/Surv12.

---

## 3. Próximos Passos de Documentação

Com todos esses tópicos mapeados e registrados:
1. **Escolher o Primeiro Eixo para Especificação Detalhada:** Recomendado iniciar pelo **Eixo 1 (Topologia & Consciência Espacial)** ou **Eixo 3 (Doutrina Tática & CQB)**, pois são a fundação onde todas as outras mecânicas se apoiam.
2. **Definir Casos de Borda e Falhas:** Para cada subsistema, documentar o que a IA faz quando o plano dá errado (ex: porta trancada a chave, sem munição, NavMesh quebrado).
