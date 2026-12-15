# 037 — Transferência de Torniquete para Aliado em Grids Dinâmicos dos Bolsos e Alinhamento Coop do Item 036 (Spec Funcional)

> **Mods alvo (100% autocontido no ICM):**
> - **Cliente:** `TRL-ImmersiveCombatMedicine` (`modded-V6`, evolução pós `v1.30.15` → `v1.30.16`)
> - **Servidor SPT 4.0:** `TRLImmersiveCombatMedicine.Server` (`mods/TRL-ImmersiveCombatMedicine/server/TRLImmersiveCombatMedicine.Server`) → pasta `SPT/user/mods/TRL-ImmersiveCombatMedicine/`
> **Base técnica de referência:** `FIKA modded-V4` (v2.10.8) e `Assembly-CSharp` (EFT 0.16.9 / SPT 4.0)
> **Status:** 🟡 Em especificação (`01-spec` → `02-spec-tech` → `03-spec-tech-review-01`)
> **Escopo:** Integração completa do **Item 036** com cura de aliados em coop (e consistência em jogadores locais/bots sem criar atalhos extras no F12).

---

## 1. Problema e Objetivo

No estado atual (`v1.30.15`), o **Item 036** funciona integralmente em auto-cura, porém a interação **médico → aliado** apresenta lacunas importantes:
1. Quando um médico aplica um **torniquete** (`CAT` / `Esmarch`) em um aliado remoto:
   - O torniquete é descartado do inventário do médico, mas o paciente recebe apenas um estado lógico (`FromRemoteAlly = true`, `SourceItem = null`);
   - O paciente **não possui** o item físico no inventário, logo não vê o fundo vermelho de item "Em uso", não consegue vincular a um atalho `4–0`, não pode remover clicando com botão direito / duplo clique no inventário, nem recupera o torniquete para continuar usando caso não houvesse espaço livre em mochila/colete no momento da aplicação;
   - Não deve existir um "botão extra no F12" para remover torniquete nem drop no chão enquanto ainda estiver garroteando o membro do paciente (mesmo com inventário 100% cheio).
2. Quando o médico trata **outras feridas do Item 036** em um aliado (`Cirurgia` em `HeavyBleeding` / bloqueio de membro necrótico / hemostático / medkits), o fluxo de aliado (`MedicalLogic` / `BandAidNetworkHandler` / `BandAidHealCheckPacketV2`) ainda valida apenas `Current <= 0` para cirurgia e não sincroniza a conversão `HeavyBleeding → LightBleeding` nem o bloqueio de necrose na ponta do handshake.

**Objetivo:**
- Criar **4 grids `1x1` dinâmicos e ocultos nos Bolsos (`Pockets`)** exclusivos para torniquetes aplicados por aliado (`tq_ally_1..4`), registrados em memória no módulo servidor próprio do ICM (`TRLImmersiveCombatMedicine.Server`) sem editar arquivos JSON base do SPT, sem acoplar ao `TarkovRedLine.Server` e sem editar `FIKA modded-V4`;
- Transferir o torniquete físico do médico para o primeiro grid `tq_ally_X` livre do paciente com sincronização total no FIKA (Host + Paciente + Observadores) e persistência na extração;
- Exibir esses grids **apenas quando ocupados** (invisíveis e sem espaço no layout quando vazios), com **fundo vermelho meio transparente / vinho**, travados com toda a UX nativa de torniquete do Item 036 (duplo clique remove, botão direito exibe `"Remover torniquete"`, vinculável em `4–0`, piscando no HUD);
- Ao remover o torniquete, tentar mover para mochila/colete/bolso livre do paciente (ou dropar/descartar somente *após* a retirada se não houver espaço), fazendo o grid `tq_ally_X` sumir imediatamente;
- Alinhar a cura de aliado em `Band-Aid` com todas as regras mecânicas do Item 036 (cirurgia em sangramento pesado, bloqueio de necrose no handshake, conversão `Heavy → Light`, hemostáticos/medkits e tratamento de bots locais sem regressões).

---

## 2. Regras Funcionais

### 2.1 Os 4 Grids Dinâmicos nos Bolsos (`tq_ally_1..4`)
1. **Capacidade e filtro:**
   - 4 grids separados de tamanho `1×1` acoplados aos bolsos do PMC (`Standard` e `Unheard/TUE`);
   - Aceitam exclusivamente torniquetes: **CAT** (`60098af40accd37ef2175f27`) e **Esmarch** (`5e831507ea0a7c419c2f9bd9`);
   - Correspondem 1:1 ao limite máximo de 4 membros periféricos (`LeftArm`, `RightArm`, `LeftLeg`, `RightLeg`).
