using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Models;

public class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public User Owner { get; set; } = null!;
    
    [Required]
    [MinLength(1, ErrorMessage = "Nane must be at least 1 characters long.")]
    [MaxLength(100, ErrorMessage = "Name must be less than 100 characters long.")]
    public string Name { get; set; } = String.Empty;
    
    [MaxLength(500, ErrorMessage = "Description must be less than 500 characters long.")]
    public string Description { get; set; } = String.Empty;

    public List<TaskItem> Tasks { get; set; } = [];
}