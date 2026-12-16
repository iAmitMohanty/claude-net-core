using TaskBoard.Core;

namespace TaskBoard.Tests;

public class BoardSessionTests
{
    [Fact]
    public void Run_AddsListsAndCompletesATask()
    {
        var directory = Path.Combine(Path.GetTempPath(), "taskboard-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var filePath = Path.Combine(directory, "tasks.json");
        try
        {
            var add = Run(filePath, ["add", "Ship", "the", "app"]);
            var list = Run(filePath, ["list"]);
            var done = Run(filePath, ["done", "1"]);
            var after = Run(filePath, ["list"]);

            Assert.Equal(0, add.ExitCode);
            Assert.Equal("Added 1: Ship the app", add.Output.Trim());
            Assert.Equal("1. [ ] Ship the app", list.Output.Trim());
            Assert.Equal(0, done.ExitCode);
            Assert.Equal("1. [x] Ship the app", after.Output.Trim());
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void Run_PrintsUsageWhenTheCommandIsMissing()
    {
        var result = Run(Path.Combine(Path.GetTempPath(), "unused-tasks.json"), []);

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("add <title>", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Run_ReportsAnUnreadableFile()
    {
        var directory = Path.Combine(Path.GetTempPath(), "taskboard-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var filePath = Path.Combine(directory, "tasks.json");
        File.WriteAllText(filePath, "{ not json");
        try
        {
            var result = Run(filePath, ["list"]);

            Assert.Equal(1, result.ExitCode);
            Assert.Contains("Could not read tasks", result.Output, StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static (int ExitCode, string Output) Run(string filePath, IReadOnlyList<string> args)
    {
        using var output = new StringWriter();
        var exitCode = BoardSession.Run(filePath, args, output);
        return (exitCode, output.ToString());
    }
}
