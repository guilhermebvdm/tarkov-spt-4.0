# Testes em jogo pendentes

> **Data:** 2026-12-14<br>
> **Status:** 🟢 Vivo<br>
> **Responsáveis:** Guilherme<br>
> **Referências:** [01-reanalise-e-arquitetura.md](./01-reanalise-e-arquitetura.md)<br>

---

Lista única do que ficou para testar em jogo, item por item, para o teste final. Decisão do Guilherme às 22:12 de 14/12/2026: testar só quando o mod estiver basicamente pronto; até lá, os itens são construídos sem instalar nada no jogo.

Cada item, ao ser codado, acrescenta aqui os testes dele. Cada teste tem um código **T-NNN-MM** (NNN = item H-NNN). Ao testar, marcar `[x]` e anotar a data; falha vira linha nova no histórico do item.

**Builds:** Release em `mods/TRL-Handling/builds/client/` (a que vai para os amigos e para o headless); Debug em `mods/TRL-Handling/builds/debug/` (só para teste solo; DLL diferente, o FIKA recusa em grupo).

**Montagem do teste FIKA:** na config do servidor FIKA, `com.trl.handling` em `Client.Mods.Required` e todos os outros mods de cliente do grupo em `Required` ou `Optional`; todos com as mesmas DLLs.

## H-001 — Base do mod (0.1.0)

Critérios completos na [spec funcional](../backlog/001-base-mod/001-base-mod-01-spec.md); roteiro no checklist da [spec técnica](../backlog/001-base-mod/001-base-mod-02-spec-tech.md) §8.

| Código | Build | O que fazer | O que confere | Resultado |
|---|---|---|---|---|
| T-001-01 | Release | Instalar só o TRL-Handling e abrir o jogo | F12 mostra TRL-Handling 0.1.0; `BepInEx/config/com.trl.handling.cfg` criado; sem as chaves `Dev Test` | [ ] |
| T-001-02 | Release | Menu → hideout → menu → raid (sair) → raid (morrer) → hideout → raid | Log: 0 recursos no menu; sessão começa e termina uma vez por tela; jogador local aparece no início de cada sessão | [ ] |
| T-001-03 | Release | Ligar `Cost Overlay` na raid e no hideout; ligar e desligar várias vezes | Tela com custo por recurso e total contra 0,05 ms; nenhuma tela duplicada | [ ] |
| T-001-04 | Debug | Desligar e religar `Enable Mod (Global)` e `Dev Test Resource` no meio da raid | Log informa na hora o desligamento e o religamento | [ ] |
| T-001-05 | Debug | Ligar `Dev Test Resource Fails` e entrar na raid | Aviso no log; os outros recursos ligam | [ ] |
| T-001-06 | Debug | Criar `fail-config.flag` ao lado da DLL e abrir o jogo | Jogo abre; log diz que o TRL-Handling não ligou; nenhum recurso na raid | [ ] |
| T-001-07 | Release | Raid terminada por morte, MIA, saída pelo menu e desconexão do host | Sessão termina em todos; a raid seguinte começa limpa | [ ] |
| T-001-08 | Release | Raid FIKA com headless e um jogador com tudo desligado no F12 | Headless sem erro e sem tela do cronômetro; jogador com tudo desligado sem erro | [ ] |
| T-001-09 | Release | FIKA: transição entre raids e entrada como espectador | Sessão nova a cada raid; espectador sem erro | [ ] |
| T-001-10 | Release | FIKA com a lista montada: um jogador sem o TRL-Handling, ou com a DLL Debug | Recusado no boot com a tela de erro de instalação do FIKA | [ ] |
| T-001-11 | Release | Junto do TRL-StancesAndMobility e do TRL-Mobility | Os três carregam sem erro | [ ] |
| T-001-12 | Release | Aplicar o [guia de convivência](./02-convivencia-stancesandmobility.md) | Arma e velocidade iguais ao jogo sem o StancesAndMobility | [ ] |

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-14 | Claude | Criado com os testes do H-001 |
