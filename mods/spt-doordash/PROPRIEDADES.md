# Propriedades F12 — spt-doordash

- **Plugin:** `doordash` (`com.tarkin.doordash`)
- **Versão:** `1.1.1`
- **Fonte:** [original/Plugin.cs](original/Plugin.cs)

> **Nota:** Itens marcados com **(Avançado)** possuem `IsAdvanced = true` em `ConfigurationManagerAttributes` e só aparecem quando a opção **"Advanced settings"** está ligada no menu F12 (BepInEx ConfigurationManager). Todas as descrições (`ConfigDescription`) no upstream vêm vazias (`""`).

---

## Geral (seção `""`)

| Nome (EN) | Tradução (pt-BR) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `Enabled` | Ativado | `bool` | `true` | — | Não | *(vazio no upstream)* |

## `Logic` *(todas Avançado)*

| Nome (EN) | Tradução (pt-BR) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `Breach Locked` | Arrombar portas trancadas | `bool` | `false` | — | **(Avançado)** | *(vazio no upstream)* |

## `Sprint Ram` *(todas Avançado)*

| Nome (EN) | Tradução (pt-BR) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `Velocity Threshold` | Limiar de velocidade (ao quadrado) | `float` | `20` | — | **(Avançado)** | *(vazio no upstream)* |
| `Ray Distance` | Distância do raycast | `float` | `0.7` | — | **(Avançado)** | *(vazio no upstream)* |

## `Physical Door` *(todas Avançado)*

| Nome (EN) | Tradução (pt-BR) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `Chance To Dislodge On Breach` | Chance de arrancar a porta ao arrombar | `float` | `0.01` | — | **(Avançado)** | *(vazio no upstream)* |
| `Dislodge Force` | Força de arremesso da porta | `float` | `10` | — | **(Avançado)** | *(vazio no upstream)* |

## `Player Effect` *(todas Avançado)*

| Nome (EN) | Tradução (pt-BR) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `Health Damage` | Dano base na vida | `float` | `10` | — | **(Avançado)** | *(vazio no upstream)* |
| `LockedBreachDamageMultiplier` | Multiplicador de dano em porta trancada | `float` | `2` | — | **(Avançado)** | *(vazio no upstream)* |
| `Contusion Time` | Duração da concussão | `float` | `0.5` | — | **(Avançado)** | *(vazio no upstream)* |
| `Contusion Strength` | Intensidade da concussão | `float` | `0.5` | — | **(Avançado)** | *(vazio no upstream)* |
| `Recoil Hands` | Recuo das mãos | `float` | `2` | — | **(Avançado)** | *(vazio no upstream)* |
| `Recoil Camera` | Recuo da câmera | `float` | `4` | — | **(Avançado)** | *(vazio no upstream)* |
| `Burn Stamina` | Consumir stamina | `bool` | `true` | — | **(Avançado)** | *(vazio no upstream)* |
| `BodyPartToHurt` | Parte do corpo machucada | `EBodyPart` | `LeftArm` | Enum `EBodyPart` | **(Avançado)** | *(vazio no upstream)* |
