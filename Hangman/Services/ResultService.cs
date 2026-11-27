using Hangman.Interfaces;
using Hangman.Models;

namespace Hangman.Services;

public class ResultService : IResultService
{
    private readonly IFileService<GameResult> fileService;

    public ResultService(IFileService<GameResult> fileService)
    {
        this.fileService = fileService;
    }

    public void AddResult(GameResult result)
    {
        List<GameResult> results = fileService.Load();
        results.Add(result);
        fileService.Save(results);
    }

    public List<GameResult> GetLastResults(int count)
    {
        return fileService.Load()
            .OrderByDescending(result => result.PlayedAt)
            .Take(count)
            .ToList();
    }

    public List<PlayerScore> GetTopPlayers(int count)
    {
        return fileService.Load()
            .GroupBy(result => result.PlayerName.ToLower())
            .Select(group => new PlayerScore
            {
                PlayerName = group.First().PlayerName,
                Games = group.Count(),
                Wins = group.Count(result => result.IsWin),
                TotalScore = group.Sum(result => result.Score)
            })
            .OrderByDescending(player => player.TotalScore)
            .ThenByDescending(player => player.Wins)
            .Take(count)
            .ToList();
    }

    public void ClearHistory()
    {
        fileService.Delete();
    }
}
