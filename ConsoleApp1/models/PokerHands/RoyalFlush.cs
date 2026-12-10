using ConsoleApp1.models;
using System.Collections.Generic;
using System.Linq;

public class RoyalFlush : PokerHand
{
    public RoyalFlush()
    {
        HandName = "Royal Flush";
        BaseChips = 100;
        Mult = 8;
    }

    public override bool IsMatch(List<Card> cards)
    {
        if (cards == null || cards.Count != 5)
            return false;

        bool isRoyal = cards
            .Select(c => (int)c.Value)
            .OrderBy(v => v)
            .SequenceEqual(new[] { 10, 11, 12, 13, 14 });

        return isRoyal && SuitHelper.IsFlush(cards);
    }
}