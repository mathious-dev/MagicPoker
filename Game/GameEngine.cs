using MagicPoker.Models;
using MagicPoker.Models.card;
using MagicPoker.Models.bot;
using MagicPoker.Interface;
namespace MagicPoker.Game;

public class GameEngine
{
    //Variables de stockage du contrat (interface)
    private readonly IGameDisplay _display;
    private  IHandEvaluator _handEvaluator;
    public int MainPot=0;
    //On stocke ensuite dans les variable du constructeur pour des raisons de sécurité et surtout éviter des bugs
    public GameEngine(IGameDisplay display,IHandEvaluator handEvaluator)
    {
        _display=display;
        _handEvaluator=handEvaluator;
    }
    public void SetHandEvaluator(IHandEvaluator newEvaluator)
    {
        _handEvaluator = newEvaluator;
    }
    // public void MultiplePLayersWin(int mainPot,List<Player>othersWinners,Player winner,string? combination,List<Card>mainCards)
    // {
    //     var allWinners=new List<Player>();
    //     allWinners.AddRange(othersWinners);
    //     allWinners.Add(winner);
    //     int countPlayer=allWinners.Count();
    //     int amount=mainPot/countPlayer;
    //     int lastCoins=mainPot % countPlayer;
    //     foreach(Player player in allWinners )
    //     {
    //         player.PlayerWin(amount,combination,mainCards);
    //         _display.MultiplePLayersWinConsole(countPlayer);
    //     }
    //     if(lastCoins>0)
    //     {
    //         winner.Coin+=lastCoins;
    //         Console.WriteLine($"\n le gagnant principal {winner} reçoit les jetons restants qui sont de {lastCoins} jetons");
    //     }
    // }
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
    //Ajouter méthode pour donner les jetons
    public void WhoWinGame(List<Player> allPlayers,List<Card> mainCards)
    {
        Player winner = new Player();
        var otherWinners=new List<Player>();
        string? combination;
        (winner,otherWinners,combination)=_handEvaluator.WhoWin(allPlayers,mainCards);
        _display.Winner(winner,combination);
        if(!otherWinners.Any())
            _display.OtherWinners(otherWinners);
    }
    public void Init(List<Bot>bots)
    {
        Random randomLevel=new Random();
        for(int i=1;i<=GameConfig.NumberBots;i++)
        {
            int randomNumber=Random.Shared.Next(1,4);
            Bot bot=randomNumber switch
            {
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
            gameEngine.Round(allPlayers,minBet,indexPlayerBigBind,player);//quand tous les tours sont finis
            if(indexPlayerBigBind+1<allPlayers.Count())
                indexPlayerBigBind++;
            else
                indexPlayerBigBind=0;
            countRound++;
            allPlayers=gameEngine.RemoveLoserPlayer(allPlayers);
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
    public void Round(List<Player>allPlayers,int minBet,int indexBigBindPlayer,Player humanPlayer)
    {
        var listCards=new List<Card>();
        var listCardsOnTable=new List<Card>();
        int handTour=1;
        var firstPlayerToPlay=new Player();
        listCards=Card.GeneralDeckCard();
        GiveCardsStart(allPlayers,listCards);
        while(handTour<5 &&allPlayers.Count(p=>!p.HasFolded)>1)
        {
            int countPlayerPlayed=0;
            Console.ForegroundColor=ConsoleColor.DarkBlue;
            Console.WriteLine($"\n______________________________\nTour {handTour}");
            Console.ResetColor();
            if(humanPlayer.Name!=null)//si l'humain est toujours là 
                humanPlayer.CheckCard();
            GiveCardOnTable(handTour,listCards,listCardsOnTable);
            if (allPlayers.Count(p => !p.AllIn) > 1)
            {
                if(handTour==1)
                {
                    if(indexBigBindPlayer<allPlayers.Count()-1)
                    {
                        allPlayers=allPlayers.Skip(indexBigBindPlayer+1)
                                            .Concat(allPlayers.Take(indexBigBindPlayer+1))
                                            .ToList();   
                    }
                    Console.WriteLine("\n\t\t\t\t|||Mise de base|||");
                    allPlayers.Last().Bet(minBet);
                    allPlayers[allPlayers.Count()-2].Bet(minBet/2);
                }
                while(allPlayers.Count()>countPlayerPlayed&& allPlayers.Count(p => !p.HasFolded) > 1)
                {
                    Console.WriteLine($"\n\t\tLa mise minimal est de : {minBet}");
                    foreach(Player player in allPlayers)
                    {
                        if (countPlayerPlayed >= allPlayers.Count() || allPlayers.Count(p => !p.HasFolded) == 1)
                            break;
                        if(player.AllIn||player.HasFolded)
                        {
                            countPlayerPlayed++;
                            continue;// On passe directement au joueur suivant
                        }
                        if(player is Bot bot)
                        {
                            bot.BotAction(minBet,listCardsOnTable);
                            minBet=ValidationBetForBotAndPlayerOrBetMore(bot,minBet,ref countPlayerPlayed);
                        }
                        else
                        {
                            Console.Write("\n Que voulez-vous faire?");
                            ChoiceUser(minBet,allPlayers,humanPlayer);
                            minBet=ValidationBetForBotAndPlayerOrBetMore(player,minBet,ref countPlayerPlayed);
                        }
                    }
                }
            }
            var activePlayersThisRound = allPlayers.Where(p => !p.HasFolded).ToList();//répétition
            if(handTour==4||allPlayers.All(p=>p.AllIn))
                Player.EveryPlayerInGameShowCard(activePlayersThisRound);
            handTour++;
            foreach(Player p in allPlayers)
            {
                p.BetOfTheTour = 0;
            }
            ShowMainPot();
        }
        var finalActivePlayers = allPlayers.Where(p => !p.HasFolded).ToList();//répétition
        if(finalActivePlayers.Count()==1)
        {
            var winner= new Player();
            winner=finalActivePlayers.First();
            winner.PlayerWin(MainPot,null,listCardsOnTable);
        }
        else
            WhoWin(finalActivePlayers,listCardsOnTable);
        MainPot=0;
    }
}
