using LibraryManager;
using LibraryManager.Data;
using LibraryManager.Models;
using LibraryManager.UI;
using Microsoft.Data.SqlClient;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var repo = new LibraryRepository(AppConfig.ConnectionString);

while (true)
{
    Console.Clear();
    ConsoleHelpers.Header("LIBRARY MANAGER");
    Console.WriteLine(" 1. List all books");
    Console.WriteLine(" 2. Search books");
    Console.WriteLine(" 3. Check out a book");
    Console.WriteLine(" 4. Return a book");
    Console.WriteLine(" 5. Show overdue loans");
    Console.WriteLine(" 6. Member's current loans   (TODO 1)");
    Console.WriteLine(" 7. Most-borrowed titles     (TODO 2)");
    Console.WriteLine(" 8. Add a new book           (TODO 3)");
    Console.WriteLine(" 9. List members             (TODO 4)");
    Console.WriteLine(" 0. Exit");

    int choice = ConsoleHelpers.ReadInt("\nChoose an option: ");
    if (choice == 0) break;

    try
    {
        switch (choice)
        {
            case 1: ShowBooks(repo.GetAllBooks()); break;
            case 2: ShowBooks(repo.SearchBooks(ConsoleHelpers.ReadText("Title or author contains: "))); break;
            case 3: CheckOut(); break;
            case 4: Return(); break;
            case 5: ShowOverdue(); break;
            case 6: /* TODO 1: ask for a MemberID, call repo.GetCurrentLoansForMember, print them */ break;
            case 7: /* TODO 2: call repo.GetMostBorrowed(5) and print a ranked list */ break;
            case 8: /* TODO 3: ask for title/author/genre/year/copies, call repo.AddBook */ break;
            case 9: /* TODO 4: call repo.GetActiveMembers and print them in a table */ break;
            default: ConsoleHelpers.Error("Not a valid option."); break;
        }
    }
    catch (SqlException ex) when (ex.Number >= 50000)
    {
        // Our own business-rule errors from THROW in the stored procedures
        ConsoleHelpers.Error($"Can't do that: {ex.Message}");
    }
    catch (SqlException ex)
    {
        ConsoleHelpers.Error($"Database error: {ex.Message}");
        ConsoleHelpers.Warning("Check the connection string in AppConfig.cs and that LibraryDB exists.");
    }
    catch (NotImplementedException ex)
    {
        ConsoleHelpers.Warning(ex.Message);
    }

    ConsoleHelpers.Pause();
}

Console.WriteLine("Goodbye!");

// ------------------------------------------------------------------
// Menu actions
// ------------------------------------------------------------------
void ShowBooks(List<Book> books)
{
    ConsoleHelpers.Header($"BOOKS ({books.Count})");
    if (books.Count == 0) { Console.WriteLine("No books found."); return; }

    Console.WriteLine($"{"ID",-4}{"Title",-30}{"Author",-26}{"Available",-10}");
    foreach (var b in books)
    {
        Console.Write($"{b.BookId,-4}{ConsoleHelpers.Fit(b.Title, 29)} {ConsoleHelpers.Fit(b.Author, 25)} ");
        if (b.IsAvailable) ConsoleHelpers.Success($"{b.CopiesAvailable}/{b.TotalCopies}");
        else               ConsoleHelpers.Error($"0/{b.TotalCopies}");
    }
}

void CheckOut()
{
    ConsoleHelpers.Header("CHECK OUT");
    int memberId = ConsoleHelpers.ReadInt("Member ID: ");
    int bookId   = ConsoleHelpers.ReadInt("Book ID:   ");

    int loanId = repo.CheckoutBook(memberId, bookId);
    ConsoleHelpers.Success($"Done! Loan #{loanId} is due back on {DateTime.Today.AddDays(14):dd MMM yyyy}.");
}

void Return()
{
    ConsoleHelpers.Header("RETURN");
    int loanId = ConsoleHelpers.ReadInt("Loan ID: ");

    decimal fine = repo.ReturnBook(loanId);
    if (fine > 0) ConsoleHelpers.Warning($"Returned late. Fine owed: R{fine:0.00}");
    else          ConsoleHelpers.Success("Returned on time. Thank you!");
}

void ShowOverdue()
{
    var loans = repo.GetOverdueLoans();
    ConsoleHelpers.Header($"OVERDUE LOANS ({loans.Count})");
    if (loans.Count == 0) { ConsoleHelpers.Success("Nothing overdue!"); return; }

    Console.WriteLine($"{"Loan",-6}{"Member",-22}{"Title",-28}{"Due",-13}{"Days",-6}{"Fine",-8}");
    foreach (var l in loans)
    {
        Console.WriteLine($"{l.LoanId,-6}{ConsoleHelpers.Fit(l.MemberName, 21)} " +
                          $"{ConsoleHelpers.Fit(l.Title, 27)} {l.DueDate:dd MMM yyyy}  " +
                          $"{l.DaysOverdue,-6}R{l.Fine:0.00}");
    }
    ConsoleHelpers.Warning($"\nTotal outstanding fines: R{loans.Sum(l => l.Fine):0.00}");
}
