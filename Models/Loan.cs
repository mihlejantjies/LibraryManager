namespace LibraryManager.Models;

public class Loan
{
    public int LoanId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTime LoanDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public int DaysOverdue
    {
        get
        {
            var end = ReturnDate ?? DateTime.Today;
            var days = (end.Date - DueDate.Date).Days;
            return days > 0 ? days : 0;
        }
    }

    public decimal Fine => DaysOverdue * 2.00m;   // R2 per day, same as the SQL script
}
