namespace Hangman.Interfaces;

public interface IInputService
{
    string ReadText(string message);
    int ReadNumber(string message, int min, int max);
}
