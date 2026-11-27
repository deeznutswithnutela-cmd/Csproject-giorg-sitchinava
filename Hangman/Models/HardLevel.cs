namespace Hangman.Models;

public class HardLevel : DifficultyLevel
{
    public override string Name => "Hard";
    public override int MaxAttempts => 5;
    public override bool ShowsCategory => false;
    protected override int PointsPerAttempt => 40;
}
