using GameStats.Domain;
using GameStats.Application;
using GameStats.Algorithms;
using GameStats.Infrastructure;
using GameStats.Reports;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GameStats.Tests;

[TestClass]
public sealed class LibraryTests
{
    private sealed class MemoryRepository : ILibraryRepository
    {
        public LibraryState Data = LibraryState.Empty;
        public bool FailSave;
        public LibraryState Load() => Data;
        public void Save(LibraryState state) { if (FailSave) throw new IOException("Simulated save failure"); Data = state; }
    }
    private sealed class RecordingLogger : IActivityLogger
    {
        public readonly List<string> Entries = [];
        public bool Fail;
        public void Write(string action, string details) { if (Fail) throw new IOException("Simulated log failure"); Entries.Add(action + " " + details); }
    }
    private static (LibraryService Service, MemoryRepository Repo, RecordingLogger Log) Setup()
    {
        var repo = new MemoryRepository(); var log = new RecordingLogger();
        return (new(repo, log), repo, log);
    }
    [TestMethod] public void PlayerTrimsUsername() => Assert.AreEqual("Alice", new Player(Guid.NewGuid(), " Alice ").Username);
    [TestMethod]
    [DataRow("")]
    [DataRow("ab")]
    [DataRow("has space")]
    [DataRow("=formula")]
    public void InvalidUsernameRejected(string name) => Assert.ThrowsExactly<ArgumentException>(() => new Player(Guid.NewGuid(), name));
    [TestMethod] public void EmptyPlayerIdRejected() => Assert.ThrowsExactly<ArgumentException>(() => new Player(Guid.Empty, "Alice"));
    [TestMethod]
    public void DuplicateUsernameRejectedIgnoringCase()
    {
        var (s, _, _) = Setup(); s.AddPlayer("Alice");
        Assert.ThrowsExactly<ArgumentException>(() => s.AddPlayer(" ALICE ")); Assert.AreEqual(1, s.State.Players.Count);
    }
    [TestMethod]
    public void DuplicateIdsRejected()
    {
        var id = Guid.NewGuid(); Assert.ThrowsExactly<ArgumentException>(() => new LibraryState([new(id, "Alice"), new(id, "Bobby")], [], []));
    }
    [TestMethod]
    public void DuplicateGameTitleRejected()
    {
        var (s, _, _) = Setup(); s.AddGame("Space Race"); Assert.ThrowsExactly<ArgumentException>(() => s.AddGame("space race"));
    }
    [TestMethod] public void BlankGameRejected() => Assert.ThrowsExactly<ArgumentException>(() => new Game(Guid.NewGuid(), "  "));
    [TestMethod] public void NegativeHoursRejected() => Assert.ThrowsExactly<ArgumentException>(() => new GameplayRecord(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), -1, 0));
    [TestMethod] public void ExcessPrecisionRejected() => Assert.ThrowsExactly<ArgumentException>(() => new GameplayRecord(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1.001m, 0));
    [TestMethod] public void MoreThan24HoursRejected() => Assert.ThrowsExactly<ArgumentException>(() => new GameplayRecord(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 24.01m, 0));
    [TestMethod] public void NegativeScoreRejected() => Assert.ThrowsExactly<ArgumentException>(() => new GameplayRecord(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 0, -1));
    [TestMethod]
    public void BoundaryValuesAccepted()
    {
        var r = new GameplayRecord(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 24, long.MaxValue); Assert.AreEqual(long.MaxValue, r.Score);
    }
    [TestMethod]
    public void MissingReferencesRejected()
    {
        Assert.ThrowsExactly<ArgumentException>(() => new LibraryState([], [], [new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 0, 0)]));
    }
    [TestMethod]
    public void RepeatedGameplayCalculatesTotalsAndBest()
    {
        var (s, _, _) = Setup(); var p = s.AddPlayer("Alice").Id; var g = s.AddGame("Space Race").Id;
        s.RecordGameplay(p, g, 1.25m, 40); s.RecordGameplay(p, g, 2.50m, 30);
        var row = s.Summaries(g).Single(); Assert.AreEqual(3.75m, row.TotalHours); Assert.AreEqual(40L, row.BestScore);
    }
    [TestMethod]
    public void CorrectionRecalculatesPreviousBest()
    {
        var (s, _, _) = Setup(); var p = s.AddPlayer("Alice").Id; var g = s.AddGame("Space Race").Id;
        var id = s.RecordGameplay(p, g, 2, 100).Id; s.RecordGameplay(p, g, 1, 50); s.CorrectGameplay(id, .5m, 10);
        Assert.AreEqual(1.5m, s.Summaries(g).Single().TotalHours); Assert.AreEqual(50L, s.Summaries(g).Single().BestScore);
        Assert.AreEqual(2, s.State.Records.Count);
    }
    [TestMethod]
    public void ZeroScoreDiffersFromNoGameplay()
    {
        var (s, _, _) = Setup(); var p = s.AddPlayer("Alice").Id; s.AddPlayer("Bobby"); var g = s.AddGame("Space Race").Id;
        s.RecordGameplay(p, g, 0, 0); Assert.AreEqual(1, new GameHighScoresReport(s, g).Generate().Rows.Count);
    }
    [TestMethod]
    public void GamesStaySeparated()
    {
        var (s, _, _) = Setup(); var p = s.AddPlayer("Alice").Id; var a = s.AddGame("A").Id; var b = s.AddGame("B").Id;
        s.RecordGameplay(p, a, 1, 10); s.RecordGameplay(p, b, 2, 999);
        Assert.AreEqual(10L, s.Summaries(a).Single().BestScore); Assert.IsNull(s.Summaries().Single().BestScore);
    }
    [TestMethod]
    public void RenamePreservesIdAndGameplay()
    {
        var (s, _, _) = Setup(); var p = s.AddPlayer("Alice").Id; var g = s.AddGame("A").Id; s.RecordGameplay(p, g, 1, 1);
        s.RenamePlayer(p, "Alicia"); s.RenameGame(g, "B"); Assert.AreEqual("Alicia", s.RequirePlayer(p).Username); Assert.AreEqual(g, s.State.Records.Single().GameId);
    }
    [TestMethod]
    public void FailedSavePreservesMemoryAndRepository()
    {
        var (s, repo, log) = Setup(); s.AddPlayer("Alice"); var before = s.State; repo.FailSave = true;
        Assert.ThrowsExactly<IOException>(() => s.AddPlayer("Bobby")); Assert.AreSame(before, s.State); Assert.AreSame(before, repo.Data); Assert.AreEqual(1, log.Entries.Count);
    }
    [TestMethod]
    public void FailedLogReportsWarningAfterSuccessfulSave()
    {
        var (s, repo, log) = Setup(); log.Fail = true; var result = s.AddPlayer("Alice"); Assert.IsNotNull(result.Warning); Assert.AreEqual(1, repo.Data.Players.Count);
    }
    [TestMethod]
    public void SearchFindsIdAndCaseInsensitiveUsername()
    {
        var p = new Player(Guid.NewGuid(), "Alice"); Assert.AreSame(p, PlayerSearch.FindById([p], p.Id)); Assert.AreSame(p, PlayerSearch.FindByUsername([p], " ALICE "));
    }
    [TestMethod] public void MissingSearchReturnsNull() { Assert.IsNull(PlayerSearch.FindById([], Guid.NewGuid())); Assert.IsNull(PlayerSearch.FindByUsername([], "Alice")); }
    [TestMethod]
    public void ManualSortMatchesBuiltInIncludingTies()
    {
        var rows = new List<PlayerSummary> { new(Guid.NewGuid(), "Zelda", 4, null), new(Guid.NewGuid(), "Alice", 4, null), new(Guid.NewGuid(), "Bobby", 1, null) };
        var manual = PlayerSorter.InsertionSort(rows, PlayerSorter.CompareHours); var expected = rows.OrderBy(x => x, Comparer<PlayerSummary>.Create(PlayerSorter.CompareHours)).ToList();
        CollectionAssert.AreEqual(expected, manual); Assert.AreEqual("Alice", manual[0].Username); Assert.AreEqual("Zelda", rows[0].Username);
    }
    [TestMethod]
    public void EmptyAndSingleSortWork()
    { Assert.AreEqual(0, PlayerSorter.InsertionSort([], PlayerSorter.CompareHours).Count); var row = new PlayerSummary(Guid.NewGuid(), "Alice", 0, null); Assert.AreSame(row, PlayerSorter.InsertionSort([row], PlayerSorter.CompareHours).Single()); }
    [TestMethod]
    public void ScoreTiesUseUsername()
    {
        var a = new PlayerSummary(Guid.NewGuid(), "Alice", 0, 4); var b = new PlayerSummary(Guid.NewGuid(), "Bobby", 0, 4);
        Assert.IsTrue(PlayerSorter.CompareScores(a, b) < 0);
    }
    [TestMethod] public void CsvEscapesQuotesAndCommas() => Assert.AreEqual("\"a,\"\"b\"\"\"", CsvReportWriter.Escape("a,\"b\""));
    [TestMethod]
    [DataRow("=1+1")]
    [DataRow(" +1")]
    [DataRow("@SUM(A1)")]
    [DataRow("\tvalue")]
    public void CsvProtectsFormulaLikeText(string input) => Assert.IsTrue(CsvReportWriter.Escape(input).StartsWith("\"'"));
    [TestMethod]
    public void ReportsRunPolymorphically()
    {
        var (s, _, _) = Setup(); var g = s.AddGame("A").Id;
        ReportBase<PlayerSummary>[] reports = [new MostActiveReport(s), new GameHighScoresReport(s, g)];
        Assert.AreEqual(3, reports[0].Generate().Headers.Count); Assert.AreEqual(4, reports[1].Generate().Headers.Count);
    }
}

