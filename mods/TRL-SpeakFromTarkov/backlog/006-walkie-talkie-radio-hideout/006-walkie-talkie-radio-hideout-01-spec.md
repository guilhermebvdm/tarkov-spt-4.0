# 006 — walkie-talkie-radio-hideout

**Mod:** TRL-SpeakFromTarkov
**Status:** Em progresso (Fase 1 compilada em v1.8.0 — aguardando teste in-raid)
**Criado:** 2026-07-24
**Atualizado:** 2026-12-07

## Visão geral

Mecanismo de comunicação à longa distância via Rádio Tático **R-12 Rugged Field Radio** (Walkie-Talkie) equipável em **Special Slot**, com modelo 3D customizado (4.499 tris LOD0 / 1.199 tris LOD1 / 252 tris Collider), animação nativa na mão esquerda ao segurar o PTT do rádio, efeitos sonoros característicos (Bandpass + saturação leve + estática + *squelch*) e dupla transmissão (rádio 2D + proximidade 3D/bots).

## Divisão em fases

### Fase 1 — Walkie-Talkie In-Raid (v1.8.0 — Implementada, aguardando validação in-raid)
- **Item Customizado (Servidor):** `R-12 Rugged Field Radio` (`TPL: 69a1f0000000000000000012`), clonado de `SpecItem` (1x2), habilitado nos `SpecialSlots`, vendido no **Mechanic LL1** (15.000 RUB), com bundle `trl_walkietalkie/item_r12_walkie_talkie.bundle`.
- **Animação na Mão Esquerda:** ao segurar o PTT do rádio (padrão `CapsLock`, configurável no F12), aciona `SetCompassState(true)` para levantar a mão esquerda sem largar a arma da direita e acopla o R-12 3D na palma esquerda (`WalkieTalkieHandController`).
- **Frequência Fixa + Alcance Global:** Canal `3` (`RadioChannelId = 3`), alcance no mapa inteiro sem culling por distância (arquitetura preparada para múltiplos canais `3..18` e interferências aleatórias na Fase 2).
- **DSP & Squelch:** filtro Bandpass (~380Hz–2.8kHz) + soft clipping + estática leve zero-alloc em `RemoteSpeaker`, e *squelch* procedural de abertura/fechamento em `RadioSquelchPlayer`.
- **Dupla Transmissão & Segurança:** transmite simultaneamente no Canal 3 (2D rádio para aliados vivos com rádio equipado ou espectadores) e Canal 0 (3D proximidade + bots). Reset forçado ao morrer, sair da raid ou desequipar/dropar o rádio.

### Fase 2 — Rádio no Menu (WebSocket + Hideout) & Expansões (Pendente)
- **Transporte no Menu:** endpoint WebSocket binário (`/sft/voice-ws`) no `TRL-SpeakFromTarkov.Server` para comunicação fora de raid sem abrir portas extras.
- **Integração Hideout:** desbloqueio do rádio no Menu condicionado à construção do **Intelligence Center** no Hideout.
- **Expansões In-Raid:** múltiplos canais selecionáveis (`CH 01`–`CH 16`) e interferências aleatórias com tempos aleatórios.

## Critérios de aceite

- [x] Modelo 3D otimizado (LOD0/LOD1/Collider) e AssetBundle LZ4 compilado em Unity 2022.3 Built-in.
- [x] Item `R-12 Rugged Field Radio` registrado no servidor SPT 4.0 com `SpecialSlot` e Mechanic LL1.
- [x] Transmissão de rádio longa distância ativa apenas quando o R-12 está equipado (Special Slot).
- [x] Animação da mão esquerda ao segurar o PTT do rádio + dupla transmissão (2D rádio + 3D proximidade).
- [x] Efeito Bandpass, estática e *squelch* de abertura/fechamento aplicados.
- [ ] Validação in-raid (encaixe visual na mão esquerda em 1ª/3ª pessoa, áudio e sincronização FIKA).
- [ ] Fase 2: WebSocket no Menu + trava do Intelligence Center no Hideout.

## Corner cases

- [ ] Perder ou dropar o Walkie-Talkie durante a transmissão de rádio.
- [ ] Bateria/durabilidade do rádio (se aplicável).

## Referências

- ROADMAP.md §5
