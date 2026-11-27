using System.Text.Json;
using Hangman.Interfaces;
using Hangman.Models;
using Hangman.Services;

IInputService inputService = new InputService();
IWordService wordService = new WordService(new JsonFileService<Word>("words.json"));
IResultService resultService = new ResultService(new JsonFileService<GameResult>("results.json"));
IGameService gameService = new GameService(wordService, resultService, inputService);

MenuService menu = new MenuService(gameService, wordService, resultService, inputService);

try
{
    menu.Run();
}
catch (JsonException)
{
    Console.WriteLine("A data file is damaged. Check the files in the Data folder.");
}
catch (IOException exception)
{
    Console.WriteLine($"File error: {exception.Message}");
}
