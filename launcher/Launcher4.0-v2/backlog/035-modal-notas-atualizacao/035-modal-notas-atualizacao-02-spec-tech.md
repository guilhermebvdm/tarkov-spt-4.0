# 035 — Botão "Ver atualização" na sessão VERSÃO + modal de notas — Spec Técnica

**Mod:** Launcher4.0-v2 / TarkovRedLine.Server  
**Status:** Em Revisão Técnica  
**Data:** 2026-09-27  
**Alvo:** `launcher/Launcher4.0-v2/` e `mods/TarkovRedLine4.0/Server/TarkovRedLine.Server/`  

---

## 1. Arquitetura e Fluxo de Dados

```
[ Servidor TarkovRedLine ]
  Launcher-Updater/server-version.json (ou server-version.txt)
        │
        ▼
  ServerVersionController.cs (GET /redline/server/version ou /updates)
        │
        │ HTTP (JSON descompactado, decompressResponse: false)
        ▼
[ Launcher Base ]
  RequestHandler.cs ──> RequestTrlServerUpdates()
        │
        ▼
  ServerManager.cs ──> DTOs (TrlServerUpdatesResponse, TrlReleaseNote, etc.)
        │
        ▼
[ Launcher UI ]
  ProfileViewModel.cs ──> OpenUpdateNotesCommand
        │
        ▼
  DialogHost.Show(UpdateNotesDialogViewModel)
        │
        ▼
  UpdateNotesDialogView.axaml (TrlDialogChrome, ScrollViewer, Itens formatados)
```

---

## 2. Componentes e Mudanças Detalhadas

### 2.1 Servidor: `TarkovRedLine.Server`

#### `Controllers/ServerVersionController.cs`
- **Fonte de dados:**
  1. Verifica se existe `Launcher-Updater/server-version.json`.
  2. Se não existir, verifica `Launcher-Updater/server-version.txt`.
- **Parser inteligente unificado:**
  - Extraído para helper estático reutilizável `GetServerVersionInfo()`:
    ```csharp
    public class ServerVersionInfo
    {
        public string Version { get; set; } = DefaultServerVersion;
        public List<UpdateReleaseDto> Updates { get; set; } = new();
    }
    ```
  - Se o arquivo for JSON válido:
    - Extrai a propriedade `version` (string).
    - Extrai a lista `updates` (cada release contendo `version`, `date`, `notes` ou `text`).
  - Se o arquivo for texto simples legado (ex: `0.10.0-beta`):
    - Lê a primeira linha não-vazia como `version`.
    - `updates` permanece como lista vazia.
- **Endpoints:**
  - `GET /redline/server/version`: retorna `{ version, updates }`. Como o cliente antigo só lê `version`, a retrocompatibilidade é total.
  - `GET /redline/server/updates`: action dedicada (ou alias) para consulta pontual de notas.

#### `Controllers/ModUpdater.cs`
- `GetServerVersionString()` passa a chamar o helper unificado `ServerVersionController.GetServerVersionInfo().Version`.
- Garante que a leitura do manifesto nunca seja poluída com chaves JSON caso o arquivo seja formatado como JSON.

---

### 2.2 Launcher Base: `SPT.Launcher.Base`

#### `Controllers/RequestHandler.cs`
- Adiciona método:
  ```csharp
  public static string RequestTrlServerUpdates()
  {
      return request.GetJson(M("/redline/server/version"), decompressResponse: false);
  }
  ```

#### `Controllers/ServerManager.cs`
- Cria DTOs correspondentes à resposta:
  ```csharp
  public class TrlUpdateReleaseDto
  {
      public string Version { get; set; } = "";
      public string Date { get; set; } = "";
      public List<string> Notes { get; set; } = new();
      public string Text { get; set; } = "";
  }

  public class TrlServerVersionResponse
  {
      public string Version { get; set; } = "";
      public List<TrlUpdateReleaseDto> Updates { get; set; } = new();
  }
  ```

---

### 2.3 Launcher UI: `SPT.Launcher`

#### `ViewModels/Dialogs/UpdateNotesDialogViewModel.cs`
- Herda de `ViewModelBase`.
- Construtor recebe lista de `TrlUpdateReleaseDto`.
- Converte cada item para `UpdateReleaseItemViewModel`:
  - `Version`: string (ex: "v1.0.0").
  - `Date`: string formatada.
  - `Lines`: `ObservableCollection<UpdateLineItemViewModel>`.
