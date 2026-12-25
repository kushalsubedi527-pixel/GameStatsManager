using System.Text.Json;
using GameStats.Algorithms;
using GameStats.Application;
using GameStats.Domain;
using GameStats.Infrastructure;
using GameStats.Presentation;
using GameStats.Reports;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GameStats.Tests;

[TestClass]
[DoNotParallelize]
public sealed class AuditRegressionTests
{
    private sealed class Repository : ILibraryRepository
    {
        public LibraryState Data = LibraryState.Empty;
        public bool FailSave;
        public bool FailLoad;
        public LibraryState Load() => FailLoad ? throw new InvalidDataException("bad input") : Data;
        public void Save(LibraryState state) { if (FailSave) throw new IOException("save failed"); Data = state; }
    }
    private sealed class Logger : IActivityLogger
    {
        public List<string> Events { get; } = [];
        public bool Denied;
        public void Write(string action, string details)
        { if (Denied) throw new UnauthorizedAccessException("log denied"); Events.Add(action + ": " + details); }
    }
    private string directory = "";
    [TestInitialize] public void Init() { directory = Path.Combine(Path.GetTempPath(), "GameStatsAudit-" + Guid.NewGuid()); Directory.CreateDirectory(directory); }
    [TestCleanup] public void Cleanup() => Directory.Delete(directory, true);
    private string FilePath(string name = "library.json") => Path.Combine(directory, name);
    private static (LibraryService S, Repository R, Logger L) Setup()
    {
        var repo = new Repository(); var log = new Logger(); return (new(repo, log), repo, log);
    }

