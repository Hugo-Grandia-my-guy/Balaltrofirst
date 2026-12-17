using ConsoleApp1.models;

public class Card : ICard
{
    public Value Rank { get; }
    public Suit Suit { get; }

    public int Chips { get; set; }

    public virtual bool MatchSuit(Suit Suit)
    {
        return this.Suit == Suit;
    }

    public Card(Value value, Suit suit)
    {
        Rank = rank;
        Suit = suit;
    }

    public virtual int Chips =>
        Rank == Value.Ace ? 11 : Math.Min((int)Rank, 10);

    public string RankName => Rank switch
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