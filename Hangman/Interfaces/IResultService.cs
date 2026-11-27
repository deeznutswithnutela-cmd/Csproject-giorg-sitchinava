using Hangman.Models;

namespace Hangman.Interfaces;

public interface IResultService
{
    void AddResult(GameResult result);
    List<GameResult> GetLastResults(int count);
    List<PlayerScore> GetTopPlayers(int count);
    void ClearHistory();
}
