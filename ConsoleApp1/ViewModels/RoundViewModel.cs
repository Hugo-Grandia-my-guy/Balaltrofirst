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
    }

    public void Render()
    {
        Console.Clear();

        Console.WriteLine("====== MINI BALATRO ======");
        Console.WriteLine($"Score: {Score}/{TargetScore}");
        Console.WriteLine($"Handen over: {HandsLeft}");
        Console.WriteLine($"Discards over: {DiscardsLeft}");
        Console.WriteLine("==========================");
    }

    public void HandleUserInput()
    {
        Console.WriteLine();
        Console.WriteLine("[P] Kaarten spelen");
        Console.WriteLine("[D] Kaarten weggooien");
        Console.WriteLine("[Q] Stoppen");

        Console.Write("Kies een actie: ");
        string? input = Console.ReadLine();

        switch (input?.ToLower())
        {
            case "p":
                Console.WriteLine("Je hebt gekozen om kaarten te spelen.");
                break;

            case "d":
                Console.WriteLine("Je hebt gekozen om kaarten weg te gooien.");
                break;

            case "q":
                Environment.Exit(0);
                break;

            default:
                Console.WriteLine("Ongeldige keuze.");
                break;
        }
    }
}
