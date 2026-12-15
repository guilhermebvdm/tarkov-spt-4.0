# 010 — Parte de servidor · Spec Técnica

**Mod:** TRL-Mobility
**Spec funcional:** [010-parte-servidor-01-spec.md](010-parte-servidor-01-spec.md)
**Criado:** 2026-12-14

> Este item não toca o código do EFT: não tem ponto de patch. As referências são o SPT (cliente `SPT.Common`, servidor `SPTarkov.Server.Core` 4.0.2) e o modelo já usado no repositório (`mods/CustomClasses/modded/Server/SkillMultipliersRouter.cs`, `mods/CustomClasses/modded/Client/SkillMultipliers.cs`).

Memória do mod: não existe. Docs técnicos lidos: `docs/technical/spt-antipatterns.md`. Sem pacote FIKA.

### Termos criados nesta spec

**Valores essenciais** — o que o servidor envia: valor-base, valor de fábrica do ajuste, mínimo e máximo do ajuste, e curvas, cada um com uma chave de texto (`devtest.sample`).<br>
**Catálogo** — a lista dos valores essenciais, compilada dentro da DLL do servidor (`EssentialsCatalog`).

## 1. Estratégia

- **Servidor:** mod de servidor SPT 4.0 (`net9.0`) com metadados próprios (`com.trl.mobility.server`) e uma rota estática `GET /trl/mobility/essentials` que devolve o catálogo em JSON. Mesmo padrão do `SkillMultipliersRouter` do CustomClasses (`StaticRouter` + `RouteAction<EmptyRequestData>`). O JSON é montado uma vez, no construtor da rota, porque o catálogo não muda enquanto o servidor roda.
- **Catálogo compilado na DLL, não num arquivo de configuração:** é o trabalho de ajuste do autor; um arquivo editável ao lado seria copiado junto do mesmo jeito e abriria espaço para o dono do servidor mudar o comportamento sem querer. Decisão técnica reversível (não muda o jogo).
- **Cliente:** `EssentialValues` é a fonte única da regra 10. A resposta é aplicada na linha principal pelo `Plugin.Update`, que só fica ligado enquanto há pedido em andamento. Resposta definitiva (rota inexistente, outra versão) para de pedir até reiniciar o jogo (review 01). Pede a rota com `RequestHandler.GetJsonAsync` (não trava a linha principal; o `GetJson` síncrono travaria, aviso em `mods/CustomClasses/modded/Client/ClassIdentities.cs:155`) no `Awake` e no início de cada sessão enquanto não tiver resposta. Um pedido por vez (`Interlocked`).
- **Bloqueio:** `Feature.NeedsServerValues` (padrão = `IsMechanic`) entra na decisão do `SessionLifecycle.Sync`. A tela de depuração e a chave geral não dependem do servidor.
- **Versão do formato:** campo `schema` (1). Diferente → recusado com aviso.
- **Ajuste do jogador:** `EssentialValue.Apply(ajuste)` limita o ajuste entre `adjustMin` e `adjustMax` e aplica `base × ajuste` (multiplicador) ou `base + ajuste` (deslocamento). As chaves do F12 de cada mecânica entram nos itens 003 a 009.
- **Projeto:** o cliente passou para `modded/Client/` e o servidor fica em `modded/Server/`, porque um projeto SDK inclui todo `.cs` abaixo da própria pasta. O `/compile-mod` compila os dois (`builds/client/` e `builds/server/`).

## 2. Pontos de patch

Nenhum.

## 3. Novas propriedades F12 (BepInEx)

