# 036 — Auto-exibição do modal de notas de atualização pós-login (pop-up de novidades)

**Mod:** Launcher4.0-v2  
**Status:** 🔵 Em andamento (Spec Funcional)  
**Data:** 2026-09-28  

---

## 1. Visão Geral

Ao entrar na tela logada (`ProfileView`), o Launcher deve verificar automaticamente se houve uma atualização no **Launcher** ou no **Servidor** desde a última vez que o jogador visualizou as notas.

Caso seja detectada uma nova versão de qualquer um dos dois e existam notas de atualização disponíveis no servidor, o modal de notas (`UpdateNotesDialogView`) é exibido automaticamente como um "pop-up de boas-vindas/novidades", gravando as versões visualizadas na configuração local para **não voltar a abrir sozinho** em logins subsequentes da mesma versão.

O botão manual **"VER ATUALIZAÇÕES"** no painel `VERSÃO` continua disponível a qualquer momento para consulta voluntária.

---

## 2. Requisitos Funcionais & Regras de Negócio

### RN-1: Persistência de Estado Local
- O estado de versões visualizadas é mantido na configuração local do Launcher (`SPT/user/launcher/config.json`) através de [`LauncherSettingsProvider`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher.Base/Helpers/LauncherSettingsProvider.cs) na classe `Settings`:
  - `LastSeenLauncherVersion`: string com a última versão do launcher visualizada (ex: `"2.11.3"`).
  - `LastSeenServerVersion`: string com a última versão do servidor visualizada (ex: `"1.0.1"`).

### RN-2: Condição de Gatilho de Auto-Exibição
O modal deve abrir automaticamente se **todas** as condições a seguir forem verdadeiras:
1. O jogador completou a navegação/login para a tela principal (`ProfileViewModel`).
2. Houve mudança de versão:
   - `CurrentLauncherVersion != LastSeenLauncherVersion`, OU
   - `ServerVersion != LastSeenServerVersion` (onde `ServerVersion` não seja nulo/vazio).
3. O servidor possui notas de atualização disponíveis (`updates.Count > 0`). Se não houver notas cadastradas (lista vazia), o modal **não abre**, evitando pop-up inútil ou incômodo ao jogador.

### RN-3: Atualização do Estado Visto
- Assim que o modal for disparado automaticamente (ou quando o usuário abrir manualmente e fechar), o Launcher atualiza:
  - `LastSeenLauncherVersion = CurrentLauncherVersion`
  - `LastSeenServerVersion = ServerVersion`
  - Salva em disco (`settings.SaveSettings()`).
- Em logins ou reinicializações subsequentes, nenhuma versão divergiu, logo o modal **não é reaberto**.

### RN-4: Não Bloqueio e Fluidez de UI
- O disparo deve ocorrer após o carregamento inicial da view (via `Dispatcher.UIThread.Post` com pequeno delay defensivo), garantindo que a tela principal termine de renderizar e os recursos visuais estejam prontos, sem travar a thread de interface.

---

## 3. Critérios de Aceite (CA)

- **CA-1:** Jogador na versão 2.11.3 que atualiza para 2.11.4: ao logar, o modal abre automaticamente exibindo as novidades.
- **CA-2:** Jogador fecha o modal e fecha o Launcher. Ao abrir e logar novamente na 2.11.4, o modal **não** abre sozinho.
- **CA-3:** Jogador permanece na 2.11.4, mas o operador do servidor lança uma atualização de servidor (ex: 1.0.1 → 1.0.2) com novas notas no `server-version.json`: no próximo login, o modal abre automaticamente informando as novidades do servidor.
- **CA-4:** Se o servidor estiver sem conexão ou com lista de notas vazia, o modal não é disparado automaticamente.
- **CA-5:** O botão "VER ATUALIZAÇÕES" continua funcional manualmente em qualquer momento.
