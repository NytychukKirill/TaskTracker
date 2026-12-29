using Microsoft.EntityFrameworkCore;
using TaskTracker.Data;
using TaskTracker.DTOs.ProjectDTO;
using TaskTracker.Models;

namespace TaskTracker.Service.ProjectServices;

public class ProjectService(AppDbContext db) : IProjectService
{
    public async Task<IEnumerable<ProjectResponse>> GetAllProjectAsync(Guid ownerId)
    {
        return await db.Projects
            .Where(p => p.OwnerId == ownerId)    
            .Select(x => new ProjectResponse
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description
            })
            .ToListAsync();
    }

    public async Task<ProjectResponse> CreateProjectAsync(CreateProjectRequest request, Guid ownerId)
    {
        var project = new Project
        {
            OwnerId = ownerId,
            Name = request.Name,
            Description = request.Description
        };
        
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        return new ProjectResponse()
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description
        };
    }

    public async Task<ProjectResponse?> GetProjectByIdAsync(Guid id, Guid ownerId)
    {
        var project = await db.Projects.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId);
        if (project == null)
        {
            return null;
        }

        return new ProjectResponse
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description
        };
    }

    public async Task<bool> UpdateProjectAsync(Guid id, UpdateProjectRequest request, Guid ownerId)
    {
        var project = await db.Projects.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId);
        if (project == null)
        {
            return false;
        }
        
        project.Name = request.Name;
        project.Description = request.Description;
        
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteProjectAsync(Guid id, Guid ownerId)
    {
        var project = await db.Projects.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId);
        if (project == null)
        {
            return false;
        }

        db.Projects.Remove(project);
        await db.SaveChangesAsync();
        return true;
    }
}