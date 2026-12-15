# 034 — Parte de servidor · Review Técnica 01

**Mod:** TRL-Handling
**Spec técnica revisada:** [034-parte-servidor-02-spec-tech.md](034-parte-servidor-02-spec-tech.md)
**Data:** 2026-12-14

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

Revisão feita por um subagente independente, que não escreveu a spec. Ele leu o servidor SPT (`references/spt-source`), o `SPT.Common` descompilado, o modelo do CustomClasses e o `compile-mod.sh`. Para os pontos de maior impacto, montou projetos de prova descartáveis:
- a injeção de dependência com o pacote real `SPTarkov.DI` 4.0.2;
- a leitura no Newtonsoft do JSON escrito pelo System.Text.Json;
- a compilação do roteador.

O Claude conferiu o PA-01-01 em `SPTarkov.DI/Annotations/Injectable.cs:7` (padrão `Scoped`) e no aviso do modelo `mods/CustomClasses/modded/Server/SkillMultiplierRegistry.cs:8-10`. Os pontos PA-01-14 e PA-01-15 vêm de pedidos do Guilherme feitos depois da spec (22:12 e 22:24). Memória do mod: não existe.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 15 · Total: 15
>
> Todos os pontos são técnicos ou já decididos pelo Guilherme; o Claude aceitou as sugestões e as aplicou no código e na spec (seção "Revisão 01 aplicada" da spec técnica).

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C | 🔴 | Guardião dos valores registrado como `Scoped`: a rota veria outra instância, sempre "não carregado" | ✅ Resolvido em 2026-12-14 |
| PA-01-02 | C | 🟡 | `--install` sobrescreve `config/` deste mod (a proteção só vale com `config/classes/`) | ✅ Resolvido em 2026-12-14 |
| PA-01-03 | B | 🟡 | Continuações do pedido voltam à thread principal (descompactar, decodificar) | ✅ Resolvido em 2026-12-14 |
| PA-01-04 | C | 🟡 | Aviso de falha repetido a cada sessão; 4 linhas de erro do próprio SPT por pedido | ✅ Resolvido em 2026-12-14 |
| PA-01-05 | A | 🟢 | Documento com defeito aparece como versão diferente; versões do mod fora do log | ✅ Resolvido em 2026-12-14 |
| PA-01-06 | B | 🟢 | Caminho de disco do host enviado aos clientes no erro | ✅ Resolvido em 2026-12-14 |
| PA-01-07 | B | 🟢 | Exceção no `Apply` deixa o pedido "em andamento" para sempre | ✅ Resolvido em 2026-12-14 |
| PA-01-08 | A | 🟢 | Versão escrita à mão em 6 lugares | ✅ Resolvido em 2026-12-14 |
| PA-01-09 | A | 🟢 | `.csproj` do servidor subespecificado; nomes fora do padrão do TRL-Mobility | ✅ Resolvido em 2026-12-14 |
| PA-01-10 | C | 🟢 | `Server/obj` dentro do projeto do cliente | ✅ Resolvido em 2026-12-14 |
| PA-01-11 | A | 🟢 | Escalar sem `min`/`max` passa a validação com 0 | ✅ Resolvido em 2026-12-14 |
| PA-01-12 | A | 🟢 | Mudar `Dev Probe Offset` não gera log novo | ✅ Resolvido em 2026-12-14 |
| PA-01-13 | C | 🟢 | `TryGetCurve` retorna `null` em vez de vetor vazio | ✅ Resolvido em 2026-12-14 |
| PA-01-14 | A | 🟡 | Log de depuração por item (pedido das 22:12) | ✅ Resolvido em 2026-12-14 |
| PA-01-15 | A | 🟢 | Ponto único de mudança de estado das mecânicas (requisito futuro das 22:24) | ✅ Resolvido em 2026-12-14 |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Pontos

### PA-01-01 · C — Erro de lógica · 🔴 Bloqueador

**Problema:** `[Injectable(TypePriority = …)]` tem padrão `Scoped` (`SPTarkov.DI/Annotations/Injectable.cs:7`), e o SPT registra a classe uma vez por interface (`DependencyInjectionHandler.cs:85-104`, `:169-170`). A instância que roda `OnLoad` não é a que o roteador recebe. O revisor provou com o pacote real: com `Scoped`, a rota viu "não carregado"; com `Singleton`, "carregado".
**Sugestão:** `[Injectable(InjectionType.Singleton, TypePriority = OnLoadOrder.PostSptModLoader + 1)]`.
**Decisão:** `[x]` Aceitar sugestão

