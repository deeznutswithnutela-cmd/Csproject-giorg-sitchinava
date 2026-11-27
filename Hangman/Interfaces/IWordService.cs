using Hangman.Models;

namespace Hangman.Interfaces;

public interface IWordService
{
    Word? GetRandomWord();
    bool AddWord(string text, string category);
    List<string> GetCategories();
}
