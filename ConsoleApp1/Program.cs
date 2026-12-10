using ConsoleApp1;
using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Game game = new Game();
        game.Start();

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

        Deck deck = new Deck(factory);
    }

}
