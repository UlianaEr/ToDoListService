using ToDoListService.ValueObjects.Base;
using ToDoListService.ValueObjects.Validators;

namespace ToDoListService.ValueObjects;

/// <summary>
/// Represents type of the entity's content.
/// </summary>
/// <param name="content">The content of the entity.</param>
public class Content(string content) : ValueObject<string>(new ContentValidator(), content);