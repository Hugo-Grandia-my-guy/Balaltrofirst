public class Pair : PokerHand
{
    public Pair()
    {
        HandName = "Pair";
        
        Mult = 2;
    }

    public override bool IsMatch(List<Card> cards)
    {
        return cards
            .GroupBy(c => c.Value)
            .Any(g => g.Count() == 2);
    }
}
