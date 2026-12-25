using GameStats.Application;
using GameStats.Infrastructure;
using GameStats.Presentation;

try
{
    if (args is ["--help"] or ["-h"])
    {
        Console.WriteLine("Usage: GameStats.Console [--data-dir DIRECTORY]");
        return 0;
    }
    string dataDirectory = args.Length switch
    {
        0 => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GameStatsManager"),
        2 when args[0] == "--data-dir" => Path.GetFullPath(args[1]),
        _ => ""
    };
    if (dataDirectory.Length == 0)
    {
        Console.Error.WriteLine("Usage: GameStats.Console [--data-dir DIRECTORY]");
        return 2;
    }
    Directory.CreateDirectory(dataDirectory);
    using var dataLock = new FileStream(Path.Combine(dataDirectory, "session.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    var repository = new JsonLibraryRepository(Path.Combine(dataDirectory, "library.json"));
    var logger = new TextActivityLogger(Path.Combine(dataDirectory, "activity.txt"));
    new ConsoleApplication(new LibraryService(repository, logger), dataDirectory).Run();
    return 0;
}
catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or ArgumentException)
{
    Console.Error.WriteLine("Startup failed: " + ex.Message);
    Console.Error.WriteLine("Check folder permissions, saved data and whether another instance is using this data directory. Existing files were not reset.");
    return 1;
}
