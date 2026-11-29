using MagicPoker.Models;
using MagicPoker.Models.bot;
using MagicPoker.Models.card;
namespace MagicPoker.Interface;

public interface IGameDisplay
{
    void PlayerEliminate(Player player);
    void Winner(Player winner,string? combination);
    void OtherWinners(List<Player> othersWinners);
    void ShowMenuOption(string[]options);
    void ExitGame();
    void InitGameStart(Bot bot);
    void GameStart();
    void ShowAllCombinations();
    void ShowInformationFromGameConfig(string[] informations,string[]informationsFromGameConfig);
    void ShowOptionsForGameConfig(string[] options);
    void AskUserForEditGameConfiguration();
    void MessageLeavingEditOfGameConfiguration();
    void NewAmountForGameConfiguration();
    void ErrorMessageEditCoins();
    void ErrorMessageEditAmountBet();
    void ErrorMessageEditNumberBots();
    void AskUserName();
    void ShowNumberRound(int countRound);
    void PlayerLoseMessage();
    void PlayerWinMessage();
    // void MultiplePLayersWinConsole(Player player);
}
