using ToDoListService.Domain;
using ToDoListService.Domain.Enums;
using ToDoListService.ValueObjects;

namespace DomainApp;

internal class Program
{
    static void Main(string[] args)
    {
        var user = new User(Guid.NewGuid(), new Username("john"));

        user.CreateTask(new Title("Купить продукты"), new Content("Молоко, хлеб, яйца"), out var task);
        user.UpdateTaskPriority(task!.Id, TaskPriority.High);
        user.CompleteTask(task.Id);

        user.CreateTask(new Title("Сделать дз"), new Content("Математика"), out var task2);
        user.DeleteTask(task2!.Id);

        Console.WriteLine(user);
        Console.WriteLine(task);
        Console.WriteLine(task2);
    }
}