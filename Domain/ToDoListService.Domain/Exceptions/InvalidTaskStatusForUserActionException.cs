namespace ToDoListService.Domain.Exceptions;

public class InvalidTaskStatusForUserActionException(TodoTask task, ToDoListService.Domain.Enums.TaskStatus status)
    : InvalidOperationException($"Cannot perform on task with status {status}. Only active tasks allow user actions.")
{
    public TodoTask Task => task;
}