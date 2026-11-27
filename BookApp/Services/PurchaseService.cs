using BookApp.Interfaces;
using BookApp.Models;

namespace BookApp.Services;

public class PurchaseService : IPurchaseService
{
    private readonly IFileService<Purchase> fileService;

    public PurchaseService(IFileService<Purchase> fileService)
    {
        this.fileService = fileService;
    }

    public bool Buy(User user, Book book)
    {
        List<Purchase> purchases = fileService.Load();

        bool alreadyBought = purchases.Any(purchase =>
            purchase.BookId == book.Id &&
            purchase.Title == book.Title &&
            purchase.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase));

        if (alreadyBought)
        {
            return false;
        }

        purchases.Add(new Purchase
        {
            Username = user.Username,
            BookId = book.Id,
            Title = book.Title,
            Author = book.Author,
            Price = book.Price,
            BoughtAt = DateTime.Now
        });

        fileService.Save(purchases);

        return true;
    }

    public List<Purchase> GetUserPurchases(string username)
    {
        return fileService.Load()
            .Where(purchase => purchase.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(purchase => purchase.BoughtAt)
            .ToList();
    }

    public decimal GetTotalSpent(string username)
    {
        return GetUserPurchases(username).Sum(purchase => purchase.Price);
    }

    public void ClearUserPurchases(string username)
    {
        List<Purchase> otherPurchases = fileService.Load()
            .Where(purchase => !purchase.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (otherPurchases.Count == 0)
        {
            fileService.Delete();
        }
        else
        {
            fileService.Save(otherPurchases);
        }
    }
}
