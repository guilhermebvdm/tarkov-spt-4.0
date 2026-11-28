# Changelog — TRL-BotMeter

## 0.1.4 — 2026-10-31

Custo de rede do FIKA, para as raids com convidados.

- **Dois sistemas novos** (índices 16 e 17, no fim, sem mudar os existentes): `fika_net` = `FikaServer.Update` / `FikaClient.Update` (o poll de pacotes e os callbacks, mais a atualização de estado dos jogadores remotos; vale no host e no convidado) e `fika_send` = `BotStateManager.SendBatchStates` (host: serializa e envia o estado de todos os bots). Ganchos baratos (uma chamada por frame ou por tick de envio), fora do modo leve. Ausentes sem o FIKA, entram em `patch_missing`.
- Alvos conferidos por reflexão na `Fika.Core` 2.10.5 instalada: uma declaração cada, método privado de instância.
- Linhas do arquivo: a lista `sys` do cabeçalho passa a ter 18 nomes e as linhas de pico (`d`) ganham 2 colunas no fim. Quem lê por nome não precisa mudar nada.
- Removida a mensagem de diagnóstico `first world is not a raid`, que saía errada logo após abrir a sessão.
- Versão 0.1.4.

## 0.1.3 — 2026-10-30

**Correção do bug que impedia qualquer gravação.** O log do teste em jogo da 0.1.2 mostrou `frame loop created/enabled` seguido, logo após `Chainloader startup complete`, de `frame loop disabled` e `destroyed`, antes de qualquer `LateUpdate`: o `GameObject` próprio do medidor (mesmo com `DontDestroyOnLoad`) era destruído no início do jogo, então a sessão nunca abria. Agora o laço de frames é componente do objeto do próprio plugin (o que o BepInEx protege). As linhas `diag:` continuam.

## 0.1.2 — 2026-10-30

Só diagnóstico (nada muda no que é medido ou gravado). Motivo: no primeiro teste em jogo (0.1.1, FIKA host em Customs) o plugin carregou, a raid rodou e a pasta `metrics` nunca foi criada, sem nenhum aviso no log, ou seja, a sessão nunca abriu.

- **Linhas `diag:` no log do BepInEx**, só em transições (nunca por frame): `frame loop created / enabled / LateUpdate running`, `raid world seen (<tipo>)`, `world gone/hideout`, `meter on/off` (com `Enable Meter` e `self-disabled`), `session opened -> <arquivo>` ou `session open failed`.
- **Avisos:** `frame loop disabled` e `frame loop destroyed` (este último também sai ao fechar o jogo, é normal), e, em raid com o medidor ligado e sem sessão por mais de 20 s, `no session is open` (no máximo 3 vezes por raid).
- Versão 0.1.2.

## 0.1.1 — 2026-10-30

Correções da primeira code review (CR-01-01 a CR-01-05).

- **Lista estática do jogo:** `retained_dead` não contava as entradas cujo bot já foi destruído (o caso das raids anteriores). Agora há `retained_gone` (janela, cabeçalho como `retained_gone0` e fim como `retained_gone1`). `-1` em `retained*` significa "lista não achada nesta versão do jogo" (antes saía `0`), e uma janela sem censo repete o último valor em vez de gravar `0`. Busca da lista pelos tipos carregáveis, com log único no BepInEx.
- **Resolução dos alvos de patch:** um alvo que lança (por exemplo, uma sobrecarga nova num SAIN de outra versão) agora vira `patch_missing` daquele sistema, em vez de desligar o medidor inteiro.
- **Log de início:** duas linhas (status; o que grava e que nada é enviado).
- **`incl`:** documentado que conta em dobro quando o mesmo sistema aninha nele mesmo (`path`); usar `sum` como custo do sistema.
- Versão 0.1.1: o 0.1.0 grava `retained_dead` sem as entradas zumbis.

## 0.1.0 — 2026-10-30

Primeira versão (item 001, código escrito pelo `/code-mod`; ainda sem validação dentro do jogo).

- Medidor de desempenho da IA dos bots: por raid, grava em `BepInEx/plugins/TRL-BotMeter/metrics/raid_<data>_<mapa>_<instalação>.jsonl` os tempos por sistema (cérebro, movimento, caminho, visão, audição, cobertura, criação de bots, componentes do SAIN, camadas do BigBrain por dono e jogadores remotos do FIKA), picos de frame com caixa-preta de 5 s, contagem de bots (acordados, em suspensão, mortos), tamanho da lista estática do jogo, GC e o custo do próprio medidor.
- Só mede: nenhum patch devolve valor nem altera o resultado de um método do jogo. Sem rede, sem nome nem ID de jogador; envio manual do arquivo.
- Quatro opções no F12: `Enable Meter` (padrão ligado), `Spike Threshold Ms`, `Max Files` e `Max Total Size MB`.
- Gravação em thread própria, sem alocação por frame; arquivo limitado (picos 1 MB, teto de 2 MB); retenção de 30 arquivos ou 20 MB.
- FIKA por reflexão (host, cliente, headless, invasão e reconexão); sem o FIKA, o BigBrain ou o SAIN, o sistema correspondente entra como ausente.
- Só ativa para o build do jogo 0.16.9 (40087); em outro build desliga e avisa no log.
