using BookApp.Interfaces;
using BookApp.Models;

namespace BookApp.Services;

public class BookManager : IBookManager
{
    private readonly IFileService<Book> fileService;
    private readonly List<Book> books;

    public BookManager(IFileService<Book> fileService)
    {
        this.fileService = fileService;
        books = fileService.Load();
    }

    public void AddBook(Book book)
    {
        book.Id = books.Any() ? books.Max(item => item.Id) + 1 : 1;
        books.Add(book);
        fileService.Save(books);
    }

    public List<Book> GetAllBooks()
    {
        return books.OrderBy(book => book.Title).ToList();
    }

    public List<Book> SearchByTitle(string title)
    {
        return books
            .Where(book => book.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
            .OrderBy(book => book.Title)
            .ToList();
    }

    public List<Book> SearchByAuthor(string author)
    {
        return books
            .Where(book => book.Author.Contains(author, StringComparison.OrdinalIgnoreCase))
            .OrderBy(book => book.Year)
            .ToList();
    }

    public Book? GetById(int id)
    {
        return books.FirstOrDefault(book => book.Id == id);
    }

    public bool UpdateBook(int id, string title, string author, int year, decimal price)
    {
        Book? book = GetById(id);

        if (book == null)
        {
            return false;
        }

        book.Title = title;
        book.Author = author;
        book.Year = year;
        book.Price = price;
        fileService.Save(books);

        return true;
    }

    public bool DeleteBook(int id)
    {
        Book? book = GetById(id);

        if (book == null)
        {
            return false;
        }

        books.Remove(book);
        fileService.Save(books);

        return true;
    }

    public Dictionary<string, int> CountByAuthor()
    {
        return books
            .GroupBy(book => book.Author)
            .OrderByDescending(group => group.Count())
            .ToDictionary(group => group.Key, group => group.Count());
    }

    public List<Book> GetBooksUpToPrice(decimal maxPrice)
    {
        return books
            .Where(book => book.Price <= maxPrice)
            .OrderBy(book => book.Price)
            .ToList();
    }

    public Book? GetCheapestBook()
    {
        return books.MinBy(book => book.Price);
    }

    public Book? GetMostExpensiveBook()
    {
        return books.MaxBy(book => book.Price);
    }
}
