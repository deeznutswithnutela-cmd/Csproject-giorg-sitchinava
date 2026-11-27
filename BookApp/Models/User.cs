namespace BookApp.Models;

public class User
{
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";

    public bool IsOwner(Book book)
    {
        return book.AddedBy.Equals(Username, StringComparison.OrdinalIgnoreCase);
    }
}
