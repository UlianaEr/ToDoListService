using ToDoListService.ValueObjects.Base;
using ToDoListService.ValueObjects.Validators;

namespace ToDoListService.ValueObjects;

/// <summary>
/// Represents points value.
/// </summary>
/// <param name="value">The points value.</param>
public class Points(int value) : ValueObject<int>(new PointsValidator(), value);