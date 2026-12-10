
using ConsoleApp1.models;
using ConsoleApp1.models.Specialcards;
using ConsoleApp1.ViewModels;

namespace ConsoleApp1;

class Game
{
    private readonly Deck deck;
    private readonly PokerHandEvaluator evaluator = new();
    private readonly List<Card> hand = new();

    private readonly Round round;
    private readonly RoundViewModel viewModel;

    private const int HandSize = 8;
    private const int MaxCardsPlayed = 5;

    private readonly List<Card> usedCards = new();

    public Game()
    {
        CardFactory factory = new CardFactory();

        deck = new Deck(factory);

        round = new Round(deck);
        viewModel = new RoundViewModel(round);
    }

    public void Start()
    {
        int roundNumber = 1;

        while (true)
        {
            hand.Clear();
            DrawCards(HandSize);

            Console.WriteLine($"=== MINI BALATRO - RONDE {roundNumber} ===");
            Console.WriteLine($"Scoredoel: {Round.TargetScore}");

            // De huidige ronde spelen
            while (round.Score < Round.TargetScore && round.HandsLeft > 0)
            {
                viewModel.RetrieveData();
                viewModel.Render();
                ShowHand();

                Console.WriteLine();
                Console.WriteLine("P = spelen, W = weggooien, Q = stoppen");
                Console.Write("> ");

                string choice = (Console.ReadLine() ?? "")
                    .Trim()
                    .ToUpperInvariant();

                if (choice == "Q")
                    break;

                if (choice != "P" && choice != "W")
                {
                    Console.WriteLine("Ongeldige keuze.");
                    Console.ReadLine();
                    continue;
                }

                List<int> selected = ReadSelection();

                if (selected.Count == 0)
                    continue;

                // KAARTEN WEGGOOIEN
                if (choice == "W")
                {
                    if (round.DiscardsLeft <= 0)
                    {
                        Console.WriteLine("Geen discards meer!");
                        Console.ReadLine();
                        continue;
                    }

                    List<Card> discarded = selected
                        .Select(i => hand[i])
                        .ToList();

                    // Bewaar weggegooide kaarten
                    usedCards.AddRange(discarded);

                    RemoveSelectedCards(selected);
                    DrawCards(selected.Count);

                    round.DiscardsLeft--;

                    viewModel.RetrieveData();

                    Console.WriteLine("Kaarten vervangen.");
                    Console.ReadLine();

                    continue;
                }

                // KAARTEN SPELEN
                List<Card> played = selected
                    .Select(i => hand[i])
                    .ToList();

                // Bewaar gespeelde kaarten
                usedCards.AddRange(played);

                var result = evaluator.Evaluate(played);

                int bonusMult = played
                    .OfType<MultiCard>()
                    .Sum(c => c.BonusMult);

                int glassMult = played
                    .OfType<Glass>()
                    .Aggregate(1, (current, card) => current * card.Times);

                int cardChips = played.Sum(c => c.Chips);
                int chips = result.BaseChips + cardChips;

                int totalMult = (result.Mult + bonusMult) * glassMult;

                int points = chips * totalMult;

                round.Score += points;
                round.HandsLeft--;

                viewModel.RetrieveData();

                Console.WriteLine();
                Console.WriteLine($"Basis Mult: x{result.Mult}");
                Console.WriteLine($"Bonus Mult: +{bonusMult}");
                Console.WriteLine($"Totale Mult: x{totalMult}");
                Console.WriteLine($"Punten verdiend: {points}");
                Console.WriteLine($"Score: {round.Score}/{Round.TargetScore}");

                RemoveSelectedCards(selected);
                DrawCards(selected.Count);

                Console.WriteLine();
                Console.WriteLine("Druk op Enter om door te gaan.");
                Console.ReadLine();
            }

            // CONTROLEREN OF DE RONDE ECHT AFGELOPEN IS
            bool roundFinished =
                round.Score >= Round.TargetScore ||
                round.HandsLeft <= 0;

            if (roundFinished)
            {
                // Verwijder gebruikte kaarten definitief
                deck.EndRound(usedCards);
                usedCards.Clear();
            }

            // CONTROLEREN OF JE GEWONNEN HEBT
            if (round.Score >= Round.TargetScore)
            {
                Console.Clear();

                Console.WriteLine("======================");
                Console.WriteLine("     RONDE GEWONNEN!");
                Console.WriteLine("======================");
                Console.WriteLine($"Score: {round.Score}/{Round.TargetScore}");
                Console.WriteLine();
                Console.WriteLine("De volgende ronde begint!");
                Console.WriteLine("Druk op Enter...");
                Console.ReadLine();

                // Nieuwe ronde starten
                round.StartNewRound();

                viewModel.RetrieveData();

                // Oude hand leegmaken
                hand.Clear();

                // Nieuwe kaarten trekken uit hetzelfde deck
                DrawCards(HandSize);

                roundNumber++;

                continue;
            }

            // JE HEBT VERLOREN OF BENT GESTOPT
            Console.Clear();

            if (round.HandsLeft <= 0)
            {
                Console.WriteLine("GAME OVER!");
            }
            else
            {
                Console.WriteLine("Spel gestopt.");
            }

            Console.WriteLine($"Eindscore: {round.Score}/{Round.TargetScore}");
            Console.WriteLine();
            Console.WriteLine("Druk op Enter om af te sluiten.");
            Console.ReadLine();

            break;
        }
    }

