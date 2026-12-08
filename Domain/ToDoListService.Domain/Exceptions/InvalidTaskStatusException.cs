namespace ToDoListService.Domain.Exceptions;

public class InvalidTaskStatusException(TodoTask task, ToDoListService.Domain.Enums.TaskStatus status)
    : InvalidOperationException($"This task {task.Id} already and status is {status}")
{
    public TodoTask Task => task;
}