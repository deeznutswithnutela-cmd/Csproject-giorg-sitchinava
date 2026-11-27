using Hangman.Interfaces;
using Hangman.Models;

namespace Hangman.Services;

public class GameService : IGameService
{
    private readonly IWordService wordService;
    private readonly IResultService resultService;
    private readonly IInputService inputService;

    private readonly DifficultyLevel[] levels =
    {
        new EasyLevel(),
        new MediumLevel(),
        new HardLevel()
    };

    public GameService(IWordService wordService, IResultService resultService, IInputService inputService)
    {
        this.wordService = wordService;
        this.resultService = resultService;
        this.inputService = inputService;
    }

    public void Play(string playerName)
    {
        DifficultyLevel level = ChooseLevel();
        Word? word = wordService.GetRandomWord();

        if (word == null)
        {
            Console.WriteLine("There are no words in the file. Add a word first.");
            return;
        }

        Game game = new Game(word, level);

        while (!game.IsOver)
        {
            ShowStatus(game);
            char letter = ReadLetter(game);

            if (game.Guess(letter))
            {
                Console.WriteLine("Correct!");
            }
            else
            {
                Console.WriteLine("Wrong letter.");
            }
        }

        FinishGame(game, playerName);
    }

    private DifficultyLevel ChooseLevel()
    {
        Console.WriteLine();
        Console.WriteLine("Choose difficulty:");

        for (int i = 0; i < levels.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {levels[i].Name} ({levels[i].MaxAttempts} attempts)");
        }

        int choice = inputService.ReadNumber("Your choice: ", 1, levels.Length);

        return levels[choice - 1];
    }

    private void ShowStatus(Game game)
    {
        Console.WriteLine();

        if (game.Level.ShowsCategory)
        {
            Console.WriteLine($"Category: {game.SecretWord.Category}");
        }

        Console.WriteLine($"Word: {game.GetMaskedWord()}");
        Console.WriteLine($"Attempts left: {game.AttemptsLeft}");
        Console.WriteLine($"Used letters: {game.GetUsedLetters()}");
    }

    private char ReadLetter(Game game)
    {
        while (true)
        {
            string input = inputService.ReadText("Enter a letter: ").ToLower();

            if (input.Length != 1 || !char.IsAsciiLetter(input[0]))
            {
                Console.WriteLine("Enter only one English letter.");
            }
            else if (game.HasGuessed(input[0]))
            {
                Console.WriteLine("You already tried this letter.");
            }
            else
            {
                return input[0];
            }
        }
    }

    private void FinishGame(Game game, string playerName)
    {
        int score = game.IsWon ? game.Level.CalculateScore(game.AttemptsLeft) : 0;

        Console.WriteLine();

        if (game.IsWon)
        {
            Console.WriteLine($"You won! The word was {game.SecretWord.Text}. Score: {score}");
        }
        else
        {
            Console.WriteLine($"You lost. The word was {game.SecretWord.Text}.");
        }

        resultService.AddResult(new GameResult
        {
            PlayerName = playerName,
            Word = game.SecretWord.Text,
            Level = game.Level.Name,
            IsWin = game.IsWon,
            Score = score,
            PlayedAt = DateTime.Now
        });
    }
}
