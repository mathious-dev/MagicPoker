using MagicPoker.Models;
using MagicPoker.Models.card;
using MagicPoker.Interface;
using MagicPoker.Models.bot;
namespace MagicPoker;

public class ConsoleDisplay : IGameDisplay
{
    // Ajouter tous les affichages dans cette classe
    public void EveryPlayerInGameShowCard(List<Player> players)
    {
        foreach(Player player in players)
        {
            ShowPlayerCard(player);
        }
    }
    public void ShowMainPot(int mainPot)
    {
        Console.WriteLine($"\nLe pot est de : {mainPot} jetons.");
    }
    /*
    *Méthodes d'affichage qui concerne les joueurs*
    */
    /*
    *Méthode pour qu'un joueur regarde une nouvelle fois ces cartes*
    */
    public void PlayerCheckCard(Player player)
    {
        Console.WriteLine($"\nVos cartes sont ");
        foreach(Card card in player.Deck)
        {
            if(card.Number>10)
                Console.WriteLine($"\n{(FaceCard)card.Number} de {card.Type}");
            else
                Console.WriteLine($"\n{card.Number} de {card.Type}");
        }
    }
    public void PlayerSleepConsole(Player player)
    {
        Console.WriteLine($"\nLe joueur {player.Name} s'est couché");
    }
    public  void HumanPlayerWatchBet(Player player)
    {
        Console.WriteLine($"\t\t\t\tVotre mise totale: {player.BetOfTheRound}");
    }
    public  void PlayerWatchBet(Player player)
    {
        Console.WriteLine($"\t\t\t\tLa mise totale de {player.Name} : {player.BetOfTheRound}");
    }
    public void HumanPlayerAllInConsole()
    {
        Console.WriteLine("\nVous avez tout miser !" );
    }
    public void PlayerAllInConsole(Player player)
    {
        Console.WriteLine($"\nLe joueur {player.Name} a tout miser !" );
    }
    public void PlayerBet(Player player,int amountBetAdded)
    {
        Console.WriteLine($"\t\t\t\tLe joueur {player.Name} mise {amountBetAdded} de plus, donc {player.BetOfTheTour} pour le tour.");
    }
    public void PlayerFirstBet(Player player,int amountBet)
    {
        Console.WriteLine($"\t\t\t\tLe joueur {player.Name} a misé {amountBet}");
    }
    public void PlayerFollowBet(Player player)
    {
        Console.WriteLine($"\nLe joueur {player.Name} suit");
    }

    /*
    *Méthodes d'affichage qui concerne la partie*
    */
    
