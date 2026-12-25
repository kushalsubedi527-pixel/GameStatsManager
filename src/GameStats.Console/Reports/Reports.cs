using System.Globalization;
using System.Text;
using GameStats.Application;
using GameStats.Algorithms;
namespace GameStats.Reports;

public sealed record ReportData(string Title, IReadOnlyList<string> Headers, IReadOnlyList<string[]> Rows);

public abstract class ReportBase<T>
{
    // Template Method: subclasses supply selection/ordering and formatting, not the workflow.
    public ReportData Generate()
    {
        var rows = SelectAndOrder();
        return new(Title, Headers, rows.Select(FormatRow).ToArray());
    }
    protected abstract string Title { get; }
    protected abstract IReadOnlyList<string> Headers { get; }
    protected abstract IReadOnlyList<T> SelectAndOrder();
    protected abstract string[] FormatRow(T row);
    protected static string Hours(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}

public sealed class MostActiveReport(LibraryService service) : ReportBase<PlayerSummary>
{
    protected override string Title => "Most active players";
    protected override IReadOnlyList<string> Headers => ["Player ID", "Username", "Total hours"];
    protected override IReadOnlyList<PlayerSummary> SelectAndOrder() => PlayerSorter.InsertionSort(service.Summaries(), PlayerSorter.CompareHours);
    protected override string[] FormatRow(PlayerSummary row) => [row.Id.ToString(), row.Username, Hours(row.TotalHours)];
}

public sealed class GameHighScoresReport(LibraryService service, Guid gameId) : ReportBase<PlayerSummary>
{
    protected override string Title => "High scores: " + service.RequireGame(gameId).Title;
    protected override IReadOnlyList<string> Headers => ["Player ID", "Username", "Best score", "Game hours"];
    protected override IReadOnlyList<PlayerSummary> SelectAndOrder() => PlayerSorter.InsertionSort(service.Summaries(gameId).Where(x => x.BestScore.HasValue), PlayerSorter.CompareScores);
    protected override string[] FormatRow(PlayerSummary row) => [row.Id.ToString(), row.Username, row.BestScore!.Value.ToString(CultureInfo.InvariantCulture), Hours(row.TotalHours)];
}

public static class CsvReportWriter
{
    public static string Escape(string text)
    {
        // Quoting alone does not stop a spreadsheet interpreting a cell as a formula.
        ArgumentNullException.ThrowIfNull(text);
        string trimmed = text.TrimStart();
        if (trimmed.Length > 0 && ("=+-@".Contains(trimmed[0]) || text[0] is '\t' or '\r' or '\n')) text = "'" + text;
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }
    public static void Write(ReportData report, string path)
    {
        ArgumentNullException.ThrowIfNull(report);
        if (report.Headers is null || report.Rows is null || report.Headers.Count == 0 || report.Headers.Any(x => x is null) ||
            report.Rows.Any(row => row is null || row.Length != report.Headers.Count || row.Any(x => x is null)))
            throw new ArgumentException("CSV requires non-null headers and consistently sized, non-null rows.");
        path = Path.GetFullPath(path);
        string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                using (var writer = new StreamWriter(stream, new UTF8Encoding(false), leaveOpen: true))
                {
                    writer.WriteLine(string.Join(",", report.Headers.Select(Escape)));
                    foreach (var row in report.Rows) writer.WriteLine(string.Join(",", row.Select(Escape)));
                    writer.Flush();
                }
                stream.Flush(true);
            }
            File.Move(temporary, path); // No overwrite: publish only the complete export.
        }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
