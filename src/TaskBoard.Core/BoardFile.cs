using System.Text.Json;

namespace TaskBoard.Core;

public static class BoardFile
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public static Board Load(string path)
    {
        if (!File.Exists(path))
        {
            return new Board();
        }

        var json = File.ReadAllText(path);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Board();
        }

        var items = JsonSerializer.Deserialize<List<TaskItem>>(json, Options) ?? [];
        return new Board(items);
    }

    public static void Save(string path, Board board)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(board.Items, Options);
        File.WriteAllText(path, json);
    }
}
