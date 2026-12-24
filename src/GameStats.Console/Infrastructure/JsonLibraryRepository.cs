using System.Text.Json;
using GameStats.Application;
using GameStats.Domain;
namespace GameStats.Infrastructure;

public sealed class JsonLibraryRepository : ILibraryRepository
{
    private readonly string path;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, PropertyNameCaseInsensitive = false };
    public JsonLibraryRepository(string path) { this.path = Path.GetFullPath(path); }
    public LibraryState Load()
    {
        if (!File.Exists(path)) return LibraryState.Empty;
        try
        {
            var document = JsonSerializer.Deserialize<LibraryDocument>(File.ReadAllText(path), Options)
                ?? throw new InvalidDataException("JSON document is null.");
            if (document.SchemaVersion != 1) throw new InvalidDataException("Unsupported JSON schema version.");
            if (document.Players is null || document.Games is null || document.Records is null)
                throw new InvalidDataException("Required JSON collections are missing.");
            return new LibraryState(
                document.Players.Select(p => new Player(p.Id, p.Username)),
                document.Games.Select(g => new Game(g.Id, g.Title)),
                document.Records.Select(r => new GameplayRecord(r.Id, r.PlayerId, r.GameId, r.Hours, r.Score)));
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or NullReferenceException)
        { throw new InvalidDataException("Saved data is invalid. Original file was preserved. " + ex.Message, ex); }
    }
    public void Save(LibraryState state)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            var data = new LibraryDocument
            {
                SchemaVersion = 1,
                Players = state.Players.Select(p => new PlayerData { Id = p.Id, Username = p.Username }).ToList(),
                Games = state.Games.Select(g => new GameData { Id = g.Id, Title = g.Title }).ToList(),
                Records = state.Records.Select(r => new RecordData { Id = r.Id, PlayerId = r.PlayerId, GameId = r.GameId, Hours = r.Hours, Score = r.Score }).ToList()
            };
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            { JsonSerializer.Serialize(stream, data, Options); stream.Flush(true); }
            if (File.Exists(path)) File.Replace(temporary, path, path + ".bak");
            else File.Move(temporary, path);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
    // Persistence DTOs deliberately stay separate from validated, immutable domain models.
    public sealed class LibraryDocument
    {
        public required int SchemaVersion { get; set; }
        public required List<PlayerData> Players { get; set; }
        public required List<GameData> Games { get; set; }
        public required List<RecordData> Records { get; set; }
    }
    public sealed class PlayerData { public required Guid Id { get; set; } public required string Username { get; set; } }
    public sealed class GameData { public required Guid Id { get; set; } public required string Title { get; set; } }
    public sealed class RecordData
    {
        public required Guid Id { get; set; } public required Guid PlayerId { get; set; }
        public required Guid GameId { get; set; } public required decimal Hours { get; set; }
        public required long Score { get; set; }
    }
}
