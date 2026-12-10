public class Straight : PokerHand
{
    public Straight()
    {
        HandName = "Straight";
        BaseChips = 15;
        Mult = 4;
    }

    public override bool IsMatch(List<Card> cards)
    {
        if (cards == null || cards.Count != 5)
            return false;

        var ranks = cards
            .Select(c => (int)c.Value)
            .Distinct()
            .OrderBy(x => x)
            .ToList();

        return ranks.Count >= 5 &&
            ranks.Zip(ranks.Skip(1), (a, b) => b - a)
                 .All(diff => diff == 1);
    }
}