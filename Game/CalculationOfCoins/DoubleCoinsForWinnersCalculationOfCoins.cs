using MagicPoker.Game;
using MagicPoker.Interface;
using MagicPoker.Models;
namespace MagicPoker;

public class DoubleCoinsForWinnersCalculationOfCoins : BasePokerCalculationOfCoins
{
    public DoubleCoinsForWinnersCalculationOfCoins(IGameDisplay display):base (display){ }
    public override void MultiplePLayersWin(List<Player>otherWinners,Player winner,List<Player> allPlayers)
    {
        var allWinners=new List<Player>();
        allWinners.AddRange(otherWinners);
        allWinners.Add(winner);
        var totalCoinsWonByWinner=new Dictionary<Player,int>();
        foreach (Player w in allWinners)
        {
            totalCoinsWonByWinner[w] = 0;
        }
        _display.MultiplePLayersWinConsole(allWinners.Count());
        var allWinnersOrderByAscendingBet=allWinners.OrderBy(p=>p.BetOfTheRound).ToList();
        var QueueAllWinnersRemainingToPay=new Queue<Player>(allWinners.OrderBy(p=>p.BetOfTheRound).ToList());
        int lastCoins=0;
        int previousBet=0;

        while(QueueAllWinnersRemainingToPay.Count>0)
        {
            int slicePot=0;
            int countPlayer=QueueAllWinnersRemainingToPay.Count;
            Player currentWinner=QueueAllWinnersRemainingToPay.Peek();
            int slice = currentWinner.BetOfTheRound - previousBet; 
            if(slice>0)
            {
                foreach(Player player in allPlayers)
                { 
                    int remainingBet = Math.Max(0, player.BetOfTheRound - previousBet);
                    int contribution = Math.Min(remainingBet, slice);
                    slicePot += contribution;
                }
                (slicePot,int lastCoinsToAdd)=CalculateCoinsPartForMultipleWinner(countPlayer,slicePot);
                lastCoins+=lastCoinsToAdd;
                foreach (Player winnerAddCoins in QueueAllWinnersRemainingToPay)
                {
                    //Sortir cela dans une méthode afin d'éviter de tout recopier 
                    winnerAddCoins.AddCoins(slicePot);
                    totalCoinsWonByWinner[winnerAddCoins] += slicePot;
                }
                previousBet=currentWinner.BetOfTheRound;
            }
            QueueAllWinnersRemainingToPay.Dequeue();
        }
        _display.CoinsWonByPlayers(totalCoinsWonByWinner);
        var listLosersWithHigherBetThanTheBiggestBetFromWinners=allPlayers.Where(p=>!allWinners.Contains(p)&&p.BetOfTheRound>previousBet).ToList();
        GiveBackBetToTheHigherBet(previousBet,listLosersWithHigherBetThanTheBiggestBetFromWinners);
        if(lastCoins>0)
        {
            winner.Coin+=lastCoins;
            _display.FirstWinner(winner,lastCoins);
        }
    }
    public override int CalculateCoinsWin(Player winner,List<Player> allPlayers)
    {
        int betOfWinner=winner.BetOfTheRound;
        int totalWin=0;
        var listPlayers=allPlayers.Where(p=>p!=winner).ToList();
        foreach(Player player in listPlayers)
        {
            totalWin+=Math.Min(player.BetOfTheRound,betOfWinner);
            int giveBackCoins=Math.Max(0,player.BetOfTheRound-betOfWinner);
            if(giveBackCoins>0)
                player.AddCoins(giveBackCoins);
        }
        return totalWin;
    }
    
}
