using System.Globalization;
using GameStats.Application;
using GameStats.Algorithms;
using GameStats.Reports;
namespace GameStats.Presentation;

public sealed class ConsoleApplication(LibraryService service, string dataDirectory)
{
    public void Run()
    {
        Console.WriteLine("GameStats Manager | Data: " + dataDirectory);
        while (true)
        {
            Console.WriteLine("\n1 Add player  2 List players  3 Rename player  4 Add game  5 List games  6 Rename game");
            Console.WriteLine("7 Record gameplay  8 List gameplay  9 Correct gameplay  10 Search players");
            Console.WriteLine("11 Sort players  12 Most active  13 Game high scores  14 Export CSV  15 Reload  0 Exit");
            Console.Write("Choice: ");
            string? choice = Console.ReadLine();
            if (choice is null or "0") return;
            try
            {
                switch (choice.Trim())
                {
                    case "1": ShowResult(service.AddPlayer(Read("Username"))); break;
                    case "2": Players(); break;
                    case "3": Players(); ShowResult(service.RenamePlayer(Id("Player ID"), Read("New username"))); break;
                    case "4": ShowResult(service.AddGame(Read("Game title"))); break;
                    case "5": Games(); break;
                    case "6": Games(); ShowResult(service.RenameGame(Id("Game ID"), Read("New title"))); break;
                    case "7":
                        Players(); var player = Id("Player ID"); Games(); var game = Id("Game ID");
                        ShowResult(service.RecordGameplay(player, game, Hours(), Score())); break;
                    case "8": Records(); break;
                    case "9": Records(); ShowResult(service.CorrectGameplay(Id("Record ID"), Hours(), Score())); break;
                    case "10": Search(); break;
                    case "11": Sort(); break;
                    case "12": Show(new MostActiveReport(service).Generate()); break;
                    case "13": Games(); Show(new GameHighScoresReport(service, Id("Game ID")).Generate()); break;
                    case "14": Export(); break;
                    case "15": service.Reload(); Console.WriteLine("Saved data reloaded."); break;
                    default: Console.WriteLine("Choose one of the listed menu numbers."); break;
                }
            }
            catch (OperationCanceledException) { Console.WriteLine("Cancelled. No change made."); }
            catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException or InvalidDataException or IOException or UnauthorizedAccessException)
            { Console.WriteLine("Operation failed: " + ex.Message); }
        }
    }
    private static string Read(string label)
    {
        Console.Write(label + " (:cancel to return): ");
        var text = Console.ReadLine();
        if (text is null || text.Trim().Equals(":cancel", StringComparison.OrdinalIgnoreCase)) throw new OperationCanceledException();
        return text;
    }
    private static Guid Id(string label) => Guid.TryParse(Read(label), out var id) && id != Guid.Empty ? id : throw new ArgumentException("Enter a valid nonempty GUID.");
    private static decimal Hours() => decimal.TryParse(Read("Hours, use decimal point"), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var hours) ? hours : throw new ArgumentException("Enter a numeric hours value.");
    private static long Score() => long.TryParse(Read("Score"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var score) ? score : throw new ArgumentException("Enter a whole-number score.");
    private static void ShowResult(OperationResult result)
    { Console.WriteLine("Saved. ID: " + result.Id); if (result.Warning is not null) Console.WriteLine("Warning: " + result.Warning); }
    private void Players()
    {
        Console.WriteLine("Players:"); foreach (var p in service.State.Players) Console.WriteLine($"{p.Id} | {p.Username}");
        if (service.State.Players.Count == 0) Console.WriteLine("No players yet.");
    }
    private void Games()
    {
        Console.WriteLine("Games:"); foreach (var g in service.State.Games) Console.WriteLine($"{g.Id} | {g.Title}");
        if (service.State.Games.Count == 0) Console.WriteLine("No games yet.");
    }
    private void Records()
    {
        Console.WriteLine("Gameplay records:");
        foreach (var r in service.State.Records)
            Console.WriteLine($"{r.Id} | {service.RequirePlayer(r.PlayerId).Username} | {service.RequireGame(r.GameId).Title} | {r.Hours.ToString("0.00", CultureInfo.InvariantCulture)} hours | score {r.Score}");
        if (service.State.Records.Count == 0) Console.WriteLine("No gameplay yet.");
    }
    private void Search()
    {
        var query = Read("Exact username or player ID").Trim();
        var p = Guid.TryParse(query, out var id) ? PlayerSearch.FindById(service.State.Players, id) : PlayerSearch.FindByUsername(service.State.Players, query);
        Console.WriteLine(p is null ? "Player not found." : $"{p.Id} | {p.Username}");
    }
    private void Sort()
    {
        var mode = Read("Sort by 1 total hours or 2 username").Trim();
        Comparison<PlayerSummary> compare = mode switch { "1" => PlayerSorter.CompareHours, "2" => PlayerSorter.CompareNames, _ => throw new ArgumentException("Choose 1 or 2.") };
        var source = service.Summaries();
        var manual = PlayerSorter.InsertionSort(source, compare);
        var reference = source.OrderBy(x => x, Comparer<PlayerSummary>.Create(compare)).ToList();
        foreach (var row in manual) Console.WriteLine($"{row.Username} | {row.TotalHours.ToString("0.00", CultureInfo.InvariantCulture)} hours");
        if (manual.Count == 0) Console.WriteLine("No players yet.");
        Console.WriteLine("Manual insertion sort agrees with built-in ordering: " + manual.SequenceEqual(reference));
    }
    private static void Show(ReportData report)
    {
        Console.WriteLine(report.Title); Console.WriteLine(string.Join(" | ", report.Headers));
        foreach (var row in report.Rows) Console.WriteLine(string.Join(" | ", row));
        if (report.Rows.Count == 0) Console.WriteLine("No results.");
    }
    private void Export()
    {
        var type = Read("Report: 1 most active or 2 per-game scores").Trim();
        ReportBase<PlayerSummary> report;
        if (type == "1") report = new MostActiveReport(service);
        else if (type == "2") { Games(); report = new GameHighScoresReport(service, Id("Game ID")); }
        else throw new ArgumentException("Choose 1 or 2.");
        var data = report.Generate(); Show(data);
        var directory = Path.Combine(dataDirectory, "reports"); Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, $"report-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.csv");
        CsvReportWriter.Write(data, path); Console.WriteLine("Exported: " + path);
    }
}
