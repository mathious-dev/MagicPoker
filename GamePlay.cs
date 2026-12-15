using MagicPoker.Interface;
using MagicPoker.Models.bot;
using MagicPoker.Models;
using MagicPoker.Game;
using MagicPoker.Game.HandEvaluator;
using MagicPoker.Game.CalculationOfCoins;
using MagicPoker.Models.spell;
using System.Security.Cryptography;
namespace MagicPoker;

public class GamePlay : IActionUser
{
    Player player=new Player();
    List<Bot> listBots=new List<Bot>();
    List<Spell> listSpells=new List<Spell>();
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
        var gameEngine=new GameEngine(_display,new ClassicHandEvaluator(),this,new ClassicCalculationOfCoins(_display));
        int minBet=GameConfig.StartAmountBet;
        int countRound=1;
        var newPlayer=new Player();
        var allPlayers=new List<Player>();
        var allSpells=new List<Spell>();
        string name="";
        Random randomBigBinder=new Random();

        while(string.IsNullOrWhiteSpace(name))
        {
            _display.AskUserName();
            name=_input.StringEnter();
        }
        newPlayer.Name=name;
        player=newPlayer;
        gameEngine.Init(listBots,listSpells);
        newPlayer.OnMoneyBet+=gameEngine.AddBetOnMainPot;
        allPlayers.AddRange(listBots);
        allPlayers.Add(player);
        allSpells.AddRange(listSpells);
        gameEngine.Game(allPlayers,player,minBet,countRound,randomBigBinder,gameEngine,allSpells);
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
        string[] tab;
        if(minBet>humanPlayer.BetOfTheRound)
            tab=["Miser","Suivre","Se coucher","Consulter vos informations","Voir les informations principales"];
        else
            tab=["Miser","Checker","Se coucher","Consulter vos informations","Voir les informations principales"];      
        while(!playerHasBetOrFinish)
        {
            _display.ShowMenuOption(tab);
            choice=_input.IntEnter();
            switch(choice)
            {
                case 1:UserBet(minBet,humanPlayer,ref playerHasBetOrFinish);break;
                case 2:
                if(minBet>humanPlayer.BetOfTheRound)
                    humanPlayer.FollowBet(minBet);
                playerHasBetOrFinish = true;
                break;
                case 3:playerHasBetOrFinish = true;break;
                case 4:_display.PlayerCheckCard(humanPlayer);_display.HumanPlayerWatchBet(humanPlayer);_display.PlayerCheckCoins(humanPlayer);break;
                case 5:_display.AllPlayerInformations(allPlayersInGame,minBet);break;
            }
        }
    }
    public void UserBet(int minBet,Player humanPlayer,ref bool hasBetOrFinish)
    {
        bool finish=false;
        int amountBet=0;
        _display.HumanPlayerWatchBet(humanPlayer);
        while(!finish)
        {
            int stop=0;
            int AllInChoice=0;
            int SecondAllInChoice=0;
            if(minBet>humanPlayer.Coin)
            {
                _display.MessageIfMinBetIsHigherThanCoinOfPlayer(minBet,humanPlayer);
                while(AllInChoice!=1&&AllInChoice!=2)
                {
                    AllInChoice=_input.IntEnter();
                    if(AllInChoice==1)
                    {
                        humanPlayer.PlayerAllIn();
                        hasBetOrFinish=true;
                        _display.HumanPlayerWatchBet(humanPlayer);
                        finish=true;
                    }
                        
                    else if(AllInChoice==2)
                    {
                        humanPlayer.PlayerSleep();
                        hasBetOrFinish=true;
                        finish = true;
                    }
                    else
                        _display.ErrorMessageFromOption();
                }
                continue; // Force à repartir au début du while
            }
            _display.MessageForAmountToBet();
            amountBet=_input.IntEnter();
            if(amountBet<minBet)
            {
                _display.ErrorMessageFromBet(minBet);
                while(stop!=1&&stop!=2)
                {
                    _display.RevokeMessageFromBetWithOption();
                    stop=_input.IntEnter();
                    if(stop==1)
                    {
                        hasBetOrFinish=false;
                        _display.RevokeMessage();
                        finish=true;
                    }
                    else if(stop != 1 && stop != 2)
                    {
                        _display.ErrorMessageFromOption();
                    } 
                }
            }
            else if(amountBet>humanPlayer.Coin)
            {
                _display.ErrorMessageFromBetTooMuchBet();
                while(SecondAllInChoice!=1&&SecondAllInChoice!=2)
                {
                    SecondAllInChoice=_input.IntEnter();
                    if(SecondAllInChoice==1)
                    {
                        humanPlayer.PlayerAllIn();
                        hasBetOrFinish=true;
                        finish = true;
                    }
                    else if(SecondAllInChoice==2)
                        _display.RevokeMessage();
                    else
                        _display.ErrorMessageFromOption();
                }
            }
            else
            {
                humanPlayer.Bet(amountBet);
                hasBetOrFinish=true;
                _display.PlayerCheckCoins(humanPlayer);
                _display.HumanPlayerWatchBet(humanPlayer);
                finish=true;
            }
        }
    }

}
