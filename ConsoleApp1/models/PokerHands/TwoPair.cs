public class TwoPair : PokerHand
{
    public TwoPair()
    {
        HandName = "Two Pair";
        BaseChips = 20;
        Mult = 2;
    }

    public override bool IsMatch(List<Card> cards)
    {
        return cards
            .GroupBy(c => c.Value)
            .Count(g => g.Count() == 2) == 2;
    }
}