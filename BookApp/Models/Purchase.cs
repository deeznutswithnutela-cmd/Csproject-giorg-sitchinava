namespace BookApp.Models;

public class Purchase
{
    public string Username { get; set; } = "";
    public int BookId { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime BoughtAt { get; set; }
}
