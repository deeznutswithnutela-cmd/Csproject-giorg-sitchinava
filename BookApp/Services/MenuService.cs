using BookApp.Interfaces;
using BookApp.Models;

namespace BookApp.Services;

public class MenuService
{
    private readonly IAuthService authService;
    private readonly IBookManager bookManager;
    private readonly IPurchaseService purchaseService;
    private readonly IInputService inputService;

    private readonly string[] startItems =
    {
        "Register",
        "Login"
    };

    private readonly string[] bookItems =
    {
        "Choose and buy a book",
        "Show all books",
        "Search by title",
        "Search by author",
        "Search by price",
        "Add book",
        "Edit my book",
        "Delete my book",
        "My books",
        "Clear my books",
        "Statistics"
    };

    public MenuService(IAuthService authService, IBookManager bookManager, IPurchaseService purchaseService, IInputService inputService)
    {
        this.authService = authService;
        this.bookManager = bookManager;
        this.purchaseService = purchaseService;
        this.inputService = inputService;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Book Manager");
            ShowItems(startItems);
            Console.WriteLine("0. Exit");

            int choice = inputService.ReadNumber("Your choice: ", 0, startItems.Length);

            switch (choice)
            {
                case 1:
                    Register();
                    break;
                case 2:
                    Login();
                    break;
                case 0:
                    Console.WriteLine("Goodbye!");
                    return;
            }
        }
    }

    private void Register()
    {
        string username = inputService.ReadText("Username: ");

        if (username.Length < 3)
        {
            Console.WriteLine("Username must have at least 3 characters.");
            return;
        }

        if (authService.UsernameExists(username))
        {
            Console.WriteLine("This username is already taken.");
            return;
        }

        string password = inputService.ReadText("Password: ");

        if (password.Length < 6 || !password.Any(char.IsDigit))
        {
            Console.WriteLine("Password must have at least 6 characters and one digit.");
            return;
        }

        authService.Register(username, password);
        Console.WriteLine("Registration completed. Now you can log in.");
    }

    private void Login()
    {
        string username = inputService.ReadText("Username: ");
        string password = inputService.ReadText("Password: ");

        User? user = authService.Login(username, password);

        if (user == null)
        {
            Console.WriteLine("Wrong username or password.");
            return;
        }

        ShowBookMenu(user);
    }

    private void ShowBookMenu(User user)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"User: {user.Username}");
            ShowItems(bookItems);
            Console.WriteLine("0. Logout");

            int choice = inputService.ReadNumber("Your choice: ", 0, bookItems.Length);

            switch (choice)
            {
                case 1:
                    BuyBook(user);
                    break;
                case 2:
                    ShowBooks(bookManager.GetAllBooks());
                    break;
                case 3:
                    ShowBooks(bookManager.SearchByTitle(inputService.ReadText("Title: ")));
                    break;
                case 4:
                    ShowBooks(bookManager.SearchByAuthor(inputService.ReadText("Author: ")));
                    break;
                case 5:
                    ShowBooks(bookManager.GetBooksUpToPrice(inputService.ReadPrice("Maximum price: ")));
                    break;
                case 6:
                    AddBook(user);
                    break;
                case 7:
                    EditBook(user);
                    break;
                case 8:
                    DeleteBook(user);
                    break;
                case 9:
                    ShowMyBooks(user);
                    break;
                case 10:
                    ClearMyBooks(user);
                    break;
                case 11:
                    ShowStatistics();
                    break;
                case 0:
                    return;
            }
        }
    }

    private void ShowItems(string[] items)
    {
        for (int i = 0; i < items.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i]}");
        }
    }

    private void AddBook(User user)
    {
        Console.WriteLine("1. Printed book");
        Console.WriteLine("2. E-book");
        int type = inputService.ReadNumber("Book type: ", 1, 2);

        string title = inputService.ReadText("Title: ");
        string author = inputService.ReadText("Author: ");
        int year = ReadYear();
        decimal price = inputService.ReadPrice("Price (GEL): ");

        Book book;

        if (type == 1)
        {
            int pageCount = inputService.ReadNumber("Page count: ", 1, 10000);
            book = new PrintedBook { PageCount = pageCount };
        }
        else
        {
            int fileSize = inputService.ReadNumber("File size (MB): ", 1, 5000);
            book = new EBook { FileSize = fileSize };
        }

        book.Title = title;
        book.Author = author;
        book.Year = year;
        book.Price = price;
        book.AddedBy = user.Username;

        bookManager.AddBook(book);
        Console.WriteLine("Book added.");
    }

    private int ReadYear()
    {
        return inputService.ReadNumber("Year: ", 1, DateTime.Now.Year);
    }

    private void ShowBooks(List<Book> books)
    {
        if (books.Count == 0)
        {
            Console.WriteLine("No books found.");
            return;
        }

        foreach (Book book in books)
        {
            Console.WriteLine(book.GetInfo());
        }
    }

    private Book? SelectOwnBook(User user)
    {
        int id = inputService.ReadNumber("Book ID: ", 1, int.MaxValue);
        Book? book = bookManager.GetById(id);

        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return null;
        }

        if (!user.IsOwner(book))
        {
            Console.WriteLine("You can only change books that you added.");
            return null;
        }

        return book;
    }

    private void EditBook(User user)
    {
        Book? book = SelectOwnBook(user);

        if (book == null)
        {
            return;
        }

        string title = inputService.ReadText("New title: ");
        string author = inputService.ReadText("New author: ");
        int year = ReadYear();
        decimal price = inputService.ReadPrice("New price (GEL): ");

        bookManager.UpdateBook(book.Id, title, author, year, price);
        Console.WriteLine("Book updated.");
    }

    private void DeleteBook(User user)
    {
        Book? book = SelectOwnBook(user);

        if (book == null)
        {
            return;
        }

        bookManager.DeleteBook(book.Id);
        Console.WriteLine("Book deleted.");
    }

    private void ShowStatistics()
    {
        List<Book> books = bookManager.GetAllBooks();

        if (books.Count == 0)
        {
            Console.WriteLine("No books found.");
            return;
        }

        Console.WriteLine($"Total books: {books.Count}");
        Console.WriteLine($"Printed books: {books.OfType<PrintedBook>().Count()}");
        Console.WriteLine($"E-books: {books.OfType<EBook>().Count()}");
        Console.WriteLine($"Average price: {books.Average(book => book.Price):F2} GEL");
        Console.WriteLine($"Cheapest: {bookManager.GetCheapestBook()?.Title}");
        Console.WriteLine($"Most expensive: {bookManager.GetMostExpensiveBook()?.Title}");
        Console.WriteLine("Books by author:");

        foreach (KeyValuePair<string, int> item in bookManager.CountByAuthor())
        {
            Console.WriteLine($"{item.Key}: {item.Value}");
        }
    }

    private void BuyBook(User user)
    {
        List<Book> books = bookManager.GetAllBooks();
        ShowBooks(books);

        if (books.Count == 0)
        {
            return;
        }

        int id = inputService.ReadNumber("Enter book ID (0 to go back): ", 0, int.MaxValue);

        if (id == 0)
        {
            return;
        }

        Book? book = bookManager.GetById(id);

        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        Console.WriteLine($"Title: {book.Title}");
        Console.WriteLine($"Author: {book.Author}");
        Console.WriteLine($"Price: {book.Price:F2} GEL");

        string answer = inputService.ReadText("Buy this book? (y/n): ");

        if (answer.ToLower() != "y")
        {
            return;
        }

        if (purchaseService.Buy(user, book))
        {
            Console.WriteLine("You bought the book.");
        }
        else
        {
            Console.WriteLine("You already have this book.");
        }
    }

    private void ShowMyBooks(User user)
    {
        List<Purchase> purchases = purchaseService.GetUserPurchases(user.Username);

        if (purchases.Count == 0)
        {
            Console.WriteLine("You have no books yet.");
            return;
        }

        foreach (Purchase purchase in purchases)
        {
            Console.WriteLine($"{purchase.Title} | {purchase.Author} | {purchase.Price:F2} GEL | {purchase.BoughtAt:g}");
        }

        Console.WriteLine($"Total spent: {purchaseService.GetTotalSpent(user.Username):F2} GEL");
    }

    private void ClearMyBooks(User user)
    {
        string answer = inputService.ReadText("Are you sure? (y/n): ");

        if (answer.ToLower() == "y")
        {
            purchaseService.ClearUserPurchases(user.Username);
            Console.WriteLine("Your book list is empty now.");
        }
    }
}
