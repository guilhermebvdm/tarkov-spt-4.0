# Propriedades F12 — TRL-BotMeter

> Opções do menu **F12** (BepInEx ConfigurationManager). **2 seções · 4 opções** (v0.1.0). Arquivo de configuração: `BepInEx/config/com.trl.botmeter.cfg`.
>
> Fonte de verdade do código: [`modded/Client/MeterConfig.cs`](modded/Client/MeterConfig.cs). Os tooltips estão em português no jogo.
> O medidor **só mede**: nenhuma opção altera o comportamento do jogo nem de nenhum bot.

## General

| Nome (EN) | Tradução (pt-BR) | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `Enable Meter` | Ligar o medidor | bool | `true` | — | Liga a medição de desempenho da IA dos bots. Cada raid gera um arquivo na pasta 'metrics' do mod, só com tempos, contagens e contexto técnico (sem nome nem ID de jogador). Nada é enviado: você envia o arquivo manualmente. Desligar fecha o arquivo da raid atual, mas não remove os ganchos do jogo: para custo zero, reinicie o jogo. |

**Estado neutro:** desligado, nenhum arquivo é criado e nenhuma medição roda. Desligar no meio da raid fecha o arquivo com `reason:"disabled"`; religar abre um arquivo novo no próximo frame, já em início ou regime (`midraid:1` no cabeçalho). Os ganchos do Harmony ficam no jogo e voltam na primeira linha; só reiniciar zera esse custo.

## Advanced

| Nome (EN) | Tradução (pt-BR) | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `Spike Threshold Ms` | Limiar de pico (ms) | float | `50` | 16 a 500 | Tempo de frame, em milissegundos, a partir do qual o medidor registra um pico com contexto. Valores menores registram mais picos, mas o arquivo atinge o limite de tamanho mais cedo. |
| `Max Files` | Máximo de arquivos | int | `30` | 5 a 200 | Quantidade máxima de arquivos de raid guardados. Ao passar disso, os mais antigos são apagados. O mais recente nunca é apagado. |
| `Max Total Size MB` | Tamanho total máximo (MB) | int | `20` | 5 a 200 | Tamanho total máximo, em megabytes, dos arquivos de raid guardados. Ao passar disso, os mais antigos são apagados. |

**Retenção:** os limites valem ao abrir cada raid e nunca apagam o arquivo mais recente nem um arquivo aberto por outra instância do jogo. A pasta termina com no máximo `Max Files` arquivos incluindo o novo.

## Constantes (não configuráveis)

Ficam fora do F12 de propósito, para reduzir a superfície de configuração; calibrar no piloto.

| Constante | Valor |
|---|---|
| Janela de medição | 1 s no carregamento e nos primeiros 60 s de raid; 10 s depois |
| Picos por raid | 50 no total; 3 no carregamento (sem detalhe); 20 nos primeiros 60 s; 20 com detalhe dos últimos 5 s; 1 a cada 5 s |
| Tamanho do arquivo | picos param em 1 MB; teto rígido de 2 MB para o arquivo todo (`trunc:1` no resumo) |
| Custo próprio do medidor | meta de 0,1 ms por frame; acima disso por 3 janelas seguidas, o modo leve remove os ganchos de alta frequência |
| Reconexão | continua o mesmo arquivo se o último foi gravado há menos de 30 min |

## Ordem no menu F12

`General` (1 opção) e `Advanced` (3 opções), nesta ordem de descoberta (`Enable Meter`, `Spike Threshold Ms`, `Max Files`, `Max Total Size MB`).
