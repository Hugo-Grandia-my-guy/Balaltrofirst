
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
        MultCard card = new MultCard(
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
        MultCard card = new MultCard(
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
        MultCard card = new MultCard(
            Value.Two,
            Suit.Hearts,
            4
        );

        // Act
        int result = card.BonusMult;

        // Assert
        Assert.AreEqual(4, result);
    }
}
