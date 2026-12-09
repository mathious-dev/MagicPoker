using MagicPoker.Models.bot;
using MagicPoker.Interface;
namespace MagicPoker.Models.bot;

public class EasyBot : Bot
{
    //refaire toute la logique qui est trop ancienne
    // public EasyBot(IGameDisplay gameDisplay) : base(gameDisplay){}
    public override void ProbabilityBet(int highestValue, int combinationInt, int maxCoin, ref int betMin, ref int betMax, int minBetOnTable)
    {
        switch (combinationInt)
        {
            case 1: // Carte Haute
                if (highestValue >= 12) // Dame, Roi, As
                {
                    if (minBetOnTable > maxCoin * 0.25)
                    {
                        betMin = 0; betMax = 0; // Check si possible, sinon fold
                    }
                    else if (minBetOnTable == 0)
                    {
                        betMin = 0;
                        betMax = (int)(maxCoin * 0.10); // Peut checker (0) ou miser un peu
                    }
                    else
                    {
                        betMin = minBetOnTable;
                        betMax = Math.Max(minBetOnTable, (int)(maxCoin * 0.15));
                    }
                }
                else // Petite carte haute
                {
                    if (minBetOnTable > maxCoin * 0.08)
                    {
                        betMin = 0; betMax = 0; // Check si possible, sinon fold
                    }
                    else
                    {
                        betMin = 0;
                        betMax = minBetOnTable; // Check si minBetOnTable == 0, sinon suit au minimum
                    }
                }
                break;

            case 2: // Paire
                if (highestValue >= 10) // Paire de 10 ou mieux
                {
                    betMin = minBetOnTable == 0 ? 0 : minBetOnTable;
                    betMax = Math.Max(minBetOnTable, (int)(maxCoin * 0.35));
                }
                else // Petite paire (2 à 9)
                {
                    betMin = 0;
                    betMax = Math.Max(minBetOnTable, (int)(maxCoin * 0.15));
                }
                break;

            case 3: // Double Paire
                if (highestValue >= 11) // Avec au moins un Valet
                {
                    betMin = Math.Max(minBetOnTable, (int)(maxCoin * 0.15));
                    betMax = Math.Max(minBetOnTable, (int)(maxCoin * 0.60));
                }
                else // Petites doubles paires
                {
                    betMin = minBetOnTable;
                    betMax = Math.Max(minBetOnTable, (int)(maxCoin * 0.30));
                }
                break;

            default: // Brelan et plus (>= 4)
                betMin = Math.Max(minBetOnTable, (int)(maxCoin * 0.25));
                betMax = Math.Max(betMin, (int)(maxCoin * 0.85)); // Garde un peu de marge au lieu d'all-in systématique
                break;
        }
    }
    public override bool Bluff()
    {
        return BluffBot(11);
    }
}
