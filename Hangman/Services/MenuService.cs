using Hangman.Interfaces;
using Hangman.Models;

namespace Hangman.Services;

public class MenuService
{
    private readonly IGameService gameService;
    private readonly IWordService wordService;
    private readonly IResultService resultService;
    private readonly IInputService inputService;

    private readonly string[] menuItems =
    {
        "Play",
        "Top players",
        "Last games",
        "Add new word",
        "Clear history"
    };

    public MenuService(IGameService gameService, IWordService wordService, IResultService resultService, IInputService inputService)
    {
        this.gameService = gameService;
        this.wordService = wordService;
        this.resultService = resultService;
        this.inputService = inputService;
    }

    public void Run()
    {
        Console.WriteLine("Welcome to Hangman!");
        string playerName = inputService.ReadText("Enter your name: ");

        while (true)
        {
            ShowMenu();
            int choice = inputService.ReadNumber("Your choice: ", 0, menuItems.Length);

            switch (choice)
            {
                case 1:
                    gameService.Play(playerName);
                    break;
                case 2:
                    ShowTopPlayers();
                    break;
                case 3:
                    ShowLastGames();
                    break;
                case 4:
                    AddWord();
                    break;
                case 5:
                    ClearHistory();
                    break;
                case 0:
                    Console.WriteLine("Goodbye!");
                    return;
            }
        }
    }

    private void ShowMenu()
    {
        Console.WriteLine();

        for (int i = 0; i < menuItems.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {menuItems[i]}");
        }

        Console.WriteLine("0. Exit");
    }

    private void ShowTopPlayers()
    {
        List<PlayerScore> players = resultService.GetTopPlayers(5);

        if (players.Count == 0)
        {
            Console.WriteLine("No games played yet.");
            return;
        }

        foreach (PlayerScore player in players)
        {
            Console.WriteLine($"{player.PlayerName}: {player.TotalScore} points, {player.Wins} wins of {player.Games} games");
        }
    }

    private void ShowLastGames()
    {
        List<GameResult> results = resultService.GetLastResults(10);

        if (results.Count == 0)
        {
            Console.WriteLine("No games played yet.");
            return;
        }

        foreach (GameResult result in results)
        {
            string status = result.IsWin ? "won" : "lost";
            Console.WriteLine($"{result.PlayedAt:g} | {result.PlayerName} {status} | {result.Word} | {result.Level} | {result.Score}");
        }
    }

    private void AddWord()
    {
        List<string> categories = wordService.GetCategories();
        Console.WriteLine($"Categories: {string.Join(", ", categories)}");

        string text = inputService.ReadText("Word: ");
        string category = inputService.ReadText("Category: ");

        if (wordService.AddWord(text, category))
        {
            Console.WriteLine("Word added.");
        }
        else
        {
            Console.WriteLine("Word must have at least 3 English letters and must not already exist.");
        }
    }

    private void ClearHistory()
    {
        string answer = inputService.ReadText("Are you sure? (y/n): ");

        if (answer.ToLower() == "y")
        {
            resultService.ClearHistory();
            Console.WriteLine("History deleted.");
        }
    }
}
