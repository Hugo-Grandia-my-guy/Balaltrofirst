public static class CardRegistration
{
    public static CardFactory CreateFactory()
    {
        CardFactory factory = new CardFactory();

        factory.Register(
            (value, suit) => value == Value.Seven,
            (value, suit) => new BonusCard(value, suit)
        );

        factory.Register(
            (value, suit) => value == Value.Two,
            (value, suit) => new MultCard(value, suit, 2)
        );

        factory.Register(
            (value, suit) => value == Value.Four && suit == Suit.Spades,
            (value, suit) => new Glass(value, suit, 2)
        );

        return factory;
    }
}