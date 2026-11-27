namespace Hangman.Models;

public class PlayerScore
{
    public string PlayerName { get; set; } = "";
    public int Games { get; set; }
    public int Wins { get; set; }
    public int TotalScore { get; set; }
}
