using System.Globalization;
using BookApp.Interfaces;

namespace BookApp.Services;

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

    public decimal ReadPrice(string message)
    {
        while (true)
        {
            string input = ReadText(message).Replace(',', '.');

            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) && price > 0 && price <= 10000)
            {
                return price;
            }

            Console.WriteLine("Enter a price from 0.01 to 10000.");
        }
    }
}
