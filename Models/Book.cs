namespace LibraryManager.Models;

public class Book
{
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public short? PublishedYear { get; set; }
    public int TotalCopies { get; set; }
    public int CopiesAvailable { get; set; }

    public bool IsAvailable => CopiesAvailable > 0;
}
