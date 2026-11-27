namespace BookApp.Models;

public class PrintedBook : Book
{
    public int PageCount { get; set; }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}  Printed, {PageCount} pages";
    }
}
