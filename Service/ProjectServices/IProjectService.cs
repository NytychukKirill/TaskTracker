using TaskTracker.DTOs.ProjectDTO;

namespace TaskTracker.Service.ProjectServices;

public interface IProjectService
{
    Task<IEnumerable<ProjectResponse>> GetAllProjectAsync(Guid ownerId);
    Task<ProjectResponse>  CreateProjectAsync(CreateProjectRequest request, Guid ownerId);
    Task<ProjectResponse?> GetProjectByIdAsync(Guid id, Guid ownerId);
    Task<bool> UpdateProjectAsync(Guid id, UpdateProjectRequest request, Guid ownerId);
    Task<bool> DeleteProjectAsync(Guid id, Guid ownerId);
}