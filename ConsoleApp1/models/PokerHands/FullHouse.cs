public class FullHouse : PokerHand
{
    public FullHouse()
    {
        HandName = "Full House";
        BaseChips = 25;
        Mult = 4;
    }

    public override bool MatchSuit(List<Card> cards)
    {
        if (cards == null || cards.Count != 5)
            return false;

        var groups = cards
            .GroupBy(c => c.Value)
            .Select(g => g.Count())
            .ToList();

        return groups.Contains(3) && groups.Contains(2);
    }
}
