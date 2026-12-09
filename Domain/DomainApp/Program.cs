using ToDoListService.Domain;
using ToDoListService.Domain.Enums;
using ToDoListService.ValueObjects;

namespace DomainApp;

internal class Program
{
    static void Main(string[] args)
    {
        var user = new User(Guid.NewGuid(), new Username("john"));
        var groceriesCategory = new Category(Guid.NewGuid(), new CategoryName("Покупки"));
        var homeworkCategory = new Category(Guid.NewGuid(), new CategoryName("Учёба"));
        var groceriesDueDate = new DueDate(DateTime.UtcNow.Date.AddDays(2));
        var homeworkDueDate = new DueDate(DateTime.UtcNow.Date.AddDays(5));

        user.CreateTask(new Title("Купить продукты"), new Content("Молоко, хлеб, яйца"),
            out var task, groceriesDueDate, groceriesCategory, new Points(10));
        user.UpdateTask(task!, new Title("Купить продукты и напитки"),
            new Content("Молоко, хлеб, яйца и вода"), TaskPriority.High,
            groceriesDueDate, groceriesCategory, new Points(20));
        user.CompleteTask(task!);

        user.CreateTask(new Title("Сделать дз"), new Content("Математика"),
            out var task2, homeworkDueDate, homeworkCategory, new Points(10));
        user.DeleteTask(task2!);

        Console.WriteLine(user);
        Console.WriteLine(task);
        Console.WriteLine(task2);
    }
}