# 009 — Agachar e inclinar · Review técnica 02 (independente)

**Mod:** TRL-Mobility
**Spec técnica revisada:** [009-agachar-inclinar-02-spec-tech.md](009-agachar-inclinar-02-spec-tech.md)
**Data:** 2026-12-14
**Revisor:** subagente independente, somente leitura (código do commit 066b5161, jogo descompilado e FIKA); também revisou o log por item (`Core/ItemLog.cs`)

**Contadores:** 🔴 1 · 🟡 3 · 🟢 4 — tratados na 0.6.1, exceto as notas.

| ID | Sev. | Evidência | Problema | Tratamento |
|---|---|---|---|---|
| PA-02-01 | 🔴 | `EFT/Player.cs:28697` (registro dentro do `Init`); `EFT/LocalPlayer.cs:95` (marca de IA depois); `Fika.Core/Main/Players/FikaBot.cs:74-86` | Quando o jogo avisa que um personagem entrou, o bot ainda não está marcado como IA: nenhum bot nascido depois de ligar ganharia as velocidades | ✅ Bot = personagem que não é o próprio e não é cópia de rede do FIKA, sem olhar a marca de IA. No headless, o personagem escondido dele, se não for marcado como próprio, ganha as velocidades sem efeito visível (não verificado) |
| PA-02-02 | 🟡 | `GClass848-1.cs:25-28`; `EFT/Player.cs:30591` | Mudar o ajuste no F12 depois da morte de um bot marcaria para recálculo um valor já descartado | ✅ Só marca se a fórmula ainda for a nossa |
| PA-02-03 | 🟡 | `PoseSpeedFeature.cs` | Um personagem que chegasse duas vezes ficaria com o multiplicador ao quadrado | ✅ Conjunto de personagens já tocados |
| PA-02-04 | 🟡 | `Core/ThrottledLog.cs` | O limite de repetição de erros era global por tipo: um erro de um item calaria o primeiro erro do mesmo tipo em outro item | ✅ Chave = item + tipo do erro |
| PA-02-05 | 🟢 | `PoseSpeedFeature.cs` | Sem os valores do servidor, o recurso dizia "On" sem efeito | ✅ Falha com um aviso e fica desligado |
| PA-02-06 | 🟢 | `PoseSpeedFeature.cs` | Bots mortos ficam na lista até o fim da raid (limpeza só acima de 64) | 📝 Limitado a uma raid; mantido |
| PA-02-07 | 🟢 | `Core/EssentialValues.cs`, `Core/SessionLifecycle.cs` | Linha de depuração montada sem a checagem; comentário fora do lugar | ✅ Corrigidos |
| PA-02-08 | 🟢 | `mods/TRL-StancesAndMobility/modded/Plugin.cs:1767` | O multiplicador de agachar do StancesAndMobility (jogo inteiro) se soma ao do Mobility | ✅ Aviso no log quando os dois estão carregados |

## Confirmado pelo revisor no código

- Ninguém recria as velocidades de postura no meio da raid (só criadas em `BasePhysicalClass.cs:803-804`; descartadas só na morte ou destruição).
- `MaxTiltStep` não é regravado pelo jogo, pelo FIKA nem por outro mod do repositório.
- A detecção de cópia de rede pelo tipo do `MovementContext` está certa (`FikaPlayer.cs:736-746`, `ObservedPlayer.cs:732-735`).
- Ordem de início do log por item, nomes de chave válidos, nada gravado no log a cada quadro sem limite.

## Não verificado

- O personagem escondido do headless; leitura de valores de personagem morto; nada testado em jogo.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Review criada; pontos tratados na 0.6.1 |
