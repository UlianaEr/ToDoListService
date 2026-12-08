using ToDoListService.Domain;
using ToDoListService.Domain.Repositories.Abstractions.Base;


namespace ToDoListService.Domain.Repositories.Abstractions;

public interface IUserRepository : IRepository<User, Guid>
{
    // Since username is unique
    Task<User?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken);
}