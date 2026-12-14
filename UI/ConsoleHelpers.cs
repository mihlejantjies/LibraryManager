namespace LibraryManager.UI;

public static class ConsoleHelpers
{
    public static void Header(string text)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"=== {text} ===");
        Console.ResetColor();
    }

    public static void Success(string text) => WriteColour(text, ConsoleColor.Green);
    public static void Error(string text)   => WriteColour(text, ConsoleColor.Red);
    public static void Warning(string text) => WriteColour(text, ConsoleColor.Yellow);

    private static void WriteColour(string text, ConsoleColor colour)
    {
        Console.ForegroundColor = colour;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    /// <summary>Keeps asking until the user types a whole number.</summary>
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value))
                return value;
            Error("Please enter a whole number.");
        }
    }

    public static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press Enter to continue...");
        Console.ReadLine();
    }

    /// <summary>Shortens long text so table columns stay aligned.</summary>
    public static string Fit(string text, int width) =>
        text.Length <= width ? text.PadRight(width) : text[..(width - 1)] + "…";
}