2. **Visibilidade dinâmica, posicionamento e estilo visual:**
   - **Posicionamento no layout:** os grids `tq_ally_1..4` ficam em uma **linha própria logo ABAIXO dos grids originais de bolso (`pocket1..4`)** — nunca ao lado deles (evitando estourar a largura horizontal ou colidir com o slot de Dogtag);
   - **Vazio:** tanto cada `GridView` vazio quanto o container da linha inteira permanecem ocultos (`SetActive(false)`), sem ocupar altura nem espaço visual e sem responder a interação;
   - **Ocupado:** a linha abaixo dos bolsos surge automaticamente exibindo **1 grid por vez** à medida que o paciente recebe torniquetes de aliados, com **fundo vermelho meio transparente (tom vinho)** destacando que é um slot temporário de garrote aplicado.
3. **Bloqueio de entrada manual:**
   - O jogador **não pode arrastar manualmente** itens (nem outros torniquetes) para dentro de `tq_ally_1..4` — esses slots servem exclusivamente para receber torniquetes aplicados por aliados ou liberar um item já presente ali para fora após remoção.
4. **Remoção e esvaziamento automático:**
   - Enquanto o torniquete estiver aplicado no membro, permanece travado em `tq_ally_X` (item com fundo vermelho sólido no `ItemView`), exatamente como na auto-cura:
     - Botão direito → **`Remover torniquete`**;
     - Duplo clique no inventário → inicia remoção animada (`BeginAnimatedRemove`);
     - Se vinculado a `4–0` → funciona normalmente via `SmartTap` (Item 036).
   - Ao concluir a remoção:
     - Destrava o item e **libera automaticamente `tq_ally_X`**:
       1. Tenta mover via rede para um espaço `1×1` livre em **Bolsos normais (`pocket1..4`) → Colete (`TacticalVest`) → Mochila (`Backpack`)**;
       2. Caso todo o inventário esteja lotado no momento da retirada, realiza `ThrowItem` (solta no chão apenas depois que já foi removido do braço/perna, pois agora há espaço livre na mão/mundo e o torniquete não é perdido silenciosamente); se falhar o drop, descarta via rede;
     - Assim que `tq_ally_X` esvazia, o `GridView` volta imediatamente a `SetActive(false)` e desaparece da tela de Bolsos.
   - **Se extrair ainda com torniquete no corpo:** como `tq_ally_1..4` existe no template de servidor do SPT, o perfil extrai sem erro de validação de inventário; fora da raid (Stash/Hideout), qualquer `tq_ally_X` ocupado continua visível e **destravado** para o jogador puxar o torniquete para o Stash (esvaziando e ocultando o slot logo em seguida).

### 2.2 Fluxo Médico → Paciente na Aplicação do Torniquete
1. Médico entra no modo médico e aciona um torniquete (`CAT` ou `Esmarch`) em `4–0`:
   - **Handshake (`BandAidHealCheckPacketV2`):** o paciente valida se possui ao menos um **membro periférico** (`LeftArm`, `RightArm`, `LeftLeg`, `RightLeg`) com `HeavyBleeding` ainda sem torniquete aplicado **e** se há um slot `tq_ally_1..4` disponível;
   - Se só houver sangramento pesado em tronco/cabeça, ou todos os membros periféricos com sangramento já estiverem garroteados, o handshake **recusa antes da animação** (zero perda de tempo e zero perda de item).
2. Ao concluir a animação do médico:
   - Médico descarta seu torniquete (`DiscardItemNetworked`);
   - Paciente recebe o torniquete físico (mesmo `TemplateId` usado pelo médico: `CAT` ou `Esmarch`) no primeiro `tq_ally_1..4` livre, sincronizado via rede para Host + Paciente + Observadores com o mesmo `MongoID`;
   - `TourniquetManager.Apply` vincula aquele `Item` ao membro tratado (`FromRemoteAlly = true`, mas com `SourceItem != null` e `IsItemInUse == true`), disparando ícone piscando no HUD, som de dor, contagem de isquemia e fundo vermelho no inventário;
   - XP de cura de efeito (se aplicável) e `TreatmentReport` são reportados normalmente ao médico.
3. **Paciente Bot Local (Host):**
   - Bots continuam **fora** do sistema de isquemia/garrote contínuo (`player.IsAI` → remove `HeavyBleeding` diretamente no `ActiveHealthController` do bot, conforme diretriz do Item 036).

