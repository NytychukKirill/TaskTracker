using Microsoft.AspNetCore.Mvc;
using TaskTracker.DTOs.ProjectDTO;
using TaskTracker.Service.Common;
using TaskTracker.Service.ProjectServices;

namespace TaskTracker.Controllers;

[Route("api/v1/projects")]
[ApiController]
public class ProjectsController(IProjectService projectService) : ControllerBase
{
    //temporary id
    private static readonly Guid OwnerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectResponse>>> GetAll()
    {
        return Ok(await projectService.GetAllProjectsAsync(OwnerId));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProjectResponse?>> GetById(Guid id)
    {
        var project = await projectService.GetProjectByIdAsync(id, OwnerId);
        {
            if (project == null)
            {
                return NotFound();
            }
            return Ok(project);
        }
    }

    [HttpPost]
    public async Task<ActionResult<ProjectResponse>> Create(CreateProjectRequest request)
    {
        var project = await projectService.CreateProjectAsync(request, OwnerId);
        if (project == null)
        {
            return Conflict();
        }
        return CreatedAtAction(nameof(GetById), new { id = project.Id }, project);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateProjectRequest request)
    {
        var result = await projectService.UpdateProjectAsync(id, request, OwnerId);
        return result switch
        {
            UpdateResult.Success => NoContent(),
            UpdateResult.NotFound => NotFound(),
            _ => Conflict()
        };
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await projectService.DeleteProjectAsync(id, OwnerId);

        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
}