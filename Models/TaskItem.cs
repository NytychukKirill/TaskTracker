using System.ComponentModel.DataAnnotations;
using TaskTracker.Models.Enums;

namespace TaskTracker.Models;

public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; } 
    
    [Required]
    [MinLength(1,  ErrorMessage = "Title must be at least 1 characters long.")]
    [MaxLength(200, ErrorMessage = "Title must be at most 200 characters long.")]
    public string Title { get; set; } =  String.Empty;
    
    [MaxLength(2000,  ErrorMessage = "Description must be at most 2000 characters long.")]
    public string Description { get; set; } =  String.Empty;

    public Project Project { get; set; } = null!;
    public Status Status { get; set; } = Status.Todo;
    public Priority Priority { get; set; } = Priority.Medium;
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; } =  DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } =  DateTime.UtcNow; 
}