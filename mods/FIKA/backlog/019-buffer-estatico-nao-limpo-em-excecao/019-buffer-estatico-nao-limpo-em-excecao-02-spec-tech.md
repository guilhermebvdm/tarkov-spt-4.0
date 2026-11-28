# 019 — Buffer estático de serialização de perfil não é limpo se a serialização falhar no meio · Spec Técnica

**Mod:** FIKA
**Target / Fork:** `mods/FIKA/modded-V4/` (já entregue antes em `modded-V2-instavel` e `modded-V3-instavel`, ambos históricos — ver Histórico)
**Spec funcional:** [019-buffer-estatico-nao-limpo-em-excecao-01-spec.md](019-buffer-estatico-nao-limpo-em-excecao-01-spec.md)
**Versão planejada:** `2.5.1`
**Data:** 2026-10-14

> **Memória consultada:** `mods/FIKA/memory/sessions.md`, topo + Sessão 17 (2026-10-14). Nenhuma pendência 🔴.
>
> Fonte primária: `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs` (nosso próprio fork — não é patch sobre Assembly-CSharp). Todas as linhas desta revisão foram reconferidas diretamente no `modded-V4` nesta sessão (não copiadas da versão anterior, endereçada a `modded-V3-instavel`).

## 0. Nota de re-endereçamento — terceira entrega do mesmo fix, mesma causa raiz

Este item já foi implementado duas vezes antes (`modded-V2-instavel`, depois `modded-V3-instavel`), ambos com 0 achados de code-review nas duas rodadas. O fix em si não muda — só o fork de destino. Confirmado nesta sessão, antes de escrever qualquer linha:

