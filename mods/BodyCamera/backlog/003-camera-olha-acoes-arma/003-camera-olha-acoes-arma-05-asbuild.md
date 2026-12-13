# 003 — camera-olha-acoes-arma · As-Built

**Mod:** BodyCamera (fork `modded-V2`)
**Spec funcional:** [003-camera-olha-acoes-arma-01-spec.md](003-camera-olha-acoes-arma-01-spec.md)
**Spec técnica:** [003-camera-olha-acoes-arma-02-spec-tech.md](003-camera-olha-acoes-arma-02-spec-tech.md)
**Última review técnica:** [003-camera-olha-acoes-arma-03-spec-tech-review-01.md](003-camera-olha-acoes-arma-03-spec-tech-review-01.md)
**Build inicial:** 2026-12-13

> Documentação **pós-implementação**. Quando diverge da spec técnica, este documento ganha.

## Build

- `bash .agents/scripts/compile-mod.sh BodyCamera --src modded-V2`: 0 erros, 0 avisos.
- `BodyCamera.dll` **2.1.1**, 4.552.192 bytes, em `mods/BodyCamera/builds/client/` (cópia `BodyCamera-261213-0734.dll`), depois da code review 01. Não instalado no jogo. (Build inicial: 2.1.0, 4.552.192 bytes.)
- Instalação manual: trocar só a `BodyCamera.dll` em `BepInEx\plugins\BodyCamera\`. O `bodycam_lens.bundle` e a pasta `sounds\` não mudam.
- Não verificado em jogo: nada deste item foi executado numa raid.

## Arquivos alterados

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/BodyCamera/modded-V2/BodyCamActionLook.cs` | Reconhece a ação da arma pelo tipo da operação, acha o ponto do olhar uma vez por ação e devolve o giro da câmera; 5 opções novas. |
| MODIFICADO | `mods/BodyCamera/modded-V2/Plugin.cs` | Registra as opções; soma o olhar da ação depois do olhar da checagem de carregador; zera junto com o balanço; versão 2.1.0. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamHandling.cs` | Recarga reconhecida por tipo (`GClass2015`, `GClass2039`); `UseLivePitch` liga a curva vertical reduzida para recarga, checar câmara e inspeção quando o olhar daquela ação está acima de 0. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamMagCheck.cs` | `FindByName` passou a `internal` para ser reusado. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamRaid.cs` | Passo `"action look"` no fim de raid; `ActionLook` no diagnóstico `holds=`. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamMenuText.cs` | 5 chaves no grupo "RELOAD & CHECKS" e os textos EN/RU. |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamera.csproj` | Versão 2.1.0. |
| MODIFICADO | `mods/BodyCamera/PROPRIEDADES.md` | Seção "Arma — recarga e checagens" com as 5 opções. |
| MODIFICADO | `mods/BodyCamera/docs/01-mudancas-v2-reaplicar-41.md` | Item 003 marcado como codado. |

## Desvios em relação à spec técnica

| Ponto | Spec | Feito | Por quê |
| --- | --- | --- | --- |
| Âncora do ponto fixo (PA-01-01) | Posição relativa ao modelo nas mãos | Relativa à peça `Weapon_root` do modelo, quando existe; senão ao modelo | `Weapon_root` é a peça que a animação inclina junto com a arma ([WeaponPrefab.cs:575](../../../../references/eft-decompiled/Assembly-CSharp/WeaponPrefab.cs#L575)); a raiz do modelo pode não acompanhar esse movimento. |
| Carregador do Load Ammo Anim | Ponto fixo como os outros | Seguido enquanto se move | Ali o carregador é o próprio alvo, e ele se move na mão durante a carga. |
| Erro dentro do cálculo | Não previsto | `try` em `Evaluate`, 3 avisos no máximo, estado zerado | Mesmo padrão do `BodyCamHandling.Evaluate`; uma falha não trava a câmera. |

## PA-01-NN resolvidos durante o build

| ID | Resumo da resolução |
| --- | --- |
| PA-01-01 | Ponto guardado no espaço de `Weapon_root` no início da ação (`SetFixed`). |
| PA-01-02 | Centro da arma só com `MeshRenderer`/`SkinnedMeshRenderer` menores que 1,5 m (`IsSolidPart`). |
| PA-01-03 | Tipo das mãos guardado; o nome só é lido quando o tipo muda. |
| PA-01-04 | Registrado na §7 da spec técnica como comportamento aceito. |
| PA-01-05 | Recarga sem `mod_magazine` cai na janela de ejeção e depois no centro da arma. |

## Testes em jogo pendentes (usuário)

1. Cada ação com a opção em 1: recarga (carregador vazio e com munição), checar câmara, esvaziar câmara (com e sem carregador), desengasgar, inspeção. O ponto deve ficar perto do centro da tela no meio da ação.
2. A mesma ação com 0,50 (meio caminho) e com 0 (sem olhar).
3. Recarga com carregador e "Handling Camera" em 1: agora há balanço (antes não havia no 4.0).
4. Revólver: checar e esvaziar câmara olham o centro da arma.
5. Inspeção com laser ou lanterna ligados: a câmera ainda vira para a arma.
6. Com o Load Ammo Anim: carregar munição no carregador vira a câmera para o carregador na mão.
7. Fim de raid com Debug Logging: a linha `Raid end:` deve mostrar `holds=none`.
8. Mira (ADS) durante a ação: o olhar some, como o da checagem de carregador.

## Mudanças posteriores

Code review 01 aplicada (CR-01-01 a CR-01-03), versão 2.1.1:

| Ação | Arquivo | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/BodyCamera/modded-V2/BodyCamActionLook.cs` | Recarga cartucho a cartucho olha a janela de ejeção (CR-01-01); erros pelo `BodyCamLogThrottle` (CR-01-02); carga de munição com a arma nas mãos deixa de ser ação (CR-01-03). |
| MODIFICADO | `mods/BodyCamera/modded-V2/Plugin.cs`, `BodyCamera.csproj` | Versão 2.1.1. |

Teste em jogo acrescentado: em arma que aceita carregador e cartucho a cartucho, carregar cartucho a cartucho com o carregador encaixado deve olhar a janela de ejeção.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-12-13 | Build concluído via `/code-mod` (2.1.0, 4.552.192 bytes) |
| 2026-12-13 | Aplicação de 3 achados de code-review 01 via /apply-code-review — IDs: CR-01-01, CR-01-02, CR-01-03 (2.1.1, 4.552.192 bytes) |
