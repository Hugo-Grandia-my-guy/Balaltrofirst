using ConsoleApp1.models;
using System.Collections.Generic;
using System.Linq;

public class StraightFlush : PokerHand
{
    public StraightFlush()
    {
        HandName = "Straight Flush";
        BaseChips = 75;
        Mult = 8;
    }

    public override bool IsMatch(List<Card> cards)
    {
        if (cards == null || cards.Count != 5)
            return false;

        var values = cards
            .Select(c => (int)c.Value)
            .OrderBy(v => v)
            .ToList();

        bool isStraight = values
            .Distinct()
            .Count() == 5 &&
            values.Last() - values.First() == 4;

        return isStraight && SuitHelper.IsFlush(cards);
    }
}