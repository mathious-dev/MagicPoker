namespace MagicPoker.Game.CalculationOfCoins;
using MagicPoker.Interface;
using MagicPoker.Models;
public class ClassicCalculationOfCoins : ICalculationOfCoins
{
    private readonly IGameDisplay _display;
    public ClassicCalculationOfCoins(IGameDisplay display)
    {
        _display=display;
    }
    public ClassicCalculationOfCoins()
    {
        
    }
    //peut être faire un système de caisse spécial avec les jetons restants
    public void MultiplePLayersWin(List<Player>otherWinners,Player winner,List<Player> allPlayers)
    {
        var allWinners=new List<Player>();
        allWinners.AddRange(otherWinners);
        allWinners.Add(winner);
        var totalCoinsWonByWinner=new Dictionary<Player,int>();
        //sécurité pour éviter une exception
        foreach (Player w in allWinners)
        {
            totalCoinsWonByWinner[w] = 0;
        }
        _display.MultiplePLayersWinConsole(allWinners.Count());
        //On trie les joueurs de la plus petite mise à la plus grande
        var allWinnersOrderByAscendingBet=allWinners.OrderBy(p=>p.BetOfTheRound).ToList();
        var QueueAllWinnersRemainingToPay=new Queue<Player>(allWinners.OrderBy(p=>p.BetOfTheRound).ToList());
        int lastCoins=0;
        int previousBet=0;

        //On va fonctionner par palier de jetons 
        //Par exemple de 0-100 puis 100-300 etc
        //Chaque palier on va donner à tous les joueurs du dessus leur part puis enlever le joueur du palier qu'on traite de la queue
        //Ainsi il ne pourra pas bénéficier de jetons qu'il n'a pas droit
        while(QueueAllWinnersRemainingToPay.Count>0)
        {
            //slicePot sera le montant gagné par le joueur
            int slicePot=0;
            
            int countPlayer=QueueAllWinnersRemainingToPay.Count;
            Player currentWinner=QueueAllWinnersRemainingToPay.Peek();
            //Montant de la mise du joueur moins celle du palier précédant
            //Exemple si c'est le premier avec 100 le calcul sera 100-0
            //slice représente le palier
            int slice = currentWinner.BetOfTheRound - previousBet; 
            if(slice>0)
            {
                foreach(Player player in allPlayers)
                { 
                    //On regarde combien il reste au joueur en mise en soustrayant avec la mise du joueur gagnant précédant
                    int remainingBet = Math.Max(0, player.BetOfTheRound - previousBet);
                    //Si le joueur a 0 à donner on prendra le 0 pour être sûr de ne pas avoir des faux jetons qui s'ajoutent
                    //Pareil si jamais le gagnant qu'on est en train d'analyser a moins de jetons que le joueur qu'on analyse
                    //Par exemple si slice = 100 et remainingBet = 300, on prend le 100 sinon on aura des faux jetons qui s'ajouteront
                    int contribution = Math.Min(remainingBet, slice);
                    slicePot += contribution;
                    
                }
                (slicePot,int lastCoinsToAdd)=CalculateCoinsPartForMultipleWinner(countPlayer,slicePot);
                lastCoins+=lastCoinsToAdd;
                //On va donner à tous les joueurs la part du premier palier et ainsi de suite
                foreach (Player winnerAddCoins in QueueAllWinnersRemainingToPay)
                {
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
    //méthode pour savoir combien le gagnant peut obtenir en jetons si jamais plusieurs joueurs all-in
    public int CalculateCoinsWin(Player winner,List<Player> allPlayers)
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
    public void GiveBackBetToTheHigherBet(int BiggestBetFromWinners,List<Player>listLoserPlayers)
    {
        foreach(Player loser in listLoserPlayers )
        {
            int amountBack=loser.BetOfTheRound-BiggestBetFromWinners;
            _display.CoinsBackToHigherBets(loser,amountBack);
            loser.AddCoins(amountBack);
        }
    }
    public (int,int) CalculateCoinsPartForMultipleWinner(int countPlayer,int amountCoins)
    {
        int amount=amountCoins/countPlayer;
        int lastCoins=amountCoins % countPlayer;
        return (amount,lastCoins);
    }
}