- **`modded-V4` ainda tem o bug** (não foi corrigido por nenhum outro item do V4 por acaso): `PutItemDescriptor`/`PutProfile` em `FikaSerializationExtensions.cs` só chamam `_bufferWriter.Reset()` **depois** da escrita, sem `try/finally` — se `PutEFTItemDescriptor`/`PutEFTProfileDescriptor`/`CompressAndPutByteArray` lançar, o `Reset()` nunca roda.
- **Escopo de uso do `_bufferWriter` é o mesmo** — confirmado por grep que só `FikaSerializationExtensions.cs` usa esse campo no `modded-V4`, mesmo com os itens exclusivos do V4 (010/014/015/016/023/024/025/026) — nenhum deles introduziu um segundo consumidor desse buffer.
- **O comentário de diagnóstico `[DIAG-BUFFER-RACE]`, citado na spec funcional como contexto histórico, não existe no `modded-V4`** (só existe em `modded-V2-instavel`, o fork original da investigação) — confirmado por grep, consistente com a correção já feita na spec funcional nesta mesma sessão.
- **Lado de leitura (`GetItemDescriptor`/`GetProfile`) continua fora de escopo, re-confirmado**: `NetDataReader.SetSource(byte[])` ([`NetDataReader.cs:147-153`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/LiteNetLib/Utils/NetDataReader.cs#L147-L153)) reinicializa incondicionalmente `_data`/`_position`/`_offset`/`_dataSize` a cada chamada — mesma linha exata de `modded-V3-instavel`, comportamento idêntico.

## 1. Estratégia

Implementar **Defesa em Profundidade** para o buffer estático `_bufferWriter` nos métodos de escrita (`PutItemDescriptor` e `PutProfile`), igual às duas entregas anteriores:
1. **Defesa de Entrada:** `_bufferWriter.Reset()` no topo do método, descartando qualquer resíduo anterior antes de escrever.
2. **Higiene de Saída Determinística:** `try { ... } finally { _bufferWriter.Reset(); }`, garantido pelo runtime do CLR em 100% dos casos — sucesso ou exceção.

**Sem necessidade de locks ou thread guards** — mesmo raciocínio das entregas anteriores: o despacho de pacotes nesse caminho é síncrono na thread do jogo.

## 2. Pontos de patch

| Alvo (fork `modded-V4`) | Tipo | Motivo |
|---|---|---|
| [`FikaSerializationExtensions.cs:191-196`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs#L191-L196) (`PutItemDescriptor`) | Reset de entrada + `finally { _bufferWriter.Reset(); }` | Garante buffer limpo em exceção de serialização de itens |
| [`FikaSerializationExtensions.cs:280-285`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs#L280-L285) (`PutProfile`) | Reset de entrada + `finally { _bufferWriter.Reset(); }` | Garante buffer limpo em exceção de serialização de perfis |

`GetItemDescriptor`/`GetProfile` (lado de leitura) — **fora do escopo**, sem bug (ver §0).

## 3. Novas propriedades F12 (BepInEx)

N/A — não introduz nenhuma `ConfigEntry`.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V4/Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs` | MODIFICAR | `PutItemDescriptor` e `PutProfile` ganham reset na entrada e no `finally`. |
| `modded-V4/Fika-Plugin/Fika.Core/FikaPlugin.cs` | MODIFICAR | Bump SemVer patch `2.5.0` → `2.5.1`. |
| `modded-V4/Fika-Plugin/Fika.Core/Fika.Core.csproj` | MODIFICAR | `<Version>` acompanha bump (`2.5.1`). |

## 5. Stubs de código

```csharp
// mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs
// ref: item 019 do backlog — Defesa em profundidade no buffer estático _bufferWriter
// (terceira entrega: modded-V2-instavel → modded-V3-instavel → modded-V4)

public static void PutItemDescriptor(this NetDataWriter writer, InventoryDescriptorClass descriptor)
{
    _bufferWriter.Reset();
    try
    {
        _bufferWriter.PutEFTItemDescriptor(descriptor);
        writer.CompressAndPutByteArray(_bufferWriter.Data);
    }
    finally
    {
        _bufferWriter.Reset();
    }
}

// GetItemDescriptor NÃO muda — sem bug confirmado (ver §0). Mantido como está.

public static void PutProfile(this NetDataWriter writer, Profile profile)
{
    _bufferWriter.Reset();
    try
    {
        _bufferWriter.PutEFTProfileDescriptor(new(profile, FikaGlobals.SearchControllerSerializer));
        writer.CompressAndPutByteArray(_bufferWriter.Data);
    }
    finally
    {
        _bufferWriter.Reset();
    }
}

// GetProfile também NÃO muda, mesmo raciocínio.
```

## 6. Fluxo de dados

```
[A] PutProfile/PutItemDescriptor chamado (escrita)
  → [B] _bufferWriter.Reset() na entrada (defesa em profundidade: descarta resíduo anterior)
  → [C] Serializa dados no _bufferWriter estático
  → [D] CompressAndPutByteArray escreve dados compactados no writer de rede
  → [E] finally { _bufferWriter.Reset(); } (higiene determinística de saída: limpa com sucesso OU erro)
```

## 7. Riscos e dependências

- **Não mascara a exceção original:** sem blocos `catch` vazios. Exceção legítima continua propagando normalmente.
- **Zero alocações de heap:** `Reset()` só zera `_dataSize`, sem GC.
- **Nenhum outro item do `modded-V4` depende do estado atual (quebrado) do buffer** — confirmado em §0 que `_bufferWriter` só é consumido neste arquivo; não há risco de regressão em código que, por acaso, dependesse do resíduo atual (não haveria razão legítima pra isso, e a busca não achou nenhum consumidor além dos dois métodos aqui).
- **Terceira entrega do mesmo fix** — risco de regressão é o mais baixo possível entre todos os itens desta sessão: mesma mudança, já validada duas vezes (0 achados em ambos os code-reviews anteriores), só o fork de destino muda.

## 8. Checklist de implementação

- [x] `PutItemDescriptor`: adicionar `_bufferWriter.Reset()` antes e no bloco `finally`.
- [x] `PutProfile`: adicionar `_bufferWriter.Reset()` antes e no bloco `finally`.
- [x] Confirmar que `GetItemDescriptor`/`GetProfile` permanecem intocados.
- [x] Bump de versão do `Fika.Core` para `2.5.1` (`FikaPlugin.cs` e `.csproj`).
- [x] Compilar Release (`dotnet build -c Release`) e validar 0 erros.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid — AP-01 | N/A | Buffer estático vive pela duração do processo, sem relação com início/fim de raid |
| 2 | Filtro MainPlayer/Fika — AP-02 | N/A | Serialização já roda só em contexto Fika (rede) |
| 3 | Alvos ofuscados/virtuais — AP-03 | N/A | Não é patch sobre Assembly-CSharp |
| 4 | Mudança de estado via API canônica — AP-04 | ✅ | `Reset()` são as mesmas chamadas já existentes, só reposicionadas pro `finally` — nenhuma API nova |
| 5 | Estado entre raids | N/A | Buffer não tem relação com raid, reutilizado durante todo o processo |
| 6 | ConfigEntry — AP-05 | N/A | Nenhuma `ConfigEntry` tocada |
| 7 | Reentry-guard — AP-07 | ✅ | Defesa em profundidade (entrada + saída) resolve o problema de resíduo sequencial |
| 8 | Flags/caches revalidados — AP-08 | N/A | Não há cache de contexto além do próprio buffer |
| 9 | Patch-point reconfirmado no dump — AP-09 | ✅ | Todas as linhas desta spec (`:191-196`, `:280-285`, `NetDataReader.cs:147-153`) foram relidas diretamente no `modded-V4` nesta sessão, não copiadas da versão anterior (ver §0). |
| 10 | Skill EFT como lever — AP-10 | N/A | Não usa skill do EFT |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Não introduz pacote novo; corrige serialização interna já usada por pacotes existentes |

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Spec técnica criada via `/create-technical-spec` — 4 métodos identificados no fork `modded-V2-instavel` |
| 2026-09-26 | Review técnica 01 — achado PA-01-01 (🟡) resolvido: escopo reduzido de 4 pra 2 métodos |
| 2026-09-27 | Spec técnica reendereçada para o fork limpo `modded-V3-instavel`, com estratégia de Defesa em Profundidade e alinhamento de linhas reais |
| 2026-10-14 | Spec técnica reendereçada para o fork ativo `modded-V4` (terceira entrega) — todas as linhas reconferidas diretamente no novo fork (não herdadas da versão anterior); confirmado que o bug ainda existe sem correção e que o escopo de uso do buffer continua restrito a um único arquivo |
