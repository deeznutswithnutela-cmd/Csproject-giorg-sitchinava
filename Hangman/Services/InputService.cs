using Hangman.Interfaces;

namespace Hangman.Services;

public class InputService : IInputService
{
    public string ReadText(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (input == null)
            {
                Environment.Exit(0);
            }

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Input cannot be empty.");
        }
    }

    public int ReadNumber(string message, int min, int max)
    {
        while (true)
        {
            string input = ReadText(message);

            if (int.TryParse(input, out int number) && number >= min && number <= max)
            {
                return number;
            }

            Console.WriteLine($"Enter a number from {min} to {max}.");
        }
    }
}
