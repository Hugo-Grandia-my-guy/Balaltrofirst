public class HighCard : PokerHand
{
    public HighCard()
    {
        HandName = "High Card";
        BaseChips = 5;
        Mult = 1;
    }

    public override bool MatchSuit(List<Card> cards)
    {
        if (cards == null || cards.Count != 1)
            return false;

        return cards != null && cards.Count > 0;
    }
}