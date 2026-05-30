using Microsoft.EntityFrameworkCore;
using TaskBoardApi.Data;
using TaskBoardApi.Models;

namespace TaskBoardApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<TaskItem> Tasks { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<TaskItem>().HasData(
new TaskItem
{
    Id = 1,
    Title = "House",
    Description = "Дом",
    IsCompleted = true,
    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
},
new TaskItem
{
    Id = 2,
    Title = "Dog",
    Description = "Собака",
    IsCompleted = true,
    CreatedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)
},
new TaskItem
{
    Id = 3,
    Title = "Evening",
    Description = "Вечер",
    IsCompleted = false,
    CreatedAt = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc)
},
new TaskItem
{
    Id = 4,
    Title = "Project",
    Description = "Проект",
    IsCompleted = false,
    CreatedAt = new DateTime(2026, 1, 4, 0, 0, 0, DateTimeKind.Utc)
}
        );
    }
}