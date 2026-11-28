# 019 — Buffer estático de serialização de perfil não é limpo se a serialização falhar no meio · Review Técnica 01

**Mod:** FIKA
**Spec técnica revisada:** [019-buffer-estatico-nao-limpo-em-excecao-02-spec-tech.md](019-buffer-estatico-nao-limpo-em-excecao-02-spec-tech.md)
**Data:** 2026-09-26

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 1 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| [PA-01-01](#pa-01-01--c--erro-de-lógica--🟡-importante) | C | 🟡 | Lado de leitura (`GetItemDescriptor`/`GetProfile`) não tem o bug — mudança nele é complexidade desnecessária | ✅ Resolvido 2026-09-26 |

## Pontos

### PA-01-01 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-09-26

**Lado de leitura (`GetItemDescriptor`/`GetProfile`) não tem o bug — mudança nele é complexidade desnecessária**

**Problema:** A spec técnica (§1, §2, §5) propõe adicionar limpeza defensiva no lado de leitura "por simetria", citando incerteza sobre o comportamento da LiteNetLib após exceção. Lendo o código real (vendorizado neste fork, `Networking/LiteNetLib/Utils/NetDataReader.cs:147-153`), `SetSource(byte[] source)` reinicializa incondicionalmente `_data`, `_position = 0`, `_offset = 0` e `_dataSize` — uma reinicialização completa, toda chamada, sem depender de nada do estado anterior do reader. Como `_bufferReader.SetSource(...)` já roda **antes** da chamada que pode lançar exceção (`GetEFTItemDescriptor`/`GetEFTProfileDescriptor`), cada leitura já começa 100% limpa, mesmo que a leitura anterior tenha lançado exceção no meio.

**Por que importa:** Adicionar `_bufferReader.Clear()` no `finally` do lado de leitura não corrige bug nenhum (não existe bug ali) — só adiciona código extra sem função real, contrariando a diretriz de não escrever tratamento pra cenário que não acontece.

**Sugestão:** Remover as mudanças propostas em `GetItemDescriptor` e `GetProfile` (§2, §4, §5, §8) — escopo da correção real fica só em `PutItemDescriptor` e `PutProfile` (lado de escrita), onde o bug foi confirmado (`.Reset()` condicional ao sucesso).

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada — spec técnica simplificada, escopo reduzido só ao lado de escrita.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Review técnica 01 criada e achado PA-01-01 resolvido na mesma passada — escopo da correção reduzido, sem bloqueadores pendentes |
