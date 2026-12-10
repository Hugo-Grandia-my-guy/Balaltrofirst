using ConsoleApp1.models;
using System.Collections.Generic;

public class Flush : PokerHand
{
    public Flush()
    {
        HandName = "Flush";
        BaseChips = 15;
        Mult = 4;
    }

    public override bool IsMatch(List<Card> cards)
    {
        if (cards == null || cards.Count != 5)
            return false;

        return SuitHelper.IsFlush(cards);
    }
}
