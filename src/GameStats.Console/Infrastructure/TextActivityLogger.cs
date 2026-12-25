using System.Globalization;
using GameStats.Application;

namespace GameStats.Infrastructure;

public sealed class TextActivityLogger : IActivityLogger
{
    private readonly string path;

    public TextActivityLogger(string path) => this.path = Path.GetFullPath(path);

    public void Write(string action, string details)
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(details);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.AppendAllText(path, $"{DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture)} | {SingleLine(action)} | {SingleLine(details)}{Environment.NewLine}");
    }

    private static string SingleLine(string text) => text.Replace("\r", "\\r").Replace("\n", "\\n");
}
