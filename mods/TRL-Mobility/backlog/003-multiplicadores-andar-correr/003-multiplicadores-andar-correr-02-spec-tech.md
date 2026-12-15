# 003 — Multiplicadores de andar e correr · Spec Técnica

**Mod:** TRL-Mobility
**Spec funcional:** [003-multiplicadores-andar-correr-01-spec.md](003-multiplicadores-andar-correr-01-spec.md)
**Criado:** 2026-12-14

## 1. Estratégia (leitura do código; não medido)

- **Andar (0.12.1, igual até a 0.11.1):** todo andar é limitado por `MovementContext.MaxSpeed` ([MovementContext.cs:910](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L910)): `SetCharacterMovementSpeed` limita a ele (:2375), e os limites de peso (:1957) e de armadura ([Player.cs:30283](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L30283)) são frações dele. Um postfix no getter multiplica o resultado só para o personagem escolhido (um único postfix, como manda o veredito do C3; os itens 004 e 005 vão usar o mesmo).
- **Por que o peso fica nativo:** os limites de peso e de armadura são gravados como fração de `MaxSpeed`, e a velocidade-alvo da corrida multiplica tudo, inclusive a parte do peso, por `StateSprintSpeedLimit`. Pesado ÷ leve dá o mesmo número com e sem o mod.
- **Segundo caminho do peso:** `UpdateCharacterControllerSpeedLimit` ([MovementContext.cs:4173](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L4173)) passa `WalkSpeedLimit` ao `SpeedLimiter` (`GClass2175.method_1`), que define um teto em m/s para o corpo (andar: 3,6 m/s na força 0, × `Lerp(0,1; 1; WalkSpeedLimit)`). É teto, não fator. Se ele cortar a velocidade do personagem pesado no jogo normal, a razão pesado/leve muda um pouco com o mod; não medido (linha 003-6).
- **Descartado (só na 0.12.0):** andar como entrada própria em `SpeedLimits`, em que valeria a menor redução entre o Mobility e o peso. A decisão das 23:42 quer as duas.
- **Correr:** a rampa de corrida mira `(Physical.SprintSpeed × SprintingSpeed + 1) × StateSprintSpeedLimit` (`SprintAcceleration`, :2544-2551), chamada a cada quadro no estado de corrida ([SprintStateClass.cs:75](../../../../references/eft-decompiled/Assembly-CSharp/SprintStateClass.cs#L75)), logo depois de `ProcessSpeedLimits`. `StateSprintSpeedLimit` é recalculado só quando um limite muda (`method_4`, :1798-1806). Um postfix em `method_4` multiplica esse valor para o personagem escolhido: nada roda a cada quadro para correr. Ligar, desligar e mudar o ajuste chamam `method_5` (:1826), que marca os limites para recálculo.
- **Bots:** a IA grava a velocidade de corrida direto (`BotMover.cs:843`, `:922`, que fixa 2,0), mas a rampa a limita ao alvo no mesmo estado. Se a IA gravar depois da rampa no quadro, a corrida dos bots não muda (não verificado; o 002 mede).
- **Quem:** próprio personagem (`WalkSprint.Own`, comparação por referência) e, com `Bots Too`, os bots simulados aqui (`SimulatedBots.IsHere`, o mesmo critério do 009, num conjunto). Personagens de outras máquinas são cópias de rede do FIKA, fora do conjunto.
- **Patches compartilhados:** os dois recursos (próprio e bots) usam os mesmos dois patches; `SharedPatchSet` liga com o primeiro e desliga com o último (um id de Harmony por patch, então não podem estar na lista própria de dois recursos).

Descartado: postfix no getter `SprintSpeed` (não age, achado 5); prefixo no setter `SprintSpeed` (a rampa lê o valor gravado e convergiria para um valor errado).

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| `EFT/MovementContext.cs:910` getter `MaxSpeed` | Postfix | Andar |
| `EFT/MovementContext.cs:1639` `OnJumpEnd()` | Prefix + Postfix | Marca o limite deixado pelo pulo, que já tem o multiplicador de andar (R-21) |
| `BotMover.cs:846` `method_16()` | Postfix | Bots: a IA grava 2 na velocidade de corrida; passa a 2 × o multiplicador (R-23) |
| `EFT/MovementContext.cs:1798` `method_4()` (recalcula os limites) | Postfix | Correr |

Overrides (AP-03): `MaxSpeed` não é virtual; `method_4` não é virtual. O `ObservedMovementContext` do FIKA herda os dois, mas as cópias de rede ficam fora do filtro.

## 3. Novas propriedades F12 (BepInEx)

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `4. Walk & Sprint` | `Walk & Sprint Speed` | bool | `true` | — | Muda a velocidade de andar e de correr do seu personagem. Texto atual no [PROPRIEDADES.md](../../PROPRIEDADES.md). |
| `4. Walk & Sprint` | `Walk Speed Adjust` | float | `1` | 0,125–1,75 | Multiplica a velocidade base de andar enviada pelo servidor. 1 = a base (80% do jogo); 1,25 = a do jogo. |
| `4. Walk & Sprint` | `Sprint Speed Adjust` | float | `1` | 0,1–2,5 | Multiplica a velocidade base de correr enviada pelo servidor. 1 = a base. O servidor limita o resultado. |
| `4. Walk & Sprint` | `Bots Too (Host/Headless)` | bool | `true` | — | Só tem efeito na máquina que simula os bots (jogo solo, anfitrião do FIKA sem headless, ou o headless). Ligada, os bots dessa máquina andam e correm com as mesmas velocidades acima. Nunca muda o personagem de outro jogador; no convidado, não faz nada. |
| `9. Debug` | `Debug Log M-003 (Walk & Sprint)` | bool | `false` | — | Linhas de depuração do item 003. |

Servidor: `walk.speed` base 0,8 (ajuste 0,125–1,75, final ×0,1 a ×1,4); `sprint.speed` base 0,8 (ajuste 0,125–2,5, final ×0,1 a ×2,0).

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Features/WalkSprintFeature.cs` | CRIAR | Multiplicadores, recursos próprio e bots, dois patches |
| `modded/Client/Core/SimulatedBots.cs` | CRIAR | Critério único de "bot simulado aqui" (009 e 003) |
| `modded/Client/Core/SharedPatchSet.cs` | CRIAR | Patch usado por mais de um recurso |
| `modded/Client/Features/PoseSpeedFeature.cs` | MODIFICAR | Usa o critério único |
| `modded/Client/Core/MobilityConfig.cs`, `Plugin.cs` | MODIFICAR | Chaves; reaplicação do ajuste; 0.7.0 |
| `modded/Server/EssentialsCatalog.cs` | MODIFICAR | `walk.speed`, `sprint.speed` |

## 7. Riscos

- Custo: o getter `MaxSpeed` é chamado várias vezes por quadro para cada personagem; para os outros personagens, o filtro é uma comparação (mais uma busca num conjunto com `Bots Too`). Não medido; o Debug Overlay mede só o trecho de correr.
- O evento de mudança de limite do jogo (`OnMaxSpeedChangedEvent`, :1823) sai antes do postfix de correr: o HUD não mostra o limite de corrida (só o de andar), então não muda nada visível (leitura).
- Bots: depende da ordem IA × rampa (acima).

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle — AP-01 | ✅ | Patches compartilhados liberados no `OnDisable`; limites marcados para recálculo |
| 2 | Filtro MainPlayer — AP-02 | ✅ | Referência do próprio personagem; conjunto dos bots |
| 3 | Overrides — AP-03 | ✅ | §2 |
| 5 | Estado entre raids | ✅ | `Own` nulo e conjunto vazio fora da sessão |
| 6 | ConfigEntry — AP-05 | ✅ | §3 |
| 9 | Membros no dump — AP-09 | ✅ | Linhas relidas em 2026-12-14 |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec técnica criada junto com o código |
| 2026-12-14 | Andar passa de postfix em `MaxSpeed` para entrada em `SpeedLimits`; correr ×0,9 (0.12.0) |
| 2026-12-14 | Volta o postfix em `MaxSpeed`, com ×0,8; correr ×0,8; segundo caminho do peso (0.12.1) |
| 2026-12-14 | Patches do pulo e da corrida dos bots; faixa do andar (revisão 03, 0.12.2) |
