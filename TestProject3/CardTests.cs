using ConsoleApp1;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;


using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class CardTests
{
    [TestMethod]
    public void Ace_ShouldGiveCorrectChips()
    {
        // Arrange
        Card card = new Card(Value.Ace, Suit.Spades);

        // Act
        int result = card.Chips;

        // Assert
        Assert.AreEqual((int)Value.Ace, result);
    }

    [TestMethod]
    public void King_ShouldGiveCorrectChips()
    {
        // Arrange
        Card card = new Card(Value.King, Suit.Hearts);

        // Act
        int result = card.Chips;

        // Assert
        Assert.AreEqual((int)Value.King, result);
    }

    [TestMethod]
    public void Two_ShouldGiveCorrectChips()
    {
        // Arrange
        Card card = new Card(Value.Two, Suit.Clubs);

        // Act
        int result = card.Chips;

        // Assert
        Assert.AreEqual((int)Value.Two, result);
    }

    [TestMethod]
    public void Ace_ShouldHaveCorrectRankName()
    {
        // Arrange
        Card card = new Card(Value.Ace, Suit.Spades);

        // Act
        string result = card.RankName;

        // Assert
        Assert.AreEqual("A", result);
    }

    [TestMethod]
    public void King_ShouldHaveCorrectRankName()
    {
        // Arrange
        Card card = new Card(Value.King, Suit.Hearts);

        // Act
        string result = card.RankName;

        // Assert
        Assert.AreEqual("K", result);
    }

    [TestMethod]
    public void Card_ShouldDisplayCorrectSuit()
    {
        // Arrange
        Card card = new Card(Value.Ace, Suit.Spades);

        // Act
        string result = card.ToString();

        // Assert
        StringAssert.Contains(result, "Spades");
    }
    [TestMethod]
    public void Jack_ShouldHaveRankNameJ()
    {
        var card = new Card(Value.Jack, Suit.Hearts);
        Assert.AreEqual("J", card.RankName);
    }

    [TestMethod]
    public void Queen_ShouldHaveRankNameQ()
    {
        var card = new Card(Value.Queen, Suit.Spades);
        Assert.AreEqual("Q", card.RankName);
    }

    [TestMethod]
    public void King_ShouldHaveRankNameK()
    {
        var card = new Card(Value.King, Suit.Clubs);
        Assert.AreEqual("K", card.RankName);
    }

    [TestMethod]
    public void Ace_ShouldHaveRankNameA()
    {
        var card = new Card(Value.Ace, Suit.Diamonds);
        Assert.AreEqual("A", card.RankName);
    }

    [TestMethod]
    public void ToString_ShouldContainRankAndSuit()
    {
        var card = new Card(Value.Ace, Suit.Spades);

        Assert.AreEqual("A of Spades", card.ToString());
    }
}
