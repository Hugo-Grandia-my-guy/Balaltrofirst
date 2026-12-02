public class StraightFlush : PokerHand
{
    public StraightFlush()
    {
        HandName = "Straight Flush";
        BaseChips = 80;
        Mult = 8;
    }

    public override bool IsMatch(List<Card> cards)
    {
        if (!new Flush().IsMatch(cards))
            return false;

        return new Straight().IsMatch(cards);
    }
}