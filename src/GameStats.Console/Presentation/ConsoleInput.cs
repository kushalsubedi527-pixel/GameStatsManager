using System.Globalization;

namespace GameStats.Presentation;

public static class ConsoleInput
{
    public static string Read(string label)
    {
        Console.Write(label + " (:cancel to return): ");
        var value = Console.ReadLine();
        if (value is null || value.Trim().Equals(":cancel", StringComparison.OrdinalIgnoreCase))
            throw new OperationCanceledException();
        return value.Trim();
    }

    public static Guid ResolveSelection(string input, IReadOnlyList<Guid> ids)
    {
        if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
        {
            if (number >= 1 && number <= ids.Count) return ids[number - 1];
            throw new ArgumentException($"Choose a number from 1 to {ids.Count}.");
        }
        if (Guid.TryParse(input, out var id) && id != Guid.Empty && ids.Contains(id)) return id;
        throw new ArgumentException("Choose a listed number or paste the full ID of a listed record.");
    }

    public static Guid Select(string label, IReadOnlyList<Guid> ids)
    {
        if (ids.Count == 0) throw new ArgumentException("There are no records to select. Create the required records first.");
        return ResolveSelection(Read(label + " number or full ID"), ids);
    }

    public static decimal Hours() => decimal.TryParse(Read("Hours (0-24, up to 2 decimal places)"),
        NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value)
        ? value : throw new ArgumentException("Enter numeric hours using a decimal point, for example 1.25.");

    public static long Score() => long.TryParse(Read("Score (whole number, zero or higher)"),
        NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
        ? value : throw new ArgumentException("Enter a whole-number score.");
}
