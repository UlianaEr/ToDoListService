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

        task = new TodoTask(title, contentParam, this, DateTime.UtcNow, dueDate, category, pointsReward);
        _tasks.Add(task);
        return true;
    }

    /// <summary>
    /// Updates all editable task fields.
    /// </summary>
    /// <param name="task">Task to update.</param>
    /// <param name="title">New title.</param>
    /// <param name="content">New content.</param>
    /// <param name="priority">New priority.</param>
    /// <param name="dueDate">New due date.</param>
    /// <param name="category">New category.</param>
    /// <param name="pointsReward">New points reward.</param>
    /// <returns>True if updated successfully.</returns>
    public bool UpdateTask(TodoTask task, Title title, Content content, TaskPriority priority,
        DueDate? dueDate, Category? category, Points pointsReward)
    {
        if (task == null || title == null || content == null || pointsReward == null)
            return false;
        if (!_tasks.Contains(task))
            return false;

        task.SetTitle(title);
        task.SetContent(content);
        task.SetPriority(priority);
        task.SetDueDate(dueDate);
        task.SetCategory(category);
        task.SetPointsReward(pointsReward);
        return true;
    }

    /// <summary>
    /// Completes the task and awards points.
    /// </summary>
    /// <param name="task">Task to complete.</param>
    /// <returns>True if completed successfully.</returns>
    public bool CompleteTask(TodoTask task)
    {
        if (task == null || !_tasks.Contains(task) || !task.Complete()) return false;
        AddPoints(task.PointsReward);
        return true;
    }

    /// <summary>
    /// Marks the task as deleted.
    /// </summary>
    /// <param name="task">Task to delete.</param>
    /// <returns>True if deleted successfully.</returns>
    public bool DeleteTask(TodoTask task)
    {
        return task != null && _tasks.Contains(task) && task.SetStatus(TaskStatusEnum.Deleted);
    }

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