    public void MultiplePLayersWinConsole(int countPlayer)
    {
        Console.WriteLine($"\n{countPlayer} joueurs ont gagné, le pot est donc partagé");
    }
    public void PlayerEliminate(Player player)
    {
        Console.WriteLine($"\nLe joueur {player.Name} est éliminé");
    }
    public void ShowMenuOption(string[] options)
    {
        int i=1;
        foreach(string option in options)
        {
            Console.WriteLine($"\n{i}.{option}");
            i++;
        }
    }
    public void ExitGame()
    {
        Console.WriteLine("Fin du jeu");
    }
    public void Winner(Player winner,string? combination)
    {
        Console.WriteLine($"\nLe gagnant est {winner.Name} avec la combinaison {combination}");
    }
    public void FirstWinner(Player winner,int lastCoins)
    {
        Console.WriteLine($"\n Le gagnant principal {winner.Name} reçoit les jetons restants qui sont de {lastCoins} jetons");
    }
    public void CoinsWonByPlayers(Dictionary<Player,int> CoinsWonByPlayer)
    {
        foreach(var data in CoinsWonByPlayer)
        {
            Player player=data.Key;
            int coinsWin=data.Value;
            Console.WriteLine($"\nLe gagnant {player.Name} gagne {coinsWin}");
        }
        
    }
    public void CoinsBackToHigherBets(Player loser,int amountBack)
    {
        Console.WriteLine($"\nLe perdant {loser.Name} récupère {amountBack}");
    }
    public void InitGameStart(Bot bot)
    {
        Console.WriteLine($"\nLe bot {bot.Name} a rejoint la partie");
    }
    public void GameStart()
    {
        Console.WriteLine("\nCommencement de la partie.");
    }
    public void ShowAllCombinations()
    {
        Console.WriteLine($"\n1.Flush Royale\nUne suite de chiffre de même couleur allant de l'As jusqu'au valet.\nExemple : ");
        Console.WriteLine($"\n2.Suite Flush\nUne suite de chiffre allant de l'As jusqu'au valet.\nExemple : ");
        Console.WriteLine($"\n3.Carré\n4 cartes du même chiffre.\nExemple : ");
        Console.WriteLine($"\n4.Full\n3 cartes du même chiffre avec une paire.\nExemple : ");
        Console.WriteLine($"\n5.Couleur\nToutes les cartes ont la même couleur.\nExemple : ");
        Console.WriteLine($"\n6.Suite\nUne suite de chiffre.\nExemple : ");
        Console.WriteLine($"\n7.Brelan\n3 cartes du même chiffre.\nExemple : ");
        Console.WriteLine($"\n8.Double paire\n2 paires donc 2 fois des cartes du même chiffre.\nExemple : ");
        Console.WriteLine($"\n9.Paire\n2 cartes du même chiffre.\nExemple : ");
        Console.WriteLine($"\n10.Carte Haute\nLa carte la plus haute de votre deck.\nExemple : ");
    }
    public void ShowInformationFromGameConfig(string[] informations,string[]informationsFromGameConfig)
    {
        int i=0;
        foreach(string information in informations)
        {
            Console.WriteLine($"\n{information} : {informationsFromGameConfig[i]}"); 
            i++;
        }
    }
    public void ShowOptionsForGameConfig(string[] options)
    {
        int i=1;
        foreach(string option in options)
        {
            Console.WriteLine($"\n{i}.{option}");
            i++;
        }
    }
    public void AskUserForEditGameConfiguration()
    {
        Console.WriteLine("\nQue voulez-vous modifier?");
    }
    public void MessageLeavingEditOfGameConfiguration()
    {
        Console.WriteLine("\nFin des modifications...");
    }
    public void NewAmountForGameConfiguration()
    {
        Console.WriteLine("\nNouveau montant : ");
    }
    public void ErrorMessageEditCoins()
    {
        Console.WriteLine("\nLe montant doit être entre 500 et 20000 jetons et un chiffre paire");
    }
    public void ErrorMessageEditAmountBet()
    {
        Console.WriteLine("\nLe montant de mise doit être entre 50 et 10000 ,un chiffre paire et surtout inférieur au pot de base du joueur");
    }
    public void ErrorMessageEditNumberBots()
    {
        Console.WriteLine("\nLe nombre de bots doit être minimum de 2 bots et maximum de 6 bots");
    }
    public void AskUserName()
    {
        Console.WriteLine("\nQuelle est votre nom? ");
    }
    public void ShowNumberRound(int countRound)
    {
        Console.WriteLine($"\n|||||||||||||||||||||||||||||||||||||||||||\nRound : {countRound}");
    }
    public void PlayerLoseMessage()
    {
        Console.WriteLine("Game Over. Vous avez perdu");
    }
    public void PlayerWinMessage()
    {
        Console.WriteLine("Félicitations. Vous avez gagné");
    }
    public void ShowPlayerCard(Player player)
    {

        Console.WriteLine($"\nles cartes du joueur {player.Name} sont ");
        foreach(Card card in player.Deck)
        {
            if(card.Number>10)
                Console.WriteLine($"\n{(FaceCard)card.Number} de {card.Type}");
            else
                Console.WriteLine($"\n{card.Number} de {card.Type}");
        }
    }
    public void NumberTour(int handTour)
    {
        Console.WriteLine($"\n______________________________\nTour {handTour}");
    }
    public void ShowCardOnTable(List<Card> cards)
    {
        if(cards.Any())
        {
            Console.WriteLine($"\nVoici les cartes sur la table\n");
            foreach(Card card in cards)
            {
                if(card.Number>10)
                    Console.WriteLine($"{(FaceCard)card.Number} de {card.Type} ");
                else
                    Console.WriteLine($" {card.Number} de {card.Type}");
            }
        }
    }
    public void AllPlayerInformations(List<Player>allPlayersInGame,int minBet)
    {
        foreach(Player player in allPlayersInGame)
        {
            if(!player.HasFolded)
                PlayerShowBetOfTheRound(player);
            else
                Console.WriteLine($"\n joueur {player.Name} est couché.");
        }
        ShowMinBet(minBet);
    }
    public void ShowMinBet(int minBet)
    {
        Console.WriteLine($"\nLa mise minimal est de {minBet}.");
    }
    public void PlayerCheckCoins(Player player)
    {
        Console.WriteLine($"\nVous avez {player.Coin} jetons");
    }
    public void MessageIfMinBetIsHigherThanCoinOfPlayer(int minBet,Player player)
    {
        Console.WriteLine($"\nLe minimum a miser est de {minBet}, ce qui est supérieur à votre pot {player.Coin} Voulez-vous all-in? \n1.OUI\n2.NON, vous vous couchez");
    }
    public void ErrorMessageFromOption()
    {
        Console.WriteLine("\nVous devez choisir une option !");
    }
    public void MessageForAmountToBet()
    {
        Console.WriteLine("\nEntrez le montant a miser");
    }
    public void ErrorMessageFromBet(int minBet)
    {
        Console.WriteLine($"\nVous devez misez plus ou égal que {minBet} !");
    }
    public void RevokeMessageFromBetWithOption()
    {
        Console.WriteLine("\nAnnuler?\n 1.OUI\n2.NON");
    }
    public void RevokeMessage()
    {
        Console.WriteLine("\nAnnulation...");
    }
    public void ErrorMessageFromBetTooMuchBet()
    {
        Console.WriteLine("\nErreur de montant vous ne pouvez pas mettre plus que votre pot\nVoulez-vous all-in?");
        Console.WriteLine("\n1.OUI\n2.NON");
    }
    public void PlayerShowBetOfTheRound(Player player)
    {
        Console.WriteLine($"\n joueur {player.Name} a misé {player.BetOfTheRound}.");
    }
    public void AskPlayerWhatDoesHeWantToDo()
    {
        Console.Write("\n Que voulez-vous faire?");
    }
    public void ShowFirstMinBet()
    {
        Console.WriteLine("\n\t\t\t\t|||Mise de base|||");
    }
    public void PlayerCheck(Player player)
    {
        Console.Write($"\nLe joueur {player.Name} check");
    }
}
