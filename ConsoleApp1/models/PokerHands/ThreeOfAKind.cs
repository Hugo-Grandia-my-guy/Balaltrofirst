public class ThreeOfAKind : PokerHand
{
    public ThreeOfAKind()
    {
        HandName = "Three of a Kind";
        BaseChips = 30;
        Mult = 3;
    }

    public override bool IsMatch(List<Card> cards)
    {
        return cards
            .GroupBy(c => c.Value)
            .Any(g => g.Count() == 3);
    }
}
