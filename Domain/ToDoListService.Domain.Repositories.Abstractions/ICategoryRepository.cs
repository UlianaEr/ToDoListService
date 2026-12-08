using ToDoListService.Domain;
using ToDoListService.Domain.Repositories.Abstractions.Base;

namespace ToDoListService.Domain.Repositories.Abstractions;

public interface ICategoryRepository : IRepository<Category, Guid>
{
    Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task<IEnumerable<Category>> GetByUserAsync(Guid userId, CancellationToken cancellationToken);
}