
namespace ConsoleApp1.models;

public class Round
{
    private readonly Deck deck;

    public int Score { get; set; } = 0;
    public int HandsLeft { get; set; } = 5;
    public int DiscardsLeft { get; set; } = 3;

    public const int TargetScore = 300;

    public int RemainingCards => deck.Count;

    // Constructor voor tests en andere situaties
    public Round() : this(new Deck())
    {
    }

    // Constructor waarbij Game het bestaande deck doorgeeft
    public Round(Deck deck)
    {
        this.deck = deck;
    }

    public void StartNewRound()
    {
        Score = 0;
        HandsLeft = 5;
        DiscardsLeft = 3;
    }
}
