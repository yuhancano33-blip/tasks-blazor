using Bunit;
using Microsoft.AspNetCore.Components;
using TasksBlazor.Components;
using TasksBlazor.Models;

namespace TasksBlazor.Tests;

public class TaskRowTests : TestContext
{
    private static TaskItem NewTask(TaskState state = TaskState.Pending, DateTime? due = null) =>
        new(7, "Prepare demo", "Slides and code", state, due, DateTime.UtcNow, null);

    [Fact]
    public void ShowsTitleAndDescription()
    {
        var cut = RenderComponent<TaskRow>(p => p.Add(x => x.Task, NewTask()));

        Assert.Equal("Prepare demo", cut.Find("h3").TextContent);
        cut.Find("p.muted").MarkupMatches("<p class=\"muted\">Slides and code</p>");
    }

    [Fact]
    public void ChangingTheSelect_RaisesOnStateChanged()
    {
        TaskState? received = null;
        var cut = RenderComponent<TaskRow>(p => p
            .Add(x => x.Task, NewTask())
            .Add(x => x.OnStateChanged, EventCallback.Factory.Create<TaskState>(this, s => received = s)));

        cut.Find("select").Change("Done");

        Assert.Equal(TaskState.Done, received);
    }

    [Fact]
    public void Delete_AsksForConfirmationFirst()
    {
        var deleted = false;
        var cut = RenderComponent<TaskRow>(p => p
            .Add(x => x.Task, NewTask())
            .Add(x => x.OnDelete, EventCallback.Factory.Create(this, () => deleted = true)));

        cut.Find("button.danger").Click();
        Assert.False(deleted);
        Assert.Contains("Delete?", cut.Markup);

        cut.Find(".confirm button.danger").Click();
        Assert.True(deleted);
    }

    [Fact]
    public void PastDueDate_IsMarkedOverdue_UnlessDone()
    {
        var today = new DateTime(2026, 12, 20);
        var pending = RenderComponent<TaskRow>(p => p
            .Add(x => x.Task, NewTask(TaskState.Pending, new DateTime(2026, 12, 10)))
            .Add(x => x.Today, today));
        var done = RenderComponent<TaskRow>(p => p
            .Add(x => x.Task, NewTask(TaskState.Done, new DateTime(2026, 12, 10)))
            .Add(x => x.Today, today));

        Assert.Contains("overdue", pending.Find(".due").ClassList);
        Assert.DoesNotContain("overdue", done.Find(".due").ClassList);
    }
}