    private void DrawCards(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            Card? card = deck.Draw();

            if (card == null)
                break;

            hand.Add(card);
        }
    }
    #region showhand_and_color
    private void ShowHand()
    {
        Console.WriteLine();
        Console.WriteLine("JOUW HAND:");

        List<string[]> renderedCards = new();

        for (int i = 0; i < hand.Count; i++)
        {
            renderedCards.Add(RenderCard(hand[i], i + 1));
        }

        for (int row = 0; row < 7; row++)
        {
            for (int i = 0; i < hand.Count; i++)
            {
                if (hand[i].Suit == Suit.Hearts ||
                    hand[i].Suit == Suit.Diamonds)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.White;
                }

                Console.Write(renderedCards[i][row] + "  ");
            }

            Console.WriteLine();
        }

        Console.ResetColor();
    }
    #endregion


    #region CardVisualization
    private string[] RenderCard(Card card, int number)
    {
        string suit = card.Suit switch
        {
            Suit.Spades => "♠",
            Suit.Hearts => "♥",
            Suit.Diamonds => "♦",
            Suit.Clubs => "♣",
            _ => "?"
        };

        string special = card switch
        {
            BonusCard => "BONUS +10",
            MultiCard m => $"MULT +{m.BonusMult}",
            Glass g => $"GLASS x{g.Times}",
            WildCard => "WILD",
            _ => ""
        };

        return new string[]
        {
            "+-----------+",
            $"|{Center($"#{number}", 11)}|",
            "|           |",
            $"|{Center(card.RankName, 11)}|",
            $"|{Center(suit, 11)}|",
            $"|{Center(special, 11)}|",
            "+-----------+"
        };
    }
    #endregion


    #region Center_visual
    private string Center(string text, int width)
    {
        if (text.Length > width)
            text = text.Substring(0, width);

        int left = (width - text.Length) / 2;

        return text.PadLeft(text.Length + left)
                   .PadRight(width);
    }
    #endregion


    #region SelectionCard
    private List<int> ReadSelection()
    {
        Console.WriteLine(
            $"Kies 1 tot {Math.Min(MaxCardsPlayed, hand.Count)} kaarten, gescheiden door spaties.");

        Console.Write("Kaarten: ");

        string input = Console.ReadLine() ?? "";
        var selected = new List<int>();

        foreach (string part in input.Split(
            new[] { ' ', ',', ';', '\t' },
            StringSplitOptions.RemoveEmptyEntries))
        {
            if (!int.TryParse(part, out int number) ||
                number < 1 || number > hand.Count)
            {
                Console.WriteLine("Ongeldig kaartnummer.");
                return new List<int>();
            }

            int index = number - 1;

            if (selected.Contains(index))
            {
                Console.WriteLine("Je mag een kaart niet dubbel kiezen.");
                return new List<int>();
            }

            selected.Add(index);
        }

        if (selected.Count == 0 || selected.Count > MaxCardsPlayed)
        {
            Console.WriteLine($"Kies minimaal 1 en maximaal {MaxCardsPlayed} kaarten.");
            return new List<int>();
        }

        return selected;
    }

    private void RemoveSelectedCards(List<int> selected)
    {
        foreach (int index in selected.OrderByDescending(i => i))
        {
            hand.RemoveAt(index);
        }
    }
    #endregion
}
