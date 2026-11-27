using System.Text.Json;
using BookApp.Interfaces;
using BookApp.Models;
using BookApp.Services;

try
{
    IInputService inputService = new InputService();
    IAuthService authService = new AuthService(new JsonFileService<User>("users.json"));
    IBookManager bookManager = new BookManager(new JsonFileService<Book>("books.json"));

    IPurchaseService purchaseService = new PurchaseService(new JsonFileService<Purchase>("purchases.json"));

    MenuService menu = new MenuService(authService, bookManager, purchaseService, inputService);
    menu.Run();
}
catch (JsonException)
{
    Console.WriteLine("FILE ERROR: Invalid JSON format.");
}
catch (IOException exception)
{
    Console.WriteLine($"FILE ERROR: {exception.Message}");
}
