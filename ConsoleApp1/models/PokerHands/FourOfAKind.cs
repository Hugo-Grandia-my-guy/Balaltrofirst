public class FourOfAKind : PokerHand
{
    public FourOfAKind()
    {
        HandName = "Four of a Kind";
        BaseChips = 35;
        Mult = 7;
    }

    public override bool MatchSuit(List<Card> cards)
    {
        if (cards == null || cards.Count != 3)
            return false;

        return cards
            .GroupBy(c => c.Value)
            .Any(g => g.Count() == 4);
    }
}