    [TestMethod]
    public void DeletingUnreferencedPlayerAndGamePersists()
    {
        var (s, r, l) = Setup(); var p = s.AddPlayer("Alice").Id; var g = s.AddGame("Arena").Id;
        s.DeletePlayer(p); s.DeleteGame(g); Assert.AreEqual(0, r.Data.Players.Count); Assert.AreEqual(0, r.Data.Games.Count);
        Assert.IsTrue(l.Events.Any(x => x.StartsWith("PLAYER_DELETED"))); Assert.IsTrue(l.Events.Any(x => x.StartsWith("GAME_DELETED")));
    }
    [TestMethod]
    public void ReferencedPlayerAndGameCannotBeDeleted()
    {
        var (s, r, _) = Setup(); var p = s.AddPlayer("Alice").Id; var g = s.AddGame("Arena").Id; s.RecordGameplay(p, g, 1, 50);
        var before = s.State;
        Assert.ThrowsExactly<ArgumentException>(() => s.DeletePlayer(p)); Assert.ThrowsExactly<ArgumentException>(() => s.DeleteGame(g));
        Assert.AreSame(before, s.State); Assert.AreSame(before, r.Data);
    }
    [TestMethod]
    public void DeletingBestSessionRecalculatesHoursAndScore()
    {
        var (s, _, _) = Setup(); var p = s.AddPlayer("Alice").Id; var g = s.AddGame("Arena").Id;
        var record = s.RecordGameplay(p, g, 2, 100).Id; s.RecordGameplay(p, g, 1, 50); s.DeleteGameplay(record);
        Assert.AreEqual(1m, s.Summaries(g).Single().TotalHours); Assert.AreEqual(50L, s.Summaries(g).Single().BestScore);
    }
    [TestMethod]
    public void DeletingAllSessionsAllowsDeletingParents()
    {
        var (s, _, _) = Setup(); var p = s.AddPlayer("Alice").Id; var g = s.AddGame("Arena").Id;
        var record = s.RecordGameplay(p, g, 0, 0).Id; s.DeleteGameplay(record);
        Assert.AreEqual(0, new GameHighScoresReport(s, g).Generate().Rows.Count); s.DeletePlayer(p); s.DeleteGame(g);
    }
    [TestMethod]
    public void MissingDeletionTargetsAreRejected()
    {
        var (s, _, _) = Setup(); var id = Guid.NewGuid();
        Assert.ThrowsExactly<ArgumentException>(() => s.DeletePlayer(id)); Assert.ThrowsExactly<ArgumentException>(() => s.DeleteGame(id));
        Assert.ThrowsExactly<ArgumentException>(() => s.DeleteGameplay(id));
    }
    [TestMethod]
    public void FailedDeletionSavePreservesStateAndLog()
    {
        var (s, r, l) = Setup(); var p = s.AddPlayer("Alice").Id; var before = s.State; r.FailSave = true;
        Assert.ThrowsExactly<IOException>(() => s.DeletePlayer(p)); Assert.AreSame(before, s.State); Assert.AreEqual(1, l.Events.Count);
    }
    [TestMethod]
    public void FailedReloadPreservesCurrentState()
    {
        var (s, r, _) = Setup(); s.AddPlayer("Alice"); var before = s.State; r.FailLoad = true;
        Assert.ThrowsExactly<InvalidDataException>(() => s.Reload()); Assert.AreSame(before, s.State);
    }
    [TestMethod]
    public void SuccessfulReloadPublishesValidatedReplacement()
    {
        var (s, r, _) = Setup(); s.AddPlayer("Alice"); r.Data = LibraryState.Empty; s.Reload(); Assert.AreEqual(0, s.State.Players.Count);
    }
    [TestMethod]
    public void DeniedLogWriteWarnsAfterSuccessfulDeletion()
    {
        var (s, r, l) = Setup(); var p = s.AddPlayer("Alice").Id; l.Denied = true; var result = s.DeletePlayer(p);
        Assert.IsNotNull(result.Warning); Assert.AreEqual(0, r.Data.Players.Count);
    }
    [TestMethod]
    public void DetailedLogIncludesCorrectedValuesAndRelations()
    {
        var (s, _, l) = Setup(); var p = s.AddPlayer("Alice").Id; var g = s.AddGame("Arena").Id;
        var id = s.RecordGameplay(p, g, 1.25m, 99).Id; s.CorrectGameplay(id, .50m, 10);
        StringAssert.Contains(l.Events.Last(), "Before:"); StringAssert.Contains(l.Events.Last(), "Hours=0.50; Score=10");
        StringAssert.Contains(l.Events.Last(), "PlayerId=" + p); StringAssert.Contains(l.Events.Last(), "GameId=" + g);
    }
    [TestMethod]
    public void DuplicateRenamePreservesOldState()
    {
        var (s, _, _) = Setup(); var a = s.AddPlayer("Alice").Id; s.AddPlayer("Bobby"); var x = s.AddGame("Arena").Id; s.AddGame("Race"); var before = s.State;
        Assert.ThrowsExactly<ArgumentException>(() => s.RenamePlayer(a, "BOBBY")); Assert.ThrowsExactly<ArgumentException>(() => s.RenameGame(x, "race")); Assert.AreSame(before, s.State);
    }
    [TestMethod]
    public void MissingTargetsForUpdatesAndSummariesAreRejected()
    {
        var (s, _, _) = Setup(); var id = Guid.NewGuid();
        Assert.ThrowsExactly<ArgumentException>(() => s.RenamePlayer(id, "Alice")); Assert.ThrowsExactly<ArgumentException>(() => s.RenameGame(id, "Arena"));
        Assert.ThrowsExactly<ArgumentException>(() => s.RecordGameplay(id, id, 1, 1)); Assert.ThrowsExactly<ArgumentException>(() => s.CorrectGameplay(id, 1, 1));
        Assert.ThrowsExactly<ArgumentException>(() => s.Summaries(id));
    }
    [TestMethod]
    public void StateCopiesSourceCollection()
    {
        var list = new List<Player> { new(Guid.NewGuid(), "Alice") }; var state = new LibraryState(list, [], []); list.Clear(); Assert.AreEqual(1, state.Players.Count);
    }
    [TestMethod]
    public void NullDomainCollectionsAndElementsAreRejected()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new LibraryState(null!, [], []));
        Assert.ThrowsExactly<ArgumentException>(() => new LibraryState([null!], [], []));
    }
    [TestMethod]
    public void DuplicateGameAndGameplayIdsAreRejected()
    {
        var p = new Player(Guid.NewGuid(), "Alice"); var g = new Game(Guid.NewGuid(), "Arena"); var id = Guid.NewGuid();
        Assert.ThrowsExactly<ArgumentException>(() => new LibraryState([p], [g, new(g.Id, "Race")], []));
        Assert.ThrowsExactly<ArgumentException>(() => new LibraryState([p], [g], [new(id, p.Id, g.Id, 1, 1), new(id, p.Id, g.Id, 2, 2)]));
    }
    [TestMethod]
    public void UsernameBoundariesAndGameValidation()
    {
        _ = new Player(Guid.NewGuid(), new string('a', 30)); Assert.ThrowsExactly<ArgumentException>(() => new Player(Guid.NewGuid(), new string('a', 31)));
        _ = new Game(Guid.NewGuid(), new string('x', 100)); Assert.ThrowsExactly<ArgumentException>(() => new Game(Guid.NewGuid(), new string('x', 101)));
        Assert.ThrowsExactly<ArgumentException>(() => new Game(Guid.Empty, "Arena")); Assert.ThrowsExactly<ArgumentException>(() => new Game(Guid.NewGuid(), "A\nB"));
    }
    [TestMethod]
    public void ManualSortHandlesReverseInputAndDeterministicIdTie()
    {
        var a = new PlayerSummary(Guid.Parse("00000000-0000-0000-0000-000000000001"), "Alice", 1, 0);
        var b = new PlayerSummary(Guid.Parse("00000000-0000-0000-0000-000000000002"), "Alice", 1, 0);
        CollectionAssert.AreEqual(new List<PlayerSummary> { a, b }, PlayerSorter.InsertionSort([b, a], PlayerSorter.CompareNames));
        Assert.IsTrue(PlayerSorter.CompareScores(a, b) < 0);
    }

    [TestMethod]
    [DataRow("null")]
    [DataRow("{\"SchemaVersion\":1,\"Players\":null,\"Games\":[],\"Records\":[]}")]
    [DataRow("{\"SchemaVersion\":1,\"Players\":[null],\"Games\":[],\"Records\":[]}")]
    [DataRow("{\"SchemaVersion\":999,\"SchemaVersion\":1,\"Players\":[],\"Games\":[],\"Records\":[]}")]
    [DataRow("{\"SchemaVersion\":1,\"Players\":[],\"Games\":[],\"Records\":[],\"Unexpected\":true}")]
    public void StrictJsonRejectsAmbiguousNullAndUnknownData(string json)
    {
        var path = FilePath(); File.WriteAllText(path, json); Assert.ThrowsExactly<InvalidDataException>(() => new JsonLibraryRepository(path).Load()); Assert.AreEqual(json, File.ReadAllText(path));
    }
    [TestMethod]
    public void MissingDirectoryIsFirstRun()
    { Assert.AreEqual(0, new JsonLibraryRepository(FilePath("missing/library.json")).Load().Players.Count); }
    [TestMethod]
    public void RealReplacementFailurePreservesOriginalAndState()
    {
        var path = FilePath(); var repo = new JsonLibraryRepository(path); var s = new LibraryService(repo, new Logger()); s.AddPlayer("Alice");
        var original = File.ReadAllBytes(path); var state = s.State; Directory.CreateDirectory(path + ".bak");
        Assert.ThrowsExactly<IOException>(() => s.AddPlayer("Bobby")); CollectionAssert.AreEqual(original, File.ReadAllBytes(path)); Assert.AreSame(state, s.State);
        Assert.AreEqual(0, Directory.GetFiles(directory, "*.tmp").Length);
    }
    [TestMethod]
    public void RealDirectoryAtDataFilePathDoesNotLookLikeEmptyLibrary()
    {
        var path = FilePath(); Directory.CreateDirectory(path);
        try { new JsonLibraryRepository(path).Load(); Assert.Fail("A directory cannot be read as a library file."); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }
    [TestMethod] public void NullSaveIsRejected() => Assert.ThrowsExactly<ArgumentNullException>(() => new JsonLibraryRepository(FilePath()).Save(null!));
    [TestMethod]
    public void CsvInvalidRowsDoNotPublishPartialExport()
    {
        var path = FilePath("bad.csv"); Assert.ThrowsExactly<ArgumentException>(() => CsvReportWriter.Write(new("Bad", ["A", "B"], [["only one"]]), path)); Assert.IsFalse(File.Exists(path));
    }
    [TestMethod]
    public void CsvPreservesEmbeddedNewlinesAndDoublesQuotes()
    {
        var path = FilePath("report.csv"); CsvReportWriter.Write(new("Text", ["A"], [["alpha,\"beta\"\nnext"]]), path);
        StringAssert.Contains(File.ReadAllText(path), "\"alpha,\"\"beta\"\"\nnext\"");
    }
    [TestMethod]
    public void CsvPublishWillNotOverwriteOrLeaveTemporaryFiles()
    {
        var path = FilePath("report.csv"); File.WriteAllText(path, "existing"); Assert.ThrowsExactly<IOException>(() => CsvReportWriter.Write(new("R", ["A"], []), path));
        Assert.AreEqual("existing", File.ReadAllText(path)); Assert.AreEqual(0, Directory.GetFiles(directory, "*.tmp").Length);
    }
    [TestMethod]
    public void LoggerKeepsOnePhysicalLinePerAction()
    {
        var path = FilePath("activity.txt"); new TextActivityLogger(path).Write("ACTION\nFORGED", "a\rb\nc");
        Assert.AreEqual(1, File.ReadAllLines(path).Length); StringAssert.Contains(File.ReadAllText(path), "ACTION\\nFORGED");
    }
    [TestMethod]
    public void InvalidConsoleHoursScoreAndSelectionKeepState()
    {
        var (_, output) = Run("1\nAlice\n4\nArena\n7\n1\n1\ninvalid\n7\n1\n1\n1\ninvalid\n7\n9\n0\n");
        StringAssert.Contains(output, "Enter numeric hours"); StringAssert.Contains(output, "Enter a whole-number score"); StringAssert.Contains(output, "Choose a number from 1 to 1");
    }
    [TestMethod]
    public void DeletionRequiresExactConfirmationAndSupportsCancel()
    {
        var (s, output) = Run("1\nAlice\n16\n1\nno\n16\n1\n:cancel\n2\n0\n"); Assert.AreEqual(1, s.State.Players.Count); StringAssert.Contains(output, "Cancelled. No change made.");
    }
    [TestMethod]
    public void ConfirmedGameplayThenParentDeletionWorksFromMenu()
    {
        var (s, _) = Run("1\nAlice\n4\nArena\n7\n1\n1\n1\n5\n18\n1\nDELETE\n16\n1\nDELETE\n17\n1\nDELETE\n0\n");
        Assert.AreEqual(0, s.State.Players.Count); Assert.AreEqual(0, s.State.Games.Count); Assert.AreEqual(0, s.State.Records.Count);
    }
    [TestMethod]
    public void RemainingMenuBranchesProduceActualOutput()
    {
        var (s, output) = Run("1\nAlice\n4\nArena\n3\n1\nAlicia\n6\n1\nRace\n5\n8\n10\nAlicia\n10\nunknown\n11\n2\n11\n9\n12\n13\n1\n14\n1\n14\n2\n1\n14\n9\n15\n999\n0\n");
        Assert.AreEqual("Alicia", s.State.Players[0].Username); StringAssert.Contains(output, "Player not found."); StringAssert.Contains(output, "Exported:"); StringAssert.Contains(output, "Saved data reloaded.");
    }
    private (LibraryService Service, string Output) Run(string input)
    {
        var oldInput = Console.In; var oldOutput = Console.Out; var output = new StringWriter(); var (s, _, _) = Setup();
        try { Console.SetIn(new StringReader(input)); Console.SetOut(output); new ConsoleApplication(s, directory).Run(); return (s, output.ToString()); }
        finally { Console.SetIn(oldInput); Console.SetOut(oldOutput); }
    }
}
