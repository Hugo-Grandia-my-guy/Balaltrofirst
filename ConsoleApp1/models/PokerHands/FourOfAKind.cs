public class FourOfAKind : PokerHand
{
    public FourOfAKind()
    {
        HandName = "Four of a Kind";
        BaseChips = 60;
        Mult = 7;
    }

    public override bool IsMatch(List<Card> cards)
    {
        return cards
            .GroupBy(c => c.Value)
            .Any(g => g.Count() == 4);
    }
}
