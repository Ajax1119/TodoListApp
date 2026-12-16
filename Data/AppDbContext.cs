using Microsoft.EntityFrameworkCore;
using TodoListApp.Models;

namespace TodoListApp.Data;

public class AppDbContext : DbContext
{
    public DbSet<TodoTask> Tasks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=todolist.db");
    }
}