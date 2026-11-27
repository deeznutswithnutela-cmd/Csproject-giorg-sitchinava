namespace Hangman.Models;

public abstract class DifficultyLevel
{
    public abstract string Name { get; }
    public abstract int MaxAttempts { get; }
    public virtual bool ShowsCategory => true;
    protected virtual int PointsPerAttempt => 10;

    public int CalculateScore(int attemptsLeft)
    {
        return attemptsLeft * PointsPerAttempt;
    }
}
