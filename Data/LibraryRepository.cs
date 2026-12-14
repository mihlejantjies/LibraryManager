using LibraryManager.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LibraryManager.Data;

/// <summary>
/// All database access lives here, so Program.cs never writes SQL itself.
/// Every query uses parameters (@Name) - never build SQL by joining strings.
/// </summary>
public class LibraryRepository
{
    private readonly string _connectionString;

    public LibraryRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    private SqlConnection OpenConnection()
    {
        var conn = new SqlConnection(_connectionString);
        conn.Open();
        return conn;
    }

    // ---------------------------------------------------------------
    // Books
    // ---------------------------------------------------------------
    public List<Book> GetAllBooks() => SearchBooks(string.Empty);

    public List<Book> SearchBooks(string searchText)
    {
        const string sql = @"
            SELECT  b.BookID, b.Title, b.Author, b.Genre, b.PublishedYear, b.TotalCopies,
                    b.TotalCopies - COUNT(l.LoanID) AS CopiesAvailable
            FROM    Books b
            LEFT JOIN Loans l ON l.BookID = b.BookID AND l.ReturnDate IS NULL
            WHERE   b.Title LIKE @Search OR b.Author LIKE @Search
            GROUP BY b.BookID, b.Title, b.Author, b.Genre, b.PublishedYear, b.TotalCopies
            ORDER BY b.Title;";

        using var conn = OpenConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 210).Value = $"%{searchText}%";

        var books = new List<Book>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            books.Add(new Book
            {
                BookId          = reader.GetInt32(0),
                Title           = reader.GetString(1),
                Author          = reader.GetString(2),
                Genre           = reader.GetString(3),
                PublishedYear   = reader.IsDBNull(4) ? null : reader.GetInt16(4),
                TotalCopies     = reader.GetInt32(5),
                CopiesAvailable = reader.GetInt32(6)
            });
        }
        return books;
    }

    // ---------------------------------------------------------------
    // Loans
    // ---------------------------------------------------------------
    public List<Loan> GetOverdueLoans()
    {
        const string sql = @"
            SELECT  l.LoanID, m.FirstName + ' ' + m.LastName, b.Title,
                    l.LoanDate, l.DueDate, l.ReturnDate
            FROM    Loans l
            JOIN    Members m ON m.MemberID = l.MemberID
            JOIN    Books   b ON b.BookID   = l.BookID
            WHERE   l.ReturnDate IS NULL AND l.DueDate < CAST(GETDATE() AS DATE)
            ORDER BY l.DueDate;";

        using var conn = OpenConnection();
        using var cmd = new SqlCommand(sql, conn);
        return ReadLoans(cmd);
    }

    /// <summary>Calls usp_CheckoutBook. Returns the new LoanID.
    /// Throws SqlException (Number 50001-50005) if a business rule fails.</summary>
    public int CheckoutBook(int memberId, int bookId)
    {
        using var conn = OpenConnection();
        using var cmd = new SqlCommand("usp_CheckoutBook", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;
        cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookId;

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>Calls usp_ReturnBook. Returns the fine owed (0 if on time).</summary>
    public decimal ReturnBook(int loanId)
    {
        using var conn = OpenConnection();
        using var cmd = new SqlCommand("usp_ReturnBook", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add("@LoanID", SqlDbType.Int).Value = loanId;

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? reader.GetDecimal(1) : 0m;
    }

    // ---------------------------------------------------------------
    // TODO (your turn!) - use the methods above as a pattern
    // ---------------------------------------------------------------

    // TODO 1: Return the current (not returned) loans for one member.
    //         Hint: same as GetOverdueLoans, but WHERE l.MemberID = @MemberID AND l.ReturnDate IS NULL
    public List<Loan> GetCurrentLoansForMember(int memberId)
    {
        throw new NotImplementedException("TODO 1: write GetCurrentLoansForMember");
    }

    // TODO 2: Return the top N most-borrowed titles with their loan counts.
    //         Hint: SELECT TOP (@Top) ... COUNT(l.LoanID) ... GROUP BY ... ORDER BY ... DESC
    public List<(string Title, int TimesBorrowed)> GetMostBorrowed(int top)
    {
        throw new NotImplementedException("TODO 2: write GetMostBorrowed");
    }

    // TODO 3: Insert a new book and return its new BookID.
    //         Hint: INSERT ... ; SELECT CAST(SCOPE_IDENTITY() AS INT);  then ExecuteScalar()
    public int AddBook(Book book)
    {
        throw new NotImplementedException("TODO 3: write AddBook");
    }

    // TODO 4: Return all active members (for the "List members" menu option).
    public List<Member> GetActiveMembers()
    {
        throw new NotImplementedException("TODO 4: write GetActiveMembers");
    }

    // ---------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------
    private static List<Loan> ReadLoans(SqlCommand cmd)
    {
        var loans = new List<Loan>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            loans.Add(new Loan
            {
                LoanId     = reader.GetInt32(0),
                MemberName = reader.GetString(1),
                Title      = reader.GetString(2),
                LoanDate   = reader.GetDateTime(3),
                DueDate    = reader.GetDateTime(4),
                ReturnDate = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
            });
        }
        return loans;
    }
}
