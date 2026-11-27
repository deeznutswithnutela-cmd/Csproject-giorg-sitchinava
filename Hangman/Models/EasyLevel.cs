namespace Hangman.Models;

public class EasyLevel : DifficultyLevel
{
    public override string Name => "Easy";
    public override int MaxAttempts => 8;
}
