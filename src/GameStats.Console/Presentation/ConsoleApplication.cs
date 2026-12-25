using GameStats.Application;
using GameStats.Algorithms;
using GameStats.Reports;
namespace GameStats.Presentation;

public sealed class ConsoleApplication(LibraryService service, string dataDirectory)
{
    public void Run()
    {
        Console.WriteLine("GameStats Manager | Data: " + dataDirectory);
        Console.WriteLine("Changes save automatically. Choose listed record numbers or use full IDs.");
        while (true)
        {
            Menu();
            string? choice = Console.ReadLine();
            if (choice is null || choice.Trim() == "0")
            { ConsoleView.Success("Session ended. Saved data is available next time."); return; }
            try { Execute(choice.Trim()); }
            catch (OperationCanceledException) { ConsoleView.Warning("Cancelled. No change made."); }
            catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException or InvalidDataException or IOException or UnauthorizedAccessException)
            { ConsoleView.Error("Operation failed: " + ex.Message); }
        }
    }

    private void Menu()
    {
        ConsoleView.Heading("GameStats Manager");
        Console.WriteLine($"{service.State.Players.Count} players   {service.State.Games.Count} games   {service.State.Records.Count} gameplay records");
        Console.WriteLine();
        Console.WriteLine("PLAYERS                     GAMES");
        Console.WriteLine(" 1  Add player               4  Add game");
        Console.WriteLine(" 2  List players             5  List games");
        Console.WriteLine(" 3  Rename player            6  Rename game");
        Console.WriteLine();
        Console.WriteLine("GAMEPLAY                    FIND AND REPORT");
        Console.WriteLine(" 7  Record gameplay         10  Search players");
        Console.WriteLine(" 8  List gameplay           11  Sort players");
        Console.WriteLine(" 9  Correct gameplay        12  Most-active ranking");
        Console.WriteLine("                            13  Game high scores");
        Console.WriteLine("                            14  Export CSV report");
        Console.WriteLine();
        Console.WriteLine("DELETE (confirmation required)");
        Console.WriteLine("16  Delete player           17  Delete game");
        Console.WriteLine("18  Delete gameplay");
        Console.WriteLine("15  Reload saved data        0  Exit");
        Console.Write("Choice: ");
    }

    private void Execute(string choice)
    {
        switch (choice)
        {
            case "1": ConsoleView.Heading("Add player"); ShowResult(service.AddPlayer(ConsoleInput.Read("Username"))); break;
            case "2": Players(); break;
            case "3": ShowResult(service.RenamePlayer(SelectPlayer(), ConsoleInput.Read("New username"))); break;
            case "4": ConsoleView.Heading("Add game"); ShowResult(service.AddGame(ConsoleInput.Read("Game title"))); break;
            case "5": Games(); break;
            case "6": ShowResult(service.RenameGame(SelectGame(), ConsoleInput.Read("New title"))); break;
            case "7":
                ConsoleView.Heading("Record gameplay");
                var player = SelectPlayer(); var game = SelectGame();
                ShowResult(service.RecordGameplay(player, game, ConsoleInput.Hours(), ConsoleInput.Score())); break;
            case "8": Records(); break;
            case "9":
                Records();
                var record = ConsoleInput.Select("Gameplay record", service.State.Records.Select(x => x.Id).ToArray());
                ShowResult(service.CorrectGameplay(record, ConsoleInput.Hours(), ConsoleInput.Score())); break;
            case "10": Search(); break;
            case "11": Sort(); break;
            case "12": Show(new MostActiveReport(service).Generate()); break;
            case "13": Show(new GameHighScoresReport(service, SelectGame()).Generate()); break;
            case "14": Export(); break;
            case "15": service.Reload(); ConsoleView.Success("Saved data reloaded."); break;
            case "16":
                var playerToDelete = SelectPlayer(); ConfirmDeletion();
                ShowResult(service.DeletePlayer(playerToDelete)); break;
            case "17":
                var gameToDelete = SelectGame(); ConfirmDeletion();
                ShowResult(service.DeleteGame(gameToDelete)); break;
            case "18":
                Records();
                var recordToDelete = ConsoleInput.Select("Gameplay record", service.State.Records.Select(x => x.Id).ToArray());
                ConfirmDeletion(); ShowResult(service.DeleteGameplay(recordToDelete)); break;
            default: ConsoleView.Warning("Choose one of the listed menu numbers."); break;
        }
    }

    private static void ConfirmDeletion()
    {
        if (ConsoleInput.Read("Type DELETE to permanently remove the selected record") != "DELETE")
            throw new OperationCanceledException();
    }

    private Guid SelectPlayer()
    {
        Players();
        var id = ConsoleInput.Select("Player", service.State.Players.Select(x => x.Id).ToArray());
        Console.WriteLine("Selected player: " + service.RequirePlayer(id).Username);
        return id;
    }

    private Guid SelectGame()
    {
        Games();
        var id = ConsoleInput.Select("Game", service.State.Games.Select(x => x.Id).ToArray());
        Console.WriteLine("Selected game: " + service.RequireGame(id).Title);
        return id;
    }

    private static void ShowResult(OperationResult result)
    {
        ConsoleView.Success("Saved. ID: " + result.Id);
        if (result.Warning is not null) ConsoleView.Warning("Warning: " + result.Warning);
    }

    private void Players()
    {
        ConsoleView.Heading("Players");
        var totals = service.Summaries().ToDictionary(x => x.Id);
        ConsoleView.Table(["No.", "Username", "Hours", "Player ID"],
            service.State.Players.Select((p, i) => (IReadOnlyList<string>)[(i + 1).ToString(), p.Username, ConsoleView.Hours(totals[p.Id].TotalHours), p.Id.ToString()]),
            [4, 24, 8, 36]);
    }

    private void Games()
    {
        ConsoleView.Heading("Games");
        ConsoleView.Table(["No.", "Game", "Game ID"],
            service.State.Games.Select((g, i) => (IReadOnlyList<string>)[(i + 1).ToString(), g.Title, g.Id.ToString()]),
            [4, 30, 36]);
        Console.WriteLine("Long titles are shortened for display; selection shows the complete title.");
    }

    private void Records()
    {
        ConsoleView.Heading("Gameplay records");
        var players = service.State.Players.ToDictionary(x => x.Id, x => x.Username);
        var games = service.State.Games.ToDictionary(x => x.Id, x => x.Title);
        ConsoleView.Table(["No.", "Player", "Game", "Hours", "Score"],
            service.State.Records.Select((r, i) => (IReadOnlyList<string>)[(i + 1).ToString(), players[r.PlayerId],
                games[r.GameId], ConsoleView.Hours(r.Hours), r.Score.ToString(System.Globalization.CultureInfo.InvariantCulture)]),
            [4, 18, 22, 7, 19]);
        Console.WriteLine("Use the listed number to correct or delete gameplay. Record IDs remain unchanged.");
    }

    private void Search()
    {
        ConsoleView.Heading("Search players");
        var query = ConsoleInput.Read("Exact username or player ID");
        var player = Guid.TryParse(query, out var id) ? PlayerSearch.FindById(service.State.Players, id) : PlayerSearch.FindByUsername(service.State.Players, query);
        if (player is null) { ConsoleView.Warning("Player not found."); return; }
        var total = service.Summaries().Single(x => x.Id == player.Id);
        Console.WriteLine($"Username: {player.Username}\nPlayer ID: {player.Id}\nTotal hours: {ConsoleView.Hours(total.TotalHours)}");
        Console.WriteLine("Choose Game high scores for results within a particular game.");
    }

    private void Sort()
    {
        ConsoleView.Heading("Sort players");
        var mode = ConsoleInput.Read("Sort by 1 total hours or 2 username");
        Comparison<PlayerSummary> compare = mode switch { "1" => PlayerSorter.CompareHours, "2" => PlayerSorter.CompareNames, _ => throw new ArgumentException("Choose 1 or 2.") };
        var source = service.Summaries();
        var manual = PlayerSorter.InsertionSort(source, compare);
        var reference = source.OrderBy(x => x, Comparer<PlayerSummary>.Create(compare)).ToList();
        ConsoleView.Table(["Rank", "Username", "Hours"],
            manual.Select((row, i) => (IReadOnlyList<string>)[(i + 1).ToString(), row.Username, ConsoleView.Hours(row.TotalHours)]), [5, 30, 12]);
        ConsoleView.Success("Manual insertion sort agrees with built-in ordering: " + manual.SequenceEqual(reference));
    }

    private static void Show(ReportData report)
    {
        ConsoleView.Heading(report.Title);
        int idColumn = report.Headers.ToList().IndexOf("Player ID");
        var visible = Enumerable.Range(0, report.Headers.Count).Where(i => i != idColumn).ToArray();
        var headers = new[] { "Rank" }.Concat(visible.Select(i => report.Headers[i])).ToArray();
        var widths = headers.Select(h => h switch { "Rank" => 5, "Username" => 30, "Best score" => 19, _ => 12 }).ToArray();
        var rows = report.Rows.Select((row, rank) => (IReadOnlyList<string>)new[] { (rank + 1).ToString() }.Concat(visible.Select(i => row[i])).ToArray());
        ConsoleView.Table(headers, rows, widths);
        Console.WriteLine("Full player IDs are included in exported CSV reports.");
    }

    private void Export()
    {
        ConsoleView.Heading("Export CSV");
        var type = ConsoleInput.Read("Report: 1 most active or 2 per-game scores");
        ReportBase<PlayerSummary> report = type switch
        {
            "1" => new MostActiveReport(service),
            "2" => new GameHighScoresReport(service, SelectGame()),
            _ => throw new ArgumentException("Choose 1 or 2.")
        };
        var data = report.Generate(); Show(data);
        var directory = Path.Combine(dataDirectory, "reports"); Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, $"report-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.csv");
        CsvReportWriter.Write(data, path); ConsoleView.Success("Exported: " + path);
    }
}
