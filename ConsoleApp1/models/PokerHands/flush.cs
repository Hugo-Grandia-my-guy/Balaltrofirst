public class Flush : PokerHand
{
    public Flush()
    {
        HandName = "Flush";
        Mult = 4;
    }

    public override bool IsMatch(List<Card> cards)
    {
        return cards
            .GroupBy(c => c.Suit)
            .Any(g => g.Count() == cards.Count);
    }
}