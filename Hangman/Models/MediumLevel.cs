namespace Hangman.Models;

public class MediumLevel : DifficultyLevel
{
    public override string Name => "Medium";
    public override int MaxAttempts => 6;
    protected override int PointsPerAttempt => 20;
}
