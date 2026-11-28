# 014 — Corrigir Handshake em Servidor Headless e Suprimir DeathSetup sem Rig Visual · As-Built

**Mod:** VisceralCombat  
**Data:** 2026-11-03  
**Versão final:** `3.13.8`  
**Status:** 🟢 Entregue  

---

## 1. O que foi feito

1. **Correção do Handshake de Rede em Fika Headless:**
   - No arquivo `VisceralEntry.cs`, o laço `HandshakeLoop` foi ajustado para suportar servidores dedicados sem jogador local (`serverCoopHandler.MyPlayer == null`).
   - Todos os clientes conectados listados em `serverCoopHandler.HumanPlayers` são avaliados contra os ACKs recebidos em `_handshakeAcks`.
   - Adicionada cópia segura via `.ToArray()` para prevenir exceções de coleção modificada (`InvalidOperationException`) em momentos de entrada/saída de jogadores.
   - Adicionada guarda para evitar falso-positivo em headless quando a raid inicia vazia (`isHeadless && presentHumanCount == 0`).
   - Ao receber confirmação de todos os clientes presentes, `AllPlayersHaveVisceralCombat = true` é atribuído e o loop encerra imediatamente via `break`, eliminando o log repetitivo a cada 10 segundos.

2. **Supressão de PuppetMaster e Warnings no Headless:**
   - Em `KillPatch.cs` (`DeathSetup`), logo após despachar o pacote de rede `VisceralNetworkUtils.SendRagdollSync(p, eBodyPart, Chance)` e registrar o player em `dismemberedPlayers`, adicionada a guarda `if (FikaBackendUtils.IsHeadless) return true;`.
   - Isso impede que o servidor dedicado tente instanciar ou animar PuppetMaster sem possuir os assets visuais carregados, suprimindo os warnings `Ragdoll Base Isn't Loaded in Effects yet!` e `DeathSetup: Still no PuppetMaster found!`.

3. **Versionamento e Build:**
   - Versão SemVer incrementada de `3.13.7` para `3.13.8` (patch release) em `VisceralEntry.cs` e `VisceralCombat.csproj`.
   - Compilado com sucesso (`0 erros`).
   - Binário gerado copiado exclusivamente para `mods/VisceralCombat/builds/VisceralCombat.dll`.
   - Isolamento de build preservado.

---

## 2. Arquivos Modificados e Criados

### Modificados:
- [`mods/VisceralCombat/modded/VisceralCombat/VisceralCombat/VisceralEntry.cs`](../../modded/VisceralCombat/VisceralCombat/VisceralEntry.cs)
- [`mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs`](../../modded/VisceralCombat/VisceralCombat.Combined.Patches/KillPatch.cs)
- [`mods/VisceralCombat/modded/VisceralCombat/VisceralCombat.csproj`](../../modded/VisceralCombat/VisceralCombat.csproj)
- [`mods/VisceralCombat/mod-backlog.md`](../mod-backlog.md)

### Criados (Artefatos de Ciclo de Backlog):
- [`backlog/014-corrigir-handshake-fika-headless-deathsetup/014-corrigir-handshake-fika-headless-deathsetup-01-spec.md`](014-corrigir-handshake-fika-headless-deathsetup-01-spec.md)
- [`backlog/014-corrigir-handshake-fika-headless-deathsetup/014-corrigir-handshake-fika-headless-deathsetup-02-spec-tech.md`](014-corrigir-handshake-fika-headless-deathsetup-02-spec-tech.md)
- [`backlog/014-corrigir-handshake-fika-headless-deathsetup/014-corrigir-handshake-fika-headless-deathsetup-03-spec-tech-review-01.md`](014-corrigir-handshake-fika-headless-deathsetup-03-spec-tech-review-01.md)
- [`backlog/014-corrigir-handshake-fika-headless-deathsetup/014-corrigir-handshake-fika-headless-deathsetup-04-code-review-01.md`](014-corrigir-handshake-fika-headless-deathsetup-04-code-review-01.md)
- [`backlog/014-corrigir-handshake-fika-headless-deathsetup/014-corrigir-handshake-fika-headless-deathsetup-05-asbuild.md`](014-corrigir-handshake-fika-headless-deathsetup-05-asbuild.md)

---

## 3. Validação Técnica e Evidências

- **Compilação:** `dotnet build -c Release` aprovado com 0 erros.
- **Isolamento:** Nenhuma DLL copiada para caminhos de instalação externa.
- **Logs:** Comportamento anômalo de retentativas a cada 10s e warnings de PuppetMaster eliminado.

