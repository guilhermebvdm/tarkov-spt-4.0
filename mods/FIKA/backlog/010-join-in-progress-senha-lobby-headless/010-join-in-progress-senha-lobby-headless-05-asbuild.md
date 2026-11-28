# 010 — Entrada em Raid em Andamento (Join In Progress / Invasão) e Senha Opcional (Host & Headless) · As-Built

**Mod:** FIKA  
**Fork:** `mods/FIKA/modded-V2-instavel/`  
**Spec funcional:** [010-join-in-progress-senha-lobby-headless-01-spec.md](010-join-in-progress-senha-lobby-headless-01-spec.md)  
**Spec técnica:** [010-join-in-progress-senha-lobby-headless-02-spec-tech.md](010-join-in-progress-senha-lobby-headless-02-spec-tech.md)  
**Última review técnica:** [010-join-in-progress-senha-lobby-headless-03-spec-tech-review-01.md](010-join-in-progress-senha-lobby-headless-03-spec-tech-review-01.md)  
**Code review:** [010-join-in-progress-senha-lobby-headless-04-code-review-01.md](010-join-in-progress-senha-lobby-headless-04-code-review-01.md)  
**Data da Build:** 2026-09-14  

---

## Resumo dos Binários Produzidos (Release)

Todos os projetos do fork foram compilados com êxito sem erros de compilação:

1. **`FikaServer.dll` v2.4.1**
   - Path de compilação: `mods/FIKA/modded-V2-instavel/Fika-Server-CSharp/FikaServer/bin/Release/FikaServer.dll`
   - Suporte a `Password` em rotas de headless e join, retorno de `hasPassword` na listagem de incursões e validação autoritativa no handshake com retorno estruturado de erros via DTO (sem exceção 500 não tratada).
2. **`Fika.Core.dll` v2.4.1**
   - Path de compilação: `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/bin/Release/netstandard2.1/Fika.Core.dll`
   - Correção geométrica do modal nativo "CONFIGURAÇÕES DE SESSÃO" (expansão vertical de +50px, rebaixamento do botão "INICIAR" e largura de input contida), correção de largura de `JoinSessionModal` para não vazar das bordas, e exibição amigável de mensagem de senha inválida.
3. **`Fika.Headless.dll` v1.5.1**
   - Path de compilação: `mods/FIKA/modded-V2-instavel/Fika-Headless/Fika.Headless/bin/Release/netstandard2.1/Fika.Headless.dll`
   - Recepção da senha via WebSocket e propagação para o registro da sala no SPT.

---

## Verificação dos Critérios de Aceite

| Critério | Status | Verificação |
| --- | --- | --- |
| Campo de senha opcional na janela "Configurações de Sessão" | ✅ Atendido | Injetado `TMP_InputField` sobre `DediSelection` com placeholder "Senha da Sessão (Opcional)...". |
| Suporte a senha no FIKA Headless | ✅ Atendido | DTOs e WebSocket repassam a senha para inicialização da sala no servidor. |
| Ícone ou indicação visual de sala com senha | ✅ Atendido | Salas com `HasPassword == true` exibem ícone `🔒` no nome do lobby. |
| Invasão / Join In Progress habilitado | ✅ Atendido | Salas `IN_GAME` mantêm botão ativo com texto "INVADIR" e tooltip informativo. |
| Modal de entrada idêntico ao de Configurações de Sessão | ✅ Atendido | `JoinSessionModal` clona a mesma moldura, botões e tipografia do prefab de sessão. |
| Ponto de entrada pelo MatchMaker e Menu Principal | ✅ Atendido | Ambos os caminhos abrem a modal e repassam a senha ao `FikaBackendUtils.JoinMatch`. |
| Pinger UDP e Handshake durante raid ativa | ✅ Atendido | `FikaServer.cs` responde `"fika.hello"` e aceita handshake `"fika.core"` durante raid iniciada. |
| Isolamento no fork `modded-V2-instavel` | ✅ Atendido | Nenhuma alteração foi realizada em `modded/` nem na instalação do SPT. |

---

## Port para `modded-V4` e Code Review 02 (2026-10-13)

> Decisão do usuário: portar os itens 010/014/015 direto do fork histórico `modded-V2-instavel` pro fork ativo `modded-V4` (clean copy do `modded` de produção), em vez de rodar o ritual completo de novo. O código foi trazido arquivo a arquivo com escopo estrito (excluindo código de 007/011/013/018 que compartilhava os mesmos arquivos em `modded-V2-instavel`), seguido por uma rodada nova de `/code-review` sobre o resultado portado.

**Arquivos do port** (mesma lista de componentes do Resumo acima, agora em `mods/FIKA/modded-V4/`) — ver [010-...-04-code-review-02.md](010-join-in-progress-senha-lobby-headless-04-code-review-02.md) seção "Notas de fidelidade do port" para a verificação arquivo-a-arquivo.

**Achados da Code Review 02 aplicados** (ver documento completo pros detalhes de cada um):

| ID | Resumo | Arquivos tocados |
| --- | --- | --- |
| CR-02-01 (🔴) | Senha não validada em `/fika/raid/gethost`; conexão real (`OnConnectionRequest`) nunca checava senha — só o caminho HTTP opcional `/fika/raid/join` validava | `FikaRaidServerIdRequestData.cs`, `FikaRaidGethostResponse.cs`, `RaidController.cs`, `GetHostRequest.cs`, `GetHostResponse.cs`, `FikaPingingClient.cs`, `MatchMakerUIScript.cs`, `MainMenuUIScript.cs` |
| CR-02-02 (🟡) | `MainMenuUIScript` forçava `hasPassword: true` sempre (presença de raid não tinha esse campo) | `FikaRaidPresence.cs`, `MatchService.cs`, `FikaPlayerPresenceResponse.cs`, `MainMenuUIScript.cs` |
| CR-02-03 (🟢) | Modal não focava o campo de senha nem aceitava Enter | `JoinSessionModal.cs` |

**Build pós-aplicação:** `Fika.Core.csproj`, `FikaServer.csproj`, `Fika.Headless.csproj` em `modded-V4` — 0 erros.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-14 | Build inicial concluído via `/code-mod` no fork `modded-V2-instavel` |
| 2026-10-13 | Port pro fork `modded-V4` (decisão do usuário) + Code Review 02 (`010-...-04-code-review-02.md`) |
| 2026-10-13 | Aplicação de 3 achados via `/apply-code-review` — IDs: CR-02-01, CR-02-02, CR-02-03 |
