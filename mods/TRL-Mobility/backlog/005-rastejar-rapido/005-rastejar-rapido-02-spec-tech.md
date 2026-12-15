# 005 — Rastejar rápido · Spec Técnica

**Mod:** TRL-Mobility
**Spec funcional:** [005-rastejar-rapido-01-spec.md](005-rastejar-rapido-01-spec.md)
**Criado:** 2026-12-14

## 1. Estratégia

Achados do mod antigo em jogo (2026-09-09), mantidos:

- O rastejo é root motion: a distância por quadro vem do próprio clipe, então nem o teto de andar (`MaxSpeed`) nem o valor "Speed" da mistura de animações mudam o rastejo. O que muda é a velocidade de reprodução do Animator, exposta pelo jogo como `MovementContext.PlayerAnimatorSetSprintToIdleSpeed` ([MovementContext.cs:3837](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L3837), sem chamador no jogo). Ela vale para **todas** as animações do personagem: é gravada só enquanto rasteja e volta a 1 em toda saída.
- `ProneMoveStateClass.EnableSprint` só grava uma marca interna e o estado deitado parado nem o sobrescreve; a tecla é lida em `Player.ToggleSprint` (aperto) e `Player.EnableSprint(false)` (soltar) ([Player.cs:26000-26008](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L26000)).
- O jogo não gasta stamina rastejando: sobretaxa pelo canal nativo de consumo (`GClass774.AddConsumption`) e corte no vermelho (`PlayerPhysicalClass.Exhausted`, :455).

Mudança em relação ao antigo: o valor "Speed" e `CharacterMovementSpeed` não são mais gravados no rastejo rápido (o antigo provou que não mudam o rastejo, e gravá-los causou o defeito nº 3 dele). A aceleração parte do ritmo atual, não do valor absoluto de `SmoothedCharacterMovementSpeed` (que no antigo começava em ~0,56 e desacelerava antes de acelerar).

## 2. Pontos de patch

| Alvo | Tipo | Motivo |
|---|---|---|
| `Player.ToggleSprint` (Player.cs:26008) | Prefix | Tecla apertada |
| `Player.EnableSprint(bool)` (Player.cs:26000) | Postfix | Tecla solta |
| `ProneMoveStateClass.ManualAnimatorMoveUpdate(float)` (:88) | Postfix | Cada quadro rastejando: ritmo, braços, sobretaxa, envio |
| `ProneMoveStateClass.Exit(bool)` (:56) | Postfix | Toda saída: ritmo 1, tecla solta |

Todos filtram pelo próprio personagem por referência, na primeira linha.

## 3. FIKA: pacote próprio (D4, D10)

- `Net/ProneRunNet.cs`: `ProneRunSpeedPacket` (envelope com tamanho, byte de versão, `ProfileId`, ritmo). Registrado em cada `IFikaNetworkManager` (o FIKA cria um por menu, lobby e raid; comparação por referência), pelo evento de criação do FIKA e de novo a cada início de sessão, **independente das chaves**, porque quem só recebe também precisa dele.
- Envio com `broadcast`: o convidado manda ao anfitrião, que repassa aos outros ([FikaServer.cs:929-934](../../../../references/fika-plugin/Fika.Core/Networking/FikaServer.cs#L929)). Só quando o ritmo muda mais de 0,03, e sempre o 1 de saída. `ReliableOrdered`: um "1" atrasado nunca é ultrapassado por um valor antigo (o antigo usava `ReliableUnordered` com reenvio a cada segundo).
- Quem recebe procura a cópia do jogador em `ObservedPlayers` e grava o ritmo; se a cópia já não estiver deitada, grava 1.
- Sem FIKA: nenhum tipo do FIKA é carregado (regra 7). Só três métodos citam o FIKA (`SendNet`, `NetInit`, `NetEnsureRegistered`, nunca embutidos) e só são chamados com o FIKA carregado; o Mobility declara dependência fraca do FIKA para carregar depois dele.

## 4. Novas propriedades F12

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `4. Walk & Sprint` | `Prone Run` | bool | `true` | — | Segurar a tecla de correr deitado faz o personagem rastejar mais rápido, gastando stamina (o jogo não gasta stamina rastejando). Acaba a stamina, volta ao rastejo normal. Com a chave ligada, a rodinha do mouse também deixa o rastejo mais lento. Desligada, rastejo normal do jogo. Vale só para o seu personagem; os outros jogadores veem as pernas no ritmo certo. |
| `4. Walk & Sprint` | `Prone Run Speed Adjust` | float | `1` | 0,5–2 | Multiplica a velocidade base de rastejar rápido enviada pelo servidor (×1,25). 1 = a base. O servidor limita o resultado. |
| `4. Walk & Sprint` | `Prone Run Stamina Adjust` | float | `0` | −8–22 | Soma ao gasto base de stamina por segundo ao rastejar rápido (8). 0 = a base. O servidor limita o resultado. |
| `4. Walk & Sprint` | `Prone Slow Crawl Floor Adjust` | float | `0` | −0,3–0,6 | Com a chave ligada, a rodinha do mouse também deixa o rastejo normal mais lento. Isto soma ao limite mínimo base dessa lentidão (0,4 = 40% do normal). 0 = a base. O servidor limita o resultado. |
| `9. Debug` | `Debug Log M-005 (Prone Run)` | bool | `false` | — | Linhas de depuração do item 005. |

Servidor: `pronerun.speed` ×1,25 (final ×1 a ×2), `pronerun.stamina` 8/s (final 0 a 30), `pronerun.floor` 0,4 (final 0,1 a 1).

## 5. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Features/ProneRunFeature.cs` | CRIAR | Recurso e quatro patches |
| `modded/Client/Net/ProneRunNet.cs` | CRIAR | Pacote, registro, envio e recepção |
| `modded/Client/TRL-Mobility.csproj` | MODIFICAR | Referência ao `Fika.Core.dll` (sem cópia) |
| `modded/Client/Core/SessionLifecycle.cs`, `MobilityConfig.cs`, `Plugin.cs` | MODIFICAR | Registro por sessão; chaves; dependência fraca; 0.9.0 |
| `modded/Server/EssentialsCatalog.cs` | MODIFICAR | `pronerun.*` |

## 7. Riscos

- O ritmo das animações é global ao personagem: enquanto rasteja rápido, recarregar ou trocar de arma também fica ×1,25 (já era assim no antigo).
- Pacote com tipo que o receptor não registrou lança erro no FIKA de quem recebe: seguro só com a D10 (mesma DLL para todos).
- Não verificado em jogo; P-17.1 do mod antigo (revalidação do rastejo rápido) nunca foi fechada.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle — AP-01 | ✅ | `ProneRun.Reset` no `OnDisable`; `Exit` em toda saída do rastejo |
| 2 | Filtro MainPlayer — AP-02 | ✅ | Referência na primeira linha dos quatro patches |
| 3 | Overrides — AP-03 | ✅ | `ProneMoveStateClass` é folha; `ToggleSprint`/`EnableSprint` não são virtuais em `Player` |
| 4 | Fika — dependência fraca | ✅ | §3 |
| 5 | Estado entre raids | ✅ | Estado estático zerado no `OnEnable` e `OnDisable` |
| 9 | Membros no dump — AP-09 | ✅ | Linhas relidas em 2026-12-14 |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec técnica criada junto com o código |
| 2026-12-14 | `Prone Run` ligada por padrão (0.12.4) |
