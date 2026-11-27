using BookApp.Models;

namespace BookApp.Interfaces;

public interface IBookManager
{
    void AddBook(Book book);
    List<Book> GetAllBooks();
    List<Book> SearchByTitle(string title);
    List<Book> SearchByAuthor(string author);
    Book? GetById(int id);
    bool UpdateBook(int id, string title, string author, int year, decimal price);
    bool DeleteBook(int id);
    Dictionary<string, int> CountByAuthor();
    List<Book> GetBooksUpToPrice(decimal maxPrice);
    Book? GetCheapestBook();
    Book? GetMostExpensiveBook();
}
