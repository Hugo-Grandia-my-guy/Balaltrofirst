public class MultiCard : Card
{
    public int BonusMult { get; set; }

    public MultiCard(Value value, Suit suit, int bonusMult)
        : base(value, suit)
    {
        BonusMult = bonusMult;
    }
}

