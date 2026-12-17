using ConsoleApp1.models;
using System.Collections.Generic;
using System.Linq;

public class Flush : PokerHand
{
    public Flush()
    {
        HandName = "Flush";
        BaseChips = 15;
        Mult = 4;
    }

    public override bool MatchSuit(List<Card> cards)
    {
        if (cards == null || cards.Count != 5)
            return false;

        return cards.Any(c => cards.All(card => card.MatchSuit(c.Suit)));
    }
}
