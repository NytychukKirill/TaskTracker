using System.ComponentModel.DataAnnotations;
using TaskTracker.Models.Enums;

namespace TaskTracker.Models;

public class User
{
    public Guid Id { get; set; }
    
    [EmailAddress]
    public string Email { get; set; } = String.Empty;
    
    [Required]
    [MinLength(8,  ErrorMessage = "Password must be at least 8 characters long.")]
    public string PasswordHash { get; set; } = String.Empty;
    
    public Role Role { get; set; }
    public bool IsBlocked { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}