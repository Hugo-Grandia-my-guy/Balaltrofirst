using ConsoleApp1.models.Specialcards;

namespace ConsoleApp1.models;

public class CardFactory
{
    private readonly Random random = new();
    // Create a card based on the given value and suit, with a chance to create special cards
    public Card Create(Value value, Suit suit)
    {
        int chance = random.Next(100);

        if (chance < 10)
            return new BonusCard(value, suit);

        if (chance < 15)
            return new MultiCard(value, suit, 2);

        if (chance < 25)
            return new Glass(value, suit, 2);

        if (chance < 35)
            return new WildCard(value, suit);

        return new Card(value, suit);
    }
}

/* Kaart	Kans
BonusCard	10%
MultiCard	5%
Glass	10%
WildCard	10%
Gewone Card	75%
Totaal	100% */