### 2.3 Alinhamento Completo Item 036 ↔ Cura de Aliado
1. **Cirurgia (`CMS` / `Surv12`) em aliado:**
   - **Necrose bloqueada:** `GetBlackedPart` e `CanUseItem` (local + handshake remoto) ignoram membros necróticos (`TourniquetManager.IsNecrotic`); se o único membro zerado estiver necrótico, o médico recebe recusa no handshake;
   - **Cirurgia em sangramento pesado:** liberada também para membros **não zerados** que tenham `HeavyBleeding` ativo;
   - **Conversão pós-cirurgia:** ao concluir cirurgia em membro de jogador (`!IsAI`) que possuía `HeavyBleeding`, remove `HeavyBleeding`, aplica `LightBleeding` residual e chama `TourniquetManager.MarkWoundTreated` no membro (mantendo a coerência visual de `Heavy` piscando → `Light` piscando até a bandagem).
2. **Hemostáticos (`CALOK-B`) e Medkits (`Salewa`, `IFAK`, `AFAK`, `Grizzly`) em aliado:**
   - Quando removem `HeavyBleeding` em jogador (`!IsAI`), selam definitivamente sem deixar `LightBleeding` e chamam `TourniquetManager.MarkWoundTreated` no membro (se houver torniquete ativo).
3. **Isolamento do Médico (`BandAidHealActive`):**
   - Preserva o isolamento atual nos drivers de auto-cura (`SurgeryImmersionDriver`, `HemostaticImmersionDriver`, `MedkitSemanticVariantDriver`), evitando afetar o estado/membros do médico durante o redirect visual de cura de aliado.

### 2.4 True Bypass (`ConfigRealisticBleedingEnabled == false`)
- Se o toggle mestre do Item 036 estiver desligado no F12:
  - Em raid, os 4 grids `tq_ally_1..4` permanecem **100% invisíveis** (`SetActive(false)`) e bloqueados contra entrada manual;
  - Médico aplicando torniquete em aliado volta ao comportamento legado de `Band-Aid` (remove `HeavyBleeding` diretamente sem transferir para `tq_ally_X` e sem `TourniquetManager`);
  - Cirurgia de aliado volta ao comportamento vanilla (apenas membro zerado `Current <= 0`).

---

## 3. Critérios de Aceite

- [ ] `TRLImmersiveCombatMedicine.Server.dll` (módulo servidor próprio em `SPT/user/mods/TRL-ImmersiveCombatMedicine/`) injeta 4 grids `1x1` (`tq_ally_1..4`) filtrados apenas para `CAT`/`Esmarch` nos templates de Bolsos (`Pockets`) em memória no boot do servidor, sem alterar arquivos base nem `FIKA`.
- [ ] Nos Bolsos da interface do jogador, `tq_ally_1..4` começam invisíveis (`SetActive(false)`, 0 altura extra) e **só aparecem em uma linha dedicada abaixo dos bolsos originais (`pocket1..4`)**, um por vez quando ocupados, com fundo **vermelho meio transparente / vinho**.
- [ ] Não é possível arrastar manualmente qualquer item para dentro de `tq_ally_1..4`.
- [ ] Quando o médico aplica CAT/Esmarch em um aliado humano coop (Host↔Client ou Client↔Client):
  - Recusa no handshake se o sangramento pesado for só em cabeça/tórax/estômago ou se o membro já tiver torniquete;
  - Consome o torniquete do médico;
  - Cria o mesmo torniquete (CAT ou Esmarch) no primeiro `tq_ally_X` livre do paciente com o mesmo `Item.Id` replicado em Host + Paciente + Observadores;
  - Ícone de sangramento pesado pisca no paciente, som de dor toca e item aparece no bolso temporário com fundo vermelho e trava de "Em uso".
- [ ] No paciente, botão direito (`Remover torniquete`), duplo clique ou atalho `4–0` (se bindado) inicia a animação de remoção; ao concluir, o torniquete sai do `tq_ally_X` para bolso/colete/mochila (ou cai no chão se inventário cheio) e o grid `tq_ally_X` desaparece imediatamente.
- [ ] Paciente extraindo com item em `tq_ally_X` não sofre erro de perfil no servidor SPT e consegue puxar o item no Stash entre raids, fazendo o grid desaparecer.
- [ ] Cirurgia em aliado bloqueia membro necrótico, aceita membro com `HeavyBleeding` mesmo não zerado e converte `HeavyBleeding → LightBleeding` + `MarkWoundTreated`.
- [ ] True Bypass desligado restaura 100% do comportamento padrão sem grids visíveis em raid.
