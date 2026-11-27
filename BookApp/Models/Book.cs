using System.Text.Json.Serialization;

namespace BookApp.Models;

[JsonDerivedType(typeof(PrintedBook), "printed")]
[JsonDerivedType(typeof(EBook), "ebook")]
public abstract class Book
{
    private string title = "";
    private string author = "";

    public int Id { get; set; }

    public string Title
    {
        get => title;
        set => title = value.Trim();
    }

    public string Author
    {
        get => author;
        set => author = value.Trim();
    }

    public int Year { get; set; }
    public decimal Price { get; set; }
    public string AddedBy { get; set; } = "";

    public virtual string GetInfo()
    {
        return $"{Id}. {Title}  {Author}  {Year}  {Price} GEL";
    }
}
