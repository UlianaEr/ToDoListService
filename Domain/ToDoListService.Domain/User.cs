using ToDoListService.Domain.Base;
using ToDoListService.Domain.Enums;
using ToDoListService.ValueObjects;
using TaskStatusEnum = ToDoListService.Domain.Enums.TaskStatus;

namespace ToDoListService.Domain;

public class User(Guid id, Username username) : Entity<Guid>(id)
{
    private readonly List<TodoTask> _tasks = [];
    public IReadOnlyCollection<TodoTask> Tasks => _tasks.AsReadOnly();

    public Username Username { get; private set; } = username ?? throw new ArgumentNullException(nameof(username));
    public Points TotalPoints { get; private set; } = new Points(0);

    public void ChangeUsername(Username newUsername)
    {
        Username = newUsername ?? throw new ArgumentNullException(nameof(newUsername));
    }

    public bool CreateTask(Title title, Content content, out TodoTask? task, DueDate? dueDate = null, Category? category = null, Points? pointsReward = null)
    {
        task = null;
        if (title == null || content == null) return false;

        task = new TodoTask(title, content, Id, DateTime.UtcNow, dueDate, category, pointsReward);
        _tasks.Add(task);
        return true;
    }

    public bool UpdateTaskTitle(Guid taskId, Title newTitle)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        return task != null && task.SetTitle(newTitle);
    }

    public bool UpdateTaskContent(Guid taskId, Content newContent)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        return task != null && task.SetContent(newContent);
    }

    public bool UpdateTaskPriority(Guid taskId, TaskPriority newPriority)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        return task != null && task.SetPriority(newPriority);
    }

    public bool UpdateTaskDueDate(Guid taskId, DueDate? dueDate)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        return task != null && task.SetDueDate(dueDate);
    }

    public bool UpdateTaskCategory(Guid taskId, Category? category)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        return task != null && task.SetCategory(category);
    }

    public bool UpdateTaskPointsReward(Guid taskId, Points points)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        return task != null && task.SetPointsReward(points);
    }

    public bool CompleteTask(Guid taskId)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        if (task == null || !task.Complete()) return false;
        AddPoints(task.PointsReward);
        return true;
    }

    public bool DeleteTask(Guid taskId)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        return task != null && task.SetStatus(TaskStatusEnum.Deleted);
    }

    public TodoTask? GetTask(Guid taskId) => _tasks.FirstOrDefault(t => t.Id == taskId);

    public void AddPoints(Points points)
    {
        TotalPoints = new Points(TotalPoints.Value + points.Value);
    }

    public override string ToString() => $"{Username} ({TotalPoints.Value} pts)";
}