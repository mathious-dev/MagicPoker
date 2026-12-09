using MagicPoker.Models.bot;
using MagicPoker.Interface;
namespace MagicPoker.Models.bot;

public class MiddleBot : Bot
{
    // public MiddleBot(IGameDisplay gameDisplay) : base(gameDisplay){}
    public override void ProbabilityBet(int highestValue, int combinationInt, int maxCoin, ref int betMin, ref int betMax, int minBetOnTable)
    {
        switch (combinationInt)
        {
            case 1: // Carte Haute
                if (highestValue >= 13) // Roi ou As
                {
                    if (minBetOnTable > maxCoin * 0.10)
                    {
                        betMin = 0; betMax = 0;
                    }
                    else if (minBetOnTable == 0)
                    {
                        betMin = 0;
                        betMax = (int)(maxCoin * 0.10);
                    }
                    else
                    {
                        betMin = minBetOnTable;
                        betMax = Math.Max(minBetOnTable, (int)(maxCoin * 0.08));
                    }
                }
                else
                {
                    // Moins qu'un Roi sans combinaison : 0 -> check si minBetOnTable == 0, sinon fold
                    betMin = 0;
                    betMax = 0;
                }
                break;

            case 2: // Paire
                if (highestValue >= 11) // Top Paire (Valet à As)
                {
                    if (minBetOnTable > maxCoin * 0.30)
                    {
                        betMin = 0; betMax = 0;
                    }
                    else
                    {
                        betMin = minBetOnTable == 0 ? 0 : minBetOnTable;
                        betMax = Math.Max(minBetOnTable, (int)(maxCoin * 0.25));
                    }
                }
                else // Petite Paire (2 à 10)
                {
                    if (minBetOnTable > maxCoin * 0.15)
                    {
                        betMin = 0; betMax = 0;
                    }
                    else if (minBetOnTable == 0)
                    {
                        betMin = 0;
                        betMax = (int)(maxCoin * 0.12);
                    }
                    else
                    {
                        betMin = minBetOnTable;
                        betMax = Math.Max(minBetOnTable, (int)(maxCoin * 0.15));
                    }
                }
                break;

            case 3: // Double Paire
                if (highestValue >= 11) // Grosse double paire
                {
                    betMin = Math.Max(minBetOnTable, (int)(maxCoin * 0.15));
                    betMax = Math.Max(betMin, (int)(maxCoin * 0.45));
                }
                else // Petite double paire
                {
                    betMin = minBetOnTable == 0 ? 0 : minBetOnTable;
                    betMax = Math.Max(minBetOnTable, (int)(maxCoin * 0.25));
                }
                break;

            default: // Brelan, Suite, Couleur... (>= 4)
                if (highestValue >= 10) // Gros jeu (>= 10)
                {
                    betMin = Math.Max(minBetOnTable, (int)(maxCoin * 0.40));
                    betMax = maxCoin;
                }
                else // Plus petit jeu fort (< 10)
                {
                    betMin = Math.Max(minBetOnTable, (int)(maxCoin * 0.20));
                    betMax = Math.Max(betMin, (int)(maxCoin * 0.60));
                }
                break;
        }
    }
    public override bool Bluff()
    {
        return BluffBot(6);
    }
}
