# 002 — diagnostico-maos-vazias-carregador

**Mod:** LoadAmmoAnim (escopo cruzado: também altera `SPT-ContinuousLoadAmmo`)
**Status:** Backlog
**Criado:** 2026-10-24

## Visão geral

Às vezes, depois de encher um carregador fora do inventário, o jogador fica com as mãos vazias e não consegue puxar a arma; só o reset do HandsAreNotBusy (tecla END) resolve. Esse reset limpa todas as causas possíveis de uma vez, então o fato de funcionar não diz **qual** trava ficou presa. Este item é **somente diagnóstico**: adicionar log rastreável nos dois mods envolvidos para que, ao reproduzir o bug, o log mostre qual condição estava presa. A correção vem em item seguinte.

## Comportamento atual

- Ao terminar (ou cancelar/interromper) o enchimento de um carregador, os dois mods devolvem a arma ao jogador: o LoadAmmoAnim ao fim da animação de guardar; o ContinuousLoadAmmo ao encerrar a sessão de carga.
- Nenhum dos dois registra em log o estado das mãos do jogador nesse momento, nem o resultado do pedido de reequipar a arma.
- O LoadAmmoAnim bloqueia em silêncio o pedido de "esvaziar as mãos" do ContinuousLoadAmmo enquanto a sua sessão de carga está ativa; se essa sessão ficar presa depois do fim, qualquer pedido futuro de esvaziar as mãos (inclusive de outros mods ou do BTR/escada) seria engolido sem aviso.
- O log nativo do jogo só registra a recusa final ("error null take to hands"), sem dizer qual condição causou a recusa.
- Quando o bug ocorre, não há como saber se a causa é: zona de buffer ligada, troca de arma pendente no inventário, mão esquerda "em ação", processo de mãos agendado e preso, arma salva ausente ou sessão de mod presa.

## Comportamento desejado

Nenhuma mudança de comportamento de jogo. Apenas log, com a etiqueta `[Hands-Diag:LoadAmmo]`, **só para o jogador local**, **nada por frame**:

0. **Origem e ações** — cada linha informa `origem=LoadAmmoAnim` ou `origem=ContinuousLoadAmmo` (os dois mods podem devolver a arma na mesma ação; cada um loga o que viu). `acao=encher` = carregador chegou ao cheio; `acao=cancelar` = o jogador (ou o ContinuousLoadAmmo) encerrou a carga antes de cheio; `acao=interrompido` = a carga terminou por causa externa (troca de mão, morte/queda, sessão derrubada pelo próprio mod). Quando o ContinuousLoadAmmo deixa o LoadAmmoAnim devolver a arma, ele **não** devolve nada: loga uma linha `delegado=LoadAmmoAnim` (com o estado da sessão do LoadAmmoAnim) e o snapshot de 1,5 s depois — sem o snapshot "antes". Isso é necessário porque, se o LoadAmmoAnim nunca devolver a arma, ele também não loga nada; o snapshot de 1,5 s do ContinuousLoadAmmo é então o único indício.
1. **Fim da ação** — dois snapshots por ação (o de 1,5 s medido em tempo real, sem escala de tempo, com tolerância de um frame; cada par recebe um número de ordem crescente `#N` para casar antes/depois): um imediatamente antes de o mod devolver a arma e outro 1,5 s depois. Cada snapshot informa: ação (encher / cancelar / interrompido); tipo e item do controlador de mãos atual; arma salva para reequipar; zona de buffer ligada e se manipular mãos nela é permitido; estado do processo de mãos e se há pedido pendente na fila; se há troca de arma em andamento e os tipos dos eventos ativos do inventário; se a mão esquerda está "em ação"; se a interação de animador está ligada; se o estado do jogador aceita entrada de mãos; estado da sessão própria de cada mod (carregando / animação própria).
2. **Resultado do reequip** — logar o resultado (sucesso/erro) do pedido de devolver a arma, ou deixar claro, pelo snapshot de 1,5 s, que o resultado nunca chegou.
3. **Mão vazia persistente** — se 1,5 s depois a mão continuar vazia, logar a linha extra `MÃO VAZIA após <ação>`.
4. **Sessão presa** — toda vez que o pedido de esvaziar as mãos for bloqueado porque a sessão do LoadAmmoAnim está ativa, logar uma linha com o tempo decorrido desde o início da sessão (detecta sessão presa). O bloqueio em si continua exatamente como hoje. Para não inundar o log se algo chamar em laço, no máximo uma linha por segundo por jogador.
5. O diagnóstico nunca pode alterar, atrasar ou quebrar a ação do jogador: qualquer falha ao coletar/logar é engolida. Sem opção nova de configuração.

## Critérios de aceite

