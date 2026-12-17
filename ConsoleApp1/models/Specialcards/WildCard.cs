
using ConsoleApp1.models;

namespace ConsoleApp1.models.Specialcards;

public class WildCard : Card
{
    public WildCard(Value value, Suit suit)
        : base(value, suit)
    {
    }

    public override bool MatchSuit(Suit suit)
    {
        return true;
    }
}