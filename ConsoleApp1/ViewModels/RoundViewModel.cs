// haalt uit het model de gegevens op en zet ze in de properties van de ViewModel
using ConsoleApp1.models;

namespace ConsoleApp1.ViewModels;

public class RoundViewModel
{
    private readonly Round round;

    // ViewModel-properties
    public int Score { get; private set; }
    public int HandsLeft { get; private set; }
    public int DiscardsLeft { get; private set; }
    public int TargetScore { get; private set; }

    public RoundViewModel(Round round)
    {
        this.round = round;

        RetrieveData();
    }

    // Gegevens ophalen uit het Model
    public void RetrieveData()
    {
        Score = round.Score;
        HandsLeft = round.HandsLeft;
        DiscardsLeft = round.DiscardsLeft;
        TargetScore = Round.TargetScore;
    }

    // Console leegmaken en spelstatus printen
    public void Render()
    {
        Console.Clear();

        Console.WriteLine("==============================");
        Console.WriteLine("       MINI BALATRO");
        Console.WriteLine("==============================");

        Console.WriteLine($"Score:         {Score}/{TargetScore}");
        Console.WriteLine($"Handen over:   {HandsLeft}");
        Console.WriteLine($"Discards over: {DiscardsLeft}");

        Console.WriteLine("==============================");
    }
}

