namespace TaskBoard.Core;

public sealed record TaskItem(int Id, string Title, bool IsDone);

public sealed class Board
{
    private readonly List<TaskItem> _items = [];

    public Board(IEnumerable<TaskItem>? items = null)
    {
        if (items is null)
        {
            return;
        }

        foreach (var item in items)
        {
            _items.Add(item);
        }
    }

    public IReadOnlyList<TaskItem> Items => _items;

    public TaskItem Add(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        var item = new TaskItem(NextId(), title.Trim(), false);
        _items.Add(item);
        return item;
    }

    public bool Complete(int id)
    {
        var index = _items.FindIndex(item => item.Id == id);
        if (index < 0)
        {
            return false;
        }

        var current = _items[index];
        _items[index] = current with { IsDone = true };
        return true;
    }

    private int NextId()
    {
        var max = 0;
        foreach (var item in _items)
        {
            if (item.Id > max)
            {
                max = item.Id;
            }
        }

        return max + 1;
    }
}
