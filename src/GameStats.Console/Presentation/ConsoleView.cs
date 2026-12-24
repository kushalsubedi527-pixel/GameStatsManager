using System.Globalization;

namespace GameStats.Presentation;

public static class ConsoleView
{
    public static void Heading(string title)
    {
        Console.WriteLine();
        WriteColor(title.ToUpperInvariant(), ConsoleColor.Cyan);
    }

    public static void Success(string message) => WriteColor(message, ConsoleColor.Green);
    public static void Warning(string message) => WriteColor(message, ConsoleColor.Yellow);
    public static void Error(string message) => WriteColor(message, ConsoleColor.Red);

    private static void WriteColor(string message, ConsoleColor color)
    {
        if (Console.IsOutputRedirected) { Console.WriteLine(message); return; }
        var previous = Console.ForegroundColor;
        try { Console.ForegroundColor = color; Console.WriteLine(message); }
        finally { Console.ForegroundColor = previous; }
    }

    public static string Hours(decimal hours) => hours.ToString("0.00", CultureInfo.InvariantCulture);

    public static string Fit(string text, int width)
    {
        if (width < 1) throw new ArgumentOutOfRangeException(nameof(width));
        // Truncate whole text elements, preserving surrogate pairs and combining marks.
        var parts = StringInfo.ParseCombiningCharacters(text);
        if (parts.Length <= width) return text.PadRight(text.Length + width - parts.Length);
        return width == 1 ? "~" : text[..parts[width - 1]] + "~";
    }

    public static void Table(IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<string>> rows, IReadOnlyList<int> widths)
    {
        if (headers.Count != widths.Count) throw new ArgumentException("Table headers and widths must match.");
        Console.WriteLine(string.Join("  ", headers.Select((h, i) => Fit(h, widths[i]))));
        int count = 0;
        foreach (var row in rows)
        {
            if (row.Count != headers.Count) throw new ArgumentException("Table row width does not match headers.");
            Console.WriteLine(string.Join("  ", row.Select((cell, i) => Fit(cell, widths[i]))));
            count++;
        }
        if (count == 0) Console.WriteLine("No results.");
        Console.WriteLine($"{count} record(s)");
    }
}