- **Parser de linhas de texto:**
  - Para cada linha recebida (de `Notes` ou dividida por `\n` em `Text`):
    - Remove quebras e espaços em branco das pontas.
    - Se estiver vazia: cria linha espaçadora suave.
    - Se iniciar com `**`:
      - Tipo: `Title`.
      - Texto: remove o `**` inicial (e final se houver).
      - `FontSize = 14`, `FontWeight = Bold`, `Foreground = White`.
    - Se iniciar com `*`:
      - Tipo: `Bullet`.
      - Texto: remove o `*` inicial e formata com `• ` indentado.
      - `FontSize = 12`, `Foreground = White`.
    - Se iniciar com `+`:
      - Tipo: `Added`.
      - Texto: remove o `+` inicial e limpa.
      - Exibe ícone `+` em verde (`TrlSuccessBrush` `#9AD27A`).
      - Texto em branco.
    - Se iniciar com `-`:
      - Tipo: `Removed`.
      - Texto: remove o `-` inicial e limpa.
      - Exibe ícone `-` em vermelho (`TrlDangerBrush` `#D27A7A` ou `#C43C31`).
      - Texto em branco.
    - Sem símbolo:
      - Tipo: `Normal`.
      - `FontSize = 12`, `Foreground = White`.

#### `Views/Dialogs/UpdateNotesDialogView.axaml` e `.cs`
- Usa `<cc:TrlDialogChrome>` como container raiz com largura adequada (ex.: `Width="540"`, `MaxHeight="580"`).
- `HeaderContent`: botão de fechar `✕` associado ao `dialogHost:DialogHost.CloseDialogCommand`.
- Corpo com `<ScrollViewer>` permitindo rolagem fluida e scrollbar customizada do tema TRL.
- Cada release tem cabeçalho próprio (versão + data) separado por `<cc:TrlLaserDivider>`.
- Botão "Fechar" no rodapé para fechar o diálogo.

#### `ViewModels/ProfileViewModel.cs`
- Cria comando `OpenUpdateNotesCommand = ReactiveCommand.CreateFromTask(OpenUpdateNotesAsync)`.
- Método `OpenUpdateNotesAsync()`:
  - Faz fetch das notas via `RequestHandler.RequestTrlServerUpdates()` com tratamento de exceção.
  - Abre o modal via `ShowDialog(new UpdateNotesDialogViewModel(...))`.
  - Se offline ou sem notas, exibe mensagem informativa no diálogo.

#### `Views/ProfileView.axaml`
- No bloco `<cc:TrlPanel Title="{Binding Source={x:Static helpers:LocalizationProvider.Instance}, Path=version_panel_title}">`:
  - Adiciona o botão:
    ```xml
    <Button Classes="ghost sm" HorizontalAlignment="Stretch" Margin="0,4,0,0"
            Command="{Binding OpenUpdateNotesCommand}" Cursor="Hand">
        <StackPanel Orientation="Horizontal" HorizontalAlignment="Center" Spacing="6">
            <TextBlock Text="{Binding Source={x:Static helpers:LocalizationProvider.Instance}, Path=view_updates_button}"
                       FontSize="{DynamicResource TrlTextXs}" FontWeight="SemiBold"/>
        </StackPanel>
    </Button>
    ```

#### Localização (`LocalizationProvider.cs`, `Portuguese.json`, `English.json`)
- Adiciona chaves:
  - `view_updates_button`: "Ver atualização" / "View updates"
  - `update_notes_dialog_title`: "NOTAS DE ATUALIZAÇÃO" / "UPDATE NOTES"
  - `no_updates_available`: "Nenhuma nota de atualização disponível no momento." / "No update notes available at this time."
  - `update_notes_close_button`: "Fechar" / "Close"

---

## 3. Matriz de Testabilidade e Riscos

| Risco | Impacto | Mitigação Técnica |
|---|---|---|
| Servidor offline ou rota inacessível | Modal falha ao abrir ou trava launcher | `try/catch` no `ProfileViewModel`; exibe diálogo com mensagem amigável de indisponibilidade |
| `server-version.txt` legado mantido em produção | Servidor quebra ao tentar parsear JSON | Bloco `try/catch` de parse com fallback para primeira linha de texto puro |
| JSON com centenas de linhas de changelog | Quebra de layout ou estouro de tela | `MaxHeight="580"` e `<ScrollViewer VerticalScrollBarVisibility="Auto">` |
| Textos sem símbolo ou linhas em branco | Ícone fantasma ou espaçamento excessivo | Verificação estrita por `StartsWith` e normalização das strings |
