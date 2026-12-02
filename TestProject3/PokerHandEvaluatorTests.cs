using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System;
using ConsoleApp1;
[TestClass]
public class PokerHandEvaluatorTests
{
    private readonly PokerHandEvaluator evaluator = new();

    [TestMethod]
    public void Pair_ShouldReturnPair()
    {
        // Arrange 
        var cards = new List<Card>
        {
            new Card(Value.Five, Suit.Clubs),
            new Card(Value.Five, Suit.Hearts),
            new Card(Value.Two, Suit.Spades),
            new Card(Value.Eight, Suit.Diamonds),
            new Card(Value.King, Suit.Clubs)
        };

        // Act 
        var result = evaluator.Evaluate(cards);

        // Assert 
        Assert.AreEqual("Pair", result.HandName);
        Assert.AreEqual(10, result.BaseChips);
        Assert.AreEqual(2, result.Mult);
    }

    [TestMethod]
    public void Flush_ShouldReturnFlush()
    {
        // Arrange 
        var cards = new List<Card>
        {
            new Card(Value.Two, Suit.Hearts),
            new Card(Value.Five, Suit.Hearts),
            new Card(Value.Seven, Suit.Hearts),
            new Card(Value.Nine, Suit.Hearts),
            new Card(Value.King, Suit.Hearts)
        };

        // Act 
        var result = evaluator.Evaluate(cards);

        // Assert 
        Assert.AreEqual("Flush", result.HandName);
    }

    [TestMethod]
    public void Straight_ShouldReturnStraight()
    {
        // Arrange 
        var cards = new List<Card>
        {
            new Card(Value.Five, Suit.Clubs),
            new Card(Value.Six, Suit.Hearts),
            new Card(Value.Seven, Suit.Spades),
            new Card(Value.Eight, Suit.Diamonds),
            new Card(Value.Nine, Suit.Clubs)
        };

        // Act 
        var result = evaluator.Evaluate(cards);

        // Assert 
        Assert.AreEqual("Straight", result.HandName);
    }

    [TestMethod]
    public void EmptyHand_ShouldReturnHighCard()
    {
        // Arrange
        var cards = new List<Card>();

        // Act
        var result = evaluator.Evaluate(cards);

        // Assert
        Assert.AreEqual("High Card", result.HandName);
        Assert.AreEqual(5, result.BaseChips);
        Assert.AreEqual(1, result.Mult);
    }
}