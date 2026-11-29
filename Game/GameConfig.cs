namespace MagicPoker.Game;

public class GameConfig
{

    public static int StartCoins{get;set;}=1000;
    public static int StartAmountBet{get;set;}=50;
    public static int NumberBots{get;set;}=3;
    public static bool EditCoins(int newAmount)
    {
        if(newAmount<500||newAmount>20000||newAmount%2!=0)
            return false;
        else
        {
            StartCoins=newAmount;
            return true;
        }
    }
    public static bool EditAmountBet(int newAmountBet)
    {
        if(newAmountBet<50||newAmountBet>StartCoins||newAmountBet>10000||newAmountBet%2!=0)
            return false;
        else
        {
            StartAmountBet=newAmountBet;
            return true;
        }
    }
    public static bool EditNumberBots(int newAmountBots)
    {
        if(newAmountBots<2||newAmountBots>6)
            return false;
        else
        {
            NumberBots=newAmountBots;
            return true;
        }
    }
}
