using ConsoleApp1.models;
using System.Collections.Generic;
using System.Linq;

public class Straight : PokerHand
{
    public Straight()
    {
        HandName = "Straight";
        BaseChips = 30;
        Mult = 4;
    }

    public override bool MatchSuit(List<Card> cards)
    {
        if (cards == null || cards.Count != 5)
            return false;

        var values = cards
            .Select(c => (int)c.Value)
            .OrderBy(v => v)
            .ToList();

        // Geen dubbele kaartwaarden
        if (values.Distinct().Count() != 5)
            return false;

        // Normale Straight, bijvoorbeeld 5-6-7-8-9
        bool normalStraight = values.Last() - values.First() == 4;

        // Aas als laagste kaart: A-2-3-4-5
        bool aceLowStraight = values.SequenceEqual(new[] { 2, 3, 4, 5, 14 });

        return normalStraight || aceLowStraight;
    }
}