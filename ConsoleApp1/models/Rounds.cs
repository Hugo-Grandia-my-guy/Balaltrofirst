namespace ConsoleApp1.models;

public class Round
{
    private Deck deck = new();

    public int Score { get; set; } = 0;
    public int HandsLeft { get; set; } = 5;
    public int DiscardsLeft { get; set; } = 3;

    public const int TargetScore = 300;

    public int RemainingCards => deck.Count;

    public void StartNewRound()
    {
        Score = 0;
        HandsLeft = 5;
        DiscardsLeft = 3;

        // Nieuw deck voor de volgende ronde
        deck = new Deck();
    }
}

// pak de data van de game.cs 
