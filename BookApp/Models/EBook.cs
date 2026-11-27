namespace BookApp.Models;

public class EBook : Book
{
    public int FileSize { get; set; }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}  E-book, {FileSize} MB";
    }
}
