public class ThreeOfAKind : PokerHand
{
    public ThreeOfAKind()
    {
        HandName = "Three of a Kind";
        BaseChips = 10;
        Mult = 3;
    }

    public override bool MatchSuit(List<Card> cards)
    {
        if (cards == null || cards.Count != 3)
            return false;

        return cards
            .GroupBy(c => c.Value)
            .Any(g => g.Count() == 3);
    }
}
