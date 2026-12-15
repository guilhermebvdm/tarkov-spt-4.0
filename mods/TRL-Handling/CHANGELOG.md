# Changelog — TRL-Handling

## 0.5.1 — 2026-12-15

- Revisão técnica do H-004 aplicada: câmera ao mirar corrigida também no ombro esquerdo e perto de parede; interromper um movimento não freia a arma de repente nem a faz engasgar; o bônus de skill de mira fica fora da compressão; a correção da câmera não apaga o que outros mods escrevem na arma.

## 0.5.0 — 2026-12-15

- Transição por curvas (item H-004): cada canal da arma tem a própria curva para entrar e sair de cada postura. Trocar de ideia no meio do movimento parte da velocidade visível, sem parada seca.
- Entrar na mira a partir de uma postura acompanha a velocidade de mira da arma (0,12 a 0,45 s), e a câmera vai direto à mira, sem mergulhar.
- `ADS Speed Compression (%)` (seção `4. Aiming`, padrão 0): aproxima a velocidade de mira de armas leves e pesadas, só no próprio personagem.
- Régua de transição no log com `Debug Log H-004 (Transition Curves)`.
- Parte de servidor: 42 curvas e 5 valores novos no `config/values.json`; saem os 5 valores `pose.*.seconds`. Cliente e servidor precisam ser da mesma versão.

## 0.4.1 — 2026-12-14

- Revisão técnica do H-003 aplicada: a postura de arma compacta com coronha dobrada ou ausente fica sempre no mesmo lugar; dobrar a coronha em postura ajusta a pose; a postura sai durante o tiro às cegas.

## 0.4.0 — 2026-12-14

- Motor de pose (item H-003): as Stances 1 a 3 movem a arma do jogador local. Pose do servidor em seis canais nos eixos da câmera, somada à pose do jogo, com ponto de giro por postura (coronha, mão direita ou cano) e desvio por cotovelo. Transição simples e provisória até as curvas do H-004.
- Posição da câmera em primeira pessoa (`Enable Camera Position`, seção `3. Camera`) e `Straighten Weapon On Canted Sights`.
- Parte de servidor: 47 valores novos de pose e câmera no `config/values.json`; cliente e servidor precisam ser da mesma versão.

## 0.3.1 — 2026-12-14

- Revisão técnica do H-002 aplicada: patch da velocidade pela roda ligado desde o carregamento; desligar recurso à prova de falha por patch; `HandlingApi.ApiVersion` lida da DLL instalada; escada resolvida sem varrer assemblies e lida ao ligar; limite de log por item e contexto.

## 0.3.0 — 2026-12-14

- Dono da postura (item H-002): postura da arma do jogador local (Stance 0 a 3) num lugar só, com teclas dedicadas, tecla de ciclo e Alt + roda (Linear ou Cycle); travas por evento ao deitar, apoiar, abrir o bipé, usar arma fixa e (com o Climbable Ladders) subir escada; Low Ready no início da raid; bloqueio do apoio ativo nas Stances 1 a 3; ponto público `HandlingApi` (postura e evento de troca). A arma ainda não se move: a pose entra no H-003.
- Parte de servidor sobe junto para 0.3.0, sem mudança de código.

## 0.2.0 — 2026-12-14

- Parte de servidor própria (item H-034): `TRL-Handling.Server` guarda o documento de valores (`config/values.json`) e o envia na rota `/trl/handling/values`. O cliente pede uma vez por execução, em segundo plano, e as mecânicas só ligam com os valores recebidos; sem resposta, ficam desligadas e o jogo segue normal.
- Log por item: toda linha começa com `[TRL-Handling][H-NNN]`; chaves `Debug Log (All)`, `Debug Log H-001 (Base)` e `Debug Log H-034 (Server Values)` no F12 (seção `9. Debug`, avançada).

## 0.1.0 — 2026-12-14

- Base do mod (item H-001): identidade TRL (`com.trl.handling`), sessão de raid e de hideout, recursos ligados só dentro da sessão, chave geral `Enable Mod (Global)` e cronômetro de custo (`Cost Overlay`).
- Nenhuma mecânica de arma ainda.
