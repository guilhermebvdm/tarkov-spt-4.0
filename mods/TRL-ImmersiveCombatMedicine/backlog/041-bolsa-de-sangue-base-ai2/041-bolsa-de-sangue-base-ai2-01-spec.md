# Spec Funcional — Item 041: Migração da Base da Bolsa de Sangue para AI-2

- **Mod:** `TRL-ImmersiveCombatMedicine` (Client `modded-V6` + Server SPT 4.0)
- **Versão alvo:** `v1.30.40`
- **Status:** Em revisão pré-implementação

---

## 1. Problema
A Bolsa de Sangue (`67b100d00000000000000001`) foi originalmente clonada a partir da **Salewa** (`544fb45d4bdc2dee738b4568`). Como o Animator Controller do `UsePrefab` da Salewa possui duas variantes internas (`0 = bandagem`, `1 = seringa`) e transições nativas em modo contínuo que retornam para a variante `0`, mesmo com múltiplos patches forçando `AnimationVariant = 1`, o personagem ainda ocasionalmente puxa uma bandagem durante o uso da Bolsa de Sangue.

## 2. Solução Proposta
Trocar o template-base clonado no servidor de **Salewa (`544fb45d4bdc2dee738b4568`)** para **AI-2 (`5755356824597772cb798962`)**, preservando integralmente o mesmo Template ID (`67b100d00000000000000001`), dimensões (`1x2`), tempo de uso (`3s`), peso (`0.8 kg`), capacidade (`400 HP`), taxa de cura (`85 HP/uso`), exclusividade de HP (`EffectsDamage = {}`) e visual 3D (`trl_icm/blood_bag.bundle`).

Como o `UsePrefab` do **AI-2** possui **exclusivamente animação de injetável/seringa** (sem estado de bandagem nem malha de bandagem no Animator), torna-se tecnicamente impossível puxar bandagem em qualquer situação (uso simples, cura contínua em múltiplos membros, 1ª pessoa ou 3ª pessoa COOP no FIKA).

---

## 3. Requisitos Funcionais

### RF-01 — Zero Impacto em Perfis, Inventário e Economia
- O Template ID permanece exatamente `67b100d00000000000000001`.
- Dimensões externas permanecem **`1x2`** (`Width = 1, Height = 2`), mantendo encaixe em todas as bolsas médicas compartimentadas (IFAK, AFAK, CAR, Salewa, Grizzly) e ofertas pré-equipadas da Therapist.
- Preço (₽24.000), Therapist LL1, craft na Medstation Lv1, liberação no Flea Market e exclusividade para HP permanecem inalterados.

### RF-02 — Animação 100% Injetável (Simples, Contínuo e COOP)
- Ao usar a Bolsa de Sangue em si mesmo (1ª pessoa) ou ser observado por aliados (3ª pessoa FIKA), o personagem executa apenas a animação de injetável do AI-2 — nunca puxando bandagem.
- Em cura contínua (múltiplos membros seguidos), todas as repetições mantêm apenas a animação de injetável.

### RF-03 — Visual 3D da Bolsa de Sangue na Mão e Pooling Seguro
- Na mão do jogador (1ª e 3ª pessoa), o estojo laranja do AI-2 é ocultado e substituído pelo modelo 3D `trl_icm/blood_bag.bundle`, mantendo a seringa do AI-2 visível.
- Quando o jogador usa um **AI-2 vanilla** depois (ou antes) de usar a Bolsa de Sangue, o pooling restaura automaticamente todas as malhas do estojo do AI-2 e oculta o modelo da Bolsa de Sangue.
- Sliders de ajuste fino no **F12** (`PosX/Y/Z`, `RotX/Y/Z`, `Scale`) continuam funcionais para calibração em 1ª pessoa.

### RF-04 — Física de Drop e Compatibilidade FIKA Headless
- A física de drop no chão (`TRL_BloodBag_PhysCollider` em `LayerMaskClass.LootLayer`) permanece inalterada e funcional para Host, convidados e FIKA Headless.
- No FIKA Headless (`isBatchMode || GraphicsDeviceType.Null`), o acoplamento visual 3D continua sendo pulado com segurança.

---

## 4. Critérios de Aceite
1. Usar Bolsa de Sangue em 1 membro → apenas animação de injetável, zero bandagem, modelo 3D da Bolsa de Sangue visível na mão.
2. Usar Bolsa de Sangue em modo contínuo (3+ membros feridos) → nenhuma repetição puxa bandagem.
3. Usar um AI-2 vanilla logo após a Bolsa de Sangue → estojo laranja do AI-2 aparece normalmente (sem bolsa de sangue grudada).
4. Em COOP (FIKA), convidado vê Host e Host vê convidado usando Bolsa de Sangue com animação de injetável e modelo 3D ancorado na mão (sem flutuar).
5. Bolsa de Sangue continua `1x2` no stash, cabe nos slots `1x2`/`2x1` das 5 bolsas médicas e não quebra perfis existentes.
6. Drop no chão por Host ou convidado continua sólido (sem cair no limbo).
