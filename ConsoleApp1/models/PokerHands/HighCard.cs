public class HighCard : PokerHand
{
    public HighCard()
    {
        HandName = "High Card";
        BaseChips = 5;
        Mult = 1;
    }

    public override bool IsMatch(List<Card> cards)
    {
        return cards != null && cards.Count > 0;
    }
}