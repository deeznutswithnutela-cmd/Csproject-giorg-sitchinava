namespace BookApp.Interfaces;

public interface IInputService
{
    string ReadText(string message);
    int ReadNumber(string message, int min, int max);
    decimal ReadPrice(string message);
}
