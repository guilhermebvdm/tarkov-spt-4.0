// Core/BotCounts.cs
namespace TarkovRedLine.BotMeter.Core;

/// <summary>
/// Contagens de 1 s do censo. Sem dependência do jogo: a Window e os testes usam este tipo.
/// Retained, RetainedDead e RetainedGone valem -1 quando a lista estática não foi achada nesta versão do jogo (CR-01-02).
/// </summary>
internal struct BotCounts
{
    public bool Available;
    public int Awake, Asleep, Dead;
    /// <summary>Tamanho da lista estática de estatísticas por bot, que o jogo nunca esvazia (achado I-17).</summary>
    public int Retained;
    /// <summary>Quantos bots da lista estática já estão mortos.</summary>
    public int RetainedDead;
    /// <summary>Entradas da lista estática cujo dono (BotOwner, um objeto do Unity) já foi destruído: as "zumbis" (CR-01-01).</summary>
    public int RetainedGone;
    /// <summary>Jogadores remotos vivos (ObservedPlayer do FIKA). Só vale se RemoteKnown (FIKA presente e mundo existe).</summary>
    public bool RemoteKnown;
    public int Remote;
}
