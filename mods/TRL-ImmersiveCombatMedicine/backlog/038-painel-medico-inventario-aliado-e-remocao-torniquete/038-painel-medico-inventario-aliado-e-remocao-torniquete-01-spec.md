# 038 — Painel Médico do Aliado Integrado ao Inventário (Coluna Direita + ECG + Remoção de Torniquete por Clique Direito) (Spec Funcional)

> **Mod:** `TRL-ImmersiveCombatMedicine` (ICM — cliente `modded-V6`, pós `v1.30.16`)
> **Referência de estudo:** `mods/healthyinventory/original/` *(SPT 4.1 — usado apenas como referência conceitual da coluna direita `Stash Panel`; implementação 100% nativa para **SPT 4.0**)*
> **Status:** 🟡 Em especificação (`01-spec` → `02-spec-tech` → `03-spec-tech-review-01`)
> **Dependência:** Complementa o [Item 037](../037-torniquete-aliado-slots-pockets-e-sync/037-torniquete-aliado-slots-pockets-e-sync-01-spec.md) sem exigir alterações no módulo servidor `TRLImmersiveCombatMedicine.Server.dll`.

---

## 1. Problema e Objetivo

Hoje, ao examinar um aliado (`F` → `Examinar (Médico)`), o `BandAidUI` abre como uma sobreposição flutuante sobre a visão em 1ª pessoa **sem liberar o cursor do mouse**:
- O médico não consegue clicar nos membros do aliado nem interagir visualmente com os efeitos ativos;
- Quando o médico aplica um torniquete no aliado (Item 037), o médico não consegue **remover** aquele torniquete diretamente de dentro do HUD médico — precisando depender do paciente (o que é problemático inclusive quando o paciente está desmaiado ou sob fogo);
- Itens médicos que não estão bindados em `4–0` (ex.: guardados na mochila/colete) exigem sair do modo médico ou bindar antes.

**Objetivo:**
Ao iniciar o exame médico de um aliado (`Examinar (Médico)`), abrir a tela nativa de **Inventário (`InventoryScreen`) do médico** com o **cursor do mouse livre**, preenchendo a **coluna vazia da direita (`Stash Panel`)** com o **Painel Médico do Aliado**:
1. **Monitor ECG ao vivo** no topo (onda cardíaca, BPM, nome e estado vital/desmaio do aliado);
2. **Saúde completa do aliado** (boneco anatômico com 7 membros, barras de HP, cores, sangramentos, fraturas e **ícone de torniquete** nos braços/pernas garroteados);
3. **Clique direito no ícone de torniquete do membro** (ou no card do membro garroteado) abre um **menu de contexto compacto (`Remover torniquete`)** que solicita ao cliente do paciente a remoção segura e sincronizada no FIKA;
4. **Aplicação de itens médicos direto do inventário do médico** (arrastar/soltar no painel do aliado ou botão direito no item médico → aplicar, fechando o inventário automaticamente para rodar a animação de cura — mantendo também compatibilidade com o modo clássico via opção no F12).

---

## 2. Regras Funcionais

### 2.1 Abertura e Fechamento do Painel no Inventário
1. **Abertura:** ao acionar `Examinar (Médico)` em um aliado vivo dentro da distância configurada:
   - Ativa o Modo Médico apontando para o paciente;
   - Solicita snapshot atualizado de efeitos e torniquetes ativos do paciente (`AllyMedicalSnapshotRequestPacketV1` → `AllyMedicalSnapshotPacketV1`);
   - Abre o **`InventoryScreen` nativo do médico** na aba `Gear` (equipamento + bolsos/colete/mochila no centro + **Painel Médico do Aliado na coluna direita `Stash Panel`**).
2. **Fechamento limpo:**
   - Apertar `Tab` ou `Esc`, clicar em `Back`, afastar-se além da distância máxima (`MedicInteractDistance + 1m`), ou se médico/paciente morrer:
   - Fecha o painel do aliado, restaura o `Stash Panel` 100% ao estado vanilla e desativa o Modo Médico (`DeactivateMedicMode`).
3. **Sem conflito com loot/Stash:**
   - Ao abrir inventário normalmente fora do Modo Médico (ou ao abrir uma caixa/corpo, onde `lootItem != null`, ou no Stash fora da raid), a coluna direita funciona **100% vanilla**.

### 2.2 Conteúdo da Coluna Direita (Painel Médico do Aliado)
1. **Cabeçalho + Monitor ECG:**
   - Nome do aliado + status (`ESTÁVEL` / `FERIDO` / `CRÍTICO` / `DESMAIADO` / `HEMORRAGIA`);
   - Monitor ECG animado em tempo real (reaproveitando o gerador de onda cardíaca e BPM já validado no `BandAidUI`).
