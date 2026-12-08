using ToDoListService.Domain;
using ToDoListService.Domain.Enums;
using ToDoListService.Domain.Repositories.Abstractions.Base;
using TaskStatusEnum = ToDoListService.Domain.Enums.TaskStatus;

namespace ToDoListService.Domain.Repositories.Abstractions;

public interface ITaskRepository : IRepository<TodoTask, Guid>
{
    Task<IEnumerable<TodoTask>> GetByUserAsync(Guid userId, CancellationToken cancellationToken);
    Task<IEnumerable<TodoTask>> GetByUserAndStatusAsync(Guid userId, TaskStatusEnum status, CancellationToken cancellationToken);
    Task<IEnumerable<TodoTask>> GetByUserAndCategoryAsync(Guid userId, Guid categoryId, CancellationToken cancellationToken);
    Task<IEnumerable<TodoTask>> SearchAsync(Guid userId, string searchTerm, CancellationToken cancellationToken);
}