using GameStats.Domain;
using GameStats.Algorithms;
namespace GameStats.Application;

public sealed class LibraryService
{
    private readonly ILibraryRepository repository;
    private readonly IActivityLogger logger;
    public LibraryState State { get; private set; }
    public LibraryService(ILibraryRepository repository, IActivityLogger logger)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(logger);
        this.repository = repository;
        this.logger = logger;
        State = repository.Load();
    }

    public OperationResult AddPlayer(string username)
    {
        var player = new Player(Guid.NewGuid(), username);
        return Commit(new(State.Players.Append(player), State.Games, State.Records), "PLAYER_CREATED", player.Id, $"Username={player.Username}");
    }
    public OperationResult RenamePlayer(Guid id, string username)
    {
        var previous = RequirePlayer(id);
        var updated = new Player(id, username);
        return Commit(new(State.Players.Select(x => x.Id == id ? updated : x), State.Games, State.Records), "PLAYER_RENAMED", id, $"OldUsername={previous.Username}; NewUsername={updated.Username}");
    }
    public OperationResult AddGame(string title)
    {
        var game = new Game(Guid.NewGuid(), title);
        return Commit(new(State.Players, State.Games.Append(game), State.Records), "GAME_CREATED", game.Id, $"Title={game.Title}");
    }
    public OperationResult RenameGame(Guid id, string title)
    {
        var previous = RequireGame(id);
        var updated = new Game(id, title);
        return Commit(new(State.Players, State.Games.Select(x => x.Id == id ? updated : x), State.Records), "GAME_RENAMED", id, $"OldTitle={previous.Title}; NewTitle={updated.Title}");
    }
    public OperationResult RecordGameplay(Guid playerId, Guid gameId, decimal hours, long score)
    {
        RequirePlayer(playerId); RequireGame(gameId);
        var record = new GameplayRecord(Guid.NewGuid(), playerId, gameId, hours, score);
        return Commit(new(State.Players, State.Games, State.Records.Append(record)), "GAMEPLAY_RECORDED", record.Id, Describe(record));
    }
    public OperationResult CorrectGameplay(Guid recordId, decimal hours, long score)
    {
        var old = State.Records.FirstOrDefault(x => x.Id == recordId)
            ?? throw new ArgumentException("Gameplay record was not found.");
        var updated = new GameplayRecord(old.Id, old.PlayerId, old.GameId, hours, score);
        return Commit(new(State.Players, State.Games, State.Records.Select(x => x.Id == recordId ? updated : x)), "GAMEPLAY_CORRECTED", recordId, $"Before: {Describe(old)}; After: {Describe(updated)}");
    }
    public OperationResult DeletePlayer(Guid id)
    {
        var player = RequirePlayer(id);
        if (State.Records.Any(x => x.PlayerId == id))
            throw new ArgumentException("Player has gameplay records. Delete those records first; no cascading deletion is performed.");
        return Commit(new(State.Players.Where(x => x.Id != id), State.Games, State.Records),
            "PLAYER_DELETED", id, $"Username={player.Username}");
    }

    public OperationResult DeleteGame(Guid id)
    {
        var game = RequireGame(id);
        if (State.Records.Any(x => x.GameId == id))
            throw new ArgumentException("Game has gameplay records. Delete those records first; no cascading deletion is performed.");
        return Commit(new(State.Players, State.Games.Where(x => x.Id != id), State.Records),
            "GAME_DELETED", id, $"Title={game.Title}");
    }

    public OperationResult DeleteGameplay(Guid recordId)
    {
        var record = State.Records.FirstOrDefault(x => x.Id == recordId)
            ?? throw new ArgumentException("Gameplay record was not found.");
        return Commit(new(State.Players, State.Games, State.Records.Where(x => x.Id != recordId)),
            "GAMEPLAY_DELETED", recordId, Describe(record));
    }

    private static string Describe(GameplayRecord record) =>
        FormattableString.Invariant($"PlayerId={record.PlayerId}; GameId={record.GameId}; Hours={record.Hours:0.00}; Score={record.Score}");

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
    private OperationResult Commit(LibraryState candidate, string action, Guid id, string details)
    {
        repository.Save(candidate);
        State = candidate;
        try
        {
            logger.Write(action, $"Id={id}; {details}; Players={State.Players.Count}; Games={State.Games.Count}; Records={State.Records.Count}");
            return new(id, null);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { return new(id, "Data saved, but activity log could not be written: " + ex.Message); }
    }
}
