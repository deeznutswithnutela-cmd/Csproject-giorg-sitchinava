using Hangman.Interfaces;
using Hangman.Models;

namespace Hangman.Services;

public class WordService : IWordService
{
    private readonly IFileService<Word> fileService;
    private readonly Random random = new Random();

    public WordService(IFileService<Word> fileService)
    {
        this.fileService = fileService;
    }

    public Word? GetRandomWord()
    {
        List<Word> words = fileService.Load()
            .Where(word => IsValidWord(word.Text))
            .ToList();

        if (words.Count == 0)
        {
            return null;
        }

        int index = random.Next(words.Count);
        Word selectedWord = words[index];
        selectedWord.Text = selectedWord.Text.ToLower();

        return selectedWord;
    }

    public bool AddWord(string text, string category)
    {
        if (!IsValidWord(text))
        {
            return false;
        }

        List<Word> words = fileService.Load();

        if (words.Any(word => word.Text.Equals(text, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        words.Add(new Word { Text = text.ToLower(), Category = category.ToLower() });
        fileService.Save(words);

        return true;
    }

    public List<string> GetCategories()
    {
        return fileService.Load()
            .Select(word => word.Category)
            .Distinct()
            .OrderBy(category => category)
            .ToList();
    }

    private bool IsValidWord(string text)
    {
        return text.Length >= 3 && text.All(char.IsAsciiLetter);
    }
}