[TestClass]
public sealed class FileTests
{
    private string directory = "";
    [TestInitialize] public void Init() { directory = Path.Combine(Path.GetTempPath(), "GameStatsTests-" + Guid.NewGuid()); Directory.CreateDirectory(directory); }
    [TestCleanup] public void Cleanup() => Directory.Delete(directory, true);
    private string PathFor(string name) => Path.Combine(directory, name);
    [TestMethod] public void MissingFileStartsEmpty() => Assert.AreEqual(0, new JsonLibraryRepository(PathFor("library.json")).Load().Players.Count);
    [TestMethod]
    public void SaveReloadAndBackupWork()
    {
        var repo = new JsonLibraryRepository(PathFor("library.json")); var p = new Player(Guid.NewGuid(), "Alice"); var g = new Game(Guid.NewGuid(), "A");
        var state = new LibraryState([p], [g], [new(Guid.NewGuid(), p.Id, g.Id, 1.25m, 20)]);
        repo.Save(state); repo.Save(state); var loaded = repo.Load(); Assert.AreEqual(1.25m, loaded.Records.Single().Hours); Assert.IsTrue(File.Exists(PathFor("library.json.bak")));
    }
    [TestMethod]
    public void MalformedFilePreserved()
    {
        var path = PathFor("library.json"); File.WriteAllText(path, "{broken"); Assert.ThrowsExactly<InvalidDataException>(() => new JsonLibraryRepository(path).Load()); Assert.AreEqual("{broken", File.ReadAllText(path));
    }
    [TestMethod]
    public void MissingRequiredJsonFieldRejected()
    {
        var path = PathFor("library.json"); File.WriteAllText(path, "{\"SchemaVersion\":1,\"Players\":[],\"Games\":[]}"); Assert.ThrowsExactly<InvalidDataException>(() => new JsonLibraryRepository(path).Load());
    }
    [TestMethod]
    public void UnknownSchemaRejected()
    {
        var path = PathFor("library.json"); File.WriteAllText(path, "{\"SchemaVersion\":2,\"Players\":[],\"Games\":[],\"Records\":[]}"); Assert.ThrowsExactly<InvalidDataException>(() => new JsonLibraryRepository(path).Load());
    }
    [TestMethod]
    public void InvalidRelationshipsRejectedOnLoad()
    {
        var path = PathFor("library.json"); var dto = new JsonLibraryRepository.LibraryDocument { SchemaVersion = 1, Players = [], Games = [], Records = [new() { Id = Guid.NewGuid(), PlayerId = Guid.NewGuid(), GameId = Guid.NewGuid(), Hours = 1, Score = 0 }] };
        File.WriteAllText(path, System.Text.Json.JsonSerializer.Serialize(dto)); Assert.ThrowsExactly<InvalidDataException>(() => new JsonLibraryRepository(path).Load());
    }
    [TestMethod]
    public void CsvWritesHeaderAndWillNotOverwrite()
    {
        var report = new ReportData("Empty", ["Username", "Hours"], []); var path = PathFor("report.csv"); CsvReportWriter.Write(report, path);
        Assert.AreEqual(1, File.ReadAllLines(path).Length); Assert.ThrowsExactly<IOException>(() => CsvReportWriter.Write(report, path));
    }
    [TestMethod]
    public void TextLogHasUtcTimestampAndAction()
    {
        var path = PathFor("activity.txt"); new TextActivityLogger(path).Write("PLAYER_CREATED", "Id=123"); var line = File.ReadAllText(path);
        StringAssert.Contains(line, "Z | PLAYER_CREATED | Id=123");
    }
}
