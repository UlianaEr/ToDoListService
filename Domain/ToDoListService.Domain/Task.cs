using ToDoListService.Domain.Base;
using ToDoListService.Domain.Enums;
using ToDoListService.Domain.Exceptions;
using ToDoListService.ValueObjects;
using TaskStatusEnum = ToDoListService.Domain.Enums.TaskStatus;

namespace ToDoListService.Domain
{
    public class TodoTask : Entity<Guid>
    {
        public Title Title { get; private set; }
        public Content Content { get; private set; }
        public DateTime CreatedAt { get; }
        public DateTime? UpdatedAt { get; private set; }
        public TaskStatusEnum Status { get; private set; } = TaskStatusEnum.Created;
        public TaskPriority Priority { get; private set; } = TaskPriority.Medium;
        public DueDate? DueDate { get; private set; }
        public Category? Category { get; private set; }
        public Points PointsReward { get; private set; } = new Points(10);
        public Guid UserId { get; }

        protected TodoTask() { }

        public TodoTask(Title title, Content content, Guid userId, DateTime createdAt, DueDate? dueDate = null, Category? category = null, Points? pointsReward = null)
            : this(Guid.NewGuid(), userId, content, createdAt, title, dueDate, category, pointsReward) { }

        protected TodoTask(Guid id, Guid userId, Content content, DateTime createdAt, Title title, DueDate? dueDate = null, Category? category = null, Points? pointsReward = null, DateTime? updatedAt = null)
            : base(id)
        {
            UserId = userId;
            Content = content ?? throw new ArgumentNullException(nameof(content));
            Title = title ?? throw new ArgumentNullException(nameof(title));
            DueDate = dueDate;
            Category = category;
            PointsReward = pointsReward ?? new Points(10);

            if (updatedAt is not null && updatedAt < createdAt)
                throw new InvalidModificationDataException(this, updatedAt.Value);

            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public bool SetTitle(Title newTitle)
        {
            if (newTitle == null) return false;
            Title = newTitle;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        public bool SetContent(Content newContent)
        {
            if (newContent == null) return false;
            Content = newContent;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        public bool SetStatus(TaskStatusEnum newStatus)
        {
            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        public bool SetPriority(TaskPriority newPriority)
        {
            Priority = newPriority;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        public bool SetDueDate(DueDate? dueDate)
        {
            DueDate = dueDate;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        public bool SetCategory(Category? category)
        {
            Category = category;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        public bool SetPointsReward(Points points)
        {
            if (points == null) return false;
            PointsReward = points;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        public bool Complete()
        {
            if (Status == TaskStatusEnum.Completed) return false;
            Status = TaskStatusEnum.Completed;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        public override string ToString()
        {
            var due = DueDate?.Value?.ToString("yyyy-MM-dd") ?? "no due date";
            var cat = Category?.Name?.Value ?? "no category";
            return $"{Title} [{Priority}] Due: {due} Cat: {cat} Reward: {PointsReward.Value}pts ({CreatedAt:yyyy-MM-dd} {Status})";
        }
    }
}