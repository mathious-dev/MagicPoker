namespace MagicPoker.Interface;
using MagicPoker.Models;
public interface ICalculationOfCoins
{
    public void MultiplePLayersWin(List<Player>otherWinners,Player winner,List<Player> allPlayers);
    public int CalculateCoinsWin(Player winner,List<Player> allPlayers);
}
