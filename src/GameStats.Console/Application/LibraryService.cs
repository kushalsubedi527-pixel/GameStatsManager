using GameStats.Domain;
using GameStats.Algorithms;
namespace GameStats.Application;

public sealed class LibraryService
{
    private readonly ILibraryRepository repository;
    private readonly IActivityLogger logger;
    public LibraryState State { get; private set; }
    public LibraryService(ILibraryRepository repository, IActivityLogger logger)
    { this.repository = repository; this.logger = logger; State = repository.Load(); }

    public OperationResult AddPlayer(string username)
    {
        var player = new Player(Guid.NewGuid(), username);
        return Commit(new(State.Players.Append(player), State.Games, State.Records), "PLAYER_CREATED", player.Id);
    }
    public OperationResult RenamePlayer(Guid id, string username)
    {
        RequirePlayer(id);
        var updated = new Player(id, username);
        return Commit(new(State.Players.Select(x => x.Id == id ? updated : x), State.Games, State.Records), "PLAYER_RENAMED", id);
    }
    public OperationResult AddGame(string title)
    {
        var game = new Game(Guid.NewGuid(), title);
        return Commit(new(State.Players, State.Games.Append(game), State.Records), "GAME_CREATED", game.Id);
    }
    public OperationResult RenameGame(Guid id, string title)
    {
        RequireGame(id);
        var updated = new Game(id, title);
        return Commit(new(State.Players, State.Games.Select(x => x.Id == id ? updated : x), State.Records), "GAME_RENAMED", id);
    }
    public OperationResult RecordGameplay(Guid playerId, Guid gameId, decimal hours, long score)
    {
        RequirePlayer(playerId); RequireGame(gameId);
        var record = new GameplayRecord(Guid.NewGuid(), playerId, gameId, hours, score);
        return Commit(new(State.Players, State.Games, State.Records.Append(record)), "GAMEPLAY_RECORDED", record.Id);
    }
    public OperationResult CorrectGameplay(Guid recordId, decimal hours, long score)
    {
        var old = State.Records.FirstOrDefault(x => x.Id == recordId)
            ?? throw new ArgumentException("Gameplay record was not found.");
        var updated = new GameplayRecord(old.Id, old.PlayerId, old.GameId, hours, score);
        return Commit(new(State.Players, State.Games, State.Records.Select(x => x.Id == recordId ? updated : x)), "GAMEPLAY_CORRECTED", recordId);
    }
    public void Reload()
    {
        var loaded = repository.Load();
        State = loaded;
    }
    public Player RequirePlayer(Guid id) => PlayerSearch.FindById(State.Players, id)
        ?? throw new ArgumentException("Player was not found.");
    public Game RequireGame(Guid id) => State.Games.FirstOrDefault(x => x.Id == id)
        ?? throw new ArgumentException("Game was not found.");
    public List<PlayerSummary> Summaries(Guid? gameId = null)
    {
        if (gameId.HasValue) RequireGame(gameId.Value);
        var totals = new Dictionary<Guid, (decimal Hours, long? Best)>();
        foreach (var record in State.Records)
        {
            if (gameId.HasValue && record.GameId != gameId.Value) continue;
            totals.TryGetValue(record.PlayerId, out var total);
            totals[record.PlayerId] = (checked(total.Hours + record.Hours),
                total.Best.HasValue ? Math.Max(total.Best.Value, record.Score) : record.Score);
        }
        return State.Players.Select(p =>
        {
            totals.TryGetValue(p.Id, out var value);
            // A best score is meaningful only within one selected game.
            return new PlayerSummary(p.Id, p.Username, value.Hours, gameId.HasValue ? value.Best : null);
        }).ToList();
    }
    private OperationResult Commit(LibraryState candidate, string action, Guid id)
    {
        repository.Save(candidate);
        State = candidate;
        try
        {
            logger.Write(action, $"Id={id}; Players={State.Players.Count}; Games={State.Games.Count}; Records={State.Records.Count}");
            return new(id, null);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { return new(id, "Data saved, but activity log could not be written: " + ex.Message); }
    }
}
