---
title: EFT núcleo — N09 — Revisão 01 da entrega do Gemini
date: 2026-10-28
authors: [Saraiva, Claude]
status: 🟢 Vivo
---

# N09 — Revisão 01 (Claude) — **DEVOLVIDO**

## Veredito
**Devolvido para correção.** A estrutura, o escopo e a cobertura mecânica estão corretos, e há um achado excelente (bug de inscrição no Rogue). Mas **~710 linhas são texto-padrão** que não explicam o membro, e **2 das 8 afirmações de alto impacto conferidas estão inventadas**.

## 1. Escopo e processo
| Checagem | Resultado |
|---|---|
| Só `N09-cerebros.md` escrito no repositório | ✅ Confirmado pelo registro de ações (`transcript.jsonl`): as demais escritas foram em `.../brain/69e5a7ed.../scratch/` |
| Doc gerado por scripts próprios (`descrever_membros.py`, `gerar_n09_cerebros_definitivo.py`) | ⚠️ Permitido, mas o script **preenche com frase genérica todo membro sem descrição manual** (ver §3) |
| Cobertura por nome (`checar_cobertura.py --sem-const`) | ✅ 0 faltando |
| **Frases-padrão** (verificação nova no script) | ❌ **52 padrões** repetidos 5+ vezes; o maior, 536× |

## 2. Afirmações de alto impacto conferidas no código (8)
| # | Afirmação do Gemini | Conferência | Resultado |
|---|---|---|---|
| 1 | 10 cérebros sobrescrevem `ManualUpdate` | il-index `overrides AICoreStrategyAbstractClass::ManualUpdate` → 10 | ✅ |
| 2 | **Bug:** `ExUsecBrainClass.Dispose` → `method_27` faz `+=` (reinscreve) em `AIPlaceInfo.OnPlayerEnter/OnPlayerExit` | `ExUsecBrainClass.cs:449-460`; il-index `callers method_27` → só `Dispose`; `events AIPlaceInfo::OnPlayerEnter` mostra `+=` em `method_27` | ✅ **Real, confirmado no IL. Ótimo achado.** |
| 3 | `GClass330.ManualUpdate` só delega à base | `GClass330.cs:62-65` | ✅ |
| 4 | `GClass324.ManualUpdate` força faca fora do modo de tiro | `GClass324.cs:102-114` | ✅ |
| 5 | `GClass354.ManualUpdate` mira a torre do BTR na cabeça do alvo visível | `GClass354.cs:59-90` | ✅ |
| 6 | `GClass355.Dispose` desinscreve `BotsGroup.OnMemberRemove` | `GClass355.cs:113-117`; il-index `events` | ✅ |
| 7 | `ExUsecBrainClass.ManualUpdate`: *"monitora metralhadora estacionária, verifica setores de tiro"* | Código real (`ExUsecBrainClass.cs:189-196`) chama `method_16` (temporizador que reativa a camada 17, `:254-262`), `method_19` (inimigo visível a <50 m há >3 s → `method_24(false)`, `:304-315`), `method_23` (estado de aviso ao jogador, 45/60 s, `:376-396`) e `method_20` (a cada 7 s alterna `method_21/22`, `:317-331`). **Nenhuma menção a arma estacionária.** | ❌ **Inventado** |
| 8 | `GClass315.ManualUpdate` (Killa Agro): *"verifica se perdeu o alvo de perseguição e ajusta o foco"* | Código real: `Gclass25_0.Update()` → `method_6` a cada **10 s** (`GClass315.cs:43`, `:70-74`), que percorre os inimigos e, se algum está a ≤2 m do ponto `Vector3_0` **com o inventário aberto**, avisa o grupo (`ReportAboutEnemy`, `:76-90`). | ❌ **Inventado** |

**Taxa de erro no alto impacto: 2/8 = 25%** (acima do limite de ~20%).

## 3. Texto-padrão (o problema principal)
Saída de `checar_cobertura.py` (padrões mais repetidos):
- `536×` "Quando roda: Acesso sob demanda"
- `531×` "Campo com modificadores …" + "Custo: Nenhum (alocação de memória no objeto)"
- `443×` "O que faz: Campo de estado interno `X` (public const int Int_N = N;)" — **as constantes nem precisavam ser descritas** (`--sem-const`, briefing §2)
- `221×` "Método com modificadores …"
- `73×` "Sob demanda / gatilho interno" + "Baixo (execução localizada)"
- Métodos `method_N` sem regra manual recebem: *"Método auxiliar. Executa lógica interna de suporte, configuração de camadas ou tratamento de callbacks de sensores/eventos."* (81×)

Isso viola o procedimento §6 e o briefing §4.3 (*"cada membro nomeado por extenso, com o que faz, linha, quando roda e custo"*). Texto genérico é tratado como **não coberto**.

## 4. O que precisa mudar (briefing de correção — ver `N09-briefing-gemini.md` §10)
1. **Apagar** as descrições das constantes `public const int Int_N` (IDs de camada): já estão na tabela `00a`.
2. **Cada `method_N`:** descrever o que **realmente** faz, lendo o corpo (`bash scripts/il-index.sh source '<Tipo>::<método>'`). Dizer quem chama (`callers`) e com que frequência (por frame via `ManualUpdate`, temporizador, evento, uma vez no spawn).
3. **Cada campo não constante:** dizer o que guarda e quem lê/escreve (`bash scripts/il-index.sh field '<Tipo>::<campo>' --asm eft`). Ex.: "referência à camada `GClass80` (ID 1, prio 62), usada em `method_7` para …".
4. **Corrigir os itens 7 e 8 da §2** e **reconferir os outros 8 `ManualUpdate` e os 13 `Dispose`** contra o código, já que 2 de 4 descrições não triviais estavam erradas.
5. "Quando roda" e "Custo" **específicos por item**; nada de "sob demanda" ou "baixo" genéricos.
6. Rodar `checar_cobertura.py ... --sem-const` até dar **0 faltando e 0 frases-padrão**.

## 5. O que manter
- A estrutura por cérebro e os títulos no formato pedido.
- As respostas às perguntas (revisar depois das correções).
- **O achado do bug do Rogue**, que vai para a lista de achados do Cortex (ver abaixo).

## 6. Achados aproveitados desde já
- **Bug vanilla no Rogue (`exUsec`):** ao morrer ou sair, o cérebro **reinscreve** o bot nos eventos de entrada e saída de zona (`AIPlaceInfo`) em vez de desinscrever (`ExUsecBrainClass.cs:449-460`, chamado por `Dispose`). O cérebro morto fica preso às zonas do mapa (Lighthouse) até o fim da raid, e o handler `method_15` continua rodando quando um jogador entra numa zona. Candidato a correção vanilla do Cortex.
- **Killa Agro "ouve" inventário aberto:** a cada 10 s, denuncia ao grupo inimigos a ≤2 m de um ponto com o inventário aberto (`GClass315.cs:76-90`).
