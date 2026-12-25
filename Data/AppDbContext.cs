using Microsoft.EntityFrameworkCore;
using TaskTracker.Models;

namespace TaskTracker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }
    
    DbSet<User> Users { get; set; }
    DbSet<TaskItem> TasksItems { get; set; }
    DbSet<Project> Projects { get; set; }
}