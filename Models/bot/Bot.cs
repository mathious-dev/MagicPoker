using System.Net.Sockets;
using MagicPoker.Interface;
using MagicPoker.Models;
using MagicPoker.Models.card;
namespace MagicPoker.Models.bot;

public abstract class Bot : Player
{
    private readonly IGameDisplay _gameDisplay;
    public Bot(IGameDisplay gameDisplay)
    {   
        _gameDisplay=gameDisplay;
    }
    public abstract void ProbabilityBet(int highestValue,int combinationInt,int maxCoin,ref int betMin,ref int betMax,int minBetOnTable);
    public abstract bool Bluff();
    public void BotAction(int minBetOnTable,List<Card>?cards,Player player)
    {
        var (combinationStart,highestValue)=EvaluateDeck(this.Deck,cards);
        int amountBet=DeclarationOfAction( highestValue, combinationStart, this.Coin,minBetOnTable);
        if(amountBet>=minBetOnTable)
        {
            if(amountBet>=this.Coin)
            {
                _gameDisplay.PlayerAllInConsole(player);
                this.PlayerAllIn();
            }
            else
            {
                _gameDisplay.PlayerBet(player,amountBet);
                Bet(amountBet);
            }
        }
        else
            _gameDisplay.PlayerSleepConsole(player);
    }
    public (int,int) EvaluateDeck(Card[] cardsOfBot,List<Card>?cardsOnTable)
    {
        int combinationNumber;
        int highestValue;
        var allCards=new List<Card>();
        if(cardsOnTable!=null&& cardsOnTable.Any())
        {
            allCards.AddRange(cardsOnTable);
            allCards.AddRange(cardsOfBot);
        }
        else
            allCards.AddRange(cardsOfBot);
        (combinationNumber,highestValue)=TestAllCombinationForBot(allCards);
        return (combinationNumber,highestValue);
    }
    //à modifier
    public (int,int) TestAllCombinationForBot(List<Card> cards)
    {
        var royalFlush=Rule.GroupCardByFollowRoyalFlush(cards);//ok
        if(royalFlush?.Any()==true)
            return ((int)Rule.RuleEnum.RoyalFlush,royalFlush.First());

        var followFlush=Rule.GroupCardByFollowFlush(cards);//ok
        if(followFlush?.Any()==true)
            return((int)Rule.RuleEnum.FollowFlush,followFlush.First());

        var square=Rule.SearchPairOrThreeSameOrFourSame(cards,4);//ok
        if(square?.Any()==true)
            return((int)Rule.RuleEnum.Square,square.First());

        var pair=Rule.SearchPairOrThreeSameOrFourSame(cards,2);//ok
        var triple=Rule.SearchPairOrThreeSameOrFourSame(cards,3);
        if(triple?.Any()==true&&pair?.Any(p=>p!=triple.First())==true) //il faut bien vérifier que c'est différent sinon dès qu'on a brelan, il trouvera aussi une paire donc un faux full
            return((int)Rule.RuleEnum.Full,triple.First());

        var color=Rule.GroupCardByColor(cards);//ok
        if(color?.Any()==true)
            return((int)Rule.RuleEnum.Color,color.First());

        var follow=Rule.GroupCardByFollow(cards);//ok
        if(follow?.Any()==true)
            return((int)Rule.RuleEnum.Follow,follow.First());

        if(triple?.Any()==true)//ok
            return((int)Rule.RuleEnum.ThreeSameKind,triple.First());

        if(pair?.Count()>=2) //ok
            return((int)Rule.RuleEnum.DoublePair,pair.First());

        if(pair?.Any()==true)//ok
            return((int)Rule.RuleEnum.Pair,pair.First());

        var highCard=cards.Max(c=>c.Number);//ok
        return((int)Rule.RuleEnum.HighCard,highCard);

    }
    public bool BluffBot(int chanceForBluff)
    {
        return Random.Shared.Next(0,chanceForBluff)==0;
    }
    public  int DeclarationOfAction(int highestValue,int combinationStart,int maxCoin,int minBetOnTable)
    {
        int amountBet;
        int betMin=0;
        int betMax=0;
        bool bluffOrNot=false;
        if(combinationStart==1)
            bluffOrNot=Bluff();
        if(!bluffOrNot)
        {
            ProbabilityBet(highestValue,combinationStart,maxCoin,ref betMin,ref betMax,minBetOnTable);
            if (betMin >= betMax) 
                amountBet = betMin; 
            else
                amountBet = Random.Shared.Next(betMin, betMax + 1); //+1 pour inclure le betMax
        }
        else
            amountBet=this.Coin;
        return amountBet;
    }
}
