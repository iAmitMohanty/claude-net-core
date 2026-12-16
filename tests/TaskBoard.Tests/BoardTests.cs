using TaskBoard.Core;

namespace TaskBoard.Tests;

public class BoardTests
{
    [Fact]
    public void Add_TrimsTitle_AndAssignsNextId()
    {
        var board = new Board([new TaskItem(4, "Existing", false)]);

        var added = board.Add("  Buy milk  ");

        Assert.Equal(5, added.Id);
        Assert.Equal("Buy milk", added.Title);
        Assert.False(added.IsDone);
    }

    [Fact]
    public void Add_RejectsBlankTitle()
    {
        var board = new Board();

        var error = Assert.Throws<ArgumentException>(() => board.Add("   "));

        Assert.Equal("title", error.ParamName);
        Assert.StartsWith("Title is required.", error.Message);
    }

    [Fact]
    public void Complete_MarksTheMatchingTask()
    {
        var board = new Board([new TaskItem(1, "Write tests", false)]);

        var completed = board.Complete(1);

        Assert.True(completed);
        Assert.True(board.Items[0].IsDone);
    }

    [Fact]
    public void Complete_ReturnsFalseWhenTheIdIsMissing()
    {
        var board = new Board();

        Assert.False(board.Complete(9));
    }
}
