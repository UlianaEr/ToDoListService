using ToDoListService.ValueObjects.Base;
using ToDoListService.ValueObjects.Exceptions;


namespace ToDoListService.ValueObjects.Validators;

/// <summary>
/// Defines a method that implements the validation of the DateTime.
/// </summary>
public class DueDateValidator : IValidator<DateTime?>
{
    /// <summary>
    /// Verifies the DateTime to make sure it is not in the past.
    /// </summary>
    /// <param name="value">A DateTime containing data.</param>
    /// <exception cref="ArgumentException"></exception>
    public void Validate(DateTime? value)
    {
        if (value.HasValue && value.Value < DateTime.UtcNow.Date)
            throw new ArgumentException("Due date cannot be in the past");
    }
}