2. **Corpo Anatômico do Aliado (7 membros):**
   - `Cabeça`, `Tórax`, `Estômago`, `Braço Esq.`, `Braço Dir.`, `Perna Esq.`, `Perna Dir.`;
   - Barra de HP (`Atual / Máximo`), cor por gravidade (verde/amarelo/laranja/vermelho/preto) e indicação visual de membro **necrótico** (bloqueado para cirurgia);
   - Ícones de efeitos ativos no membro: `HeavyBleeding` (piscando quando contido por torniquete!), `LightBleeding`, `Fracture`, `Pain`, `Contusion`, `Tremor` e **`Torniquete` (`ico_tourniquet`)**.

### 2.3 Remoção de Torniquete pelo Médico (Clique Direito no Ícone)
1. **Gatilho visual:** qualquer braço ou perna do aliado que possua torniquete ativo exibe o **ícone de torniquete (`ico_tourniquet`)** destacado (com tooltip indicando tempo/estado, ex.: `Torniquete ativo — Clique direito para remover`).
2. **Menu de contexto (`Clique Direito`):**
   - Clicar com o **botão direito** sobre o ícone de torniquete (ou sobre o card do membro com torniquete) abre um **menuzinho compacto** junto ao cursor contendo a opção:
     - **`Remover torniquete`** (localizado EN/PT via `MedicLocale`);
   - Clicar fora do menu ou pressionar `Esc` fecha o menuzinho sem fechar o inventário.
3. **Execução segura em rede (FIKA):**
   - Ao clicar em **`Remover torniquete`**, o cliente do médico envia `AllyTourniquetRemoveRequestPacketV1(DoctorProfileId, PatientProfileId, BodyPart)`;
   - O **cliente do paciente** recebe o pedido, valida se ainda há torniquete ativo naquele membro e executa `TourniquetManager.Remove(patient, bodyPart)` + `TourniquetAllyPocketHelper.EvacuateAfterRemoval(patient, item)` no próprio `InventoryController` (zero risco de desync no FIKA);
   - Funciona mesmo se o paciente estiver **desmaiado (`Fainted`)** ou aplicando outra ação;
   - Após remover, o paciente envia um novo snapshot (`AllyMedicalSnapshotPacketV1`) e o ícone de torniquete some imediatamente do painel do médico (com toast de confirmação para ambos).

### 2.4 Aplicação de Itens Médicos pelo Inventário do Médico
- Com o inventário aberto no Modo Médico:
  - **Drag-and-drop:** arrastar qualquer item médico válido do inventário do médico (bolsos, colete, mochila, container seguro) e soltar sobre o **Painel Médico do Aliado** (ou sobre um membro específico) fecha o inventário e dispara o fluxo normal de cura de aliado (`BandAidController` → handshake → animação);
  - **Clique direito em item médico no inventário do médico:** adiciona opção **`Aplicar no aliado`** (ou reaproveita fluxo sem conflitar com auto-cura) que fecha o inventário e inicia o tratamento;
  - **Config F12 (`Modo do Painel Médico de Aliado`):** permite escolher entre **`Integrado ao Inventário` (padrão)** e **`HUD Flutuante Clássico`** (mantendo 100% retrocompatibilidade).

---

## 3. Critérios de Aceite

- [ ] Ao acionar `Examinar (Médico)` em um aliado, abre o `InventoryScreen` do médico com cursor livre e a coluna direita (`Stash Panel`) exibindo **ECG + saúde dos 7 membros do aliado**.
- [ ] Ao abrir o inventário normalmente (sem examinar aliado), ao lootear caixas/corpos ou no Stash fora da raid, o inventário permanece **100% vanilla**.
- [ ] Efeitos reais do aliado remoto (`HeavyBleeding`, `LightBleeding`, `Fracture`, `Torniquete ativo`, `Necrose`) aparecem no painel via snapshot sincronizado em rede.
- [ ] Membros do aliado com torniquete ativo exibem o ícone `ico_tourniquet`; **clique direito** no ícone abre o menuzinho **`Remover torniquete`**.
- [ ] Clicar em **`Remover torniquete`** remove o torniquete no paciente (evacuando `tq_ally_X` para bolsa/mochila do paciente sem erro no FIKA) e remove o ícone do painel do médico em tempo real — funcionando inclusive em aliado desmaiado.
- [ ] Arrastar um item médico do inventário do médico para o painel do aliado fecha o inventário e inicia a cura/animação normal do `BandAidController`.
- [ ] Fechar o inventário (`Tab`/`Esc`) ou se afastar do aliado encerra o Modo Médico e restaura o `Stash Panel` sem vazamentos.
- [ ] Opção no F12 permite alternar entre Painel Integrado ao Inventário e HUD Flutuante Clássico.
