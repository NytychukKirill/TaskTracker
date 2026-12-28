using System.ComponentModel.DataAnnotations;
using TaskTracker.Models.Enums;

namespace TaskTracker.DTOs.TaskDTO;

public record UpdateTaskRequest
{
    [Required]
    [MinLength(1)]
    [MaxLength(200)]
    public string Title { get; init; } = String.Empty;
    
    [MaxLength(2000)]
    public string Description { get; init; } =  String.Empty;
    
    [Required]
    public Status? Status { get; init; }
    
    [Required]
    public Priority? Priority { get; init; }
    
    public DateTime? DueDate { get; init; }
}