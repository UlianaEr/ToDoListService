using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoListService.Domain;
using ToDoListService.ValueObjects;
using ToDoListService.ValueObjects.Validators;

namespace ToDoListService.Infrastructure.EntityFramework.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Username)
            .IsRequired()
            .HasConversion(username => username.Value, str => new Username(str))
            .HasMaxLength(UsernameValidator.MAX_LENGTH);

        builder.Property(u => u.TotalPoints)
            .IsRequired()
            .HasConversion(points => points.Value, value => new Points(value));

        builder.HasMany(u => u.Tasks)
            .WithOne()
            .HasForeignKey("UserId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Metadata.FindNavigation(nameof(User.Tasks))?.SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}