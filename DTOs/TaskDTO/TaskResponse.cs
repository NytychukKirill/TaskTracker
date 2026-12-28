using TaskTracker.Models.Enums;

namespace TaskTracker.DTOs.TaskDTO;

public record TaskResponse
{
    public required Guid Id { get; init; } 
    public required Guid ProjectId { get; init; } 
    public required string Title { get; init; } 
    public required string Description { get; init; }
    public required Status Status { get; init; }
    public required Priority Priority { get; init; } 
    public required DateTime? DueDate { get; init; }
    public required DateTime CreatedAt { get; init; } 
    public required DateTime UpdatedAt { get; init; } 
}