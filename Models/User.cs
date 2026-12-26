using System.ComponentModel.DataAnnotations;
using TaskTracker.Models.Enums;

namespace TaskTracker.Models;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [EmailAddress]
    public string Email { get; set; } = String.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = String.Empty;
    
    public Role Role { get; set; } = Role.User;
    public bool IsBlocked { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Project> Projects { get; set; } = [];
}