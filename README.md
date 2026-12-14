# Library Manager (C# console + SQL Server)

A beginner C# project that sits on top of the `LibraryDB` database from `LibrarySystem.sql`.

## Setup
1. Run `LibrarySystem.sql` in SSMS so `LibraryDB` exists, including the stored procedures.
2. Open `AppConfig.cs` and set `Server=` to your SQL Server instance (`localhost`, `localhost\SQLEXPRESS` or `(localdb)\MSSQLLocalDB`).
3. Open the folder in Visual Studio 2022 (or open `LibraryManager.csproj`), or run from a terminal:
   ```
   dotnet run
   ```
   The `Microsoft.Data.SqlClient` package restores automatically. You need the .NET 8 SDK.

## Project structure
```
LibraryManager/
├── Program.cs                 menu loop + menu actions
├── AppConfig.cs               connection string
├── Models/                    Book, Member, Loan (plain data classes)
├── Data/LibraryRepository.cs  ALL the SQL lives here
└── UI/ConsoleHelpers.cs       input validation, coloured output
```

## Already working
- List and search books, with live copies-available counts
- Check out a book (calls `usp_CheckoutBook`; business-rule errors are shown nicely)
- Return a book (calls `usp_ReturnBook` and shows any fine)
- Overdue loans with fines and a total

## Your TODOs (in order of difficulty)
1. **Member's current loans:** `GetCurrentLoansForMember` + menu option 6
2. **Most-borrowed titles:** `GetMostBorrowed` + menu option 7 (returns a tuple list)
3. **Add a book:** `AddBook` + menu option 8 (use `SCOPE_IDENTITY()`)
4. **List members:** `GetActiveMembers` + menu option 9

## Stretch goals
- Add a member, and deactivate a member
- Show a member's full borrowing history
- Make the repository methods `async` (`OpenAsync`, `ExecuteReaderAsync`)
- Move the connection string into `appsettings.json`
- Add an `ILibraryRepository` interface and write unit tests against a fake one
- Rebuild the UI in WPF, reusing the same `Models` and `Data` folders unchanged

