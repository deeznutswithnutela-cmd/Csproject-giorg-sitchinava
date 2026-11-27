namespace Hangman.Models;

public class Game
{
    private readonly List<char> guessedLetters = new List<char>();
    private int mistakes;

    public Game(Word secretWord, DifficultyLevel level)
    {
        SecretWord = secretWord;
        Level = level;
    }

    public Word SecretWord { get; }
    public DifficultyLevel Level { get; }
    public int AttemptsLeft => Level.MaxAttempts - mistakes;
    public bool IsWon => SecretWord.Text.All(letter => guessedLetters.Contains(letter));
    public bool IsLost => AttemptsLeft <= 0;
    public bool IsOver => IsWon || IsLost;

    public bool HasGuessed(char letter)
    {
        return guessedLetters.Contains(letter);
    }

    public bool Guess(char letter)
    {
        guessedLetters.Add(letter);

        if (SecretWord.Text.Contains(letter))
        {
            return true;
        }

        mistakes++;
        return false;
    }

    public string GetMaskedWord()
    {
        char[] letters = SecretWord.Text
            .Select(letter => guessedLetters.Contains(letter) ? letter : '_')
            .ToArray();

        return string.Join(" ", letters);
    }

    public string GetUsedLetters()
    {
        return string.Join(", ", guessedLetters.OrderBy(letter => letter));
    }
}
