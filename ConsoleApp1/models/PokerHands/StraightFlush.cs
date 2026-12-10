public class StraightFlush : PokerHand
{
    public StraightFlush()
    {
        HandName = "Straight Flush";
        BaseChips = 25;
        Mult = 8;
    }

    public override bool IsMatch(List<Card> cards)
    {
        if (cards == null || cards.Count != 5)
            return false;

        if (!new Flush().IsMatch(cards))
            return false;

        return new Straight().IsMatch(cards);
    }
}