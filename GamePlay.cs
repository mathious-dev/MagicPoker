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

}
