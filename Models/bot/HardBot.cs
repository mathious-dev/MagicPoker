using MagicPoker.Models.bot;
using MagicPoker.Interface;
namespace MagicPoker.Models.bot;

public class HardBot : Bot
{
    // public HardBot(IGameDisplay gameDisplay) : base(gameDisplay){}
    public override void ProbabilityBet(int highestValue, int combinationInt, int maxCoin, ref int betMin, ref int betMax, int minBetOnTable)
    {
        switch (combinationInt)
        {
            case 1: // Carte Haute
                if (highestValue == 14) // As uniquement
                {
                    if (minBetOnTable > maxCoin * 0.05)
                    {
                        betMin = 0; betMax = 0; // Check si possible, sinon fold
                    }
                    else if (minBetOnTable == 0)
                    {
                        betMin = 0;
                        betMax = (int)(maxCoin * 0.08); // Check ou petite mise d'ouverture
                    }
                    else
                    {
                        betMin = minBetOnTable;
                        betMax = minBetOnTable; // Suit simplement si raisonnable
                    }
                }
                else
                {
                    // Moins qu'un As sans combinaison : 0 -> check si minBetOnTable == 0, sinon fold
                    betMin = 0;
                    betMax = 0;
                }
                break;

            case 2: // Paire
                if (highestValue >= 12) // Paire de Dame, Roi ou As
                {
                    if (minBetOnTable > maxCoin * 0.25)
                    {
                        betMin = 0; betMax = 0; // Pot control : check si possible, sinon fold
                    }
                    else
                    {
                        betMin = minBetOnTable == 0 ? 0 : minBetOnTable;
                        betMax = Math.Max(minBetOnTable, (int)(maxCoin * 0.30));
                    }
                }
                else // Paire moyenne/faible
                {
                    if (minBetOnTable > maxCoin * 0.10)
                    {
                        betMin = 0; betMax = 0;
                    }
                    else if (minBetOnTable == 0)
                    {
                        betMin = 0;
                        betMax = (int)(maxCoin * 0.10); // Peut checker ou miser léger
                    }
                    else
                    {
                        betMin = minBetOnTable;
                        betMax = minBetOnTable; // Just call
                    }
                }
                break;

            case 3: // Double Paire
                if (highestValue >= 12) // Top Double Paire
                {
                    betMin = Math.Max(minBetOnTable, (int)(maxCoin * 0.25));
                    betMax = Math.Max(betMin, (int)(maxCoin * 0.55));
                }
                else
                {
                    if (minBetOnTable > maxCoin * 0.40)
                    {
                        betMin = 0; betMax = 0;
                    }
                    else
                    {
                        betMin = minBetOnTable == 0 ? 0 : minBetOnTable;
                        betMax = Math.Max(minBetOnTable, (int)(maxCoin * 0.30));
                    }
                }
                break;

            default: // Monstre (Combinaison 4 et plus)
                if (highestValue >= 10)
                {
                    int strongRaise = Math.Max(minBetOnTable * 2, (int)(maxCoin * 0.50));
                    betMin = Math.Min(maxCoin, strongRaise);
                    betMax = maxCoin;
                }
                else
                {
                    betMin = Math.Max(minBetOnTable, (int)(maxCoin * 0.30));
                    betMax = Math.Max(betMin, (int)(maxCoin * 0.70));
                }
                break;
        }
    }
    public override bool Bluff()
    {
        return BluffBot(4);
    }
}
