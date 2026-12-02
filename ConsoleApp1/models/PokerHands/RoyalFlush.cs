using ConsoleApp1.models.PokerHands;

public class RoyalFlush : PokerHand
{
    public RoyalFlush()
    {
        HandName = "Royal Flush";
        BaseChips = 100;
        Mult = 8;
    }

    public override bool IsMatch(List<Card> cards)
    {
        if (!new StraightFlush().IsMatch(cards))
            return false;

        var ranks = cards
            .Select(c => (int)c.Value)
            .Distinct()
            .OrderBy(x => x)
            .ToList();

        return ranks.Contains(10) && ranks.Contains(14);
    }
}