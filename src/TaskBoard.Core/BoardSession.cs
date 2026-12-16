using System.Text.Json;

namespace TaskBoard.Core;

public static class BoardSession
{
    public const string Usage = """
        Task board
          add <title>   Add a task
          list          Show tasks
          done <id>     Mark a task complete
        """;

    public static int Run(string filePath, IReadOnlyList<string> args, TextWriter output)
    {
        if (args.Count == 0)
        {
            output.WriteLine(Usage);
            return 1;
        }

        try
        {
            var board = BoardFile.Load(filePath);
            switch (args[0].ToLowerInvariant())
            {
                case "add":
                    return Add(filePath, board, args, output);
                case "list":
                    return List(board, output);
                case "done":
                    return Done(filePath, board, args, output);
                default:
                    output.WriteLine(Usage);
                    return 1;
            }
        }
        catch (ArgumentException ex)
        {
            output.WriteLine(ex.Message);
            return 1;
        }
        catch (JsonException)
        {
            output.WriteLine($"Could not read tasks from {filePath}.");
            return 1;
        }
    }

    private static int Add(string filePath, Board board, IReadOnlyList<string> args, TextWriter output)
    {
        if (args.Count < 2)
        {
            output.WriteLine("A title is required.");
            return 1;
        }

        var title = string.Join(' ', args.Skip(1));
        var item = board.Add(title);
        BoardFile.Save(filePath, board);
        output.WriteLine($"Added {item.Id}: {item.Title}");
        return 0;
    }

    private static int List(Board board, TextWriter output)
    {
        if (board.Items.Count == 0)
        {
            output.WriteLine("No tasks.");
            return 0;
        }

        foreach (var task in board.Items)
        {
            var mark = task.IsDone ? "x" : " ";
            output.WriteLine($"{task.Id}. [{mark}] {task.Title}");
        }

        return 0;
    }

    private static int Done(string filePath, Board board, IReadOnlyList<string> args, TextWriter output)
    {
        if (args.Count != 2 || !int.TryParse(args[1], out var id))
        {
            output.WriteLine("Usage: done <id>");
            return 1;
        }

        if (!board.Complete(id))
        {
            output.WriteLine($"No task with id {id}.");
            return 1;
        }

        BoardFile.Save(filePath, board);
        output.WriteLine($"Completed {id}.");
        return 0;
    }
}
