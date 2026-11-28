# Propriedades de Configuração — TRL-VolumetricSmoke

- **Plugin:** `com.trl.volumetricsmoke` (TRL-VolumetricSmoke v1.0.0)
- **Arquivo de Origem:** [original/TRLVolumetricSmokePlugin.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-VolumetricSmoke/original/TRLVolumetricSmokePlugin.cs)

> As opções abaixo ficam disponíveis no menu de configuração in-game do BepInEx (tecla **F12**).

---

### 01. Graphics

| Propriedade | Tradução pt-BR | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `Enable Volumetric Smoke` | Ativar Fumaça Volumétrica | `bool` | `true` | - | Ativa a renderização volumétrica estilo CS2 com reação a tiros. Desative se estiver em uma GPU de entrada (ex: GTX 1050 Ti). |

---

### 02. Physics & Wind

| Propriedade | Tradução pt-BR | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `Enable Wind Physics` | Ativar Física de Vento | `bool` | `true` | - | Desloca a fumaça e a área de oclusão de acordo com o vetor de vento da cena. |

---

### 03. Timing

| Propriedade | Tradução pt-BR | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `Smoke Growth Duration` | Duração do Crescimento da Fumaça | `float` | `6.0` | `1.0` a `15.0` | Tempo em segundos para a fumaça atingir seu volume total (evita expansão abrupta instantânea). |
