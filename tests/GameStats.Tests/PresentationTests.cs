using GameStats.Domain;
using GameStats.Application;
using GameStats.Presentation;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GameStats.Tests;

[TestClass]
[DoNotParallelize]
public sealed class PresentationTests
{
    [TestMethod]
    public void NumberSelectionFindsFirstAndLast()
    {
        Guid[] ids = [Guid.NewGuid(), Guid.NewGuid()];
        Assert.AreEqual(ids[0], ConsoleInput.ResolveSelection("1", ids));
        Assert.AreEqual(ids[1], ConsoleInput.ResolveSelection("2", ids));
    }
    [TestMethod]
    public void FullIdSelectionStillWorks()
    {
        Guid[] ids = [Guid.NewGuid(), Guid.NewGuid()]; Assert.AreEqual(ids[1], ConsoleInput.ResolveSelection(ids[1].ToString(), ids));
    }
    [TestMethod]
    [DataRow("0")]
    [DataRow("-1")]
    [DataRow("3")]
    [DataRow("text")]
    [DataRow("")]
    public void InvalidSelectionRejected(string input) => Assert.ThrowsExactly<ArgumentException>(() => ConsoleInput.ResolveSelection(input, [Guid.NewGuid(), Guid.NewGuid()]));
    [TestMethod] public void UnknownGuidRejected() => Assert.ThrowsExactly<ArgumentException>(() => ConsoleInput.ResolveSelection(Guid.NewGuid().ToString(), [Guid.NewGuid()]));
    [TestMethod] public void EmptyGuidRejected() => Assert.ThrowsExactly<ArgumentException>(() => ConsoleInput.ResolveSelection(Guid.Empty.ToString(), [Guid.NewGuid()]));
    [TestMethod] public void EmptyListHasNoValidNumber() => Assert.ThrowsExactly<ArgumentException>(() => ConsoleInput.ResolveSelection("1", []));
    [TestMethod] public void FitPadsShortText() => Assert.AreEqual("Hi   ", ConsoleView.Fit("Hi", 5));
    [TestMethod] public void FitTruncatesWithVisibleMarker() => Assert.AreEqual("Play~", ConsoleView.Fit("PlayerLong", 5));
    [TestMethod] public void FitKeepsCombiningTextIntact() => Assert.AreEqual("a\u0301b~", ConsoleView.Fit("a\u0301bcd", 3));
    [TestMethod] public void FitKeepsEmojiIntact() => Assert.AreEqual("🎮~", ConsoleView.Fit("🎮abc", 2));
    [TestMethod] public void FitRejectsZeroWidth() => Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ConsoleView.Fit("a", 0));

    private sealed class MemoryRepository : ILibraryRepository
    {
        public LibraryState Data = LibraryState.Empty;
        public LibraryState Load() => Data;
        public void Save(LibraryState state) => Data = state;
    }
    private sealed class SilentLogger : IActivityLogger { public void Write(string action, string details) { } }

    private static (LibraryService Service, string Output) Run(string input)
    {
        var originalInput = Console.In; var originalOutput = Console.Out;
        var writer = new StringWriter(); var service = new LibraryService(new MemoryRepository(), new SilentLogger());
        try
        {
            Console.SetIn(new StringReader(input)); Console.SetOut(writer);
            new ConsoleApplication(service, Path.GetTempPath()).Run();
            return (service, writer.ToString());
        }
        finally { Console.SetIn(originalInput); Console.SetOut(originalOutput); }
    }

    [TestMethod]
    public void NumberSelectionsRecordGameplayThroughMenu()
    {
        var (service, output) = Run("1\nAlice\n4\nSpace Race\n7\n1\n1\n1.25\n100\n0\n");
        Assert.AreEqual(1, service.State.Records.Count); Assert.AreEqual(1.25m, service.State.Records[0].Hours);
        StringAssert.Contains(output, "Selected player: Alice"); StringAssert.Contains(output, "Selected game: Space Race");
    }
    [TestMethod]
    public void CancellationInsideGameplayLeavesNoRecord()
    {
        var (service, output) = Run("1\nAlice\n4\nSpace Race\n7\n1\n:cancel\n0\n");
        Assert.AreEqual(0, service.State.Records.Count); StringAssert.Contains(output, "Cancelled. No change made.");
    }
    [TestMethod]
    public void EofExitsMenuCleanly()
    {
        var (_, output) = Run(""); StringAssert.Contains(output, "Session ended.");
    }
    [TestMethod]
    public void MissingPlayersDoesNotAskForGameplayValues()
    {
        var (service, output) = Run("7\n0\n"); Assert.AreEqual(0, service.State.Records.Count);
        StringAssert.Contains(output, "There are no records to select.");
    }
    [TestMethod]
    public void WhitespaceExitIsAccepted()
    {
        var (_, output) = Run(" 0 \n"); StringAssert.Contains(output, "Session ended."); Assert.IsFalse(output.Contains("Choose one of the listed"));
    }
    [TestMethod]
    public void CorrectionByNumberRecalculatesStatistics()
    {
        var (service, _) = Run("1\nAlice\n4\nSpace Race\n7\n1\n1\n1\n100\n7\n1\n1\n2\n50\n9\n1\n0.5\n10\n0\n");
        var row = service.Summaries(service.State.Games[0].Id).Single(); Assert.AreEqual(2.5m, row.TotalHours); Assert.AreEqual(50L, row.BestScore);
    }
}
