
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ConsoleApp1.models;

[TestClass]
public class RoundTests
{
    private Round CreateRound()
    {
        var deck = new Deck();
        return new Round(deck);
    }

    [TestMethod]
    public void NewRound_ShouldStartWithZeroScore()
    {
        var round = CreateRound();

        Assert.AreEqual(0, round.Score);
    }

    [TestMethod]
    public void NewRound_ShouldHaveFiveHandsLeft()
    {
        var round = CreateRound();

        Assert.AreEqual(5, round.HandsLeft);
    }

    [TestMethod]
    public void NewRound_ShouldHaveThreeDiscardsLeft()
    {
        var round = CreateRound();

        Assert.AreEqual(3, round.DiscardsLeft);
    }

    [TestMethod]
    public void StartNewRound_ShouldResetScoreAndHands()
    {
        var round = CreateRound();

        round.Score = 250;
        round.HandsLeft = 1;
        round.DiscardsLeft = 0;

        round.StartNewRound();

        Assert.AreEqual(0, round.Score);
        Assert.AreEqual(5, round.HandsLeft);
        Assert.AreEqual(3, round.DiscardsLeft);
    }

    [TestMethod]
    public void StartNewRound_ShouldResetDeckTo52Cards()
    {
        var deck = new Deck();
        var round = new Round(deck);

        for (int i = 0; i < 8; i++)
        {
            deck.Draw();
        }

        Assert.AreEqual(44, round.RemainingCards);

        round.StartNewRound();

        Assert.AreEqual(52, round.RemainingCards);
    }
}
