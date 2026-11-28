# 001 — Fix 02 · Clima (chuva/neve) não sincronizava para o convidado

**Mod:** TRL-WeatherSync
**Item raiz:** [001-sincronizacao-continua-clima-raid-01-spec.md](001-sincronizacao-continua-clima-raid-01-spec.md)
**Criado:** 2026-10-21
**Disparado por:** feedback in-raid — Host com chuva, convidado sem chuva (e o mesmo com neve).

## Contexto
O log do Host mostrava papel `Source` e pacote registrado (envio OK). O receptor não reproduzia a chuva. A sincronização entre jogadores nunca havia sido testada com peers reais (P-2.4).

## Causa raiz
`ApplyReceivedWeather` usava `packet.TargetTime` como `WeatherClass.Time`. Esse valor é `DateTime.UtcNow` (relógio REAL) do Source, mas o eixo de tempo da `WeatherCurve` é o relógio de JOGO (`WeatherCurve.cs:83-90`, `GameDateTime.Calculate().Ticks`, acelerado pelo `TimeFactor`), e `SetWeatherForce` (`WeatherController.cs:120-125`) cria a curva de `StartTime=agora de jogo` até `FinishTime=end.Time`. Com os relógios em domínios diferentes, a transição durava horas (ou era inválida), e o receptor seguia no clima local.

## Mudanças aplicadas
| Arquivo | Mudança |
|---|---|
| `modded/Client/WeatherSyncSession.cs` | Receptor calcula `Time` no próprio relógio de jogo: `GameDateTime.Calculate().Ticks + SyncInterval × TimeFactor`. `packet.TargetTime` fica no layout (AP-11), mas é ignorado. |
| `Plugin.cs` / `.csproj` | Versão `1.3.0 → 1.3.1`. |

## Observação (neve)
Neve só aparece se o convidado também estiver em Winter. A estação vem do `season-cycle.json` do SPT local de cada jogador (item 002) — precisa ser idêntico nos dois.

## Checklist de validação
- [x] Compila (`dotnet build`, 0 erros/0 avisos)
- [ ] In-raid com convidado: chuva/intensidade igual ao Host
- [ ] Neve com ambos em Winter
- [ ] raid1 → exit → raid2 sem estado vazado

## Histórico
| Data | Evento |
|---|---|
| 2026-10-21 | Fix criado e aplicado; falta `/compile-mod` e teste com peers reais. |
