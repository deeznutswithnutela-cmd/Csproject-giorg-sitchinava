using BookApp.Models;

namespace BookApp.Interfaces;

public interface IPurchaseService
{
    bool Buy(User user, Book book);
    List<Purchase> GetUserPurchases(string username);
    decimal GetTotalSpent(string username);
    void ClearUserPurchases(string username);
}
