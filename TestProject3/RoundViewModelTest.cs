
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ConsoleApp1.models;
using ConsoleApp1.ViewModels;

[TestClass]
public class RoundViewModelTests
{
    [TestMethod]
    public void Constructor_ShouldReceiveRound()
    {
        // Arrange
        var round = new Round();

        // Act
        var viewModel = new RoundViewModel(round);

        // Assert
        Assert.IsNotNull(viewModel);
    }

    [TestMethod]
    public void RetrieveData_ShouldCopyScore()
    {
        // Arrange
        var round = new Round();
        round.Score = 150;

        var viewModel = new RoundViewModel(round);

        // Act
        viewModel.RetrieveData();

        // Assert
        Assert.AreEqual(150, viewModel.Score);
    }

    [TestMethod]
    public void RetrieveData_ShouldCopyHandsLeft()
    {
        // Arrange
        var round = new Round();
        round.HandsLeft = 2;

        var viewModel = new RoundViewModel(round);

        // Act
        viewModel.RetrieveData();

        // Assert
        Assert.AreEqual(2, viewModel.HandsLeft);
    }

    [TestMethod]
    public void RetrieveData_ShouldCopyDiscardsLeft()
    {
        // Arrange
        var round = new Round();
        round.DiscardsLeft = 1;

        var viewModel = new RoundViewModel(round);

        // Act
        viewModel.RetrieveData();

        // Assert
        Assert.AreEqual(1, viewModel.DiscardsLeft);
    }

    [TestMethod]
    public void TargetScore_ShouldBe300()
    {
        // Arrange
        var round = new Round();
        var viewModel = new RoundViewModel(round);

        // Assert
        Assert.AreEqual(300, viewModel.TargetScore);
    }
}
