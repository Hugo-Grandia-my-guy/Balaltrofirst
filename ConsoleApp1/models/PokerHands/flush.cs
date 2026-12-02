public class Flush : PokerHand
{
    public Flush()
    {
        HandName = "Flush";
        BaseChips = 35;
        Mult = 4;
    }

    public override bool IsMatch(List<Card> cards)
    {
        return cards
            .GroupBy(c => c.Suit)
            .Any(g => g.Count() == cards.Count);
    }
}