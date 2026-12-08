using ToDoListService.Domain.Base;
using ToDoListService.Domain.Exceptions;
using ToDoListService.ValueObjects;

namespace ToDoListService.Domain;

public class Category(Guid id, CategoryName name) : Entity<Guid>(id)
{
    public CategoryName Name { get; private set; } = name ?? throw new ArgumentNullValueException(nameof(name));

    /// <summary>
    /// Change category name
    /// </summary>
    /// <param name="newName"></param>
    /// <returns></returns>
    public bool ChangeName(CategoryName newName)
    {
        if (newName == null) throw new ArgumentNullValueException(nameof(newName));

        if (Name == newName) return false;

        Name = newName;
        return true;
    }
}