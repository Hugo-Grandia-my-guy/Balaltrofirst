public abstract class PokerHand
{
    public string HandName { get; protected set; }
    public int BaseChips { get; protected set; }
    public int Mult { get; protected set; }

    public abstract bool MatchSuit(List<Card> cards);
}
// Example of a specific poker hand implementation