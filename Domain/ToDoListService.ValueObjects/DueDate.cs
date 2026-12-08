using ToDoListService.ValueObjects.Base;
using ToDoListService.ValueObjects.Validators;

namespace ToDoListService.ValueObjects;

/// <summary>
/// Represents due date of the task.
/// </summary>
/// <param name="value">The due date of the entity.</param>
public class DueDate(DateTime? value) : ValueObject<DateTime?>(new DueDateValidator(), value);