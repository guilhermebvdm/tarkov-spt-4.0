# Changelog — TRL-Handling

## 0.2.0 — 2026-12-14

- Parte de servidor própria (item H-034): `TRL-Handling.Server` guarda o documento de valores (`config/values.json`) e o envia na rota `/trl/handling/values`. O cliente pede uma vez por execução, em segundo plano, e as mecânicas só ligam com os valores recebidos; sem resposta, ficam desligadas e o jogo segue normal.
- Log por item: toda linha começa com `[TRL-Handling][H-NNN]`; chaves `Debug Log (All)`, `Debug Log H-001 (Base)` e `Debug Log H-034 (Server Values)` no F12 (seção `9. Debug`, avançada).

## 0.1.0 — 2026-12-14

- Base do mod (item H-001): identidade TRL (`com.trl.handling`), sessão de raid e de hideout, recursos ligados só dentro da sessão, chave geral `Enable Mod (Global)` e cronômetro de custo (`Cost Overlay`).
- Nenhuma mecânica de arma ainda.
