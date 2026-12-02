using MagicPoker.Interface;
using MagicPoker.Models.bot;
using MagicPoker.Models;
using MagicPoker.Game;
namespace MagicPoker;

public class GamePlay
{
    Player player=new Player();
    List<Bot> listBots=new List<Bot>();
    private readonly IGameDisplay _display;
    private readonly IInputPlayer _input;
    public GamePlay(IGameDisplay display,IInputPlayer input)
    {
        _display=display;
        _input=input;
        Menu();
    }
    public void Menu()
    {
        string[] options;
        int choice=1;
        int countGame=1;
        while(choice!=4)
        {
            if(countGame>1)
                options=["Rejouer","Voir les combinaisons possibles","Configuration de jeu","Quitter"];
            else
                options=["Jouer","Voir les combinaisons possibles","Configuration de jeu","Quitter"];
            _display.ShowMenuOption(options);
            choice=_input.IntEnter();
            switch(choice)
            {
                case 1: StartGame();countGame++;break;
                case 2: Combinations();break;
                case 3 :EditSettings();break;
                case 4: _display.ExitGame();break;
            }
        }
    }
    public void StartGame()
    {
        var gameEngine=new GameEngine(_display,new ClassicHandEvaluator());
        gameEngine.Init(listBots);
        int minBet=GameConfig.StartAmountBet;
        int countRound=1;
        var newPlayer=new Player();
        var allPlayers=new List<Player>();
        string name="";
        Random randomBigBinder=new Random();

        while(string.IsNullOrWhiteSpace(name))
        {
            _display.AskUserName();
            name=_input.StringEnter();
        }
        newPlayer.Name=name;
        player=newPlayer;
        gameEngine.Init(listBots);
        newPlayer.OnMoneyBet+=gameEngine.AddBetOnMainPot;
        allPlayers.AddRange(listBots);
        allPlayers.Add(player);
        gameEngine.Game(allPlayers,player,minBet,countRound,randomBigBinder,gameEngine);
        listBots.Clear();
        countRound=1;
    }
    
