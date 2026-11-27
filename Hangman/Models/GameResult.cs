namespace Hangman.Models;

public class GameResult
{
    public string PlayerName { get; set; } = "";
    public string Word { get; set; } = "";
    public string Level { get; set; } = "";
    public bool IsWin { get; set; }
    public int Score { get; set; }
    public DateTime PlayedAt { get; set; }
}
