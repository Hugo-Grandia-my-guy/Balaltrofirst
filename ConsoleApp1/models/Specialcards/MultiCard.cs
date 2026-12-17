public class MultiCard : Card
{
    public int BonusMult { get; }

    public MultiCard(Value value, Suit suit, int bonusMult)
        : base(value, suit)
    {
        BonusMult = bonusMult;
    }

    public override string ToString()
    {
        return $"{base.ToString()} [MULT +{BonusMult}]";
    }
}

