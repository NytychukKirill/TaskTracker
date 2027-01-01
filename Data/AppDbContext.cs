using Microsoft.EntityFrameworkCore;
using TaskTracker.Models;
using TaskTracker.Models.Enums;

namespace TaskTracker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }
    
    public DbSet<User> Users { get; set; }
    public DbSet<TaskItem> TasksItems { get; set; }
    public DbSet<Project> Projects { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Project>()
            .HasIndex(p => new { p.OwnerId, p.Name })
            .IsUnique();
        
        //temporary user
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Email = "test@example.com",
            PasswordHash = "temporary",
            Role = Role.User,
            CreatedAt = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}