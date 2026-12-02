
using ConsoleApp1.models;

[TestClass]
public class RoundTests
{
    [TestMethod]
    public void NewRound_ShouldStartWithZeroScore()
    {
        var round = new Round();

        Assert.AreEqual(0, round.Score);
    }

    [TestMethod]
    public void NewRound_ShouldHaveFiveHandsLeft()
    {
        var round = new Round();

        Assert.AreEqual(5, round.HandsLeft);
    }

    [TestMethod]
    public void NewRound_ShouldHaveThreeDiscardsLeft()
    {
        var round = new Round();

        Assert.AreEqual(3, round.DiscardsLeft);
    }

    [TestMethod]
    public void StartNewRound_ShouldResetScoreAndHands()
    {
        var round = new Round();

        round.Score = 250;
        round.HandsLeft = 1;
        round.DiscardsLeft = 0;

        round.StartNewRound();

        Assert.AreEqual(0, round.Score);
        Assert.AreEqual(5, round.HandsLeft);
        Assert.AreEqual(3, round.DiscardsLeft);
    }
}