### PA-01-02 · C · 🟡

**Problema:** `compile-mod.sh:389-392` só protege a instalação quando há `config/classes/`; aqui a pasta `config/` é copiada por cima.
**Sugestão:** corrigir o texto da spec; antes do H-005 (editor que grava no servidor), separar o arquivo que o editor grava ou generalizar o script.
**Decisão:** `[x]` Aceitar sugestão (texto corrigido; o resto fica registrado como pré-requisito do H-005)

### PA-01-03 · B · 🟡

**Problema:** o `SPT.Common` não usa `ConfigureAwait(false)`; chamado na thread principal, o trabalho depois de cada `await` interno volta a ela.
**Sugestão:** `Task.Run(() => RequestHandler.GetJsonAsync(Route))`; a corrotina e o `Apply` ficam como estão.
**Decisão:** `[x]` Aceitar sugestão

### PA-01-04 · C · 🟡

**Problema:** `Fail` avisa a cada sessão; o cliente do SPT faz 4 tentativas com um `LogError` cada.
**Sugestão:** aviso único por execução; o roteiro explica as linhas de erro da fonte "Client".
**Decisão:** `[x]` Aceitar sugestão

### PA-01-05 · A · 🟢

**Sugestão:** testar `error` antes do formato, com mensagem própria; na divergência, logar a versão do mod no servidor e no cliente; registrar que o documento de erro substitui o "não envia".
**Decisão:** `[x]` Aceitar sugestão

### PA-01-06 · B · 🟢

**Sugestão:** motivo genérico ao cliente; o caminho só no log do servidor.
**Decisão:** `[x]` Aceitar sugestão

### PA-01-07 · B · 🟢

**Sugestão:** try/catch em volta do `Apply` na corrotina, chamando `Fail`.
**Decisão:** `[x]` Aceitar sugestão

### PA-01-08 · A · 🟢

**Sugestão:** no servidor, a versão vem do próprio assembly; os três campos do `.csproj` do cliente listados.
**Decisão:** `[x]` Aceitar sugestão

### PA-01-09 · A · 🟢

**Sugestão:** `.csproj` como o do TRL-Mobility (Sdk comum, `ImplicitUsings`, pacotes 4.0.2); GUID `com.trl.handling.server`, assembly `TRL-Handling.Server`.
**Decisão:** `[x]` Aceitar sugestão

### PA-01-10 · C · 🟢

**Sugestão:** manter `Compile Remove="Server/**"` (cobre `Server/obj`).
**Decisão:** `[x]` Aceitar sugestão (o cliente não muda de pasta; mover para `Client/` mudaria todos os caminhos do H-001)

### PA-01-11 · A · 🟢

**Sugestão:** `[JsonRequired]` em `base`, `min` e `max`; cada item futuro amplia o `ValuesFile` junto com o JSON.
**Decisão:** `[x]` Aceitar sugestão

### PA-01-12 · A · 🟢

**Sugestão:** o roteiro manda desligar e religar `Dev Test Resource` depois de mudar o deslocamento.
**Decisão:** `[x]` Aceitar sugestão (já estava no T-034-05)

### PA-01-13 · C · 🟢

**Sugestão:** atribuir `keys` só no sucesso.
**Decisão:** `[x]` Aceitar sugestão

### PA-01-14 · A · 🟡

**Log de depuração por item** (reanálise §5.1 item 9). **Sugestão:** `Core/ItemLog.cs` com `H-001 (Base)` e `H-034 (Server Values)`, chave `Debug Log (All)`; todo log do mod passa por ele; servidor com o prefixo `[TRL-Handling][H-034]`.
**Decisão:** `[x]` Aceitar sugestão

### PA-01-15 · A · 🟢

**Ponto único de mudança** (reanálise §5.1 item 10). `Feature.TurnOn`/`TurnOff` já é o único lugar onde uma mecânica liga ou desliga. **Sugestão:** comentário no código marcando o ponto do aviso futuro (H-035); nada implementado.
**Decisão:** `[x]` Aceitar sugestão
