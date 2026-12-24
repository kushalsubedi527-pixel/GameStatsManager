using System.Globalization;
using GameStats.Application;
namespace GameStats.Infrastructure;
public sealed class TextActivityLogger(string path) : IActivityLogger
{
    public void Write(string action, string details)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        File.AppendAllText(path, $"{DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture)} | {action} | {details}{Environment.NewLine}");
    }
}
