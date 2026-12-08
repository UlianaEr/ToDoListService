using Microsoft.EntityFrameworkCore;
using ToDoListService.Domain;
using ToDoListService.Domain.Repositories.Abstractions;
using ToDoListService.Infrastructure.EntityFramework;
using ToDoListService.ValueObjects;

namespace ToDoListService.Infrastructure.EntityFramework.RepositoriesEF;

public class EfCategoryRepository(ApplicationDbContext context)
    : EfRepository<Category, Guid>(context), ICategoryRepository
{
    private readonly DbSet<Category> _categories = context.Set<Category>();

    public Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken)
        => _categories.FirstOrDefaultAsync(c => c.Name.Equals(new CategoryName(name)), cancellationToken);

    public Task<IEnumerable<Category>> GetByUserAsync(Guid userId, CancellationToken cancellationToken)
        => _categories.AsNoTracking()
            .ToListAsync(cancellationToken)
            .ContinueWith(t => (IEnumerable<Category>)t.Result);
}