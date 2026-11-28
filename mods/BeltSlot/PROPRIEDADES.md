# BeltSlot — Propriedades (F12 / BepInEx ConfigurationManager)

> **Plugin:** `BeltSlot` — BeltSlot v1.0.1<br>
> **Fonte:** [original/Helpers/Settings.cs](original/Helpers/Settings.cs)<br>

Nenhuma propriedade usa `ConfigurationManagerAttributes` (`Order`/`IsAdvanced`) — todas aparecem com "Advanced settings" desligado, na ordenação padrão do ConfigurationManager.

## A. Belt Location

| Propriedade | Tradução (pt-BR) | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| Belt slot location | Localização do slot do cinto | `enum` (`BeltSlotLocationOption`) | `BelowPockets` | `AbovePockets`, `BelowPockets` | Ajusta a localização do slot do cinto, requer reinício. |