    public void Combinations()
    {
        _display.ShowAllCombinations();
    }
    public void EditSettings()
    {
        string[] options={"Jetons de base","Mise de départ","Nombre de bots","Quitter"};
        string[] informations={"Jetons de base","Mise de départ","Nombre de bots"};
        string[] informationsFromGameConfig;
        int choice=0;
        while(choice!=4)
        {
            informationsFromGameConfig=new string[]{GameConfig.StartCoins.ToString(),GameConfig.StartAmountBet.ToString(),GameConfig.NumberBots.ToString()};
            _display.ShowInformationFromGameConfig(informations,informationsFromGameConfig);
            _display.ShowOptionsForGameConfig(options);
            _display.AskUserForEditGameConfiguration();
            choice=_input.IntEnter();
            switch(choice)
            {
                case 1:MethodForEditCoinsAmountBetAndBots(true,false,false);break;
                case 2:MethodForEditCoinsAmountBetAndBots(false,true,false);break;
                case 3:MethodForEditCoinsAmountBetAndBots(false,false,true);break;
                case 4:_display.MessageLeavingEditOfGameConfiguration();break;
            }
        }
    }
    public void MethodForEditCoinsAmountBetAndBots(bool coins,bool amountBet,bool amountBot)
    {
        int amount=0;
        bool valid=false;
        while(!valid)
        {
            _display.NewAmountForGameConfiguration();
            amount=_input.IntEnter();
            if(coins)
            {
               EditCoinsGestion(ref valid,amount); 
               if(!valid)
                    _display.ErrorMessageEditCoins();
            }           
            else if(amountBet)
            {
                EditAmountBetGestion(ref valid,amount);
                if(!valid)
                    _display.ErrorMessageEditAmountBet();
            }   
            else if(amountBot)
            {
                EditAmountBotGestion(ref valid,amount);
                if(!valid)
                    _display.ErrorMessageEditNumberBots();
            }  
        }
    }
    public void EditAmountBotGestion(ref bool valid,int amount)
    {
        valid=GameConfig.EditNumberBots(amount);
    }
    public void EditCoinsGestion(ref bool valid,int amount)
    {
        valid=GameConfig.EditCoins(amount);
    }
    public void EditAmountBetGestion(ref bool valid,int amount)
    {
        valid=GameConfig.EditAmountBet(amount);
    }
    public void ChoiceUser(int minBet,List<Player>allPlayersInGame,Player humanPlayer)
    {
        bool playerHasBetOrFinish=false;
        int choice=0;
        string[] tab={"Miser","Suivre","Se coucher","Consulter vos informations","Voir les informations principales"};
        while(!playerHasBetOrFinish)
        {
            int i=1;
            foreach(string sentenceChoice in tab)
            {
                Console.WriteLine($"\n{i}.{sentenceChoice}");
                i++;
            }
            choice=Gestion.IntEnter();
            switch(choice)
            {
                case 1:UserBet(minBet,humanPlayer,ref playerHasBetOrFinish);break;
                case 2 : 
                humanPlayer.FollowBet(minBet);
                playerHasBetOrFinish = true;
                break;
                case 3:playerHasBetOrFinish = true;humanPlayer.PlayerSleep();break;
                case 4:humanPlayer.CheckCard();humanPlayer.CheckBet();break;
                case 5:
                foreach(Player player in allPlayersInGame)
                {
                    if(player.BetOfTheRound>0)
                        Console.WriteLine($"\n joueur {player.Name} a misé {player.BetOfTheRound}");
                    else
                        Console.WriteLine($"\n joueur {player.Name} est couché");
                }
                Console.WriteLine($"\nLe pot principal est de {MainPot} et la mise minimal est de {minBet}");
                break;
            }
        }
    }
    public void UserBet(int minBet,Player humanPlayer,ref bool hasBetOrFinish)
    {
        bool finish=false;
        int amountBet=0;
        Console.WriteLine($"\nVous avez {humanPlayer.Coin} jetons");
        while(!finish)
        {
            int stop=0;
            int AllInChoice=0;
            int SecondAllInChoice=0;
            if(minBet>humanPlayer.Coin)
            {
                Console.WriteLine($"\nLe minimum a miser est de {minBet}, ce qui est supérieur à votre pot {humanPlayer.Coin} Voulez-vous all-in? \n1.OUI\n2.NON, vous vous couchez");
                while(AllInChoice!=1&&AllInChoice!=2)
                {
                    AllInChoice=Gestion.IntEnter();
                    if(AllInChoice==1)
                    {
                        humanPlayer.PlayerAllIn();
                        hasBetOrFinish=true;
                        humanPlayer.CheckBet();
                        finish=true;
                    }
                        
                    else if(AllInChoice==2)
                    {
                        humanPlayer.PlayerSleep();
                        hasBetOrFinish=true;
                        finish = true;
                    }
                    else
                        Console.WriteLine("\nVous devez choisir une option !");
                }
                continue; // Force à repartir au début du while
            }
            Console.WriteLine("\nEntrez le montant a miser");
            amountBet=Gestion.IntEnter();
            if(amountBet<minBet)
            {
                Console.WriteLine($"\nVous devez misez plus ou égal que {minBet} !");
                while(stop!=1&&stop!=2)
                {
                    Console.WriteLine("\nAnnuler?\n 1.OUI\n2.NON");
                    stop=Gestion.IntEnter();
                    if(stop==1)
                    {
                        hasBetOrFinish=false;
                        Console.WriteLine("\nAnnulation...");
                        finish=true;
                    }
                    else if(stop != 1 && stop != 2)
                    {
                        Console.WriteLine("\nVous devez choisir une option !");
                    } 
                }
            }
            else if(amountBet>humanPlayer.Coin)
            {
                Console.WriteLine("\nErreur de montant vous ne pouvez pas mettre plus que votre pot\nVoulez-vous all-in?");
                Console.WriteLine("\n1.OUI\n2.NON");
                while(SecondAllInChoice!=1&&SecondAllInChoice!=2)
                {
                    SecondAllInChoice=Gestion.IntEnter();
                    if(SecondAllInChoice==1)
                        humanPlayer.PlayerAllIn();
                    else if(SecondAllInChoice==2)
                        Console.WriteLine("\nAnnulation...");
                    else
                        Console.WriteLine("\nVous devez choisir une option!");
                }
            }
            else
            {
                humanPlayer.Bet(amountBet);
                hasBetOrFinish=true;
                Console.WriteLine($"\nVotre pot est de {humanPlayer.Coin}");
                Console.WriteLine($"\nVotre mise totale est de {humanPlayer.BetOfTheRound}");
                finish=true;
            }
        }
    }

}
