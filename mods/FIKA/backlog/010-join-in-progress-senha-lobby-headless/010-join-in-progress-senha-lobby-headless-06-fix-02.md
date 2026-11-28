# 010 — Fix 02: requester do headless entra na própria raid com senha

**Mod:** FIKA
**Fork:** `modded-V4` (2.10.7)
**Status:** Compilado (0 erros); teste em raid pendente
**Criado:** 2026-11-17

## Problema
Jogador cria raid no headless com senha. O headless registra a partida com a senha certa, mas o jogador que pediu (requester) é barrado ao entrar: tela "Erro de conexão — Não foi possível iniciar o FikaPinger!". Log do jogador: `GetHost rejected: Senha incorreta para a partida selecionada.`

## Causa
O aviso `RequesterJoinRaid` do websocket só carrega o `MatchId`. `HeadlessRequesterWebSocket.HandleRequesterJoinRaidAsync` chamava `MatchMakerUIScript.JoinMatch(..., null, false)` sem senha, e o `GetHost` do servidor (CR-02-01) rejeita senha vazia em partida protegida.

## Correção
- `FikaBackendUtils.HeadlessRequesterPassword` (novo, estático): guarda a senha digitada.
- `MatchMakerUIScript`: grava a senha antes de `StartHeadless`; limpa em erro e ao reabrir o matchmaker.
- `HeadlessRequesterWebSocket`: lê a senha, limpa, e passa para `JoinMatch`.
- `FikaBackendUtils` (reset fora de transit) também limpa a senha.
- Servidor e headless não mudaram.

## Build
`Fika.Core.dll` 2.10.7, 0 erros (2026-11-17 22:32), cópia em `mods/FIKA/builds/V4-2.10.7/`.

## Teste pendente
Criar raid no headless com senha; o requester deve entrar sem erro. Repetir sem senha (deve seguir funcionando) e com outro jogador entrando pela lista com a senha.
