using ToDoListService.ValueObjects.Base;
using ToDoListService.ValueObjects.Exceptions;


namespace ToDoListService.ValueObjects.Validators;

/// <summary>
/// Defines a method that implements the validation of the integer.
/// </summary>
public class PointsValidator : IValidator<int>
{
    /// <summary>
    /// The Points's max value
    /// </summary>
    public static int MAX_VALUE => 1000000;
    /// <summary>
    /// The Points's min value
    /// </summary>
    public static int MIN_VALUE => 0;
    /// <summary>
    /// Verifies the integer to make sure it is not negative.
    /// </summary>
    /// <param name="value">An integer containing data.</param>
    /// <exception cref="ArgumentException"></exception>
    public void Validate(int value)
    {
        if (value < MIN_VALUE)
            throw new ArgumentException("Points cannot be negative");
        if (value > MAX_VALUE)
            throw new ArgumentException($"Points cannot exceed {MAX_VALUE}");
    }
}