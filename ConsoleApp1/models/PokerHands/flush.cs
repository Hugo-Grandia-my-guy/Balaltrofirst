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

        return cards
            .GroupBy(c => c.Suit)
            .Any(g => g.Count() == cards.Count);
    }
}