Nenhuma neste item.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Server/TRL-Mobility.Server.csproj` | CRIAR | `net9.0`, pacotes `SPTarkov.*` 4.0.2 (mesma linha do CustomClasses), versão 0.2.0 |
| `modded/Server/MobilityServerMetadata.cs` | CRIAR | Metadados do mod de servidor |
| `modded/Server/EssentialsCatalog.cs` | CRIAR | Catálogo e formato da resposta |
| `modded/Server/EssentialsRouter.cs` | CRIAR | Rota `/trl/mobility/essentials` |
| `modded/Client/Core/EssentialValues.cs` | CRIAR | Pedido assíncrono, validação, consulta de valor e curva, `Apply` |
| `modded/Client/Core/Feature.cs` | MODIFICAR | `NeedsServerValues` |
| `modded/Client/Core/SessionLifecycle.cs` | MODIFICAR | Bloqueio sem valores; novo pedido no início da sessão; log do estado |
| `modded/Client/Plugin.cs` | MODIFICAR | Versão 0.2.0; primeiro pedido no boot |
| `modded/Client/Features/DevTestFeature.cs` | MODIFICAR | Lê `devtest.sample` e `devtest.curve` para conferir o canal |
| `modded/Client/Features/DebugOverlayFeature.cs` | MODIFICAR | Mostra o estado dos valores do servidor |
| `modded/Client/TRL-Mobility.csproj` | MODIFICAR | Movido para `Client/`; referências `SPT.Common` e `Newtonsoft.Json`; versão 0.2.0 |

## 5. Stubs de código

São o próprio código, compilado com `/compile-mod TRL-Mobility` em 2026-12-14 22:20: cliente 0.3.0 (28.672 bytes) e servidor 0.3.0 (15.872 bytes), 0 avisos, 0 erros. Trecho do bloqueio:

```csharp
// modded/Client/Core/SessionLifecycle.cs
bool want = s != null
            && f.ToggleOn
            && (!f.IsMechanic || master)
            && (!f.NeedsServerValues || values)      // values = EssentialValues.Ready
            && (!f.NeedsLocalPlayer || s.TryResolvePlayer());
```

## 6. Fluxo de dados

```
Boot cliente:  Plugin.Awake → EssentialValues.RequestIfNeeded → GetJsonAsync("/trl/mobility/essentials")
Servidor SPT:  EssentialsRouter (StaticRouter) → JSON do EssentialsCatalog (montado uma vez)
Resposta:      schema == 1? → _payload (troca única de referência) → Ready → Sync (se na linha principal)
Sem resposta:  State = "no answer: motivo" → aviso único → mecânicas desligadas
Sessão:        SessionLifecycle.Begin → RequestIfNeeded (se ainda não Ready) → Sync
Mecânica:      EssentialValues.TryGet(chave) → EssentialValue.Apply(ajuste do F12) → valor final
```

## 7. Riscos e dependências

- **Contrato JSON entre servidor e cliente:** o servidor serializa com `System.Text.Json` (via `JsonUtil` do SPT) e o cliente lê com `Newtonsoft.Json`. Nomes fixados com `[JsonPropertyName]`/`[JsonProperty]`; o modo vai como texto. ⚠️ Ida e volta não verificada em execução.
- **Proteção:** só impede a DLL de cliente sozinha. Quem tiver a DLL do servidor tem os valores; quem descompilar o cliente pode trocar a fonte. Fora de escopo, como decidido (D13 rejeitou só a "trava" sim/não, não pediu proteção forte).
- **FIKA:** todos os clientes e o headless falam com o mesmo servidor SPT, então todos recebem os mesmos valores.
- **TRL-Handling:** terá a própria parte de servidor (D13: "cada mod tem sua versão server"); rota e GUID diferentes (`/trl/handling/...`).

## 8. Checklist de implementação

- [x] Mover o cliente para `modded/Client/`.
- [x] Criar o projeto de servidor e a rota.
- [x] `EssentialValues` e bloqueio no `Sync`.
- [x] Compilar os dois sem instalar.
- [ ] Teste em jogo (lista única: `docs/02-teste-em-jogo.md`, itens 010-1 a 010-5).

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid — AP-01 | ✅ | Sem estado de raid novo; valores valem pela execução do jogo; pedido repetido no `Begin` |
| 2 | Filtro MainPlayer/Fika — AP-02 | N/A | Nenhum patch novo |
| 3 | Alvos ofuscados/virtuais — AP-03 | N/A | Nenhum patch novo |
| 4 | API canônica — AP-04 | N/A | Não muda estado do jogo |
| 5 | Estado entre raids | ✅ | `_payload` imutável depois de recebido; nada de raid guardado |
| 6 | Semântica de ConfigEntry — AP-05 | N/A | Nenhuma chave nova |
| 7 | Reentry-guard — AP-07 | ✅ | Um pedido por vez (`Interlocked` em `RequestIfNeeded`) |
| 8 | Flags/caches validados — AP-08 | ✅ | `schema` conferido antes de aceitar |
| 9 | Patch-points no dump — AP-09 | N/A | Nenhum patch |
| 10 | Skill EFT como lever — AP-10 | N/A | — |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Valores vêm do servidor SPT, não da rede do FIKA |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec técnica criada junto com o código compilado |
| 2026-12-14 | Ajustes da review técnica 01 (0.3.0) |
