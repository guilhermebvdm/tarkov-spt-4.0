# 001 — Piscada preta luneta FSR

**Mod:** SPT-Dynamic-External-Resolution
**Status:** Backlog
**Criado:** 2026-11-12

## Visão geral

Ao entrar ou sair da mira com luneta (imagem dentro da luneta, "PiP") com FSR ligado e o recurso de resolução externa do mod ativo, a tela inteira **pisca preta por um instante**. Dá uma sensação estranha e quebra a imersão. Este item investiga a causa e define como eliminar ou esconder a piscada, aproveitando o que o mod TRL-ImmersiveCombatMedicine descobriu sobre como o FSR/DLSS funciona na câmera do jogo (ver a nota técnica `001-piscada-preta-luneta-fsr-00-notas-icm-fsr.md` nesta pasta).

## Comportamento atual

- O mod troca o modo de escala do upscaler (FSR 2, FSR 3, DLSS) ou o fator de supersampling quando o jogador entra na mira com luneta, para reduzir a resolução da imagem externa (a de fora da luneta). Ao sair da luneta, devolve o modo original.
- Relato do usuário: com FSR ligado e o mod ativo, **a tela pisca preta ao acionar a luneta**. A piscada incomoda; o ganho de desempenho é desejado, a piscada não.
- Causa ainda **não confirmada**. A hipótese principal é que a troca do modo do upscaler em plena raid recria os buffers de imagem da câmera e alguns quadros saem pretos ou sem imagem (ver as notas).

## Comportamento desejado

- Entrar e sair da luneta com FSR (e DLSS) ligado **não mostra tela preta nem congelamento**, com o mesmo ganho de desempenho de hoje (ou o mais próximo possível).
- Se a piscada não puder ser removida na origem, ela deve ser **disfarçada** (por exemplo, segurando a última imagem válida durante a troca), de modo a não ser percebida como piscada preta.
- Sem upscaler (supersampling comum), o comportamento atual se mantém.

## Critérios de aceite

- [ ] Com FSR 2 ligado e o mod ativo, entrar e sair da luneta 20 vezes seguidas não produz nenhum quadro preto visível (conferido por gravação de tela quadro a quadro).
- [ ] O mesmo vale para FSR 3 e para DLSS.
- [ ] Nenhuma troca de modo produz imagem congelada, ampliada ou deslocada (zoom para um canto, retângulo menor que a tela) em nenhum momento da transição.
- [ ] O ganho de desempenho da resolução externa reduzida dentro da luneta continua presente (taxa de quadros dentro da luneta igual ou melhor que a de hoje).
- [ ] O log do mod registra, a cada troca, o modo de origem, o modo de destino e quanto tempo a troca levou, para diagnosticar casos restantes.
- [ ] **Fika/multiplayer:** N/A: a mudança é só de renderização local; nada é enviado pela rede nem afeta outros jogadores.
- [ ] **Estado entre raids:** ao terminar a raid (extração, morte, MIA, troca de mapa) com a luneta em uso, o modo do upscaler volta ao configurado pelo jogador no menu do jogo, e a raid seguinte começa com ele correto, sem resíduo da troca.

## Corner cases

- [ ] Alternar mira (entrar e sair da luneta) em sequência rápida, várias vezes por segundo.
- [ ] Trocar de arma ou de luneta durante a mira.
- [ ] Mira com óptica de variável (zoom) e mira com miras não ópticas (red dot, ferro): a troca só deve ocorrer na óptica.
- [ ] Jogador com concussão, desmaio ou outro efeito de tela ativo no momento da troca (por exemplo, os efeitos do mod TRL-ImmersiveCombatMedicine).
- [ ] Mudança do modo de upscaler pelo próprio jogador no menu durante a raid.
- [ ] Jogador sem suporte a DLSS (mod deve cair para FSR ou supersampling sem erro).
- [ ] Alt-Tab / perda de foco durante a troca.

## Fora de escopo

- [ ] A definir

## Referências

- Nota técnica deste item: [001-piscada-preta-luneta-fsr-00-notas-icm-fsr.md](001-piscada-preta-luneta-fsr-00-notas-icm-fsr.md)
- Código atual do mod: `mods/SPT-Dynamic-External-Resolution/modded/DynamicExternalResolutionPatches.cs`

## Histórico

| Data | Evento |
|---|---|
| 2026-11-12 | Item criado via `/add-backlog-item` |
