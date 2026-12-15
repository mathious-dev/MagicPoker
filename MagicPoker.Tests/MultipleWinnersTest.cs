namespace MagicPoker.Tests;

using MagicPoker.Game;
using MagicPoker.Game.CalculationOfCoins;
using MagicPoker.Models;
using MagicPoker.Game.CalculationOfCoins;
public class MultipleWinnersTest
{
    [Fact]
    public void TestMultipleWinners()
    {
        // Arrange
        var alice = new Player { Name = "Alice", BetOfTheRound = 100 ,Coin=0};
        var bob = new Player { Name = "Bob", BetOfTheRound = 300 ,Coin=0};
        var charlie = new Player { Name = "Charlie", BetOfTheRound = 500 ,Coin=0};
        var arthur = new Player { Name = "Arthur", BetOfTheRound = 600 ,Coin=400};
        var allPlayers=new List<Player>{alice,bob,charlie,arthur};
        var winner=alice;
        var otherWinners=new List<Player>{bob,charlie};
        
        // Act
        var consoleDisplay=new ConsoleDisplay();
        var gameEngine=new GameEngine(consoleDisplay);
        var calculationOfCoins= new ClassicCalculationOfCoins(consoleDisplay);
        calculationOfCoins.MultiplePLayersWin(otherWinners,winner,allPlayers);

        // Assert
        Assert.Equal(134, alice.Coin);
        Assert.Equal(433, bob.Coin);
        Assert.Equal(833, charlie.Coin);
        Assert.Equal(500, arthur.Coin);
    }
}
