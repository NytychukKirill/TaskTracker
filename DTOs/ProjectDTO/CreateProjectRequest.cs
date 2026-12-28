using System.ComponentModel.DataAnnotations;
using TaskTracker.Models;

namespace TaskTracker.DTOs.ProjectDTO;

public record CreateProjectRequest
{
    [Required]
    [MinLength(1)]
    [MaxLength(100)]
    public string Name { get; set; } = String.Empty;
    
    [MaxLength(500)]
    public string Description { get; set; } = String.Empty;
}