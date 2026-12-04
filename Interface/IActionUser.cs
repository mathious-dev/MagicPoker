using MagicPoker.Models;
namespace MagicPoker.Interface;

public interface IActionUser
{
    void ChoiceUser(int minBet,List<Player>allPlayersInGame,Player humanPlayer);
    void UserBet(int minBet,Player humanPlayer,ref bool hasBetOrFinish);
}
