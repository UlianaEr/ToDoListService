using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoListService.Domain;
using ToDoListService.Domain.Enums;
using ToDoListService.ValueObjects;
using ToDoListService.ValueObjects.Validators;
using TaskStatusEnum = ToDoListService.Domain.Enums.TaskStatus;

namespace ToDoListService.Infrastructure.EntityFramework.Configurations;

public class TaskConfiguration : IEntityTypeConfiguration<TodoTask>
{
    public void Configure(EntityTypeBuilder<TodoTask> builder)
    {
        builder.ToTable("Tasks");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .IsRequired()
            .HasConversion(t => t.Value, str => new Title(str))
            .HasMaxLength(TitleValidator.MAX_LENGTH);

        builder.Property(t => t.Content)
            .IsRequired()
            .HasConversion(c => c.Value, str => new Content(str))
            .HasMaxLength(ContentValidator.MAX_LENGTH);

        builder.Property(t => t.Status)
            .HasDefaultValue(TaskStatusEnum.Created)
            .HasConversion<string>();

        builder.Property(t => t.Priority)
            .HasDefaultValue(TaskPriority.Medium)
            .HasConversion<string>();

        builder.Property(t => t.CreatedAt).IsRequired();

        builder.Property(t => t.UpdatedAt).IsRequired(false);

        builder.Property(t => t.DueDate)
            .IsRequired(false)
            .HasConversion(d => d != null ? d.Value : null, d => d != null ? new DueDate(d.Value) : null);

        builder.Property(t => t.PointsReward)
            .IsRequired()
            .HasConversion(p => p.Value, value => new Points(value));

        builder.HasOne(t => t.Category)
            .WithMany()
            .HasForeignKey("CategoryId")
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(t => t.User)
            .WithMany("_tasks")
            .HasForeignKey("UserId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}