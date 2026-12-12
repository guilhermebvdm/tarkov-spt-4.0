# Como gerar o bundle do shader da lente do BodyCamera

Este projeto Unity existe para uma coisa só: **gerar o arquivo `bodycam_lens.bundle`**, que contém o shader da lente do BodyCamera (item 002, "lente em um passe"). Sem esse arquivo, o BodyCam funciona, mas a lente (fisheye, borrão, sujeira, vinheta) fica desligada, com um aviso no log.

> **Versão do Unity: 2022.3.43f1**, a mesma do jogo. Um bundle gerado por outra versão **não abre no jogo**.

---

## Jeito 1 — pela linha de comando (sem abrir a Unity)

Com o editor da Unity **fechado**, rodar no PowerShell, a partir da pasta `mods\BodyCamera\unity-shader-project`:

```powershell
& "C:\Program Files\Unity\Hub\Editor\2022.3.43f1\Editor\Unity.exe" -batchmode -nographics -quit -projectPath "$PWD\My project" -executeMethod BodyCam.EditorTools.BuildBodyCamBundle.BuildBatch -logFile "$PWD\build.log"
```

- Na primeira vez, a Unity importa o projeto, o que leva alguns minutos. As próximas vezes são rápidas.
- Deu certo quando o `build.log` tem a linha **`[BodyCam] Bundle written:`** com o tamanho do arquivo.
- Deu errado quando ele tem **`[BodyCam]`** seguido de `Shader error` ou outra exceção. Envie a linha para o Claude.

## Jeito 2 — pelo editor da Unity

1. No **Unity Hub**, abrir a pasta `unity-shader-project\My project` com o editor **2022.3.43f1**.
2. Esperar a barra de progresso no canto inferior direito sumir.
3. Abrir a aba **Console** (menu **Window → General → Console**). Não pode haver mensagem vermelha.
4. No menu de cima, clicar em **BodyCam → Build Lens Bundle**.
5. A janelinha **"Bundle written to: …"** aparece e o Windows abre a pasta do arquivo.

## Onde fica o arquivo e como instalar

- O bundle é gravado em `mods\BodyCamera\builds\shaders\`. Ao lado dele aparecem outros arquivos (`.manifest`, `shaders`). **Só o `bodycam_lens.bundle` importa.**
- Copiar **só** o `bodycam_lens.bundle` para a pasta do mod, `...\BepInEx\plugins\BodyCamera\`, ao lado de `BodyCamera.dll` (a mesma pasta da `sounds\` e do `icon.png`).
- O bundle só é lido quando o jogo abre. Trocar o arquivo com o jogo aberto vale só na próxima abertura.

## Se algo der errado

| O que você vê | O que fazer |
|---|---|
| Linha de comando termina sem `[BodyCam] Bundle written:` | Procure `[BodyCam]` ou `error` no `build.log` e envie ao Claude. |
| "It looks like another Unity instance is running with this project open" | Feche a Unity e rode de novo. |
| Menu **BodyCam** não aparece no editor | Espere a importação terminar; veja o Console. |
| Console com vermelho citando `BodyCamLensOnePass.shader` | Erro no shader. Copie a mensagem inteira e envie ao Claude. |
| Log do jogo diz que o bundle não foi encontrado | O arquivo não está ao lado de `BodyCamera.dll`. |
| Log do jogo diz que não foi possível abrir o bundle | O bundle foi gerado com outra versão da Unity. Gere de novo com a 2022.3.43f1. |

## Se o jogo trocar de versão da Unity

O EFT roda na Unity 2022.3.43f1 (o `BepInEx\LogOutput.log` mostra `Running under Unity v…`). Se uma atualização do jogo trocar essa versão, o bundle antigo deixa de abrir: é preciso instalar o editor novo no Unity Hub e gerar o bundle de novo com ele.

## O que há neste projeto

| Caminho | O que é |
|---|---|
| `My project\Assets\BodyCam\Shaders\BodyCamLensOnePass.shader` | O shader da lente: fisheye, borrão radial, sujeira, vinheta, sobreposição e menu num único desenho |
| `My project\Assets\BodyCam\Editor\BuildBodyCamBundle.cs` | O comando **BodyCam → Build Lens Bundle** e a entrada da linha de comando |
| `..\builds\shaders\` | Onde o bundle gerado é gravado (fora do git) |

As pastas `Library`, `Temp`, `Logs` e `UserSettings` são temporárias da Unity e não vão para o git.

---

Projeto do port TRL do BodyCamera (autor original do mod: RedSparrow1337), `modded-V2`, item 002. Mesmo molde do projeto do shader do TRL-ImmersiveCombatMedicine.
