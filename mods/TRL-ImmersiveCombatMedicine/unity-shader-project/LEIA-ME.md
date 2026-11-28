# Como gerar o bundle do shader da concussão (guia para quem nunca usou Unity)

Este projeto Unity existe para uma única coisa: **gerar o arquivo `icm_concussion.bundle`**, que contém o efeito de tela da concussão do ICM. Você só precisa de um clique no menu do Unity e de copiar um arquivo.

> **Versão do Unity: 2022.3.43f1** (a mesma do jogo). Não abra este projeto com outra versão; o bundle gerado por outra versão **não abre no jogo**.

---

## Parte 1 — Gerar o bundle

1. **Abra o Unity Hub** e abra este projeto (pasta `unity-shader-project\My project`), com o editor **2022.3.43f1**.
2. Espere a barra de progresso no canto inferior direito sumir (o Unity "importa" e "compila" os arquivos).
3. Olhe a aba **Console** (se não estiver visível: menu **Window → General → Console**).
   - Não deve haver mensagens **vermelhas**. Amarelas (avisos) podem ser ignoradas.
   - Se aparecer uma janelinha perguntando **"Enter Safe Mode?"**, clique em **Ignore** e me chame: significa que algum arquivo de código tem erro.
4. Na barra de menus de cima, procure o menu **ICM**. Clique em **ICM → Build Shader Bundle**.
   - Se o menu **ICM** não aparece: espere mais um pouco (o Unity ainda está compilando) ou clique em qualquer lugar da janela do Unity para ele reler os arquivos.
5. Uma janelinha **"Bundle gerado em: …"** aparece e o Windows abre a pasta com o arquivo. Clique **OK**.
6. A pasta é `mods\TRL-ImmersiveCombatMedicine\builds\shaders\`. Dentro dela haverá vários arquivos (`icm_concussion.bundle`, `icm_concussion.bundle.manifest`, `shaders`, `shaders.manifest`).
   - **Só o `icm_concussion.bundle` importa.** Ele deve ter **mais de 0 KB** (algumas dezenas de KB).

## Parte 2 — Instalar no jogo

1. Copie **somente** `icm_concussion.bundle` para a **pasta do plugin do ICM**, a mesma onde fica `TRLImmersiveCombatMedicine.dll`:
   `...\BepInEx\plugins\TRL-ImmersiveCombatMedicine\`
2. Abra o jogo, entre numa raid e aperte a tecla de teste (padrão: **ponto do teclado numérico**).
3. Para conferir que o bundle foi carregado, abra o `BepInEx\LogOutput.log` e procure por **`[Concussao] bundle carregado`**. A linha mostra o tamanho e o tempo de carregamento.
   - Se aparecer **`[Concussao] camada visual indisponível: …`**, o motivo vem escrito na própria linha (arquivo não encontrado, versão do Unity diferente, shader não suportado).

> Dá para trocar o `icm_concussion.bundle` com o jogo aberto, mas o novo só passa a valer na **próxima vez que o jogo abrir**.

---

## Se algo der errado

| O que você vê | O que fazer |
|---|---|
| Menu **ICM** não aparece | Espere a barra de progresso terminar; clique na janela do Unity; veja o Console por mensagens vermelhas. |
| Console com **vermelho** falando de `ICM_Concussion.shader` | Há erro no shader. Copie a mensagem inteira e envie para o Claude. |
| Janela **"Enter Safe Mode?"** | Clique em **Ignore** e envie o texto do erro do Console. |
| `Build Shader Bundle` mostra erro **"BuildAssetBundles devolveu null"** | O shader não compilou. Veja o Console (vermelho) e envie a mensagem. |
| O jogo mostra **`bundle não encontrado`** no log | O arquivo não está na pasta certa. Confira o caminho da Parte 2, passo 1. |
| O jogo mostra **`não foi possível abrir`** no log | O bundle foi gerado com outra versão do Unity. Abra o projeto com **2022.3.43f1** e gere de novo. |
| O jogo mostra **`shader … não é suportado`** | A placa de vídeo/API gráfica não suporta o shader. Envie a linha do log. |
| A tela fica **rosa** | Não deveria acontecer (o mod não aplica o efeito se o shader falhar). Envie o log. |

## Se o jogo for atualizado e o Unity mudar

O EFT roda em **Unity 2022.3.43f1** (conferido em `EscapeFromTarkov_Data\globalgamemanagers`; o `BepInEx\LogOutput.log` também mostra a linha `Running under Unity v…`). Se uma atualização do jogo trocar essa versão, o bundle antigo deixa de abrir (`não foi possível abrir` no log). Nesse caso é preciso instalar o editor da nova versão no Unity Hub, abrir o projeto com ela e refazer a Parte 1.

## Refazer o bundle depois de mudar o shader

Sempre que o arquivo `Assets\ICM\Shaders\ICM_Concussion.shader` mudar (por exemplo, depois de um ajuste pedido ao Claude), basta repetir **ICM → Build Shader Bundle** e copiar o `icm_concussion.bundle` de novo.

## O que há neste projeto

| Caminho | O que é |
|---|---|
| `My project\Assets\ICM\Shaders\ICM_Concussion.shader` | O shader (a "receita" do efeito de tela) |
| `My project\Assets\ICM\Editor\BuildIcmBundle.cs` | O botão do menu **ICM → Build Shader Bundle** |
| `..\builds\shaders\` | Onde o bundle gerado é salvo (não é versionado no git) |

As pastas `Library`, `Temp` e `Logs` são temporárias do Unity e **não** vão para o git.

---

**Autor:** Umbigo Preto · **Produto (Unity):** TRL ICM Concussion Shader · Projeto do mod TRL-ImmersiveCombatMedicine (item 030).
