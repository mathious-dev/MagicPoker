using MagicPoker.Models;
using MagicPoker.Models.card;
using MagicPoker.Models.bot;
using MagicPoker.Interface;
namespace MagicPoker.Game;

public class GameEngine
{
    //Variables de stockage du contrat (interface)
    private readonly IGameDisplay _display;
    private readonly IActionUser _actionUser;
    private  IHandEvaluator _handEvaluator;
    public int MainPot=0;
    //On stocke ensuite dans les variable du constructeur pour des raisons de sécurité et surtout éviter des bugs
    public GameEngine(IGameDisplay display,IHandEvaluator handEvaluator,IActionUser actionUser)
    {
        _display=display;
        _handEvaluator=handEvaluator;
        _actionUser=actionUser;
    }
    public GameEngine(IGameDisplay display)
    {
        _display = display;
    }
    public void SetHandEvaluator(IHandEvaluator newEvaluator)
    {
        _handEvaluator = newEvaluator;
    }
    //peut être faire un système de caisse spécial avec les jetons restants
    public void MultiplePLayersWin(List<Player>otherWinners,Player winner,List<Player> allPlayers)
    {
        var allWinners=new List<Player>();
        allWinners.AddRange(otherWinners);
        allWinners.Add(winner);
        var totalCoinsWonByWinner=new Dictionary<Player,int>();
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
                totalCoinsWonByWinner[currentWinner]=slicePot;
                //On va donner à tous les joueurs la part du premier palier et ainsi de suite
                foreach(Player winnerAddCoins in QueueAllWinnersRemainingToPay)
                {
                    winnerAddCoins.AddCoins(slicePot);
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
    public List<Player> RemoveLoserPlayer(List<Player> players)
    {
        var newListPlayer=new List<Player>();
        foreach(Player player in players)
        {
            if(player.Coin>0)
                newListPlayer.Add(player);
            else
                _display.PlayerEliminate(player);
        }
        return newListPlayer;
    }
    public void WhoWinGame(List<Player> allPlayers,List<Card> mainCards)
    {
        string? combination;
        (var winner,var otherWinners,combination)=_handEvaluator.WhoWin(allPlayers,mainCards);
        _display.Winner(winner,combination);
        if(otherWinners.Any())
            MultiplePLayersWin(otherWinners,winner,allPlayers);
        else
        {
            var amountCoinsWin=CalculateCoinsWin(winner,allPlayers);
            winner.AddCoins(amountCoinsWin);  
        }
    }

    //méthode pour savoir combien le gagnant peut obtenir en jetons si jamais plusieurs joueurs all-in
    public int CalculateCoinsWin(Player winner,List<Player> allPlayers)
    {
        int betOfWinner=winner.BetOfTheRound;
        int countPlayerWithBiggerBetOrEqualBet=1;
        int amountCoinsWinWithSmallerAllIn=0;
        var listPlayers=allPlayers.Where(p=>p!=winner).ToList();
        foreach(Player player in listPlayers)
        {
            if(player.BetOfTheRound>=betOfWinner)
            {
                countPlayerWithBiggerBetOrEqualBet++;
                if(player.BetOfTheRound>betOfWinner)
                    player.AddCoins(player.BetOfTheRound-betOfWinner);
            }
            else
                amountCoinsWinWithSmallerAllIn+=player.BetOfTheRound;
        }
        return amountCoinsWinWithSmallerAllIn+(betOfWinner*countPlayerWithBiggerBetOrEqualBet);
    }
    public void Init(List<Bot>bots)
    {
        Random randomLevel=new Random();
        for(int i=1;i<=GameConfig.NumberBots;i++)
        {
            int randomNumber=Random.Shared.Next(1,4);
            Bot bot=randomNumber switch
            {
                // 1=>new EasyBot(_display){Name="bot"+i},
                // 2=>new MiddleBot(_display){Name="bot"+i},
                // _=>new HardBot(_display){Name="bot"+i}
                1=>new EasyBot{Name="bot"+i},
                2=>new MiddleBot{Name="bot"+i},
                _=>new HardBot{Name="bot"+i}
            };
            bots.Add(bot);
        }

        _display.GameStart();
        foreach(Bot bot in bots)
        {
            _display.InitGameStart(bot);
            bot.OnMoneyBet+=AddBetOnMainPot;
        }
    }
    public  void AddBetOnMainPot(int amountBet)
    {
        MainPot+=amountBet;
    }
    public void Game(List<Player>allPlayers,Player player,int minBet,int countRound,Random randomBigBinder,GameEngine gameEngine)
    {
        int indexPlayerBigBind=0;
        while(allPlayers.Count(p=>p.Coin>0)>1&&allPlayers.Contains(player))
        {
            if(countRound==1)
                indexPlayerBigBind=randomBigBinder.Next(0,allPlayers.Count());  
            _display.ShowNumberRound(countRound);
            gameEngine.Round(allPlayers,minBet,indexPlayerBigBind,player,gameEngine);//quand tous les tours sont finis
            allPlayers=gameEngine.RemoveLoserPlayer(allPlayers);
            if(indexPlayerBigBind+1<allPlayers.Count())
                indexPlayerBigBind++;
            else
                indexPlayerBigBind=0;
            countRound++;
            double newBetMin=countRound/10;
            if(newBetMin<1)
                minBet=50;
            else
                //Mettre un int et important ici car on oblige vraiment à augmenter tous les 10 rounds
                minBet=50*((int)newBetMin+1);
            foreach(Player p in allPlayers)
            {
                p.DefaultFields();
            }
        }
        if(!allPlayers.Contains(player))
            _display.PlayerLoseMessage();
        else
            _display.PlayerWinMessage();
    }
    public void Round(List<Player>allPlayers,int minBet,int indexBigBindPlayer,Player humanPlayer,GameEngine gameEngine)
    {
        var listCards=new List<Card>();
        var listCardsOnTable=new List<Card>();
        int handTour=1;
        var firstPlayerToPlay=new Player();
        var listTurnPlayer=new Queue<Player>();
        listCards=Deck.GeneralDeckCard();
        Deck.GiveCardsStart(allPlayers,listCards);
        while(handTour<5 &&allPlayers.Count(p=>!p.HasFolded)>1)
        {
            _display.NumberTour(handTour);
            if(humanPlayer.Name!=null)//si l'humain est toujours là 
                _display.ShowPlayerCard(humanPlayer);
            Deck.GiveCardOnTable(handTour,listCards,listCardsOnTable);
            _display.ShowCardOnTable(listCardsOnTable);
            if (allPlayers.Count(p => !p.HasFolded && !p.AllIn) > 1)
            {
                //Partie de la méthode pour savoir qui va faire la petite et grosse mise de départ
                if(handTour==1)
                {
                    _display.ShowFirstMinBet();
                    if(indexBigBindPlayer==0)
                    {
                        allPlayers.First().Bet(minBet);
                        _display.PlayerFirstBet(allPlayers.First(),minBet);
                        allPlayers.Last().Bet(minBet/2);
                        _display.PlayerFirstBet(allPlayers.Last(),minBet/2);
                    }
                    else
                    {
                        allPlayers[indexBigBindPlayer].Bet(minBet);
                        _display.PlayerFirstBet(allPlayers[indexBigBindPlayer],minBet);
                        allPlayers[indexBigBindPlayer-1].Bet(minBet/2);
                         _display.PlayerFirstBet(allPlayers[indexBigBindPlayer-1],minBet/2);
                    }
                }

                listTurnPlayer=MakePlayerQueue(handTour,indexBigBindPlayer,allPlayers);
                while(allPlayers.Count(p => !p.HasFolded) > 1&&listTurnPlayer.Count>0)
                {
                    Player player=listTurnPlayer.Dequeue();
                    //sécurité
                    if(player.AllIn||player.HasFolded)
                        continue;// On passe directement au joueur suivant
                    else
                        _display.ShowMinBet(minBet);
                    if(player is Bot bot)
                    {
                        bot.BotAction(minBet,listCardsOnTable,player);
                        minBet=ValidationBetForBotAndPlayerOrBetMore(bot,minBet,listTurnPlayer,allPlayers);
                    }
                    else
                    {
                        _display.AskPlayerWhatDoesHeWantToDo();
                        _actionUser.ChoiceUser(minBet,allPlayers,humanPlayer);
                        minBet=ValidationBetForBotAndPlayerOrBetMore(player,minBet,listTurnPlayer,allPlayers);
                    }
                }
            }
            var activePlayersThisRound = allPlayers.Where(p => !p.HasFolded).ToList();//répétition
            if(handTour==4||allPlayers.All(p=>p.AllIn))
                _display.EveryPlayerInGameShowCard(activePlayersThisRound);
            handTour++;
            foreach(Player p in allPlayers)
            {
                p.BetOfTheTour = 0;
            }
            _display.ShowMainPot(MainPot);
        }
        var finalActivePlayers = allPlayers.Where(p => !p.HasFolded).ToList();//répétition
        WhoWinGame(finalActivePlayers,listCardsOnTable);
        MainPot=0;
    }
    public int ValidationBetForBotAndPlayerOrBetMore(Player player,int minBet,Queue<Player>listPlayersPlaying,List<Player>allPlayers)
    {
        if(!player.AllIn&&player.BetOfTheRound<minBet)
        {
            player.PlayerSleep(); 
            _display.PlayerSleepConsole(player);
        }
        else if(player.BetOfTheRound>minBet)
        {
            if(player.AllIn)
               _display.PlayerAllInConsole(player); 
            int previousMinbet=minBet;
            int addedToBet=player.BetOfTheRound-previousMinbet;
            minBet=player.BetOfTheRound;
            _display.PlayerBet(player,addedToBet);
            _display.PlayerWatchBet(player);
            ReturnPlayerIntoQueueBecauseOfRaiseBet(listPlayersPlaying,allPlayers,player);
        }
        else if(player.BetOfTheRound==minBet)
        {
            if(player.BetOfTheTour==0)
                _display.PlayerCheck(player);
            else
            {
                _display.PlayerFollowBet(player);
                _display.PlayerShowBetOfTheRound(player); 
            }
        }
        return minBet;
    }
    public void ReturnPlayerIntoQueueBecauseOfRaiseBet(Queue<Player>listPlayersPlaying,List<Player>allPlayers,Player playerRaising)
    {
        var secondListAllPlayer=new List<Player>();
        //On va prendre tous les joueurs après celui qui a mis une plus grosse mise et ne pas prendre ce joueur en question
        int raisingIndex=allPlayers.IndexOf(playerRaising);
        //sécurité
        if (allPlayers == null || allPlayers.Count == 0 || raisingIndex < 0)
            return;
        
        secondListAllPlayer=new List<Player>(allPlayers.Skip(raisingIndex+1).Concat(allPlayers.Take(raisingIndex)).Where(p=>p!=playerRaising&&!p.AllIn&&!p.HasFolded));
        listPlayersPlaying.Clear();
        foreach(Player player in secondListAllPlayer)
        {
            listPlayersPlaying.Enqueue(player);
        }
    }
    public Queue<Player> MakePlayerQueue(int handTour,int indexBigBindPlayer,List<Player> allPlayers)
    {
        var playerBigRise=allPlayers[indexBigBindPlayer];
        var listTurnPlayer=new Queue<Player>();
        if(handTour==1)

            //c'est celui après la grosse mise qui doit commencer
            listTurnPlayer=new Queue<Player>(allPlayers.Skip(indexBigBindPlayer+1).Concat(allPlayers.Take(indexBigBindPlayer+1)));
        else
        {
            //c'est celui qui fait la petite mise qui doit commencer
            if(indexBigBindPlayer==0)
                listTurnPlayer=new Queue<Player>(allPlayers.Skip(allPlayers.Count()-1).Concat(allPlayers.Take(allPlayers.Count()-1)));
            else
                listTurnPlayer=new Queue<Player>(allPlayers.Skip(indexBigBindPlayer-1).Concat(allPlayers.Take(indexBigBindPlayer-1)));
        }
        return listTurnPlayer;
    }
}
