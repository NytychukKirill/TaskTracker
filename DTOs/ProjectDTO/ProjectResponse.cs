using TaskTracker.Models;

namespace TaskTracker.DTOs.ProjectDTO;

public record ProjectResponse
{
    public required Guid Id { get; init; } 
    public required string Name { get; init; }
    public required string Description { get; init; }
}