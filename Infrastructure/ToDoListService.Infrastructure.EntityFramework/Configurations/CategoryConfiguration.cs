using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoListService.Domain;
using ToDoListService.ValueObjects;
using ToDoListService.ValueObjects.Validators;

namespace ToDoListService.Infrastructure.EntityFramework.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasConversion(name => name.Value, str => new CategoryName(str))
            .HasMaxLength(CategoryNameValidator.MAX_LENGTH);
    }
}