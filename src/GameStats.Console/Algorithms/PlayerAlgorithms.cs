using GameStats.Application;
using GameStats.Domain;
namespace GameStats.Algorithms;

public static class PlayerSearch
{
    public static Player? FindById(IReadOnlyList<Player> players, Guid id)
    {
        foreach (var player in players) if (player.Id == id) return player;
        return null;
    }
    public static Player? FindByUsername(IReadOnlyList<Player> players, string username)
    {
        foreach (var player in players)
            if (string.Equals(player.Username, username.Trim(), StringComparison.OrdinalIgnoreCase)) return player;
        return null;
    }
}

public static class PlayerSorter
{
    public static int CompareHours(PlayerSummary a, PlayerSummary b)
    {
        int comparison = b.TotalHours.CompareTo(a.TotalHours);
        return comparison != 0 ? comparison : CompareNames(a, b);
    }
    public static int CompareNames(PlayerSummary a, PlayerSummary b)
    {
        int comparison = StringComparer.OrdinalIgnoreCase.Compare(a.Username, b.Username);
        return comparison != 0 ? comparison : a.Id.CompareTo(b.Id);
    }
    public static int CompareScores(PlayerSummary a, PlayerSummary b)
    {
        int comparison = Nullable.Compare(b.BestScore, a.BestScore);
        return comparison != 0 ? comparison : CompareNames(a, b);
    }
    public static List<PlayerSummary> InsertionSort(IEnumerable<PlayerSummary> source, Comparison<PlayerSummary> compare)
    {
        var rows = source.ToList();
        for (int i = 1; i < rows.Count; i++)
        {
            var current = rows[i];
            int j = i - 1;
            while (j >= 0 && compare(rows[j], current) > 0)
            { rows[j + 1] = rows[j]; j--; }
            rows[j + 1] = current;
        }
        return rows;
    }
}
