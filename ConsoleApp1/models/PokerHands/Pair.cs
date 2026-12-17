public class Pair : PokerHand
{
    public Pair()
    {
        HandName = "Pair";
        BaseChips = 10;
        Mult = 2;
    }

    public override bool MatchSuit(List<Card> cards)
    {
        

        return cards
            .GroupBy(c => c.Value)
            .Any(g => g.Count() == 2);
    }
}