- [ ] Ao encher um carregador até o fim, o log contém dois snapshots `[Hands-Diag:LoadAmmo]` com `acao=encher` (antes da devolução da arma e ~1,5 s depois), com todos os campos listados e sem erro no console do BepInEx.
- [ ] Ao cancelar o enchimento (ex.: fechar/trocar de mão no meio) e ao interrompê-lo, o log registra os mesmos dois snapshots com `acao=cancelar` / `acao=interrompido`.
- [ ] O resultado do pedido de devolver a arma aparece no log como sucesso ou erro (com a mensagem de erro); se o pedido for descartado sem resposta, o snapshot de 1,5 s traz `resultado=sem-resposta`, evidencia mão vazia e a linha `MÃO VAZIA após <acao>` é emitida.
- [ ] Cada ação gera no máximo 3 linhas de diagnóstico por mod (snapshot antes, snapshot depois, e `MÃO VAZIA` só se aplicável), mais a linha do resultado do reequip.
- [ ] Quando a sessão do LoadAmmoAnim está ativa e o pedido de esvaziar as mãos é bloqueado, o log mostra uma linha com os segundos desde o início da sessão.
- [ ] Nenhuma diferença de comportamento in-game em relação à versão anterior (animação, tempo de enchimento, reequip, velocidade de movimento) e nenhuma nova entrada no painel F12.
- [ ] **Fika/multiplayer:** o diagnóstico só roda para o jogador local; jogadores remotos observados (animação reproduzida por pacote) e bots não geram nenhuma linha `[Hands-Diag:LoadAmmo]`, e nenhum pacote de rede novo é enviado.
- [ ] **Estado entre raids:** nenhum estado de diagnóstico sobrevive à raid: uma checagem agendada de 1,5 s que vença o fim da raid (saída, morte, alt-F4) não loga nem lança exceção; raid2 começa sem resíduo de raid1.

## Corner cases

- [ ] Enchimento encadeado de vários carregadores seguidos (troca de carregador sem sair da animação): só o fim real da sessão gera o par de snapshots; a troca intermediária de carregador não gera snapshot de "fim".
- [ ] Jogador entra no inventário, cai/morre ou sai da raid dentro da janela de 1,5 s: a segunda checagem é descartada em silêncio (jogador nulo/destruído).
- [ ] Duas ações terminam em menos de 1,5 s uma da outra: cada ação gera seu próprio par de snapshots, identificáveis pela ação e por um sufixo de ordem, sem misturar os resultados.
- [ ] Os dois mods tentam devolver a arma na mesma ação: sem linhas duplicadas por mod (cada `origem` aparece uma vez por ação) e a ordem de devolução original não muda por causa do diagnóstico.
- [ ] O pedido de devolver a arma é descartado em silêncio pelo jogo (mão esquerda em ação) e o resultado nunca chega: o snapshot de 1,5 s é o único indício e deve trazer `resultado=sem-resposta`.
- [ ] Mod ContinuousLoadAmmo instalado **sem** o LoadAmmoAnim (ou vice-versa): cada mod loga o que enxerga; o estado da sessão do outro mod aparece como indisponível, sem erro.
- [ ] Campo do jogo não encontrado/inacessível (ex.: build diferente do jogo): o snapshot sai com `n/d` naquele campo e o restante do log continua.
- [ ] Interação com o reset do HandsAreNotBusy (END) logo após o bug: o reset não pode ser afetado nem duplicar linhas; as linhas do diagnóstico anteriores ao reset permanecem no log.
- [ ] Ação cancelada antes de a animação própria do LoadAmmoAnim chegar a começar (sessão só do ContinuousLoadAmmo): ainda gera o par de snapshots com o estado da sessão do LoadAmmoAnim marcado como inativo.

## Fora de escopo

- [ ] Corrigir a trava (vem em item seguinte, depois que o log mostrar a causa).
- [ ] Qualquer mudança em `mods/FIKA/` ou em outros mods (incluindo o reset do HandsAreNotBusy).
- [ ] Nova opção de configuração (F12) ou chave para ligar/desligar o diagnóstico.
- [ ] Logs por frame ou monitoramento contínuo de mãos fora do fim de ação de enchimento.
- [ ] Instalar a DLL no jogo (o usuário copia manualmente).

## Referências

- Bug relatado pelo usuário na sessão de 2026-10-24 (mãos vazias após encher carregador; só o END resolve).
- Log nativo do jogo: `Logs/log_*/*traces.log` → "error null take to hands".
- Mod relacionado (apenas leitura): HandsAreNotBusy.

## Histórico

| Data | Evento |
|---|---|
| 2026-10-24 | Item criado via `/add-backlog-item` |
| 2026-10-24 | Spec funcional criada via `/create-spec` (sem memória prévia relevante: LoadAmmoAnim snapshot v1.8.14 sem pendências; ContinuousLoadAmmo v1.1.15 sem pendências) |
| 2026-10-24 | Revisão `/review-spec` — 5 gaps + 3 corner cases corrigidos (definição de ações e origem, delegação CLA→LoadAmmoAnim, limite de volume e throttle da sessão presa, relógio do snapshot de 1,5 s, `resultado=sem-resposta`) |
| 2026-10-24 | Ajuste durante `/create-technical-spec` — caso `delegado` passa a ter o snapshot de 1,5 s (única evidência quando o LoadAmmoAnim não devolve a arma) |
