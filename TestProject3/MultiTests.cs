
using System;
using ConsoleApp1;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class MultCardTests
{
    [TestMethod]
    public void MultCard_ShouldHaveBonusMult4()
    {
        // Arrange
        MultiCard card = new MultiCard(
            Value.Two,
            Suit.Hearts,
            4
        );

        // Act
        int bonus = card.BonusMult;

        // Assert
        Assert.AreEqual(4, bonus);
    }

    [TestMethod]
    public void MultCard_DefaultBonus_ShouldBe4()
    {
        // Arrange
        MultiCard card = new MultiCard(
            Value.Two,
            Suit.Hearts,
            4
        );

        // Act
        int bonus = card.BonusMult;

        // Assert
        Assert.AreEqual(4, bonus);
    }

    [TestMethod]
    public void MultCard_ShouldHaveCorrectBonus()
    {
        // Arrange
        MultiCard card = new MultiCard(
            Value.Two,
            Suit.Hearts,
            4
        );

        // Act
        int result = card.BonusMult;

        // Assert
        Assert.AreEqual(4, result);
    }
    [TestMethod]
    public void Constructor_ShouldSetBonusMult()
    {
        var card = new MultiCard(Value.Two, Suit.Hearts, 4);

        Assert.AreEqual(4, card.BonusMult);
    }

    [TestMethod]
    public void Constructor_ShouldSetCorrectValue()
    {
        var card = new MultiCard(Value.King, Suit.Spades, 3);

        Assert.AreEqual(Value.King, card.Value);
    }

    [TestMethod]
    public void Constructor_ShouldSetCorrectSuit()
    {
        var card = new MultiCard(Value.Ace, Suit.Diamonds, 2);

        Assert.AreEqual(Suit.Diamonds, card.Suit);
    }
}
