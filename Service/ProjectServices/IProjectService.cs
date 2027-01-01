using TaskTracker.DTOs.ProjectDTO;
using TaskTracker.Service.Common;

namespace TaskTracker.Service.ProjectServices;

public interface IProjectService
{
    Task<IEnumerable<ProjectResponse>> GetAllProjectsAsync(Guid ownerId);
    Task<ProjectResponse?>  CreateProjectAsync(CreateProjectRequest request, Guid ownerId);
    Task<ProjectResponse?> GetProjectByIdAsync(Guid id, Guid ownerId);
    Task<UpdateResult> UpdateProjectAsync(Guid id, UpdateProjectRequest request, Guid ownerId);
    Task<bool> DeleteProjectAsync(Guid id, Guid ownerId);
}