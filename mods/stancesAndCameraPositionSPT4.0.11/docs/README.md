# Documentação Técnica — TRL-StancesAndMobility

Bem-vindo ao índice central da documentação técnica e arquitetural do mod **TRL-StancesAndMobility** (SPT 4.0 / EFT 0.16.9).

---

## 📚 Sumário de Artigos Técnicos

| Documento | Assunto / Escopo | Status |
| :--- | :--- | :--- |
| **[01. Visão Geral e Arquitetura](./01-visao-geral-e-arquitetura.md)** | Arquitetura central, ciclo de vida, convenção de eixos da arma e estrutura de código. | 🟢 Vivo |
| **[02. Sistema de Posturas e Transições](./02-sistema-de-posturas-e-transicoes.md)** | StanceManager, Action Stances, Snap on Fire e física de molas (SpringDamp). | 🟢 Vivo |
| **[03. Sistemas de Mira (ADS) e Movimentação](./03-sistemas-de-mira-ads-e-movimentacao.md)** | Compressão de velocidade de ADS, limites de velocidade e fadiga de braços. | 🟢 Vivo |
| **[04. Sistemas de Apoiamento e Respiração](./04-sistemas-de-apoiamento-e-respiracao.md)** | Passive Mount, bloqueio de mount ativo, Hold Breath e Oxygen UI. | 🟢 Vivo |
| **[05. Manual Chambering e Mecânicas de Armas](./05-manual-chambering-e-mecanicas-de-armas.md)** | Alimentação manual de câmara, inspeção de munição e cuidados com inventário. | 🟢 Vivo |
| **[06. Integração FIKA Coop e Rede](./06-integracao-fika-coop-e-rede.md)** | Sincronização em rede, Canal 3 LiteNetLib, pacotes e renderização pré-IK. | 🟢 Vivo |
| **[Relatório de Auditoria Técnica de Código (Review 01)](./relatorio-auditoria-codigo-01.md)** | Auditoria profunda estática, diagnóstico do bug de armas/inventário e plano de ação. | 🟢 Vivo |

---

## 📂 Arquivos de Código-Fonte Mapeados (`modded/`)

- **Ponto de Entrada:** [`Plugin.cs`](../modded/Plugin.cs)
- **Gerenciador de Estados:** [`StanceManager.cs`](../modded/StanceManager.cs)
- **Segurança de Mãos:** [`HandsStateGuard.cs`](../modded/HandsStateGuard.cs)
- **Fadiga / Stamina:** [`StaminaController.cs`](../modded/StaminaController.cs)
- **Matemática de Molas:** [`SpringMath.cs`](../modded/SpringMath.cs)
- **Patches de Postura & Mecânicas:** [`Patches/`](../modded/Patches/)
- **Módulo de Rede FIKA:** [`Networking/`](../modded/Networking/)
- **Overlays Gráficos:** [`UI/`](../modded/UI/)

---

## 🗂️ Histórico de forks e consolidação (2026-10-26)

Até 2026-10-26 o código do mod vivia em quatro pastas irmãs. Elas foram consolidadas em **uma só pasta de trabalho, `modded/`** (a convenção do repositório: `original/` = upstream intocado, `modded/` = nossa versão). Nada foi perdido: o histórico está no git e cada ponto tem uma tag.

| Pasta (removida) | O que era | Como recuperar |
|---|---|---|
| `modded` (antiga) | Linha original, até o commit `91344e95` | tag `stances-pre-consolidacao` |
| `modded-bak` | Cópia de segurança antiga (42 arquivos) | tag `stances-pre-consolidacao` |
| `modded-testchannel` | Fork estável **v2.27.1** (manual chambering com ferrolho retido apenas até a recarga) | tag `stances-v2.27.1-testchannel` |
| `modded-testchannel-holdopen` | Fork de trabalho **v2.29.0**, aprovado como estável; **é o conteúdo atual de `modded/`** | tag `stances-v2.29.0-holdopen` |

**O que a v2.29.0 acrescentou sobre a v2.27.1:** ferrolho retido persistente (último tiro, recarga, remoção do carregador, troca de arma), dry rack que trava o ferrolho com carregador vazio, ciclo manual de pumps, engatilhar manual de revólveres (Rhino e RSh-12, tiro e tiro seco) e cão armado no meio do gesto de ciclar.

**Restaurar uma pasta antiga** (exemplo, sem sobrescrever a atual):

```bash
git checkout stances-v2.27.1-testchannel -- mods/stancesAndCameraPositionSPT4.0.11/modded-testchannel
```

As DLLs compiladas de cada etapa continuam arquivadas em `builds/` (ignorado pelo git; é a única cópia dos binários). Specs e reviews antigos do backlog que citam `modded-testchannel` são registro histórico e foram mantidos como estavam: leia `modded-testchannel` como `modded/`.
