using ConsoleApp1;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;


using Microsoft.VisualStudio.TestTools.UnitTesting;
[TestClass]
public class CardTests
{
    #region Card Chips Tests

    [TestMethod]
    public void Ace_ShouldGiveCorrectChips()
    {
        Card card = new Card(Value.Ace, Suit.Spades);

        int result = card.Chips;

        Assert.AreEqual((int)Value.Ace, result);
    }

    [TestMethod]
    public void King_ShouldGiveCorrectChips()
    {
        Card card = new Card(Value.King, Suit.Hearts);

        int result = card.Chips;

        Assert.AreEqual((int)Value.King, result);
    }

    [TestMethod]
    public void Two_ShouldGiveCorrectChips()
    {
        Card card = new Card(Value.Two, Suit.Clubs);

        int result = card.Chips;

        Assert.AreEqual((int)Value.Two, result);
    }

    #endregion

    #region Card Rank Name Tests

    [TestMethod]
    public void Ace_ShouldHaveCorrectRankName()
    {
        Card card = new Card(Value.Ace, Suit.Spades);

        string result = card.RankName;

        Assert.AreEqual("A", result);
    }

    [TestMethod]
    public void King_ShouldHaveCorrectRankName()
    {
        Card card = new Card(Value.King, Suit.Hearts);

        string result = card.RankName;

        Assert.AreEqual("K", result);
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

    #endregion

    #region Card ToString Tests

    [TestMethod]
    public void Card_ShouldDisplayCorrectSuit()
    {
        Card card = new Card(Value.Ace, Suit.Spades);

        string result = card.ToString();

        StringAssert.Contains(result, "Spades");
    }

    [TestMethod]
    public void ToString_ShouldContainRankAndSuit()
    {
        var card = new Card(Value.Ace, Suit.Spades);

        Assert.AreEqual("A of Spades", card.ToString());
    }

    #endregion
}
