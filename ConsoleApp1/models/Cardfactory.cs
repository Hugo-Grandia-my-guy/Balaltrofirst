using ConsoleApp1.models.Specialcards;

namespace ConsoleApp1.models;

public class CardFactory
{
    private readonly Random random = new();

    public Card Create(Value value, Suit suit)
    {
        int chance = random.Next(100);

        if (chance < 10)
            return new BonusCard(value, suit);

        if (chance < 15)
            return new MultiCard(value, suit, 2);

        if (chance < 18)
            return new Glass(value, suit, 2);

        if (chance < 23)
            return new WildCard(value, suit);

        return new Card(value, suit);
    }
}
/*Kaarttype	Kans
BonusCard   10%
MultiCard	5%
Glass	3%
Normale Card	82%
*/
