using MagicPoker.Interface;
using MagicPoker.Models;
using MagicPoker.Models.card;
namespace MagicPoker.Game.HandEvaluator;

public class ReverseHandEvaluator : BasePokerHandEvaluator
{
    public override (Player,List<Player>,string?) WhoWin(List<Player> listPlayers,List<Card> cardPlace)
    {
        var worstCombination=(Rule.RuleEnum)10;
        var listWorstCards=new List<int>();
        var othersWinners=new List<Player>();
        var winner=new Player();
        
        foreach(Player player in listPlayers)
        {
            var result=WichCombination(player.Deck.ToList(),cardPlace);
            if(result.combination<worstCombination)
            {
                worstCombination=result.combination;
                winner=player;
                listWorstCards=result.listCards;
                othersWinners.Clear();
            }
            else if(result.combination==worstCombination)
            {
                //Zip permet de comparer 2 listes
                var winnerListCards= result.listCards.Zip(listWorstCards,(a,b)=>a.CompareTo(b))
                                                    .FirstOrDefault(x=>x!=0);
                if(winnerListCards>0)
                {
                    listWorstCards=result.listCards;
                    winner=player;
                    othersWinners.Clear();
                }
                else if(winnerListCards==0)
                    othersWinners.Add(player);
            }
        }
        return (winner,othersWinners,worstCombination.ToString());
    }
}
