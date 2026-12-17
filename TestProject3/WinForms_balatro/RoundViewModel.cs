// haalt uit het model de gegevens op en zet ze in de properties van de ViewModel
using ConsoleApp1.models;

namespace ConsoleApp1.ViewModels;

public class RoundViewModel
{
    private readonly Round round;

    public int Score { get; private set; }
    public int HandsLeft { get; private set; }
    public int DiscardsLeft { get; private set; }
    public int TargetScore { get; private set; }

    public int RemainingCards { get; private set; }

    public RoundViewModel(Round round)
    {
        this.round = round;
        RetrieveData();
    }

    public void RetrieveData()
    {
        Score = round.Score;
        HandsLeft = round.HandsLeft;
        DiscardsLeft = round.DiscardsLeft;
        TargetScore = Round.TargetScore;
        RemainingCards = round.RemainingCards;
    }

    public void Render()
    {
        Console.Clear();

        Console.WriteLine("====== MINI BALATRO ======");
        Console.WriteLine($"Score: {Score}/{TargetScore}");
        Console.WriteLine($"Handen over: {HandsLeft}");
        Console.WriteLine($"Discards over: {DiscardsLeft}");
        Console.WriteLine($"Kaarten over in deck: {RemainingCards}");
        Console.WriteLine("==========================");
    }

    public void HandleUserInput()
    {
        Console.WriteLine();
        Console.WriteLine("[S] Selecteer kaart");
        Console.WriteLine("[P] Speel hand");
        Console.WriteLine("[D] Gooi kaarten weg");
        Console.WriteLine("[Q] Stoppen");

        Console.Write("Kies een actie: ");
        string? input = Console.ReadLine();

        switch (input?.ToLower())
        {
            case "s":
                SelectCard();
                break;

            case "p":
                PlayHand();
                break;

            case "d":
                DiscardHand();
                break;

            case "q":
                return;

            default:
                Console.WriteLine("Ongeldige keuze.");
                break;
        }
    }
    public void SelectCard()
    {
        Console.WriteLine("Selecteer een kaart...");
    }

    public void PlayHand()
    {
        round.HandsLeft--;

        // Hier komt straks je berekening van de score

        RetrieveData();
    }

    public void DiscardHand()
    {
        round.DiscardsLeft--;

        RetrieveData();
    }
    public void Run()
    {
        while (round.Score < Round.TargetScore && round.HandsLeft > 0)
        {
            RetrieveData();

            Render();

            HandleUserInput();
        }
    }
}
