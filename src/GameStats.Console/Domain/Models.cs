namespace GameStats.Domain;

public sealed class Player
{
    public Guid Id { get; }
    public string Username { get; }
    public Player(Guid id, string username)
    {
        if (id == Guid.Empty) throw new ArgumentException("Player ID cannot be empty.");
        username = (username ?? "").Trim();
        if (username.Length is < 3 or > 30 || username.Any(c => !char.IsLetterOrDigit(c) && c != '_' && c != '-'))
            throw new ArgumentException("Username must contain 3-30 letters, digits, underscores or hyphens.");
        Id = id; Username = username;
    }
}

public sealed class Game
{
    public Guid Id { get; }
    public string Title { get; }
    public Game(Guid id, string title)
    {
        if (id == Guid.Empty) throw new ArgumentException("Game ID cannot be empty.");
        title = (title ?? "").Trim();
        if (title.Length is < 1 or > 100 || title.Any(char.IsControl))
            throw new ArgumentException("Game title must contain 1-100 characters without control characters.");
        Id = id; Title = title;
    }
}

public sealed class GameplayRecord
{
    public Guid Id { get; }
    public Guid PlayerId { get; }
    public Guid GameId { get; }
    public decimal Hours { get; }
    public long Score { get; }
    public GameplayRecord(Guid id, Guid playerId, Guid gameId, decimal hours, long score)
    {
        if (id == Guid.Empty || playerId == Guid.Empty || gameId == Guid.Empty)
            throw new ArgumentException("Gameplay IDs cannot be empty.");
        if (hours < 0 || hours > 24 || decimal.Round(hours, 2) != hours)
            throw new ArgumentException("Hours must be between 0 and 24 with at most two decimal places.");
        if (score < 0) throw new ArgumentException("Score cannot be negative.");
        Id = id; PlayerId = playerId; GameId = gameId; Hours = hours; Score = score;
    }
}

public sealed class LibraryState
{
    public IReadOnlyList<Player> Players { get; }
    public IReadOnlyList<Game> Games { get; }
    public IReadOnlyList<GameplayRecord> Records { get; }
    public LibraryState(IEnumerable<Player> players, IEnumerable<Game> games, IEnumerable<GameplayRecord> records)
    {
        ArgumentNullException.ThrowIfNull(players);
        ArgumentNullException.ThrowIfNull(games);
        ArgumentNullException.ThrowIfNull(records);
        Players = Array.AsReadOnly(players.ToArray());
        Games = Array.AsReadOnly(games.ToArray());
        Records = Array.AsReadOnly(records.ToArray());
        Validate();
    }
    public static LibraryState Empty => new([], [], []);
    private void Validate()
    {
        if (Players.Any(x => x is null) || Games.Any(x => x is null) || Records.Any(x => x is null))
            throw new ArgumentException("Library collections cannot contain null records.");
        if (Players.Select(x => x.Id).Distinct().Count() != Players.Count ||
            Games.Select(x => x.Id).Distinct().Count() != Games.Count ||
            Records.Select(x => x.Id).Distinct().Count() != Records.Count)
            throw new ArgumentException("Duplicate record IDs in library.");
        if (Players.Select(x => x.Username).Distinct(StringComparer.OrdinalIgnoreCase).Count() != Players.Count)
            throw new ArgumentException("Duplicate usernames in library.");
        if (Games.Select(x => x.Title).Distinct(StringComparer.OrdinalIgnoreCase).Count() != Games.Count)
            throw new ArgumentException("Duplicate game titles in library.");
        var players = Players.Select(x => x.Id).ToHashSet();
        var games = Games.Select(x => x.Id).ToHashSet();
        if (Records.Any(x => !players.Contains(x.PlayerId) || !games.Contains(x.GameId)))
            throw new ArgumentException("Gameplay refers to a missing player or game.");
    }
}
