# Spec Funcional — Item 043: Trava Definitiva de Animação de Seringa + Correção 3ª Pessoa FIKA da Bolsa de Sangue

- **Mod:** `TRL-ImmersiveCombatMedicine` (Client `modded-V6` + compatível com FIKA `modded-V4` / Headless)
- **Status:** Em revisão pré-implementação

---

## 1. Problemas Investigados
1. **Sorteio de animação de bandagem na Bolsa de Sangue (herdada da Salewa):**
   Mesmo com patches anteriores, a Bolsa de Sangue ainda podia puxar animação de bandagem (`AnimationVariant = 0`) em vez de injetar a seringa no braço (`AnimationVariant = 1`), tanto em modo contínuo (1ª pessoa) quanto em 3ª pessoa COOP (onde o próprio FIKA re-sorteava `Random.Range(0, VariantsNumber)` ignorando o pacote!).
2. **Jogador B vendo o 3D da Salewa na mão do Jogador A em 3ª pessoa COOP:**
   Jogador A via corretamente a Bolsa de Sangue em 1ª pessoa, mas Jogador B observando o Jogador A em 3ª pessoa ainda via o modelo 3D da Salewa na mão dele.

---

## 2. Causas Raiz Confirmadas no Código Real (`Assembly-CSharp` + `Fika.Core`)

### Ponto 1 — Todos os 5 pontos exatos de sorteio/alternância de animação:
1. `EFT.InventoryLogic.Item.GetRandomAnimationVariant()` *(chamado em `Player.cs:7248`)* — sorteio inicial em 1ª pessoa (`Random.Range(0, VariantsNumber)`).
2. `Player.MedsController.smethod_10(Player.MedsController)` *(`Player.cs:23609`)* — incrementa `_animationVariant` e aplica `Mathf.Repeat(..., length)` no modo contínuo (alterna `1 → 0`).
3. `Player.MedsController.Class1172.method_6()` *(`Player.cs:23773`)* — incrementa `int_0` e aplica `Mathf.Repeat(..., length)` ao avançar para o próximo membro.
4. `CoopObservedMedsController.ObservedMedsOperation.ObservedStart` *(`CoopObservedMedsController.cs:133`)* — **o FIKA ignora `AnimationVariant` do pacote** e sorteia `UnityEngine.Random.Range(0, component.VariantsNumber)` em 3ª pessoa!
5. `CoopObservedMedsController.ObservedMedsOperation.HealthController_EffectRemovedEvent` *(`CoopObservedMedsController.cs:158–163`)* — incrementa `this.animation` e alterna `1 → 0` em 3ª pessoa no FIKA!

### Ponto 2 — Por que o Jogador B via o 3D da Salewa em 3ª pessoa:
- **Não falta pacote de rede:** em `ObservedCoopPlayer.cs:1338 → 1492`, o FIKA **já envia o `ItemId` real da Bolsa de Sangue (`67b100d00000000000000001`)** dentro do `ProceedPacket` e instancia `CoopObservedMedsController` com o `Item` correto.
- **Bug real:** o prefab 3ª pessoa possui múltiplos renderers/LODs (`LODGroup` + `LOD0/LOD1/LOD2` + `bint`), e o código anterior (`v1.30.38`) salvava **apenas um único `Renderer SalewaRenderer`** (o último do loop) no `BloodBagLiveAnchorUpdater`, deixando os outros LODs da Salewa serem reabilitados a cada frame pelo `LODGroup` / `PlayerBody.UpdatePlayerRenders` na visão do Jogador B!

---

## 3. Requisitos Funcionais

### RF-01 — Trava 100% na Animação de Seringa (`AnimationVariant = 1`)
- Em **1ª pessoa** (uso simples e modo contínuo) e em **3ª pessoa COOP (FIKA)**, a Bolsa de Sangue **nunca** sorteia nem alterna para `0` (bandagem) — trava sempre na variante `1` (injetar seringa no braço).
- A trava se aplica **exclusivamente** à Bolsa de Sangue (`67b100d00000000000000001`), mantendo Salewa vanilla e demais medkits intactos (ex.: bots).

### RF-02 — Substituição Visual 3D Completa em 3ª Pessoa (Jogador B vê Bolsa de Sangue)
- Ao observar outro jogador usando Bolsa de Sangue no FIKA, **todos** os renderers do estojo/bandagem (todos os LODs) e seus `LODGroup` são ocultados e mantidos ocultos em `LateUpdate()`, exibindo exclusivamente o modelo 3D da Bolsa de Sangue (`trl_icm/blood_bag.bundle`) + seringa.
- Pooling seguro: se o mesmo prefab for reutilizado depois por uma Salewa/AI-2 vanilla (ex.: bot), todos os renderers e `LODGroup` originais são restaurados.
- Log diagnóstico único confirmando que o patch de 3ª pessoa (`CoopObservedMedsController.Spawn`) foi aplicado com sucesso e listando os renderers ocultados em 3ª pessoa.

### RF-03 — Compatibilidade FIKA Headless
- No FIKA Headless (`isBatchMode || GraphicsDeviceType.Null`), o acoplamento visual 3D continua sendo pulado, mantendo física de drop intacta.

---

## 4. Critérios de Aceite
1. Jogador A usa Bolsa de Sangue (1 membro ou 4 membros em modo contínuo) → **100%** das vezes executa apenas animação de seringa, nunca bandagem.
2. Jogador B observa Jogador A usando Bolsa de Sangue em COOP → vê **apenas** a Bolsa de Sangue 3D + animação de seringa (zero Salewa 3D, zero bandagem).
3. Jogador A observa Jogador B usando Bolsa de Sangue em COOP → mesmo resultado simétrico.
4. Bots usando Salewa/AI-2 vanilla continuam exibindo o modelo original normalmente (pooling preservado).
