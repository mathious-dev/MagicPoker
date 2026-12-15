namespace MagicPoker.Tests;
using MagicPoker.Models;
using MagicPoker.Models.card;
using MagicPoker.Game.HandEvaluator;
public class WhoWinReverseTest
{
    [Fact]
    public void ReverseWinnerTest()
    {
        var player1=new Player
        {
            Name="Math",
            Deck =
            [
                new(2,TypeCard.Carreau){},
                new(7,TypeCard.Carreau){}
            ]
        };
        var player2=new Player
        {
            Name="Benoit",
            Deck =
            [
                new(12,TypeCard.Pique){},
                new(14,TypeCard.Carreau){}
            ]
        };
        var listPlayers=new List<Player>();
        listPlayers.Add(player1);
        listPlayers.Add(player2);
        var listCards=new List<Card>()
        {
            new Card(14,TypeCard.Pique),
            new Card(3,TypeCard.Pique) ,
            new Card(8,TypeCard.Pique ) ,
            new Card(5,TypeCard.Pique),
            new Card(10,TypeCard.Coeur) 
        };
        //Act
        var handEvaluator= new ReverseHandEvaluator();
        var (winner,othersWinners,combination)=handEvaluator.WhoWin(listPlayers,listCards);
        //Assert
        Assert.Equal(player1,winner);
        Assert.Equal(Rule.RuleEnum.HighCard.ToString(),combination);
        Assert.Empty(othersWinners);
    }
    
}
