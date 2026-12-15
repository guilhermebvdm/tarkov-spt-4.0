# 010 — Parte de servidor · Review técnica 01

**Mod:** TRL-Mobility
**Spec técnica revisada:** [010-parte-servidor-02-spec-tech.md](010-parte-servidor-02-spec-tech.md)
**Data:** 2026-12-14
**Revisor:** subagente independente (leu o código do mod, `references/spt-source/` e o `spt-common.dll` descompilado) + conferência do Claude

**Contadores:** 🔴 0 · 🟡 2 · 🟢 7 — tratados no código (0.3.0), exceto os de nota.

| ID | Sev. | Evidência | Problema | Tratamento |
|---|---|---|---|---|
| PA-01-01 | 🟡 | `Client.SendWithRetriesAsync` (spt-common); `references/spt-source/.../HttpServer.cs:38-47` | Sem a parte de servidor, a rota responde 404; o cliente do SPT tenta 4 vezes e grava erro com pilha em cada uma, a cada início de sessão. O aviso do mod não dizia que faltava a parte de servidor | ✅ Resposta definitiva (rota inexistente, formato de outra versão, resposta sem valores) para de pedir até reiniciar o jogo; só falha de rede tenta de novo no início da sessão. Aviso diz "TRL-Mobility-Server is not installed". Os erros do próprio cliente do SPT continuam aparecendo uma vez no boot |
| PA-01-02 | 🟡 | `Core/EssentialValues.cs` (comparação de linha) | Se a resposta chegasse fora da linha principal, as mecânicas podiam ficar desligadas a raid inteira | ✅ A resposta sempre é aplicada na linha principal pelo `Plugin.Update`, que só roda enquanto há pedido em andamento e se desliga em seguida |
| PA-01-03 | 🟢 | — | Resposta no meio da sessão liga as mecânicas no meio da raid | 📝 Aceito: é o mesmo que ligar uma mecânica pelo F12 no meio da raid; todo `OnEnable` de mecânica precisa aguentar isso (regra para 003 a 009) |
| PA-01-04 | 🟢 | `Core/EssentialValues.cs` | Exceção no `Sync` dentro do pedido virava "no answer" com `Ready` verdadeiro | ✅ `Sync` saiu do pedido (vai pelo `Update`) |
| PA-01-05 | 🟢 | `Core/EssentialValues.cs` | Formato novo do servidor quebrava a leitura antes de conferir o `schema` | ✅ Lê o `schema` primeiro (`JObject`), depois o resto |
| PA-01-06 | 🟢 | `Core/Feature.cs` | `NeedsServerValues` podia ser sobrescrito por uma mecânica | ✅ Não pode mais |
| PA-01-07 | 🟢 | `Core/EssentialValues.cs` (`Apply`) | Ajuste `NaN` de `.cfg` editado à mão passava; `AdjustMin > AdjustMax` não era conferido | ✅ `NaN`/infinito usa o valor de fábrica; valores inválidos do servidor são ignorados com aviso |
| PA-01-08 | 🟢 | `Server/EssentialsRouter.cs` | Catálogo montado duas vezes | ✅ Uma vez |
| PA-01-09 | 🟢 | `references/spt-source/.../SptHttpListener.cs:113-117` | A rota não exige sessão; qualquer um com acesso ao servidor lê o JSON | 📝 Dentro do objetivo da D13 (a DLL de cliente sozinha não funciona) |

## Confirmado pelo revisor no código

- `JsonUtil` do SPT sem política de nomes; `[JsonConverter]` na propriedade vence o conversor de enum do SPT, então o modo sai como texto; `double[][]` sai como arrays. Newtonsoft lê tudo. (Leitura de fonte; não executado.)
- `GetJsonAsync` não usa `ConfigureAwait(false)`.
- Metadados e `[Injectable]` no mesmo formato do CustomClasses; campos exigidos pelo `ModDllLoader` preenchidos.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Review criada; pontos tratados na 0.3.0 |
