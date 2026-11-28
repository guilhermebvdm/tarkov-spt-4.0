# 019 — Buffer estático de serialização de perfil não é limpo se a serialização falhar no meio · As-Built

**Mod:** FIKA  
**Target / Fork:** `mods/FIKA/modded-V4/` (terceira entrega — anteriormente em `modded-V2-instavel` e `modded-V3-instavel`, ambos históricos)  
**Versão Entregue:** `2.5.1` (V4) / `2.3.23` (V3-instavel, histórico)  
**Spec funcional:** [019-buffer-estatico-nao-limpo-em-excecao-01-spec.md](019-buffer-estatico-nao-limpo-em-excecao-01-spec.md)  
**Spec técnica:** [019-buffer-estatico-nao-limpo-em-excecao-02-spec-tech.md](019-buffer-estatico-nao-limpo-em-excecao-02-spec-tech.md)  
**Última review técnica:** [019-buffer-estatico-nao-limpo-em-excecao-03-spec-tech-review-03.md](019-buffer-estatico-nao-limpo-em-excecao-03-spec-tech-review-03.md)  
**Data da entrega V4:** 2026-10-14  

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` — atualmente no fork ativo `modded-V4`; seções abaixo preservam o histórico das entregas anteriores em `modded-V2-instavel`/`modded-V3-instavel` (ambos congelados).

## Arquivos alterados (Fork `modded-V4`, entrega atual)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | [FikaSerializationExtensions.cs](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs#L191) | `PutItemDescriptor` e `PutProfile`: Adicionada Defesa em Profundidade com `_bufferWriter.Reset()` antes da escrita e no bloco `finally`, garantindo higiene de memória estática em qualquer cenário de exceção. Lado de leitura (`GetItemDescriptor`/`GetProfile`) permaneceu intocado (confirmado imune via `SetSource`). |
| MODIFICADO | [FikaPlugin.cs](../../modded-V4/Fika-Plugin/Fika.Core/FikaPlugin.cs#L49) | Bump de versão SemVer patch `FikaVersion` de `2.5.0` → `2.5.1`. |
| MODIFICADO | [Fika.Core.csproj](../../modded-V4/Fika-Plugin/Fika.Core/Fika.Core.csproj#L6) | `<Version>` acompanha o bump acima (`2.5.1`). |

## Arquivos alterados (histórico — Fork `modded-V3-instavel`, entrega anterior)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs` | Mesma correção, aplicada em 2026-09-27. |
| MODIFICADO | `modded-V3-instavel/Fika-Plugin/Fika.Core/FikaPlugin.cs` | Bump `2.3.22` → `2.3.23`. |
| MODIFICADO | `modded-V3-instavel/Fika-Plugin/Fika.Core/Fika.Core.csproj` | `<Version>` → `2.3.23`. |

## PA-NN-MM resolvidos durante o ciclo

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🟡 | Escopo reduzido de 4 para 2 métodos — confirmado por leitura direta da LiteNetLib vendorizada que o lado de leitura (`SetSource`) já reinicializa por completo a cada chamada, sem risco real de resíduo. |
| PA-02-01 | F — Qualidade · 🟢 | Adoção da estratégia de Defesa em Profundidade: reset defensivo de entrada descartando qualquer resíduo prévio + reset determinístico no `finally` de saída. |

## Binários Produzidos (Release)

- **Binário atual:** `Fika.Core.dll` (v2.5.1), `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/bin/Release/netstandard2.1/Fika.Core.dll` — `dotnet build -c Release` (0 erros). `Fika.Headless` resincronizado e recompilado (0 erros).
- **Binário histórico:** `Fika.Core.dll` (v2.3.23), `mods/FIKA/modded-V3-instavel/.../Fika.Core.dll`.
- **Isolamento:** Nenhuma DLL foi copiada para a pasta do jogo (`D:/SPT`), cumprindo estritamente as regras de build.

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-26 | Build concluído via `/code-mod` — `Fika.Core` v2.4.9 (fork `modded-V2-instavel`) |
| 2026-09-27 | Build concluído via `/code-mod` — `Fika.Core` v2.3.23 (fork limpo `modded-V3-instavel`, Defesa em Profundidade) |
| 2026-10-14 | Build concluído via `/code-mod` — `Fika.Core` v2.5.1 (fork ativo `modded-V4`, terceira entrega, ritual completo incluindo `/review-spec`/`/review-technical-spec` a pedido do usuário) |
