
using ConsoleApp1;
using ConsoleApp1.models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class CardTests
{
    [DataTestMethod]
    [DataRow(Value.Ace, Suit.Spades, (int)Value.Ace, "A", "A of Spades")]
    [DataRow(Value.King, Suit.Hearts, (int)Value.King, "K", "K of Hearts")]
    [DataRow(Value.Queen, Suit.Clubs, (int)Value.Queen, "Q", "Q of Clubs")]
    [DataRow(Value.Jack, Suit.Hearts, (int)Value.Jack, "J", "J of Hearts")]
    [DataRow(Value.Two, Suit.Diamonds, (int)Value.Two, "2", "2 of Diamonds")]
    public void Card_ShouldHaveCorrectProperties(
        Value value,
        Suit suit,
        int expectedChips,
        string expectedRank,
        string expectedString)
    {
        Card card = new Card(value, suit);

        Assert.AreEqual(expectedChips, card.Chips);
        Assert.AreEqual(expectedRank, card.RankName);
        Assert.AreEqual(expectedString, card.ToString());
    }
}