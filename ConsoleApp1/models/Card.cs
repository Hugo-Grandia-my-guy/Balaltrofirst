using ConsoleApp1.models;

public class Card : ICard
{
    public Value Value { get; set; }
    public Suit Suit { get; set; }

    public int Chips { get; set; }

    public virtual bool MatchSuit(Suit Suit)
    {
        return this.Suit == Suit;
    }

    public Card(Value value, Suit suit)
    {
        Value = value;
        Suit = suit;
        Chips = (int)value;
    }

    public string RankName
    {
        get
        {
            return Value switch
            {
                Value.Jack => "J",
                Value.Queen => "Q",
                Value.King => "K",
                Value.Ace => "A",
                _ => ((int)Value).ToString()
            };
        }
    }
}