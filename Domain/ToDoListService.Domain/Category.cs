using ToDoListService.Domain.Base;
using ToDoListService.Domain.Exceptions;
using ToDoListService.ValueObjects;

namespace ToDoListService.Domain;

public class Category(Guid id, CategoryName name) : Entity<Guid>(id)
{
    public CategoryName Name { get; private set; } = name ?? throw new ArgumentNullValueException(nameof(name));

    /// <summary>
    /// Protected constructor for entity framework.
    /// </summary>
    protected Category() : this(default!, default!) { }

    /// <summary>
    /// Changes the category name.
    /// </summary>
    /// <param name="newName">New category name.</param>
    /// <returns>True if changed successfully.</returns>
    public bool ChangeName(CategoryName newName)
    {
        if (newName == null) throw new ArgumentNullValueException(nameof(newName));

        if (Name == newName) return false;

        Name = newName;
        return true;
    }
}