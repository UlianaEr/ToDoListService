using ToDoListService.ValueObjects.Base;
using ToDoListService.ValueObjects.Validators;

namespace ToDoListService.ValueObjects;

/// <summary>
/// Represents type of the entity's category name.
/// </summary>
/// <param name="name">The category name of the entity.</param>
public class CategoryName(string name) : ValueObject<string>(new CategoryNameValidator(), name);