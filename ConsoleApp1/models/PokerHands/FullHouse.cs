public class FullHouse : PokerHand
{
    public FullHouse()
    {
        HandName = "Full House";
        BaseChips = 40;
        Mult = 4;
    }

    public override bool IsMatch(List<Card> cards)
    {
        var groups = cards
            .GroupBy(c => c.Value)
            .Select(g => g.Count())
            .ToList();

        return groups.Contains(3) && groups.Contains(2);
    }
}
