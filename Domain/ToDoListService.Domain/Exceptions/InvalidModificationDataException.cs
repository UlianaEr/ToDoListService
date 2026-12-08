namespace ToDoListService.Domain.Exceptions;

public class InvalidModificationDataException(TodoTask task, DateTime modificationData)
: ArgumentException($"The modification time {modificationData} is invalid for task id{task.Id}")
{
    public TodoTask Task => task;
    public DateTime ModificationData => modificationData;
}