using Microsoft.EntityFrameworkCore;
using ToDoListService.Domain;
using ToDoListService.Domain.Enums;
using ToDoListService.Domain.Repositories.Abstractions;
using ToDoListService.Infrastructure.EntityFramework;
using TaskStatusEnum = ToDoListService.Domain.Enums.TaskStatus;

namespace ToDoListService.Infrastructure.EntityFramework.RepositoriesEF;

public class EfTaskRepository(ApplicationDbContext context)
    : EfRepository<TodoTask, Guid>(context), ITaskRepository
{
    private readonly DbSet<TodoTask> _tasks = context.Set<TodoTask>();

    public Task<IEnumerable<TodoTask>> GetByUserAsync(Guid userId, CancellationToken cancellationToken)
        => _tasks.Where(t => t.User.Id == userId)
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ContinueWith(t => (IEnumerable<TodoTask>)t.Result);

    public Task<IEnumerable<TodoTask>> GetByUserAndStatusAsync(Guid userId, TaskStatusEnum status, CancellationToken cancellationToken)
        => _tasks.Where(t => t.User.Id == userId && t.Status == status)
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ContinueWith(t => (IEnumerable<TodoTask>)t.Result);

    public Task<IEnumerable<TodoTask>> GetByUserAndCategoryAsync(Guid userId, Guid categoryId, CancellationToken cancellationToken)
        => _tasks.Where(t => t.User.Id == userId && t.Category != null && t.Category.Id == categoryId)
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ContinueWith(t => (IEnumerable<TodoTask>)t.Result);

    public Task<IEnumerable<TodoTask>> SearchAsync(Guid userId, string searchTerm, CancellationToken cancellationToken)
    {
        var lowerTerm = searchTerm.ToLower();
        return _tasks.Where(t => t.User.Id == userId &&
            (t.Title.Value.ToLower().Contains(lowerTerm) ||
             t.Content.Value.ToLower().Contains(lowerTerm)))
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ContinueWith(t => (IEnumerable<TodoTask>)t.Result);
    }
}