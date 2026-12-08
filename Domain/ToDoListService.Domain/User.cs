using ToDoListService.Domain.Base;
using ToDoListService.Domain.Enums;
using ToDoListService.Domain.Exceptions;
using ToDoListService.ValueObjects;
using TaskStatusEnum = ToDoListService.Domain.Enums.TaskStatus;

namespace ToDoListService.Domain;

public class User(Guid id, Username username) : Entity<Guid>(id)
{
    private readonly ICollection<TodoTask> _tasks = [];
    public IReadOnlyCollection<TodoTask> Tasks => _tasks.ToList().AsReadOnly();

    public Username Username { get; private set; } = username ?? throw new ArgumentNullValueException(nameof(username));
    public Points TotalPoints { get; private set; } = new Points(0);

    /// <summary>
    /// Protected constructor for entity framework.
    /// </summary>
    protected User() : this(default!, default!) { }

    /// <summary>
    /// Changes the user's username.
    /// </summary>
    /// <param name="newUsername">New user's username.</param>
    public void ChangeUsername(Username newUsername)
    {
        Username = newUsername ?? throw new ArgumentNullValueException(nameof(newUsername));
    }

    /// <summary>
    /// Creates a new task for the user.
    /// </summary>
    /// <param name="title">Task title.</param>
    /// <param name="contentParam">Task content.</param>
    /// <param name="task">Created task.</param>
    /// <param name="dueDate">Optional due date.</param>
    /// <param name="category">Optional category.</param>
    /// <param name="pointsReward">Optional points reward.</param>
    /// <returns>True if task created successfully.</returns>
    public bool CreateTask(Title title, Content contentParam, out TodoTask? task, DueDate? dueDate = null, Category? category = null, Points? pointsReward = null)
    {
        task = null;
        if (title == null || contentParam == null) return false;

        task = new TodoTask(title, contentParam, Id, DateTime.UtcNow, dueDate, category, pointsReward);
        _tasks.Add(task);
        return true;
    }

    /// <summary>
    /// Updates the task title.
    /// </summary>
    /// <param name="taskId">Task identifier.</param>
    /// <param name="newTitle">New title.</param>
    /// <returns>True if updated successfully.</returns>
    public bool UpdateTaskTitle(Guid taskId, Title newTitle)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        return task != null && task.SetTitle(newTitle);
    }

    /// <summary>
    /// Updates the task content.
    /// </summary>
    /// <param name="taskId">Task identifier.</param>
    /// <param name="newContent">New content.</param>
    /// <returns>True if updated successfully.</returns>
    public bool UpdateTaskContent(Guid taskId, Content newContent)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        return task != null && task.SetContent(newContent);
    }

    /// <summary>
    /// Updates the task priority.
    /// </summary>
    /// <param name="taskId">Task identifier.</param>
    /// <param name="newPriority">New priority.</param>
    /// <returns>True if updated successfully.</returns>
    public bool UpdateTaskPriority(Guid taskId, TaskPriority newPriority)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        return task != null && task.SetPriority(newPriority);
    }

    /// <summary>
    /// Updates the task due date.
    /// </summary>
    /// <param name="taskId">Task identifier.</param>
    /// <param name="dueDate">New due date.</param>
    /// <returns>True if updated successfully.</returns>
    public bool UpdateTaskDueDate(Guid taskId, DueDate? dueDate)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        return task != null && task.SetDueDate(dueDate);
    }

    /// <summary>
    /// Updates the task category.
    /// </summary>
    /// <param name="taskId">Task identifier.</param>
    /// <param name="category">New category.</param>
    /// <returns>True if updated successfully.</returns>
    public bool UpdateTaskCategory(Guid taskId, Category? category)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        return task != null && task.SetCategory(category);
    }

    /// <summary>
    /// Updates the task points reward.
    /// </summary>
    /// <param name="taskId">Task identifier.</param>
    /// <param name="points">New points reward.</param>
    /// <returns>True if updated successfully.</returns>
    public bool UpdateTaskPointsReward(Guid taskId, Points points)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        return task != null && task.SetPointsReward(points);
    }

    /// <summary>
    /// Completes the task and awards points.
    /// </summary>
    /// <param name="taskId">Task identifier.</param>
    /// <returns>True if completed successfully.</returns>
    public bool CompleteTask(Guid taskId)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        if (task == null || !task.Complete()) return false;
        AddPoints(task.PointsReward);
        return true;
    }

    /// <summary>
    /// Marks the task as deleted.
    /// </summary>
    /// <param name="taskId">Task identifier.</param>
    /// <returns>True if deleted successfully.</returns>
    public bool DeleteTask(Guid taskId)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        return task != null && task.SetStatus(TaskStatusEnum.Deleted);
    }

    /// <summary>
    /// Gets a task by identifier.
    /// </summary>
    /// <param name="taskId">Task identifier.</param>
    /// <returns>Task if found, otherwise null.</returns>
    public TodoTask? GetTask(Guid taskId) => _tasks.FirstOrDefault(t => t.Id == taskId);

    /// <summary>
    /// Adds points to the user's total.
    /// </summary>
    /// <param name="points">Points to add.</param>
    public void AddPoints(Points points)
    {
        TotalPoints = new Points(TotalPoints.Value + points.Value);
    }

    public override string ToString() => $"{Username} ({TotalPoints.Value} pts)";
}