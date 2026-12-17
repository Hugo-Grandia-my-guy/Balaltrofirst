public class TwoPair : PokerHand
{
    public TwoPair()
    {
        HandName = "Two Pair";
        
        Mult = 2;
    }

    public override bool MatchSuit(List<Card> cards)
    {
        if (cards == null || cards.Count != 4)
            return false;

        return cards
            .GroupBy(c => c.Value)
            .Count(g => g.Count() == 2) == 2;
    }
}