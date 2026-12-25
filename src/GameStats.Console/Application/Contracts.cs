using GameStats.Domain;
namespace GameStats.Application;

public interface ILibraryRepository
{
    LibraryState Load();
    void Save(LibraryState state);
}
public interface IActivityLogger { void Write(string action, string details); }
public sealed record OperationResult(Guid Id, string? Warning);
public sealed record PlayerSummary(Guid Id, string Username, decimal TotalHours, long? BestScore);
