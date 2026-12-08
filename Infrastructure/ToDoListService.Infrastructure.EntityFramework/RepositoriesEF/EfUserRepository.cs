using Microsoft.EntityFrameworkCore;
using ToDoListService.Domain;
using ToDoListService.Domain.Repositories.Abstractions;
using ToDoListService.Infrastructure.EntityFramework;
using ToDoListService.ValueObjects;

namespace ToDoListService.Infrastructure.EntityFramework.RepositoriesEF;

public class EfUserRepository(ApplicationDbContext context)
    : EfRepository<User, Guid>(context), IUserRepository
{
    private readonly DbSet<User> _users = context.Set<User>();

    public override Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _users.Include("_tasks")
        .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken)
        => _users.Include("_tasks")
        .FirstOrDefaultAsync(u => u.Username.Equals(new Username(username)), cancellationToken);
}