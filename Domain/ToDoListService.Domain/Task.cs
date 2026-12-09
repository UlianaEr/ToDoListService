using ToDoListService.Domain.Base;
using ToDoListService.Domain.Enums;
using ToDoListService.Domain.Exceptions;
using ToDoListService.ValueObjects;
using TaskStatusEnum = ToDoListService.Domain.Enums.TaskStatus;

namespace ToDoListService.Domain
{
    public class TodoTask : Entity<Guid>
    {
        public Title Title { get; private set; } = null!;
        public Content Content { get; private set; } = null!;
        public DateTime CreatedAt { get; }
        public DateTime? UpdatedAt { get; private set; }
        public TaskStatusEnum Status { get; private set; } = TaskStatusEnum.Created;
        public TaskPriority Priority { get; private set; } = TaskPriority.Medium;
        public DueDate? DueDate { get; private set; }
        public Category? Category { get; private set; }
        public Points PointsReward { get; private set; } = new Points(10);
        public User User { get; private set; } = null!;

        /// <summary>
        /// Protected constructor for entity framework.
        /// </summary>
        protected TodoTask() : base(default!) { }

        public TodoTask(Title title, Content content, User user, DateTime createdAt, DueDate? dueDate = null, Category? category = null, Points? pointsReward = null)
            : this(Guid.NewGuid(), user, content, createdAt, title, dueDate, category, pointsReward) { }

        protected TodoTask(Guid id, User user, Content content, DateTime createdAt, Title title, DueDate? dueDate = null, Category? category = null, Points? pointsReward = null, DateTime? updatedAt = null)
            : base(id)
        {
            User = user ?? throw new ArgumentNullValueException(nameof(user));
            Content = content ?? throw new ArgumentNullValueException(nameof(content));
            Title = title ?? throw new ArgumentNullValueException(nameof(title));
            DueDate = dueDate;
            Category = category;
            PointsReward = pointsReward ?? new Points(10);

            if (updatedAt is not null && updatedAt < createdAt)
                throw new InvalidModificationDataException(this, updatedAt.Value);

            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Sets the task title.
        /// </summary>
        /// <param name="newTitle">New title.</param>
        /// <returns>True if updated successfully.</returns>
        public bool SetTitle(Title newTitle)
        {
            if (newTitle == null) return false;
            Title = newTitle;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        /// <summary>
        /// Sets the task content.
        /// </summary>
        /// <param name="newContent">New content.</param>
        /// <returns>True if updated successfully.</returns>
        public bool SetContent(Content newContent)
        {
            if (newContent == null) return false;
            Content = newContent;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        /// <summary>
        /// Sets the task status.
        /// </summary>
        /// <param name="newStatus">New status.</param>
        /// <returns>True if updated successfully.</returns>
        public bool SetStatus(TaskStatusEnum newStatus)
        {
            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        /// <summary>
        /// Sets the task priority.
        /// </summary>
        /// <param name="newPriority">New priority.</param>
        /// <returns>True if updated successfully.</returns>
        public bool SetPriority(TaskPriority newPriority)
        {
            Priority = newPriority;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        /// <summary>
        /// Sets the task due date.
        /// </summary>
        /// <param name="dueDate">New due date.</param>
        /// <returns>True if updated successfully.</returns>
        public bool SetDueDate(DueDate? dueDate)
        {
            DueDate = dueDate;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        /// <summary>
        /// Sets the task category.
        /// </summary>
        /// <param name="category">New category.</param>
        /// <returns>True if updated successfully.</returns>
        public bool SetCategory(Category? category)
        {
            Category = category;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        /// <summary>
        /// Sets the task points reward.
        /// </summary>
        /// <param name="points">New points reward.</param>
        /// <returns>True if updated successfully.</returns>
        public bool SetPointsReward(Points points)
        {
            if (points == null) return false;
            PointsReward = points;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        /// <summary>
        /// Completes the task.
        /// </summary>
        /// <returns>True if completed successfully.</returns>
        public bool Complete()
        {
            if (Status == TaskStatusEnum.Completed) return false;
            Status = TaskStatusEnum.Completed;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        public override string ToString()
        {
            var due = DueDate?.Value?.ToString("yyyy-MM-dd") ?? "не указана";
            var cat = Category?.Name?.Value ?? "не указана";
            return $"{Title} [{Priority}] Дата выполнения (Due date): {due}; Категория (Category): {cat}; Награда: {PointsReward.Value} очков ({CreatedAt:yyyy-MM-dd}; {Status})";
        }
    }
}