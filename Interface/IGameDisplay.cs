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
    void ShowPlayerCard(Player player);
    void NumberTour(int handTour);
    void ShowCardsPlaceOrPlayerDeck(IEnumerable<Card> cards);
    void PlayerCheckCard(Player player);
    void PlayerCheckBet(Player player);
    void AllPlayerInformations(List<Player>allPlayersInGame,int minBet);
    void MessageIfMinBetIsHigherThanCoinOfPlayer(int minBet,Player player);
    void ErrorMessageFromOption();
    void MessageForAmountToBet();
    void ErrorMessageFromBet(int minBet);
    void RevokeMessageFromBetWithOption();
    void RevokeMessage();
    void ErrorMessageFromBetTooMuchBet();
    void PlayerFollowBet(Player player);
    void PlayerSleepConsole(Player player);
    void PlayerCheckCoins(Player player);
    void EveryPlayerInGameShowCard(List<Player> players);
    void ShowMainPot(int mainPot);
    void MultiplePLayersWinConsole(int countPlayer);
    // void MultiplePLayersWinConsole(Player player);
}
